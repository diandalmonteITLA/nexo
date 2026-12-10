using System.ComponentModel.DataAnnotations;
using Core.Domain.Common;

namespace Core.Domain.Entities
{
    public class ServiceReview : BaseEntity
    {
        [Required]
        public int ServiceRequestId { get; set; }
        public ServiceRequest? ServiceRequest { get; set; }

        [Required]
        [MaxLength(450)]
        public string ReviewerUserId { get; set; } = string.Empty;

        [Required]
        [MaxLength(450)]
        public string RevieweeUserId { get; set; } = string.Empty;

        [Range(1, 5)]
        public int Rating { get; set; }

        [MaxLength(500)]
        public string? Comment { get; set; }

        public bool IsHidden { get; set; }
        public bool IsDeleted { get; set; }
        public bool SupportAlertPending { get; set; }

        public ICollection<ReviewReport> Reports { get; set; } = new List<ReviewReport>();
        public ICollection<ServiceReviewPhoto> Photos { get; set; } = new List<ServiceReviewPhoto>();
    }
}
