using Core.Domain.Enums;

namespace Core.Application.Extensions
{
    public static class QuoteStatusExtensions
    {
        public static string ToSpanishText(this QuoteRequestStatus status)
        {
            return status switch
            {
                QuoteRequestStatus.Pending => "Pendiente",
                QuoteRequestStatus.Quoted => "Con cotizaciones",
                QuoteRequestStatus.Accepted => "Aceptada",
                QuoteRequestStatus.Closed => "Cerrada",
                QuoteRequestStatus.Cancelled => "Cancelada",
                _ => status.ToString()
            };
        }

        public static string ToBadgeClass(this QuoteRequestStatus status)
        {
            return status switch
            {
                QuoteRequestStatus.Pending => "bg-warning text-dark",
                QuoteRequestStatus.Quoted => "bg-info text-dark",
                QuoteRequestStatus.Accepted => "bg-success",
                QuoteRequestStatus.Closed => "bg-secondary",
                QuoteRequestStatus.Cancelled => "bg-danger",
                _ => "bg-secondary"
            };
        }

        public static string ToSpanishText(this QuoteRecipientStatus status)
        {
            return status switch
            {
                QuoteRecipientStatus.Pending => "Esperando respuesta",
                QuoteRecipientStatus.Quoted => "Cotización enviada",
                QuoteRecipientStatus.Accepted => "Aceptada",
                QuoteRecipientStatus.Rejected => "Rechazada",
                QuoteRecipientStatus.Declined => "No disponible",
                _ => status.ToString()
            };
        }

        public static string ToBadgeClass(this QuoteRecipientStatus status)
        {
            return status switch
            {
                QuoteRecipientStatus.Pending => "bg-warning text-dark",
                QuoteRecipientStatus.Quoted => "bg-info text-dark",
                QuoteRecipientStatus.Accepted => "bg-success",
                QuoteRecipientStatus.Rejected => "bg-danger",
                QuoteRecipientStatus.Declined => "bg-secondary",
                _ => "bg-secondary"
            };
        }

        public static string ToSpanishText(this QuoteStatus status)
        {
            return status switch
            {
                QuoteStatus.Pending => "Pendiente",
                QuoteStatus.Accepted => "Aceptada",
                QuoteStatus.Rejected => "Rechazada",
                _ => status.ToString()
            };
        }

        public static string ToBadgeClass(this QuoteStatus status)
        {
            return status switch
            {
                QuoteStatus.Pending => "bg-warning text-dark",
                QuoteStatus.Accepted => "bg-success",
                QuoteStatus.Rejected => "bg-danger",
                _ => "bg-secondary"
            };
        }
    }
}
