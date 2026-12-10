using Core.Domain.Enums;

namespace Core.Application.DTOs.Quote
{
    public class ProfessionalQuoteRequestDto
    {
        public int RecipientId { get; set; }
        public int QuoteRequestId { get; set; }
        public string ClientName { get; set; } = string.Empty;
        public string ClientEmail { get; set; } = string.Empty;
        public string ClientPhone { get; set; } = string.Empty;
        public Specialty Specialty { get; set; }
        public string Location { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public QuoteRequestStatus RequestStatus { get; set; }
        public QuoteRecipientStatus RecipientStatus { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<QuoteRequestImageDto> Images { get; set; } = new();
        public QuoteDto? Quote { get; set; }
    }
}
