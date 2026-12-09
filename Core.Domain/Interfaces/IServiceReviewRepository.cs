using Core.Domain.Entities;

namespace Core.Domain.Interfaces
{
    public interface IServiceReviewRepository
    {
        Task<List<ServiceReview>> GetByServiceRequestIdAsync(int serviceRequestId);
        Task<List<ServiceReview>> GetByRevieweeUserIdAsync(string userId);
        Task<bool> AddAsync(ServiceReview review);
    }
}
