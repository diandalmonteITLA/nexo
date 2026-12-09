using System.ComponentModel.DataAnnotations;
using Core.Domain.Enums;

namespace Core.Application.ViewModels.Quote
{
    public class CreateQuoteRequestViewModel
    {
        public List<int> SelectedProfessionalIds { get; set; } = new();

        [Required(ErrorMessage = "Seleccione la categoría del servicio.")]
        [Display(Name = "Categoría del servicio")]
        public Specialty Specialty { get; set; }

        [Required(ErrorMessage = "Indique la ubicación o sector.")]
        [StringLength(150, MinimumLength = 3, ErrorMessage = "La ubicación debe tener entre 3 y 150 caracteres.")]
        [Display(Name = "Ubicación / sector")]
        public string Location { get; set; } = string.Empty;

        [Required(ErrorMessage = "Describa el problema o servicio que necesita.")]
        [StringLength(1024, MinimumLength = 20, ErrorMessage = "La descripción debe tener entre 20 y 1024 caracteres.")]
        [Display(Name = "Descripción del problema")]
        public string Description { get; set; } = string.Empty;

        public List<ProfessionalOptionViewModel> Professionals { get; set; } = new();
    }

    public class ProfessionalOptionViewModel
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public Specialty Specialty { get; set; }
        public string Location { get; set; } = string.Empty;
        public bool IsSelected { get; set; }
    }
}
