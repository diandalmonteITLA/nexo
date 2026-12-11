using System.ComponentModel.DataAnnotations;
using Core.Application.DTOs.Quote;
using Core.Domain.Enums;

namespace Core.Application.ViewModels.Quote
{
    public class RespondQuoteViewModel
    {
        public int RecipientId { get; set; }
        public int QuoteRequestId { get; set; }
        public string ClientName { get; set; } = string.Empty;
        public Specialty Specialty { get; set; }
        public string Location { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public List<QuoteImageViewModel> Images { get; set; } = new();
        public QuoteDto? ExistingQuote { get; set; }

        [Required(ErrorMessage = "Ingresa el monto estimado de la cotización.")]
        [Range(0.01, 10000000, ErrorMessage = "El monto debe estar entre RD$0.01 y RD$10,000,000.")]
        [Display(Name = "Monto estimado (RD$)")]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Ingresa el tiempo estimado para realizar el trabajo.")]
        [StringLength(100, ErrorMessage = "El tiempo estimado no puede exceder 100 caracteres.")]
        [Display(Name = "Tiempo estimado")]
        public string EstimatedDuration { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Los comentarios no pueden exceder 1000 caracteres.")]
        [Display(Name = "Comentarios")]
        public string? Comments { get; set; }

        public bool HasResponded => ExistingQuote != null;
    }
}
