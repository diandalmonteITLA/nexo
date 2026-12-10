using Core.Application.Interfaces;
using Core.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers
{
    [Authorize(Roles = nameof(Roles.Admin))]
    public class AdminController : Controller
    {
        private readonly IReputationService _reputation;
        private readonly IWebHostEnvironment _environment;

        public AdminController(IReputationService reputation, IWebHostEnvironment environment)
        {
            _reputation = reputation;
            _environment = environment;
        }

        [HttpGet]
        public async Task<IActionResult> Reviews() => View(await _reputation.GetForModerationAsync());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Moderate(int reviewId, ModerationAction moderation)
        {
            if (!Enum.IsDefined(moderation)) return BadRequest();

            var (found, removed) = await _reputation.ModerateAsync(reviewId, moderation);
            if (!found) return NotFound();

            foreach (var url in removed)
            {
                var path = Path.Combine(_environment.WebRootPath, "uploads", "reviews", Path.GetFileName(url));
                if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
            }

            TempData["SuccessMessage"] = "Cambio aplicado.";
            return RedirectToAction(nameof(Reviews));
        }
    }
}
