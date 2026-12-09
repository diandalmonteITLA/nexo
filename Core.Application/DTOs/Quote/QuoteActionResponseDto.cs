namespace Core.Application.DTOs.Quote
{
    public class QuoteActionResponseDto
    {
        public bool HasError { get; set; }
        public string? Error { get; set; }
        public int QuoteRequestId { get; set; }
    }
}
