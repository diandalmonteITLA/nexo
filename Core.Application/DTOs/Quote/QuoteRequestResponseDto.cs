namespace Core.Application.DTOs.Quote
{
    public class QuoteRequestResponseDto
    {
        public bool HasError { get; set; }
        public string? Error { get; set; }
        public int QuoteRequestId { get; set; }
    }
}
