using Core.Application.DTOs.ServiceRequest;
using Core.Application.Interfaces;
using Core.Application.ViewModels.ServiceRequest;
using Core.Domain.Entities;
using Core.Domain.Enums;
using Core.Domain.Interfaces;

namespace Core.Application.Services
{
    public class ServiceRequestService : IServiceRequestService
    {
        private readonly IServiceRequestRepository _requestRepository;
        private readonly IProfessionalProfileRepository _profileRepository;
        private readonly IProfessionalProfileService _profileService;

        public ServiceRequestService(
            IServiceRequestRepository requestRepository,
            IProfessionalProfileRepository profileRepository,
            IProfessionalProfileService profileService)
        {
            _requestRepository = requestRepository;
            _profileRepository = profileRepository;
            _profileService = profileService;
        }

        public async Task<(bool HasError, string? Error)> CreateAsync(CreateServiceRequestViewModel vm, string clientId)
        {
            if (vm.ScheduledDate.Date < DateTime.Today)
            {
                return (true, "La fecha del servicio no puede ser anterior al día de hoy.");
            }

            var professional = await _profileRepository.GetByIdAsync(vm.ProfessionalProfileId);
            if (professional == null || !professional.IsActive)
            {
                return (true, "El profesional seleccionado no está disponible.");
            }

            var entity = new ServiceRequest
            {
                ClientId = clientId,
                ProfessionalProfileId = vm.ProfessionalProfileId,
                Description = vm.Description.Trim(),
                ScheduledDate = vm.ScheduledDate.Date,
                ScheduledTime = vm.ScheduledTime,
                Address = vm.Address.Trim(),
                Status = ServiceRequestStatus.Pending
            };

            entity.History.Add(new ServiceRequestHistory
            {
                PreviousStatus = null,
                NewStatus = ServiceRequestStatus.Pending,
                ChangedByUserId = clientId,
                Comment = "Solicitud creada por el cliente."
            });

            await _requestRepository.AddAsync(entity);
            return (false, null);
        }

        public async Task<bool> CompleteAsync(int requestId, string professionalUserId)
        {
            var profile = await _profileRepository.GetByUserIdAsync(professionalUserId);
            var request = await _requestRepository.GetByIdAsync(requestId);
            if (profile == null || request == null || request.ProfessionalProfileId != profile.Id
                || request.Status is not (ServiceRequestStatus.Pending or ServiceRequestStatus.Accepted))
            {
                return false;
            }

            request.Status = ServiceRequestStatus.Completed;
            request.UpdatedAt = DateTime.UtcNow;
            await _requestRepository.UpdateAsync(request);
            return true;
        }

        public async Task<List<ServiceRequestDto>> GetClientRequestsAsync(string clientId)
        {
            var requests = await _requestRepository.GetByClientIdAsync(clientId);
            return requests.Select(ToDto).ToList();
        }

        public async Task<List<ServiceRequestDto>> GetProfessionalRequestsAsync(string professionalUserId)
        {
            var profile = await _profileRepository.GetByUserIdAsync(professionalUserId);
            if (profile == null)
            {
                return [];
            }

            var requests = await _requestRepository.GetByProfessionalProfileIdAsync(profile.Id);
            return requests.Select(ToDto).ToList();
        }

        public async Task<List<ProfessionalOptionDto>> GetActiveProfessionalsAsync()
        {
            var professionals = await _profileService.GetAllActiveProfilesAsync();

            return professionals
                .Select(p => new ProfessionalOptionDto
                {
                    Id = p.Id,
                    DisplayText = $"{p.FullName} · {p.Specialty.GetDisplayName()} ({p.Location ?? "Sin ubicación"})"
                })
                .ToList();
        }

        private static ServiceRequestDto ToDto(ServiceRequest request) => new()
        {
            Id = request.Id,
            ClientId = request.ClientId,
            ProfessionalProfileId = request.ProfessionalProfileId,
            ProfessionalSpecialty = request.ProfessionalProfile?.Specialty.ToString() ?? "General",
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
