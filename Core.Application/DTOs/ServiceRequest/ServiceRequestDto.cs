using Core.Domain.Enums;

namespace Core.Application.DTOs.ServiceRequest
{
    public class ServiceRequestDto
    {
        public int Id { get; set; }
        public string ClientId { get; set; } = string.Empty;
        public int ProfessionalProfileId { get; set; }
        public string ProfessionalSpecialty { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime ScheduledDate { get; set; }
        public string ScheduledTime { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public ServiceRequestStatus Status { get; set; }
        public string? StatusReason { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
