using System.ComponentModel.DataAnnotations;
using Core.Domain.Common;
using Core.Domain.Enums;

namespace Core.Domain.Entities
{
    public class ServiceRequest : BaseEntity
    {
        [Required]
        public string ClientId { get; set; } = string.Empty;

        [Required]
        public int ProfessionalProfileId { get; set; }
        public ProfessionalProfile? ProfessionalProfile { get; set; }

        [Required]
        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public DateTime ScheduledDate { get; set; }

        [Required]
        [MaxLength(20)]
        public string ScheduledTime { get; set; } = string.Empty;

        [Required]
        [MaxLength(250)]
        public string Address { get; set; } = string.Empty;

        public ServiceRequestStatus Status { get; set; } = ServiceRequestStatus.Pending;

        /// <summary>Motivo del rechazo o la cancelación (obligatorio en esos estados).</summary>
        [MaxLength(500)]
        public string? StatusReason { get; set; }

        /// <summary>Observaciones del profesional sobre la solicitud.</summary>
        [MaxLength(1000)]
        public string? Observations { get; set; }

        /// <summary>Historial de cambios (trazabilidad).</summary>
        public ICollection<ServiceRequestHistory> History { get; set; } = new List<ServiceRequestHistory>();
    }
}
