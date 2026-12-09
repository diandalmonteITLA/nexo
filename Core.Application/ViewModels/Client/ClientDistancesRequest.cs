using System.ComponentModel.DataAnnotations;

namespace Core.Application.ViewModels.Client
{
    public class ClientDistancesRequest
    {
        [Required]
        [Range(-90, 90)]
        public double? Latitude { get; init; }

        [Required]
        [Range(-180, 180)]
        public double? Longitude { get; init; }

        [Required]
        public int[] ProfileIds { get; init; } = [];
    }
}
