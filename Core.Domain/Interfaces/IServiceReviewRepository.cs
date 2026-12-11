using Core.Domain.Entities;

namespace Core.Domain.Interfaces
{
    public interface IServiceReviewRepository
    {
        Task<List<ServiceReview>> GetByServiceRequestIdAsync(int serviceRequestId);
        Task<List<ServiceReview>> GetByRevieweeUserIdAsync(string userId);
        Task<bool> AddAsync(ServiceReview review);
        Task<ServiceReview?> GetByIdAsync(int id);
        Task<List<ServiceReview>> GetForModerationAsync();
        Task SaveChangesAsync();
    }
}
