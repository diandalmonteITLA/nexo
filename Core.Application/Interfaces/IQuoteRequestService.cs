using Core.Application.DTOs.Quote;
using Core.Domain.Enums;

namespace Core.Application.Interfaces
{
    public interface IQuoteRequestService
    {
        Task<QuoteRequestResponseDto> CreateAsync(CreateQuoteRequestDto dto);
        Task<List<QuoteRequestSummaryDto>> GetClientRequestsAsync(string clientUserId);
        Task<QuoteRequestDetailDto?> GetClientRequestAsync(int id, string clientUserId);
        Task<List<ProfessionalQuoteRequestDto>> GetProfessionalRequestsAsync(string professionalUserId);
        Task<ProfessionalQuoteRequestDto?> GetProfessionalRequestAsync(int recipientId, string professionalUserId);
        Task<QuoteActionResponseDto> SubmitQuoteAsync(int recipientId, string professionalUserId, SubmitQuoteDto dto);
        Task<QuoteActionResponseDto> AcceptQuoteAsync(int quoteId, string clientUserId);
        Task<QuoteActionResponseDto> RejectQuoteAsync(int quoteId, string clientUserId);
    }
}
