namespace Core.Application.ViewModels.Client
{
    public class ProfessionalSummaryViewModel
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Specialty { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string ShortDescription { get; set; } = string.Empty;
        public decimal? AverageRating { get; set; }
        public bool HasApproximateLocation { get; set; }
    }
}
