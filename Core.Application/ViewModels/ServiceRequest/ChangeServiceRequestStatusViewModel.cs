using System.ComponentModel.DataAnnotations;
using Core.Domain.Enums;

namespace Core.Application.ViewModels.ServiceRequest
{
    public class ChangeServiceRequestStatusViewModel
    {
        [Required]
        public int Id { get; set; }

        [Required(ErrorMessage = "Debe indicar el nuevo estado.")]
        public ServiceRequestStatus NewStatus { get; set; }

        [MaxLength(500, ErrorMessage = "El motivo no puede superar los 500 caracteres.")]
        [Display(Name = "Motivo")]
        public string? Reason { get; set; }
    }
}
