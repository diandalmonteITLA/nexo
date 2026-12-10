using System.ComponentModel.DataAnnotations;
using Core.Domain.Common;
using Core.Domain.Enums;

namespace Core.Domain.Entities
{
    public class Quote : BaseEntity
    {
        public int QuoteRequestProfessionalId { get; set; }
        public QuoteRequestProfessional QuoteRequestProfessional { get; set; } = null!;

        public decimal Amount { get; set; }

        [Required]
        [MaxLength(100)]
        public string EstimatedDuration { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Comments { get; set; }

        public QuoteStatus Status { get; set; } = QuoteStatus.Pending;

        public DateTime? RespondedAt { get; set; }
    }
}
