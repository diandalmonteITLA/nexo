namespace Core.Application.DTOs.Quote
{
    public class SubmitQuoteDto
    {
        public decimal Amount { get; set; }
        public string EstimatedDuration { get; set; } = string.Empty;
        public string? Comments { get; set; }
    }
}
