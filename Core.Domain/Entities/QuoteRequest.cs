using System.ComponentModel.DataAnnotations;
using Core.Domain.Common;
using Core.Domain.Enums;

namespace Core.Domain.Entities
{
    public class QuoteRequest : BaseEntity
    {
        [Required]
        public string ClientUserId { get; set; } = string.Empty;

        public Specialty Specialty { get; set; } = Specialty.None;

        [Required]
        [MaxLength(150)]
        public string Location { get; set; } = string.Empty;

        [Required]
        [MaxLength(1024)]
        public string Description { get; set; } = string.Empty;

        public QuoteRequestStatus Status { get; set; } = QuoteRequestStatus.Pending;

        public ICollection<QuoteRequestProfessional> Recipients { get; set; } = new List<QuoteRequestProfessional>();

        public ICollection<QuoteRequestImage> Images { get; set; } = new List<QuoteRequestImage>();
    }
}
