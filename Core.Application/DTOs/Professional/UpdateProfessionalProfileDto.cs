using Core.Domain.Enums;

namespace Core.Application.DTOs.Professional
{
    public class UpdateProfessionalProfileDto
    {
        public string UserId { get; set; } = string.Empty;
        public string? Description { get; set; }
        public Specialty Specialty { get; set; }
        public string? Location { get; set; }
        public double? ApproximateLatitude { get; set; }
        public double? ApproximateLongitude { get; set; }
    }
}
