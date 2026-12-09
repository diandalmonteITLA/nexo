using Core.Application.Interfaces;
using Core.Application.ViewModels.Client;
using Core.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Web.Controllers
{
    [Authorize(Roles = nameof(Roles.Client))]
    public class ClientController : Controller
    {
        private readonly IProfessionalProfileService _professionalProfileService;

        public ClientController(IProfessionalProfileService professionalProfileService)
        {
            _professionalProfileService = professionalProfileService;
        }

        [HttpGet]
        public async Task<IActionResult> Index([StringLength(120)] string? query, Specialty? category)
        {
            if (!ModelState.IsValid || category == Specialty.None)
            {
                return BadRequest();
            }

            query = query?.Trim();
            var dtos = await _professionalProfileService.SearchSummariesAsync(query, category);

            var viewModels = dtos.Select(dto => new ProfessionalSummaryViewModel
            {
                Id = dto.Id,
                FullName = dto.FullName,
                Specialty = dto.Specialty.GetDisplayName(),
                Location = dto.Location,
                ShortDescription = dto.ShortDescription,
                AverageRating = dto.AverageRating,
                HasApproximateLocation = dto.HasApproximateLocation
            }).ToList();

            return View(new ProfessionalSearchViewModel
            {
                Query = query,
                Category = category,
                Results = viewModels
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Distances([FromBody] ClientDistancesRequest? request)
        {
            if (!ModelState.IsValid
                || request?.Latitude is not double latitude
                || request.Longitude is not double longitude
                || request.ProfileIds.Length == 0)
            {
                return BadRequest();
            }

            var distances = await _professionalProfileService.GetDistancesAsync(
                Math.Round(latitude, 2), Math.Round(longitude, 2), request.ProfileIds.ToHashSet());
            return Json(distances);
        }
    }
}
