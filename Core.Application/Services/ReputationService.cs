using Core.Application.DTOs.Review;
using Core.Domain.Enums;
using Core.Application.Interfaces;
using Core.Domain.Entities;
using Core.Domain.Interfaces;

namespace Core.Application.Services
{
    public class ReputationService : IReputationService
    {
        private readonly IProfessionalProfileRepository _profiles;
        private readonly IServiceReviewRepository _reviews;
        private readonly INotificationRepository _notifications;
        private readonly IAccountService _accounts;

        public ReputationService(
            IProfessionalProfileRepository profiles,
            IServiceReviewRepository reviews,
            INotificationRepository notifications,
            IAccountService accounts)
        {
            _profiles = profiles;
            _reviews = reviews;
            _notifications = notifications;
            _accounts = accounts;
        }

        public static decimal? CalculateAverage(IEnumerable<ServiceReview> reviews)
        {
            var ratings = reviews.Where(r => !r.IsHidden && !r.IsDeleted).Select(r => r.Rating).ToList();
            return ratings.Count == 0 ? null : Math.Round((decimal)ratings.Average(), 2);
        }

        public async Task<int?> GetProfileIdAsync(string userId)
            => (await _profiles.GetByUserIdAsync(userId))?.Id;

        public async Task<ProfessionalReputationDto?> GetProfessionalAsync(int profileId, string viewerUserId)
        {
            var profile = await _profiles.GetByIdAsync(profileId);
            if (profile == null) return null;

            var user = await _accounts.GetUserById(profile.UserId);
            if (user == null) return null;

            var reviews = (await _reviews.GetByRevieweeUserIdAsync(profile.UserId))
                .Where(r => !r.IsHidden && !r.IsDeleted)
                .OrderByDescending(r => r.CreatedAt);

            var result = new ProfessionalReputationDto
            {
                ProfileId = profile.Id,
                FullName = $"{user.Name} {user.LastName}".Trim(),
                Specialty = profile.Specialty.GetDisplayName(),
                Description = profile.Description,
                Location = profile.Location,
                IsActive = profile.IsActive,
                AverageRating = CalculateAverage(reviews)
            };
            foreach (var review in reviews)
            {
                result.Reviews.Add(await ToDtoAsync(review, viewerUserId));
            }

            return result;
        }

        public async Task<bool> ReportAsync(int reviewId, string reporterUserId, string reason)
        {
            reason = reason?.Trim() ?? string.Empty;
            var review = await _reviews.GetByIdAsync(reviewId);
            if (review == null || review.IsHidden || review.IsDeleted
                || review.ReviewerUserId == reporterUserId
                || reason.Length is 0 or > 300
                || review.Reports.Any(r => r.ReporterUserId == reporterUserId))
            {
                return false;
            }

            review.Reports.Add(new ReviewReport { ReporterUserId = reporterUserId, Reason = reason });
            await _reviews.SaveChangesAsync();
            return true;
        }

        public async Task<List<PublicReviewDto>> GetForModerationAsync()
        {
            var result = new List<PublicReviewDto>();
            foreach (var review in await _reviews.GetForModerationAsync())
            {
                result.Add(await ToDtoAsync(review, string.Empty));
            }

            // Primero lo pendiente: alertas de soporte y reportes
            return result
                .OrderByDescending(r => r.SupportAlertPending || r.ReportReasons.Count > 0)
                .ThenByDescending(r => r.CreatedAt)
                .ToList();
        }

        public async Task<(bool Found, List<string> RemovedPhotoUrls)> ModerateAsync(int reviewId, ModerationAction action)
        {
            var review = await _reviews.GetByIdAsync(reviewId);
            if (review == null || review.IsDeleted) return (false, []);

            var removed = new List<string>();
            switch (action)
            {
                case ModerationAction.Hide:
                    review.IsHidden = true;
                    break;
                case ModerationAction.Restore:
                    review.IsHidden = false;
                    break;
                case ModerationAction.Delete:
                    // Borrado lógico: así no se puede volver a reseñar el mismo servicio
                    review.IsDeleted = true;
                    removed = review.Photos.Select(p => p.Url).ToList();
                    review.Photos.Clear();
                    review.Comment = null;
                    break;
            }

            review.SupportAlertPending = false;
            foreach (var report in review.Reports) report.IsResolved = true;
            review.UpdatedAt = DateTime.UtcNow;
            await _reviews.SaveChangesAsync();

            var profile = await _profiles.GetByUserIdAsync(review.RevieweeUserId);
            if (profile != null)
            {
                profile.AverageRating = CalculateAverage(await _reviews.GetByRevieweeUserIdAsync(profile.UserId));
                profile.UpdatedAt = DateTime.UtcNow;
                await _profiles.UpdateAsync(profile);
            }

            return (true, removed);
        }

        public async Task<List<Notification>> GetNotificationsAsync(string userId)
        {
            var items = await _notifications.GetByUserIdAsync(userId);
            await _notifications.MarkAllAsReadAsync(userId);
            return items;
        }

        private async Task<PublicReviewDto> ToDtoAsync(ServiceReview review, string viewerUserId)
        {
            var author = await _accounts.GetUserById(review.ReviewerUserId);
            return new PublicReviewDto
            {
                Id = review.Id,
                AuthorName = author == null ? "Usuario" : $"{author.Name} {author.LastName}".Trim(),
                Rating = review.Rating,
                Comment = review.Comment,
                CreatedAt = review.CreatedAt,
                IsMine = review.ReviewerUserId == viewerUserId,
                IsHidden = review.IsHidden,
                SupportAlertPending = review.SupportAlertPending,
                PhotoUrls = review.Photos.Select(p => p.Url).ToList(),
                ReportReasons = review.Reports.Where(r => !r.IsResolved).Select(r => r.Reason).ToList()
            };
        }
    }
}
