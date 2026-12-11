using Core.Application.DTOs.ServiceRequest;
using Core.Domain.Enums;

namespace Core.Application.ViewModels.ServiceRequest
{
    public class ManageRequestsFilterViewModel
    {
        public ServiceRequestStatus? Status { get; set; }
        public string? Search { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }

        public List<ManagedServiceRequestDto> Requests { get; set; } = new();
    }
}
