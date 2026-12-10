using Core.Application.DTOs.Review;
using Core.Domain.Entities;

namespace Core.Application.Interfaces
{
    public enum ModerationAction { Hide, Restore, Delete, CloseAlerts }

    public interface IReputationService
    {
        Task<ProfessionalReputationDto?> GetProfessionalAsync(int profileId, string viewerUserId);
        Task<int?> GetProfileIdAsync(string userId);
        Task<bool> ReportAsync(int reviewId, string reporterUserId, string reason);
        Task<List<PublicReviewDto>> GetForModerationAsync();
        Task<(bool Found, List<string> RemovedPhotoUrls)> ModerateAsync(int reviewId, ModerationAction action);
        Task<List<Notification>> GetNotificationsAsync(string userId);
    }
}
