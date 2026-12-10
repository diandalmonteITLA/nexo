using Core.Domain.Enums;

namespace Core.Application.DTOs.ServiceRequest
{
    /// <summary>Detalle completo de una solicitud para el profesional (HU11).</summary>
    public class ServiceRequestDetailDto : ManagedServiceRequestDto
    {
        public string? ClientEmail { get; set; }
        public string? ClientPhone { get; set; }
        public string? Observations { get; set; }
        public DateTime? UpdatedAt { get; set; }

        /// <summary>Estados a los que se puede pasar desde el estado actual.</summary>
        public List<ServiceRequestStatus> AllowedTransitions { get; set; } = new();

        /// <summary>Falso cuando la solicitud está en un estado final (completada, rechazada o cancelada).</summary>
        public bool CanEdit { get; set; }

        public List<ServiceRequestHistoryDto> History { get; set; } = new();
    }
}
