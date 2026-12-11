using Core.Domain.Enums;

namespace Core.Application.DTOs.ServiceRequest
{
    public class ServiceRequestHistoryDto
    {
        public ServiceRequestStatus? PreviousStatus { get; set; }
        public ServiceRequestStatus NewStatus { get; set; }
        public string ChangedByName { get; set; } = string.Empty;
        public string Comment { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
