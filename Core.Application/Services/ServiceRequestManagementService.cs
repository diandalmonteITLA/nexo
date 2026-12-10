using System.Globalization;
using Core.Application.DTOs.ServiceRequest;
using Core.Application.DTOs.User;
using Core.Application.Interfaces;
using Core.Application.ViewModels.ServiceRequest;
using Core.Domain.Entities;
using Core.Domain.Enums;
using Core.Domain.Interfaces;

namespace Core.Application.Services
{
    /// <summary>
    /// HU11: gestión de servicios solicitados. El profesional visualiza las solicitudes que le asignaron
    /// los clientes, actualiza su estado, edita la programación y deja trazabilidad de cada cambio.
    /// </summary>
    public class ServiceRequestManagementService : IServiceRequestManagementService
    {
        private const string ProfileNotFoundError = "Aún no tienes un perfil profesional. Completa tu perfil primero para recibir solicitudes.";
        private const string RequestNotFoundError = "La solicitud no existe o no está asignada a ti.";
        private const string UnknownUserName = "Usuario";

        private readonly IServiceRequestRepository _requestRepository;
        private readonly IProfessionalProfileRepository _profileRepository;
        private readonly IUserNotificationRepository _notificationRepository;
        private readonly IAccountService _accountService;

        public ServiceRequestManagementService(
            IServiceRequestRepository requestRepository,
            IProfessionalProfileRepository profileRepository,
            IUserNotificationRepository notificationRepository,
            IAccountService accountService)
        {
            _requestRepository = requestRepository;
            _profileRepository = profileRepository;
            _notificationRepository = notificationRepository;
            _accountService = accountService;
        }

        // ---------------------------------------------------------------------------------
        // Listado con filtros y búsqueda
        // ---------------------------------------------------------------------------------
        public async Task<List<ManagedServiceRequestDto>> GetProfessionalRequestsAsync(
            string professionalUserId,
            ServiceRequestStatus? status,
            string? search,
            DateTime? dateFrom,
            DateTime? dateTo)
        {
            var profile = await _profileRepository.GetByUserIdAsync(professionalUserId);
            if (profile == null)
            {
                return new List<ManagedServiceRequestDto>();
            }

            var requests = await _requestRepository.GetByProfessionalProfileIdAsync(profile.Id);
            var users = await LoadUsersAsync(requests.Select(r => r.ClientId));

            IEnumerable<ServiceRequest> query = requests;

            if (status.HasValue)
            {
                query = query.Where(r => r.Status == status.Value);
            }

            if (dateFrom.HasValue)
            {
                var from = dateFrom.Value.Date;
                query = query.Where(r => r.ScheduledDate.Date >= from);
            }

            if (dateTo.HasValue)
            {
                var to = dateTo.Value.Date;
                query = query.Where(r => r.ScheduledDate.Date <= to);
            }

            var term = search?.Trim();
            if (!string.IsNullOrEmpty(term))
            {
                var hasNumber = int.TryParse(term.TrimStart('#'), NumberStyles.None, CultureInfo.InvariantCulture, out var number);

                query = query.Where(r =>
                    (hasNumber && r.Id == number)
                    || GetFullName(users, r.ClientId).Contains(term, StringComparison.OrdinalIgnoreCase)
                    || r.Description.Contains(term, StringComparison.OrdinalIgnoreCase));
            }

            return query.Select(r => MapToListItem(r, users)).ToList();
        }

