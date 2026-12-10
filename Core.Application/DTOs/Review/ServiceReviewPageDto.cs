using Core.Application.DTOs.ServiceRequest;

namespace Core.Application.DTOs.Review
{
    public class ServiceReviewPageDto
    {
        public ServiceRequestDto Request { get; set; } = new();
        public bool CanReview { get; set; }
        public string CounterpartyLabel { get; set; } = string.Empty;
        public ServiceReviewDto? ExistingReview { get; set; }
        public List<ServiceReviewDto> Reviews { get; set; } = [];
    }
}
