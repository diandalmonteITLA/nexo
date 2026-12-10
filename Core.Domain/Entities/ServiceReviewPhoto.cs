using System.ComponentModel.DataAnnotations;
using Core.Domain.Common;

namespace Core.Domain.Entities
{
    public class ServiceReviewPhoto : BaseEntity
    {
        [Required]
        public int ServiceReviewId { get; set; }
        public ServiceReview? ServiceReview { get; set; }

        [Required]
        [MaxLength(500)]
        public string Url { get; set; } = string.Empty;
    }
}
