using Core.Domain.Entities;

namespace Core.Domain.Interfaces
{
    public interface IQuoteRequestRepository
    {
        Task<QuoteRequest> AddAsync(QuoteRequest request);
        Task UpdateAsync(QuoteRequest request);
        Task SaveChangesAsync();
        Task<QuoteRequest?> GetByIdWithDetailsAsync(int id);
        Task<List<QuoteRequest>> GetByClientAsync(string clientUserId);
        Task<List<QuoteRequest>> GetByProfessionalUserIdAsync(string professionalUserId);
        Task<QuoteRequestProfessional?> GetRecipientWithDetailsAsync(int recipientId);
        Task<Quote?> GetQuoteWithDetailsAsync(int quoteId);
    }
}
