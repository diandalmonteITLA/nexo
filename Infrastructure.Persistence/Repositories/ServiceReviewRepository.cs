using Core.Domain.Entities;
using Core.Domain.Interfaces;
using Infrastructure.Persistence.Context;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public class ServiceReviewRepository : IServiceReviewRepository
    {
        private readonly NexoContext _context;

        public ServiceReviewRepository(NexoContext context)
        {
            _context = context;
        }

        public Task<List<ServiceReview>> GetByServiceRequestIdAsync(int serviceRequestId)
        {
            return _context.ServiceReviews
                .Include(review => review.Photos)
                .Where(review => review.ServiceRequestId == serviceRequestId)
                .OrderBy(review => review.CreatedAt)
                .ToListAsync();
        }

        public Task<List<ServiceReview>> GetByRevieweeUserIdAsync(string userId)
        {
            return _context.ServiceReviews
                .Include(review => review.Photos)
                .Include(review => review.Reports)
                .Where(review => review.RevieweeUserId == userId)
                .ToListAsync();
        }

        public Task<ServiceReview?> GetByIdAsync(int id)
        {
            return _context.ServiceReviews
                .Include(review => review.Photos)
                .Include(review => review.Reports)
                .FirstOrDefaultAsync(review => review.Id == id);
        }

        public Task<List<ServiceReview>> GetForModerationAsync()
        {
            return _context.ServiceReviews
                .Include(review => review.Photos)
                .Include(review => review.Reports)
                .Where(review => !review.IsDeleted)
                .ToListAsync();
        }

        public Task SaveChangesAsync() => _context.SaveChangesAsync();

        public async Task<bool> AddAsync(ServiceReview review)
        {
            await _context.ServiceReviews.AddAsync(review);

            try
            {
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException exception) when (IsUniqueConstraintViolation(exception))
            {
                _context.Entry(review).State = EntityState.Detached;
                return false;
            }
        }

        private static bool IsUniqueConstraintViolation(DbUpdateException exception)
        {
            return exception.InnerException is SqlException { Number: 2601 or 2627 };
        }
    }
}
