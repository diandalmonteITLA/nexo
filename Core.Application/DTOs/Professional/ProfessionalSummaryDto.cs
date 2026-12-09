using Core.Domain.Enums;

namespace Core.Application.DTOs.Professional
{
    public class ProfessionalSummaryDto
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public Specialty Specialty { get; set; }
        public string Location { get; set; } = string.Empty;
        public string ShortDescription { get; set; } = string.Empty;
        public decimal? AverageRating { get; set; }
        public bool HasApproximateLocation { get; set; }
    }
}
