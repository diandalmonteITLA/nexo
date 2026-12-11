using Core.Application.DTOs.Quote;
using Core.Application.Interfaces;
using Core.Domain.Entities;
using Core.Domain.Enums;
using Core.Domain.Interfaces;

namespace Core.Application.Services
{
    public class QuoteRequestService : IQuoteRequestService
    {
        private const int MaxProfessionalsPerRequest = 20;
        private const int MaxImagesPerRequest = 3;
        private const decimal MaxQuoteAmount = 10000000m;

        private readonly IQuoteRequestRepository _repository;
        private readonly IProfessionalProfileRepository _profileRepository;
        private readonly IAccountService _accountService;

        public QuoteRequestService(
            IQuoteRequestRepository repository,
            IProfessionalProfileRepository profileRepository,
            IAccountService accountService)
        {
            _repository = repository;
            _profileRepository = profileRepository;
            _accountService = accountService;
        }

        public async Task<QuoteRequestResponseDto> CreateAsync(CreateQuoteRequestDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.ClientUserId))
            {
                return CreateError("No se pudo identificar al cliente autenticado.");
            }

            var professionalIds = (dto.ProfessionalProfileIds ?? new List<int>())
                .Where(id => id > 0)
                .Distinct()
                .ToList();

            if (professionalIds.Count == 0)
            {
                return CreateError("Debe seleccionar al menos un profesional.");
            }

            if (professionalIds.Count > MaxProfessionalsPerRequest)
            {
                return CreateError($"Puede solicitar cotizaciones a un máximo de {MaxProfessionalsPerRequest} profesionales a la vez.");
            }

            var description = (dto.Description ?? string.Empty).Trim();
            if (description.Length < 20)
            {
                return CreateError("La descripción del problema debe tener al menos 20 caracteres.");
            }

            if (description.Length > 1024)
            {
                return CreateError("La descripción del problema no puede exceder 1024 caracteres.");
            }

            var location = (dto.Location ?? string.Empty).Trim();
            if (location.Length < 3 || location.Length > 150)
            {
                return CreateError("La ubicación o sector debe tener entre 3 y 150 caracteres.");
            }

            if (dto.Specialty == Specialty.None || !Enum.IsDefined(dto.Specialty))
            {
                return CreateError("Debe seleccionar la categoría del servicio.");
            }

            if ((dto.Images?.Count ?? 0) > MaxImagesPerRequest)
            {
                return CreateError($"Puede adjuntar un máximo de {MaxImagesPerRequest} fotografías.");
            }

            var profiles = new List<ProfessionalProfile>();
            foreach (var professionalId in professionalIds)
            {
                var profile = await _profileRepository.GetByIdAsync(professionalId);
                if (profile == null || !profile.IsActive)
                {
                    return CreateError("Uno de los profesionales seleccionados ya no está disponible.");
                }

                if (profile.Specialty != dto.Specialty)
                {
                    return CreateError("Selecciona únicamente profesionales de la categoría del servicio.");
                }

                profiles.Add(profile);
            }

            var request = new QuoteRequest
            {
                ClientUserId = dto.ClientUserId,
                Specialty = dto.Specialty,
                Location = location,
                Description = description,
                Status = QuoteRequestStatus.Pending
            };

            foreach (var profile in profiles)
            {
                request.Recipients.Add(new QuoteRequestProfessional
                {
                    ProfessionalProfileId = profile.Id,
                    Status = QuoteRecipientStatus.Pending
                });
            }

            foreach (var image in dto.Images ?? new List<QuoteRequestImageDto>())
            {
                if (string.IsNullOrWhiteSpace(image.FilePath))
                {
                    continue;
                }

                request.Images.Add(new QuoteRequestImage
                {
                    FilePath = image.FilePath,
                    OriginalFileName = image.OriginalFileName
                });
            }

            await _repository.AddAsync(request);