        // ---------------------------------------------------------------------------------
        // Detalle
        // ---------------------------------------------------------------------------------
        public async Task<ServiceRequestDetailDto?> GetRequestDetailAsync(string professionalUserId, int requestId)
        {
            var (request, _) = await GetOwnedRequestAsync(professionalUserId, requestId);
            if (request == null)
            {
                return null;
            }

            var userIds = request.History.Select(h => h.ChangedByUserId).Append(request.ClientId);
            var users = await LoadUsersAsync(userIds);
            users.TryGetValue(request.ClientId, out var client);

            return new ServiceRequestDetailDto
            {
                Id = request.Id,
                ClientId = request.ClientId,
                ClientName = GetFullName(users, request.ClientId),
                ClientEmail = client?.Email,
                ClientPhone = client?.Phone,
                Description = request.Description,
                ScheduledDate = request.ScheduledDate,
                ScheduledTime = request.ScheduledTime,
                Address = request.Address,
                Status = request.Status,
                StatusReason = request.StatusReason,
                Observations = request.Observations,
                CreatedAt = request.CreatedAt,
                UpdatedAt = request.UpdatedAt,
                AllowedTransitions = request.Status.GetAllowedTransitions().ToList(),
                CanEdit = !request.Status.IsFinal(),
                History = request.History
                    .OrderByDescending(h => h.CreatedAt)
                    .ThenByDescending(h => h.Id)
                    .Select(h => new ServiceRequestHistoryDto
                    {
                        PreviousStatus = h.PreviousStatus,
                        NewStatus = h.NewStatus,
                        ChangedByName = GetFullName(users, h.ChangedByUserId),
                        Comment = h.Comment,
                        CreatedAt = h.CreatedAt
                    })
                    .ToList()
            };
        }

        // ---------------------------------------------------------------------------------
        // Cambio de estado
        // ---------------------------------------------------------------------------------
        public async Task<(bool HasError, string? Error)> ChangeStatusAsync(string professionalUserId, ChangeServiceRequestStatusViewModel vm)
        {
            var (request, error) = await GetOwnedRequestAsync(professionalUserId, vm.Id);
            if (request == null)
            {
                return (true, error);
            }

            var current = request.Status;
            var target = vm.NewStatus;

            if (current.IsFinal())
            {
                return (true, $"La solicitud está {current.GetDisplayName().ToLowerInvariant()} y ya no puede modificarse.");
            }

            if (!current.GetAllowedTransitions().Contains(target))
            {
                return (true, $"No se puede cambiar una solicitud de \"{current.GetDisplayName()}\" a \"{target.GetDisplayName()}\".");
            }

            var reason = string.IsNullOrWhiteSpace(vm.Reason) ? null : vm.Reason.Trim();

            if (target.RequiresReason() && reason == null)
            {
                return (true, "Debe indicar un motivo para rechazar o cancelar la solicitud.");
            }

            if (reason != null && reason.Length > 500)
            {
                return (true, "El motivo no puede superar los 500 caracteres.");
            }

            request.Status = target;
            request.StatusReason = target.RequiresReason() ? reason : null;
            request.UpdatedAt = DateTime.UtcNow;

            var historyComment = target.RequiresReason()
                ? $"Motivo: {reason}"
                : reason ?? $"Estado actualizado a \"{target.GetDisplayName()}\".";

            request.History.Add(new ServiceRequestHistory
            {
                PreviousStatus = current,
                NewStatus = target,
                ChangedByUserId = professionalUserId,
                Comment = historyComment
            });

            await _requestRepository.UpdateAsync(request);

            var message = $"Tu solicitud #{request.Id} ahora está en estado \"{target.GetDisplayName()}\".";
            if (target.RequiresReason())
            {
                message += $" Motivo: {reason}";
            }

            await NotifyClientAsync(request, message);
            return (false, null);
        }

