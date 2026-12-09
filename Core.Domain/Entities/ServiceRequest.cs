using System.ComponentModel.DataAnnotations;
using Core.Domain.Common;
using Core.Domain.Enums;

namespace Core.Domain.Entities
{
    public class ServiceRequest : BaseEntity
    {
        [Required]
        public string ClientId { get; set; } = string.Empty;

        [Required]
        public int ProfessionalProfileId { get; set; }
        public ProfessionalProfile? ProfessionalProfile { get; set; }

        [Required]
        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public DateTime ScheduledDate { get; set; }

        [Required]
        [MaxLength(20)]
        public string ScheduledTime { get; set; } = string.Empty;

        [Required]
        [MaxLength(250)]
        public string Address { get; set; } = string.Empty;

        public ServiceRequestStatus Status { get; set; } = ServiceRequestStatus.Pending;
    }
}