using Core.Domain.Enums;

namespace Core.Application.DTOs.Professional
{
    public class ProfessionalProfileDto
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;

        //From Identity (AppUser)
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;

        //From Domain (ProfessionalProfile)
        public string? Description { get; set; }
        public Specialty Specialty { get; set; }
        public string? Location { get; set; }
        public double? ApproximateLatitude { get; set; }
        public double? ApproximateLongitude { get; set; }

        /*
        public string? ProfilePictureUrl { get; set; }
        public double AverageRating { get; set; }
        public int TotalReviews { get; set; }
        */
    }
}
