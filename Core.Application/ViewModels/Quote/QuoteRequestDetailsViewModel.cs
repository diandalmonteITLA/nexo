using Core.Application.DTOs.Quote;
using Core.Domain.Enums;

namespace Core.Application.ViewModels.Quote
{
    public class QuoteRequestDetailsViewModel
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public Specialty Specialty { get; set; }
        public string Location { get; set; } = string.Empty;
        public QuoteRequestStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<QuoteImageViewModel> Images { get; set; } = new();
        public List<QuoteComparisonItemViewModel> Items { get; set; } = new();
        public bool HasAcceptedQuote { get; set; }
        public string? AcceptedProfessionalName { get; set; }
        public decimal? AcceptedAmount { get; set; }
    }

    public class QuoteComparisonItemViewModel
    {
        public int RecipientId { get; set; }
        public int ProfessionalProfileId { get; set; }
        public string ProfessionalName { get; set; } = string.Empty;
        public string ProfessionalPhone { get; set; } = string.Empty;
        public Specialty Specialty { get; set; }
        public QuoteRecipientStatus RecipientStatus { get; set; }
        public QuoteDto? Quote { get; set; }
        public bool CanDecide { get; set; }
    }
}
