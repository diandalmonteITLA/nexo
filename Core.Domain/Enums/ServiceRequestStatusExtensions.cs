namespace Core.Domain.Enums
{
    /// <summary>
    /// Reglas de negocio del ciclo de vida de una solicitud de servicio (HU11).
    /// </summary>
    public static class ServiceRequestStatusExtensions
    {
        private static readonly Dictionary<ServiceRequestStatus, ServiceRequestStatus[]> Transitions = new()
        {
            [ServiceRequestStatus.Pending] = new[] { ServiceRequestStatus.Accepted, ServiceRequestStatus.Rejected },
            [ServiceRequestStatus.Accepted] = new[] { ServiceRequestStatus.InProgress, ServiceRequestStatus.Cancelled },
            [ServiceRequestStatus.InProgress] = new[] { ServiceRequestStatus.Completed, ServiceRequestStatus.Cancelled },
            [ServiceRequestStatus.Rejected] = Array.Empty<ServiceRequestStatus>(),
            [ServiceRequestStatus.Completed] = Array.Empty<ServiceRequestStatus>(),
            [ServiceRequestStatus.Cancelled] = Array.Empty<ServiceRequestStatus>()
        };

        /// <summary>Estados a los que se puede pasar desde el estado actual.</summary>
        public static IReadOnlyList<ServiceRequestStatus> GetAllowedTransitions(this ServiceRequestStatus status)
        {
            return Transitions.TryGetValue(status, out var next)
                ? next
                : Array.Empty<ServiceRequestStatus>();
        }

        /// <summary>Un estado final no admite más cambios ni ediciones.</summary>
        public static bool IsFinal(this ServiceRequestStatus status)
        {
            return status.GetAllowedTransitions().Count == 0;
        }

        /// <summary>Rechazar o cancelar exige indicar un motivo.</summary>
        public static bool RequiresReason(this ServiceRequestStatus status)
        {
            return status == ServiceRequestStatus.Rejected || status == ServiceRequestStatus.Cancelled;
        }

        public static string GetDisplayName(this ServiceRequestStatus status)
        {
            return status switch
            {
                ServiceRequestStatus.Pending => "Pendiente",
                ServiceRequestStatus.Accepted => "Aprobada",
                ServiceRequestStatus.InProgress => "En proceso",
                ServiceRequestStatus.Completed => "Completada",
                ServiceRequestStatus.Rejected => "Rechazada",
                ServiceRequestStatus.Cancelled => "Cancelada",
                _ => status.ToString()
            };
        }
    }
}
