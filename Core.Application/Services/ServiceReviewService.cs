using Core.Application.DTOs.Review;
using Core.Application.DTOs.ServiceRequest;
using Core.Application.Interfaces;
using Core.Domain.Entities;
using Core.Domain.Enums;
using Core.Domain.Interfaces;

namespace Core.Application.Services
{
    public class ServiceReviewService : IServiceReviewService
    {
        private readonly IServiceRequestRepository _requestRepository;
        private readonly IProfessionalProfileRepository _profileRepository;
        private readonly IServiceReviewRepository _reviewRepository;

        private readonly INotificationRepository _notificationRepository;

        public ServiceReviewService(
            IServiceRequestRepository requestRepository,
            IProfessionalProfileRepository profileRepository,
            IServiceReviewRepository reviewRepository,
            INotificationRepository notificationRepository)
        {
            _notificationRepository = notificationRepository;
            _requestRepository = requestRepository;
            _profileRepository = profileRepository;
            _reviewRepository = reviewRepository;
        }

        public async Task<ServiceReviewPageDto?> GetReviewPageAsync(int serviceRequestId, string userId)
        {
            var request = await _requestRepository.GetByIdAsync(serviceRequestId);
            if (request == null)
            {
                return null;
            }

            var professional = await _profileRepository.GetByIdAsync(request.ProfessionalProfileId);
            if (professional == null)
            {
                return null;
            }

            var isClient = request.ClientId == userId;
            var isProfessional = professional.UserId == userId;
            if (!isClient && !isProfessional)
            {
                return null;
            }

            var reviews = await _reviewRepository.GetByServiceRequestIdAsync(serviceRequestId);
            var existingReview = reviews.FirstOrDefault(review => review.ReviewerUserId == userId);
            var revieweeUserId = isClient ? professional.UserId : request.ClientId;

            return new ServiceReviewPageDto
            {
                Request = new ServiceRequestDto
                {
                    Id = request.Id,
                    ClientId = request.ClientId,
                    ProfessionalProfileId = request.ProfessionalProfileId,
                    ProfessionalSpecialty = professional.Specialty.ToString(),
                    Description = request.Description,
                    ScheduledDate = request.ScheduledDate,
                    ScheduledTime = request.ScheduledTime,
                    Address = request.Address,
                    Status = request.Status,
                    StatusReason = request.StatusReason,
                    CreatedAt = request.CreatedAt
                },
                CanReview = request.Status == ServiceRequestStatus.Completed
                    && existingReview == null
                    && userId != revieweeUserId,
                CounterpartyLabel = isClient
                    ? $"Profesional {professional.Specialty}"
                    : "Cliente",
                ExistingReview = existingReview == null ? null : ToDto(existingReview, userId),
                Reviews = reviews
                    .Where(review => review.ReviewerUserId == userId || (!review.IsHidden && !review.IsDeleted))
                    .Select(review => ToDto(review, userId)).ToList()
            };
        }

        public async Task<(bool HasError, string? Error)> CreateAsync(
            int serviceRequestId,
            string reviewerUserId,
            int rating,
            string? comment,
            IReadOnlyCollection<string> photoUrls)
        {
            if (rating is < 1 or > 5)
            {
                return (true, "Selecciona una calificación entre 1 y 5 estrellas.");
            }

            if (comment?.Length > 500)
            {
                return (true, "El comentario no puede superar los 500 caracteres.");
            }

            if (photoUrls.Count > 5 || photoUrls.Any(url =>
                    string.IsNullOrWhiteSpace(url)
                    || url.Length > 500
                    || !url.StartsWith("/uploads/reviews/", StringComparison.Ordinal)))
            {
                return (true, "Las fotografías adjuntas no son válidas.");
            }

            var request = await _requestRepository.GetByIdAsync(serviceRequestId);
            if (request == null)
            {
                return (true, "La solicitud de servicio no existe.");
            }

            if (request.Status != ServiceRequestStatus.Completed)
            {
                return (true, "Solo puedes calificar servicios completados.");
            }

            var professional = await _profileRepository.GetByIdAsync(request.ProfessionalProfileId);
            if (professional == null)
            {
                return (true, "No se encontró el profesional asociado a la solicitud.");
            }

            var isClient = request.ClientId == reviewerUserId;
            var isProfessional = professional.UserId == reviewerUserId;
            if (!isClient && !isProfessional)
            {
                return (true, "No tienes permiso para calificar esta solicitud.");
            }

            var revieweeUserId = isClient ? professional.UserId : request.ClientId;
            if (reviewerUserId == revieweeUserId)
            {
                return (true, "No puedes calificarte a ti mismo.");
            }

            // La base en memoria no aplica índices únicos, por eso se valida aquí
            var previous = await _reviewRepository.GetByServiceRequestIdAsync(request.Id);
            if (previous.Any(item => item.ReviewerUserId == reviewerUserId))
            {
                return (true, "Ya enviaste una calificación para este servicio.");
            }

            var review = new ServiceReview
            {
                ServiceRequestId = request.Id,
                ReviewerUserId = reviewerUserId,
                RevieweeUserId = revieweeUserId,
                Rating = rating,
                Comment = string.IsNullOrWhiteSpace(comment) ? null : comment.Trim(),
                SupportAlertPending = rating <= 2,
                Photos = photoUrls.Select(url => new ServiceReviewPhoto { Url = url }).ToList()
            };

            if (!await _reviewRepository.AddAsync(review))
            {
                return (true, "Ya enviaste una calificación para este servicio.");
            }

            if (isClient)
            {
                var professionalReviews = await _reviewRepository.GetByRevieweeUserIdAsync(professional.UserId);
                professional.AverageRating = ReputationService.CalculateAverage(professionalReviews);
                professional.UpdatedAt = DateTime.UtcNow;
                await _profileRepository.UpdateAsync(professional);

                await _notificationRepository.AddAsync(new Notification
                {
                    UserId = professional.UserId,
                    Message = $"Recibiste una reseña de {rating} estrella(s) por el servicio #{request.Id}."
                });
            }

            return (false, null);
        }

        private static ServiceReviewDto ToDto(ServiceReview review, string userId)
        {
            return new ServiceReviewDto
            {
                Id = review.Id,
                Rating = review.Rating,
                Comment = review.IsDeleted ? "Reseña eliminada por moderación." : review.Comment,
                CreatedAt = review.CreatedAt,
                IsMine = review.ReviewerUserId == userId,
                PhotoUrls = review.Photos.Select(photo => photo.Url).ToList()
            };
        }
    }
}
