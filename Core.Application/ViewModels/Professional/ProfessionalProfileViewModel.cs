using System.ComponentModel.DataAnnotations;
using Core.Domain.Enums;

namespace Core.Application.ViewModels.Professional
{
    public class ProfessionalProfileViewModel
    {
        public string UserId { get; set; } = string.Empty;

        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; } = string.Empty;

        // Editable Profile fields
        [Display(Name = "Description")]
        [MaxLength(1024, ErrorMessage = "La descripción no puede superar los 1024 caracteres.")]
        public string? Description { get; set; }

        [Display(Name = "Specialty")]
        [Required(ErrorMessage = "Selecciona una especialidad.")]
        public Specialty Specialty { get; set; }

        [Display(Name = "Location")]
        [Required(ErrorMessage = "Ingresa tu sector o municipio.")]
        [MaxLength(150, ErrorMessage = "El sector o municipio no puede superar los 150 caracteres.")]
        public string? Location { get; set; }

        [Range(-90, 90, ErrorMessage = "La latitud no es válida.")]
        public double? ApproximateLatitude { get; set; }

        [Range(-180, 180, ErrorMessage = "La longitud no es válida.")]
        public double? ApproximateLongitude { get; set; }

        /*
        public string? ProfilePictureUrl { get; set; }
        public double AverageRating { get; set; }
        public int TotalReviews { get; set; }
        */
    }
}
