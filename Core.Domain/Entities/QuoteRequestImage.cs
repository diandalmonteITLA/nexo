using System.ComponentModel.DataAnnotations;
using Core.Domain.Common;

namespace Core.Domain.Entities
{
    public class QuoteRequestImage : BaseEntity
    {
        public int QuoteRequestId { get; set; }
        public QuoteRequest QuoteRequest { get; set; } = null!;

        [Required]
        [MaxLength(500)]
        public string FilePath { get; set; } = string.Empty;

        [MaxLength(255)]
        public string? OriginalFileName { get; set; }
    }
}
