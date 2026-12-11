namespace Core.Application.DTOs.Review
{
    public class ProfessionalReputationDto
    {
        public int ProfileId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Specialty { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Location { get; set; }
        public bool IsActive { get; set; }
        public decimal? AverageRating { get; set; }
        public List<PublicReviewDto> Reviews { get; set; } = [];
    }

    public class PublicReviewDto
    {
        public int Id { get; set; }
        public string AuthorName { get; set; } = string.Empty;
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsMine { get; set; }
        public bool IsHidden { get; set; }
        public bool SupportAlertPending { get; set; }
        public List<string> PhotoUrls { get; set; } = [];
        public List<string> ReportReasons { get; set; } = [];
    }
}
