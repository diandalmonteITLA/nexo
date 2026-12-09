using Core.Domain.Enums;

namespace Core.Application.DTOs.Quote
{
    public class QuoteDto
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public string EstimatedDuration { get; set; } = string.Empty;
        public string? Comments { get; set; }
        public QuoteStatus Status { get; set; }
        public DateTime? RespondedAt { get; set; }
    }
}
