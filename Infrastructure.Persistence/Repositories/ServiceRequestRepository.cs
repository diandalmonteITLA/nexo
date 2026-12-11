using Core.Domain.Entities;
using Core.Domain.Interfaces;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public class ServiceRequestRepository : GenericRepository<ServiceRequest>, IServiceRequestRepository
    {
        private readonly NexoContext _context;

        public ServiceRequestRepository(NexoContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<ServiceRequest>> GetByClientIdAsync(string clientId)
        {
            return await _context.ServiceRequests
                .Include(sr => sr.ProfessionalProfile)
                .Where(sr => sr.ClientId == clientId)
                .OrderByDescending(sr => sr.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<ServiceRequest>> GetByProfessionalProfileIdAsync(int professionalProfileId)
        {
            return await _context.ServiceRequests
                .Include(sr => sr.ProfessionalProfile)
                .Where(sr => sr.ProfessionalProfileId == professionalProfileId)
                .OrderByDescending(sr => sr.CreatedAt)
                .ToListAsync();
        }

        public Task<ServiceRequest?> GetByIdWithHistoryAsync(int id)
        {
            return _context.ServiceRequests
                .Include(request => request.ProfessionalProfile)
                .Include(request => request.History)
                .FirstOrDefaultAsync(request => request.Id == id);
        }
    }
}
