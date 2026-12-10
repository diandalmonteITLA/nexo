using Core.Domain.Enums;

namespace Core.Application.DTOs.Quote
{
    public class QuoteRequestDetailDto
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public Specialty Specialty { get; set; }
        public string Location { get; set; } = string.Empty;
        public QuoteRequestStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<QuoteRequestImageDto> Images { get; set; } = new();
        public List<QuoteRecipientDto> Recipients { get; set; } = new();
        public bool HasAcceptedQuote { get; set; }
        public string? AcceptedProfessionalName { get; set; }
        public decimal? AcceptedAmount { get; set; }
    }
}
