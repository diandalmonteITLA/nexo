using System.ComponentModel.DataAnnotations;
using Core.Domain.Common;
using Core.Domain.Enums;

namespace Core.Domain.Entities
{
    public class ProfessionalProfile : BaseEntity
    {
        [Required]
        public string UserId { get; set; } = string.Empty;

        [MaxLength(1024)]
        public string? Description { get; set; }

        public Specialty Specialty { get; set; } = Specialty.None;

        [MaxLength(150)]
        public string? Location { get; set; }

        public double? ApproximateLatitude { get; set; }
        public double? ApproximateLongitude { get; set; }
        public decimal? AverageRating { get; set; }

        /*
        [MaxLength(500)]
        public string? ProfilePictureUrl { get; set; }
        */

        public bool IsActive { get; set; } = true;
    }
}
