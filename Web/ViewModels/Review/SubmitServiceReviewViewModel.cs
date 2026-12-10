using System.ComponentModel.DataAnnotations;
using Core.Application.DTOs.Review;
using Microsoft.AspNetCore.Http;

namespace Web.ViewModels.Review
{
    public class SubmitServiceReviewViewModel
    {
        [Range(1, 5, ErrorMessage = "Selecciona una calificación entre 1 y 5 estrellas.")]
        public int Rating { get; set; }

        [StringLength(500, ErrorMessage = "El comentario no puede superar los 500 caracteres.")]
        public string? Comment { get; set; }

        public int ServiceRequestId { get; set; }
       
        #nullable disable
        public List<IFormFile> Photos { get; set; } = [];
        #nullable restore
        public ServiceReviewPageDto Page { get; set; } = new();
    }
}
