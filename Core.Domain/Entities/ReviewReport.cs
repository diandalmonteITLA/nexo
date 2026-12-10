using System.ComponentModel.DataAnnotations;
using Core.Domain.Common;

namespace Core.Domain.Entities
{
    public class ReviewReport : BaseEntity
    {
        public int ServiceReviewId { get; set; }
        public ServiceReview? ServiceReview { get; set; }

        [Required, MaxLength(450)]
        public string ReporterUserId { get; set; } = string.Empty;

        [Required, MaxLength(300)]
        public string Reason { get; set; } = string.Empty;

        public bool IsResolved { get; set; }
    }
}