            return new QuoteRequestResponseDto
            {
                QuoteRequestId = request.Id
            };
        }

        public async Task<List<QuoteRequestSummaryDto>> GetClientRequestsAsync(string clientUserId)
        {
            var requests = await _repository.GetByClientAsync(clientUserId);
            return requests.Select(MapSummary).ToList();
        }

        public async Task<QuoteRequestDetailDto?> GetClientRequestAsync(int id, string clientUserId)
        {
            var request = await _repository.GetByIdWithDetailsAsync(id);
            if (request == null || request.ClientUserId != clientUserId)
            {
                return null;
            }

            return await MapDetailAsync(request);
        }

        public async Task<List<ProfessionalQuoteRequestDto>> GetProfessionalRequestsAsync(string professionalUserId)
        {
            var requests = await _repository.GetByProfessionalUserIdAsync(professionalUserId);
            var result = new List<ProfessionalQuoteRequestDto>();

            foreach (var request in requests)
            {
                var recipient = request.Recipients.FirstOrDefault(r => r.ProfessionalProfile.UserId == professionalUserId);
                if (recipient == null)
                {
                    continue;
                }

                result.Add(await MapProfessionalRequestAsync(recipient));
            }

            return result;
        }

        public async Task<ProfessionalQuoteRequestDto?> GetProfessionalRequestAsync(int recipientId, string professionalUserId)
        {
            var recipient = await _repository.GetRecipientWithDetailsAsync(recipientId);
            if (recipient == null || recipient.ProfessionalProfile.UserId != professionalUserId)
            {
                return null;
            }

            return await MapProfessionalRequestAsync(recipient);
        }

        public async Task<QuoteActionResponseDto> SubmitQuoteAsync(int recipientId, string professionalUserId, SubmitQuoteDto dto)
        {
            var recipient = await _repository.GetRecipientWithDetailsAsync(recipientId);
            if (recipient == null || recipient.ProfessionalProfile.UserId != professionalUserId)
            {
                return ActionError("Solicitud de cotización no encontrada.");
            }

            if (recipient.Quote != null || recipient.Status != QuoteRecipientStatus.Pending)
            {
                return ActionError("Ya enviaste una cotización para esta solicitud.", recipient.QuoteRequestId);
            }

            if (recipient.QuoteRequest.Status is QuoteRequestStatus.Accepted or QuoteRequestStatus.Cancelled or QuoteRequestStatus.Closed)
            {
                return ActionError("La solicitud ya no está disponible para cotizar.", recipient.QuoteRequestId);
            }

            if (dto.Amount <= 0 || dto.Amount > MaxQuoteAmount)
            {
                return ActionError("El monto estimado debe ser mayor que cero y no puede exceder RD$10,000,000.", recipient.QuoteRequestId);
            }

            var estimatedDuration = (dto.EstimatedDuration ?? string.Empty).Trim();
            if (estimatedDuration.Length == 0)
            {
                return ActionError("Debe indicar el tiempo apróximado de ejecución.", recipient.QuoteRequestId);
            }

            if (estimatedDuration.Length > 100)
            {
                return ActionError("El tiempo estimado no puede exceder 100 caracteres.", recipient.QuoteRequestId);
            }

            var comments = dto.Comments?.Trim();
            if (comments?.Length > 1000)
            {
                return ActionError("Los comentarios no pueden exceder 1000 caracteres.", recipient.QuoteRequestId);
            }

            recipient.Quote = new Quote
            {
                QuoteRequestProfessionalId = recipient.Id,
                Amount = dto.Amount,
                EstimatedDuration = estimatedDuration,
                Comments = comments,
                Status = QuoteStatus.Pending,
                RespondedAt = DateTime.UtcNow
            };
            recipient.Status = QuoteRecipientStatus.Quoted;

            if (recipient.QuoteRequest.Status == QuoteRequestStatus.Pending)
            {
                recipient.QuoteRequest.Status = QuoteRequestStatus.Quoted;
            }

            await _repository.SaveChangesAsync();

            return new QuoteActionResponseDto
            {
                QuoteRequestId = recipient.QuoteRequestId
            };
        }

        public async Task<QuoteActionResponseDto> AcceptQuoteAsync(int quoteId, string clientUserId)
        {
            var quote = await _repository.GetQuoteWithDetailsAsync(quoteId);
            if (quote == null)
            {
                return ActionError("Cotización no encontrada.");
            }

            var recipient = quote.QuoteRequestProfessional;
            var request = recipient.QuoteRequest;

            if (request.ClientUserId != clientUserId)
            {
                return ActionError("No tiene permiso para modificar esta solicitud.");
            }

            if (request.Status == QuoteRequestStatus.Accepted)
            {
                return ActionError("Ya existe una cotización aceptada para esta solicitud.", request.Id);
            }

            if (quote.Status != QuoteStatus.Pending)
            {
                return ActionError("Esta cotización ya no está disponible para aceptar.", request.Id);
            }

            quote.Status = QuoteStatus.Accepted;
            recipient.Status = QuoteRecipientStatus.Accepted;

            foreach (var other in request.Recipients)
            {
                if (other.Id == recipient.Id)
                {
                    continue;
                }

                if (other.Status is QuoteRecipientStatus.Pending or QuoteRecipientStatus.Quoted)
                {
                    other.Status = QuoteRecipientStatus.Rejected;
                }

                if (other.Quote != null && other.Quote.Status == QuoteStatus.Pending)
                {
                    other.Quote.Status = QuoteStatus.Rejected;
                }
            }

            request.Status = QuoteRequestStatus.Accepted;
            await _repository.SaveChangesAsync();

            return new QuoteActionResponseDto
            {
                QuoteRequestId = request.Id
            };
        }

        public async Task<QuoteActionResponseDto> RejectQuoteAsync(int quoteId, string clientUserId)
        {
            var quote = await _repository.GetQuoteWithDetailsAsync(quoteId);
            if (quote == null)
            {
                return ActionError("Cotización no encontrada.");
            }

            var recipient = quote.QuoteRequestProfessional;
            var request = recipient.QuoteRequest;

            if (request.ClientUserId != clientUserId)
            {
                return ActionError("No tiene permiso para modificar esta solicitud.");
            }

            if (quote.Status != QuoteStatus.Pending)
            {
                return ActionError("Esta cotización ya no está disponible para rechazar.", request.Id);
            }

            quote.Status = QuoteStatus.Rejected;
            recipient.Status = QuoteRecipientStatus.Rejected;

            var hasPendingQuote = request.Recipients.Any(r => r.Quote != null && r.Quote.Status == QuoteStatus.Pending);
            var hasPendingRecipient = request.Recipients.Any(r => r.Status == QuoteRecipientStatus.Pending);
            if (!hasPendingQuote && !hasPendingRecipient)
            {
                request.Status = QuoteRequestStatus.Closed;
            }

            await _repository.SaveChangesAsync();

            return new QuoteActionResponseDto
            {
                QuoteRequestId = request.Id
            };
        }

        private static QuoteRequestResponseDto CreateError(string message)
        {
            return new QuoteRequestResponseDto
            {
                HasError = true,
                Error = message
            };
        }

        private static QuoteActionResponseDto ActionError(string message, int quoteRequestId = 0)
        {
            return new QuoteActionResponseDto
            {
                HasError = true,
                Error = message,
                QuoteRequestId = quoteRequestId
            };
        }

        private static QuoteRequestSummaryDto MapSummary(QuoteRequest request)
        {
            var acceptedQuote = request.Recipients
                .FirstOrDefault(r => r.Quote != null && r.Quote.Status == QuoteStatus.Accepted)
                ?.Quote;

            var pendingAmounts = request.Recipients
                .Where(r => r.Quote != null && r.Quote.Status == QuoteStatus.Pending)
                .Select(r => (decimal?)r.Quote!.Amount)
                .ToList();

            return new QuoteRequestSummaryDto
            {
                Id = request.Id,
                Specialty = request.Specialty,
                Location = request.Location,
                Description = request.Description,
                Status = request.Status,
                CreatedAt = request.CreatedAt,
                RecipientCount = request.Recipients.Count,
                QuoteCount = request.Recipients.Count(r => r.Quote != null),
                LowestQuote = acceptedQuote?.Amount
                    ?? (pendingAmounts.Count == 0 ? null : pendingAmounts.Min())
            };
        }

        private async Task<QuoteRequestDetailDto> MapDetailAsync(QuoteRequest request)
        {
            var dto = new QuoteRequestDetailDto
            {
                Id = request.Id,
                Description = request.Description,
                Specialty = request.Specialty,
                Location = request.Location,
                Status = request.Status,
                CreatedAt = request.CreatedAt,
                Images = request.Images
                    .OrderBy(i => i.Id)
                    .Select(i => new QuoteRequestImageDto
                    {
                        FilePath = i.FilePath,
                        OriginalFileName = i.OriginalFileName
                    })
                    .ToList()
            };

            foreach (var recipient in request.Recipients.OrderBy(r => r.ProfessionalProfileId))
            {
                var profile = recipient.ProfessionalProfile;
                var user = await _accountService.GetUserById(profile.UserId);
                var professionalName = user == null
                    ? "Profesional no disponible"
                    : $"{user.Name} {user.LastName}".Trim();

                dto.Recipients.Add(new QuoteRecipientDto
                {
                    RecipientId = recipient.Id,
                    ProfessionalProfileId = profile.Id,
                    ProfessionalName = professionalName,
                    ProfessionalEmail = user?.Email ?? string.Empty,
                    ProfessionalPhone = user?.Phone ?? string.Empty,
                    Specialty = profile.Specialty,
                    Status = recipient.Status,
                    Quote = MapQuote(recipient.Quote)
                });

                if (!dto.HasAcceptedQuote && recipient.Status == QuoteRecipientStatus.Accepted && recipient.Quote != null)
                {
                    dto.HasAcceptedQuote = true;
                    dto.AcceptedProfessionalName = professionalName;
                    dto.AcceptedAmount = recipient.Quote.Amount;
                }
            }

            return dto;
        }

        private async Task<ProfessionalQuoteRequestDto> MapProfessionalRequestAsync(QuoteRequestProfessional recipient)
        {
            var request = recipient.QuoteRequest;
            var client = await _accountService.GetUserById(request.ClientUserId);

            return new ProfessionalQuoteRequestDto
            {
                RecipientId = recipient.Id,
                QuoteRequestId = request.Id,
                ClientName = client == null ? "Cliente" : $"{client.Name} {client.LastName}".Trim(),
                ClientEmail = client?.Email ?? string.Empty,
                ClientPhone = client?.Phone ?? string.Empty,
                Specialty = request.Specialty,
                Location = request.Location,
                Description = request.Description,
                RequestStatus = request.Status,
                RecipientStatus = recipient.Status,
                CreatedAt = request.CreatedAt,
                Images = request.Images
                    .OrderBy(i => i.Id)
                    .Select(i => new QuoteRequestImageDto
                    {
                        FilePath = i.FilePath,
                        OriginalFileName = i.OriginalFileName
                    })
                    .ToList(),
                Quote = MapQuote(recipient.Quote)
            };
        }

        private static QuoteDto? MapQuote(Quote? quote)
        {
            if (quote == null)
            {
                return null;
            }

            return new QuoteDto
            {
                Id = quote.Id,
                Amount = quote.Amount,
                EstimatedDuration = quote.EstimatedDuration,
                Comments = quote.Comments,
                Status = quote.Status,
                RespondedAt = quote.RespondedAt
            };
        }
    }
}
