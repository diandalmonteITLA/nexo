using Core.Domain.Entities;

namespace Core.Domain.Interfaces
{
    public interface IServiceRequestRepository : IGenericRepository<ServiceRequest>
    {
        Task<List<ServiceRequest>> GetByClientIdAsync(string clientId);
        Task<List<ServiceRequest>> GetByProfessionalProfileIdAsync(int professionalProfileId);
        Task<ServiceRequest?> GetByIdWithHistoryAsync(int id);
    }
}
