using Core.Application.DTOs.ServiceRequest;
using Core.Domain.Enums;

namespace Web.ViewModels
{
    public class ServiceHistoryViewModel
    {
        public ServiceRequestStatus? Status { get; init; }
        public Specialty? Category { get; init; }
        public DateTime? DateFrom { get; init; }
        public DateTime? DateTo { get; init; }
        public bool IsProfessional { get; init; }
        public List<ServiceRequestDto> Requests { get; set; } = [];
    }
}
