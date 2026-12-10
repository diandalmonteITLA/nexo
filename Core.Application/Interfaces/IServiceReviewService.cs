using Core.Application.DTOs.Review;

namespace Core.Application.Interfaces
{
    public interface IServiceReviewService
    {
        Task<ServiceReviewPageDto?> GetReviewPageAsync(int serviceRequestId, string userId);
        Task<(bool HasError, string? Error)> CreateAsync(
            int serviceRequestId,
            string reviewerUserId,
            int rating,
            string? comment,
            IReadOnlyCollection<string> photoUrls);
    }
}