        // ---------------------------------------------------------------------------------
        // Edición (fecha, hora y observaciones)
        // ---------------------------------------------------------------------------------
        public async Task<(bool HasError, string? Error)> UpdateRequestAsync(string professionalUserId, EditManagedServiceRequestViewModel vm)
        {
            var (request, error) = await GetOwnedRequestAsync(professionalUserId, vm.Id);
            if (request == null)
            {
                return (true, error);
            }

            if (request.Status.IsFinal())
            {
                return (true, $"La solicitud está {request.Status.GetDisplayName().ToLowerInvariant()} y ya no puede modificarse.");
            }

            var newDate = vm.ScheduledDate.Date;
            var newTime = vm.ScheduledTime?.Trim() ?? string.Empty;
            var newObservations = string.IsNullOrWhiteSpace(vm.Observations) ? null : vm.Observations.Trim();

            if (!TimeOnly.TryParseExact(newTime, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            {
                return (true, "La hora del servicio no es válida (formato HH:mm).");
            }

            if (newObservations != null && newObservations.Length > 1000)
            {
                return (true, "Las observaciones no pueden superar los 1000 caracteres.");
            }

            var scheduleChanged = request.ScheduledDate.Date != newDate || request.ScheduledTime != newTime;
            var observationsChanged = request.Observations != newObservations;

            if (!scheduleChanged && !observationsChanged)
            {
                return (true, "No realizaste ningún cambio.");
            }

            if (scheduleChanged && newDate < DateTime.Today)
            {
                return (true, "La fecha del servicio no puede ser anterior al día de hoy.");
            }

            var changes = new List<string>();
            var formattedDate = newDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

            if (scheduleChanged)
            {
                request.ScheduledDate = newDate;
                request.ScheduledTime = newTime;
                changes.Add($"Reprogramada para el {formattedDate} a las {newTime}");
            }

            if (observationsChanged)
            {
                request.Observations = newObservations;
                changes.Add("Observaciones actualizadas");
            }

            request.UpdatedAt = DateTime.UtcNow;
            request.History.Add(new ServiceRequestHistory
            {
                PreviousStatus = request.Status,
                NewStatus = request.Status,
                ChangedByUserId = professionalUserId,
                Comment = string.Join(". ", changes) + "."
            });

            await _requestRepository.UpdateAsync(request);

            if (scheduleChanged)
            {
                await NotifyClientAsync(
                    request,
                    $"Tu solicitud #{request.Id} fue reprogramada para el {formattedDate} a las {newTime}.");
            }

            return (false, null);
        }

        // ---------------------------------------------------------------------------------
        // Helpers
        // ---------------------------------------------------------------------------------

        /// <summary>Carga la solicitud solo si pertenece al profesional autenticado.</summary>
        private async Task<(ServiceRequest? Request, string? Error)> GetOwnedRequestAsync(string professionalUserId, int requestId)
        {
            var profile = await _profileRepository.GetByUserIdAsync(professionalUserId);
            if (profile == null)
            {
                return (null, ProfileNotFoundError);
            }

            var request = await _requestRepository.GetByIdWithHistoryAsync(requestId);
            if (request == null || request.ProfessionalProfileId != profile.Id)
            {
                return (null, RequestNotFoundError);
            }

            return (request, null);
        }

        private async Task NotifyClientAsync(ServiceRequest request, string message)
        {
            await _notificationRepository.AddAsync(new UserNotification
            {
                UserId = request.ClientId,
                ServiceRequestId = request.Id,
                Message = message
            });
        }

        private async Task<Dictionary<string, UserDto?>> LoadUsersAsync(IEnumerable<string> userIds)
        {
            var users = new Dictionary<string, UserDto?>();
            foreach (var id in userIds.Distinct())
            {
                users[id] = await _accountService.GetUserById(id);
            }

            return users;
        }

        private static string GetFullName(Dictionary<string, UserDto?> users, string userId)
        {
            if (users.TryGetValue(userId, out var user) && user != null)
            {
                var fullName = $"{user.Name} {user.LastName}".Trim();
                if (fullName.Length > 0)
                {
                    return fullName;
                }
            }

            return UnknownUserName;
        }

        private static ManagedServiceRequestDto MapToListItem(ServiceRequest request, Dictionary<string, UserDto?> users)
        {
            return new ManagedServiceRequestDto
            {
                Id = request.Id,
                ClientId = request.ClientId,
                ClientName = GetFullName(users, request.ClientId),
                Description = request.Description,
                ScheduledDate = request.ScheduledDate,
                ScheduledTime = request.ScheduledTime,
                Address = request.Address,
                Status = request.Status,
                StatusReason = request.StatusReason,
                CreatedAt = request.CreatedAt
            };
        }
    }
}
