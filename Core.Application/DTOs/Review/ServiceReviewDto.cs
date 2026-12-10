namespace Core.Application.DTOs.Review
{
    public class ServiceReviewDto
    {
        public int Id { get; set; }
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsMine { get; set; }
        public List<string> PhotoUrls { get; set; } = [];
    }
}
