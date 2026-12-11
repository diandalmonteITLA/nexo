using Core.Domain.Enums;

namespace Core.Application.Extensions
{
    public static class ServiceRequestStatusExtensions
    {
        public static string ToSpanishText(this ServiceRequestStatus status) => status switch
        {
            ServiceRequestStatus.Pending => "Pendiente",
            ServiceRequestStatus.Accepted => "Aceptada",
            ServiceRequestStatus.InProgress => "En proceso",
            ServiceRequestStatus.Rejected => "Rechazada",
            ServiceRequestStatus.Completed => "Completada",
            ServiceRequestStatus.Cancelled => "Cancelada",
            _ => "Estado sin determinar"
        };
    }
}
