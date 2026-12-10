using Core.Domain.Enums;

namespace Core.Application.DTOs.Quote
{
    public class QuoteRequestSummaryDto
    {
        public int Id { get; set; }
        public Specialty Specialty { get; set; }
        public string Location { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public QuoteRequestStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public int RecipientCount { get; set; }
        public int QuoteCount { get; set; }
        public decimal? LowestQuote { get; set; }
    }
}
