using Core.Domain.Enums;

namespace Core.Application.DTOs.Quote
{
    public class CreateQuoteRequestDto
    {
        public string ClientUserId { get; set; } = string.Empty;
        public List<int> ProfessionalProfileIds { get; set; } = new();
        public Specialty Specialty { get; set; }
        public string Location { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public List<QuoteRequestImageDto> Images { get; set; } = new();
    }

    public class QuoteRequestImageDto
    {
        public string FilePath { get; set; } = string.Empty;
        public string? OriginalFileName { get; set; }
    }
}
