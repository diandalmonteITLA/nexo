using Core.Domain.Enums;

namespace Core.Application.DTOs.Quote
{
    public class QuoteRecipientDto
    {
        public int RecipientId { get; set; }
        public int ProfessionalProfileId { get; set; }
        public string ProfessionalName { get; set; } = string.Empty;
        public string ProfessionalEmail { get; set; } = string.Empty;
        public string ProfessionalPhone { get; set; } = string.Empty;
        public Specialty Specialty { get; set; }
        public QuoteRecipientStatus Status { get; set; }
        public QuoteDto? Quote { get; set; }
    }
}
