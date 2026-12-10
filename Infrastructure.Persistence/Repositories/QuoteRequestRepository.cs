using Core.Domain.Entities;
using Core.Domain.Interfaces;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public class QuoteRequestRepository : IQuoteRequestRepository
    {
        private readonly NexoContext _dbContext;

        public QuoteRequestRepository(NexoContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<QuoteRequest> AddAsync(QuoteRequest request)
        {
            await _dbContext.QuoteRequests.AddAsync(request);
            await _dbContext.SaveChangesAsync();
            return request;
        }

        public async Task UpdateAsync(QuoteRequest request)
        {
            _dbContext.QuoteRequests.Update(request);
            await _dbContext.SaveChangesAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _dbContext.SaveChangesAsync();
        }

        public async Task<QuoteRequest?> GetByIdWithDetailsAsync(int id)
        {
            return await _dbContext.QuoteRequests
                .Include(r => r.Images)
                .Include(r => r.Recipients)
                    .ThenInclude(p => p.ProfessionalProfile)
                .Include(r => r.Recipients)
                    .ThenInclude(p => p.Quote)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<List<QuoteRequest>> GetByClientAsync(string clientUserId)
        {
            return await _dbContext.QuoteRequests
                .Include(r => r.Images)
                .Include(r => r.Recipients)
                    .ThenInclude(p => p.ProfessionalProfile)
                .Include(r => r.Recipients)
                    .ThenInclude(p => p.Quote)
                .Where(r => r.ClientUserId == clientUserId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<QuoteRequest>> GetByProfessionalUserIdAsync(string professionalUserId)
        {
            return await _dbContext.QuoteRequests
                .Include(r => r.Images)
                .Include(r => r.Recipients)
                    .ThenInclude(p => p.ProfessionalProfile)
                .Include(r => r.Recipients)
                    .ThenInclude(p => p.Quote)
                .Where(r => r.Recipients.Any(p => p.ProfessionalProfile.UserId == professionalUserId))
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<QuoteRequestProfessional?> GetRecipientWithDetailsAsync(int recipientId)
        {
            return await _dbContext.QuoteRequestProfessionals
                .Include(p => p.ProfessionalProfile)
                .Include(p => p.Quote)
                .Include(p => p.QuoteRequest)
                    .ThenInclude(r => r.Images)
                .FirstOrDefaultAsync(p => p.Id == recipientId);
        }

        public async Task<Quote?> GetQuoteWithDetailsAsync(int quoteId)
        {
            return await _dbContext.Quotes
                .Include(q => q.QuoteRequestProfessional)
                    .ThenInclude(p => p.ProfessionalProfile)
                .Include(q => q.QuoteRequestProfessional)
                    .ThenInclude(p => p.QuoteRequest)
                        .ThenInclude(r => r.Recipients)
                            .ThenInclude(p => p.Quote)
                .FirstOrDefaultAsync(q => q.Id == quoteId);
        }
    }
}
