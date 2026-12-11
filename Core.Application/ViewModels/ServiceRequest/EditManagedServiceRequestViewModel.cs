using System.ComponentModel.DataAnnotations;

namespace Core.Application.ViewModels.ServiceRequest
{
    public class EditManagedServiceRequestViewModel
    {
        [Required]
        public int Id { get; set; }

        [Required(ErrorMessage = "La fecha del servicio es obligatoria.")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha programada")]
        public DateTime ScheduledDate { get; set; }

        [Required(ErrorMessage = "La hora del servicio es obligatoria.")]
        [Display(Name = "Hora programada")]
        public string ScheduledTime { get; set; } = string.Empty;

        [MaxLength(1000, ErrorMessage = "Las observaciones no pueden superar los 1000 caracteres.")]
        [Display(Name = "Observaciones")]
        public string? Observations { get; set; }
    }
}
