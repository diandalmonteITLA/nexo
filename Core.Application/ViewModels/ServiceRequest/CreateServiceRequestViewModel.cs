using System.ComponentModel.DataAnnotations;
using Core.Application.DTOs.ServiceRequest;

namespace Core.Application.ViewModels.ServiceRequest
{
    public class CreateServiceRequestViewModel
    {
        [Required(ErrorMessage = "Debe seleccionar un profesional.")]
        [Display(Name = "Profesional")]
        public int ProfessionalProfileId { get; set; }

        [Required(ErrorMessage = "La descripción del trabajo es obligatoria.")]
        [MaxLength(1000, ErrorMessage = "La descripción no puede superar los 1000 caracteres.")]
        [Display(Name = "Descripción del servicio requerido")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha del servicio es obligatoria.")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha del servicio")]
        public DateTime ScheduledDate { get; set; } = DateTime.Today.AddDays(1);

        [Required(ErrorMessage = "La hora del servicio es obligatoria.")]
        [Display(Name = "Hora preferida")]
        public string ScheduledTime { get; set; } = string.Empty;

        [Required(ErrorMessage = "La dirección es obligatoria.")]
        [MaxLength(250, ErrorMessage = "La dirección no puede superar los 250 caracteres.")]
        [Display(Name = "Dirección donde se realizará el servicio")]
        public string Address { get; set; } = string.Empty;

        public List<ProfessionalOptionDto> AvailableProfessionals { get; set; } = new();
    }
}