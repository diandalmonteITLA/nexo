using System.ComponentModel.DataAnnotations;
using Core.Domain.Common;
using Core.Domain.Enums;

namespace Core.Domain.Entities
{
    /// <summary>
    /// Registro de cada cambio sobre una solicitud: quién, cuándo (CreatedAt) y qué cambió.
    /// </summary>
    public class ServiceRequestHistory : BaseEntity
    {
        public int ServiceRequestId { get; set; }
        public ServiceRequest? ServiceRequest { get; set; }

        /// <summary>Nulo cuando el registro corresponde a la creación de la solicitud.</summary>
        public ServiceRequestStatus? PreviousStatus { get; set; }

        public ServiceRequestStatus NewStatus { get; set; }

        [Required]
        [MaxLength(450)]
        public string ChangedByUserId { get; set; } = string.Empty;

        [Required]
        [MaxLength(700)]
        public string Comment { get; set; } = string.Empty;
    }
}
