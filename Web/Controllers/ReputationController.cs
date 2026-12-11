using System.Security.Claims;
using Core.Application.Interfaces;
using Core.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers
{
    [Authorize(Roles = $"{nameof(Roles.Client)},{nameof(Roles.Professional)}")]
    public class ReputationController : Controller
    {
        private readonly IReputationService _reputation;

        public ReputationController(IReputationService reputation) => _reputation = reputation;

        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

        [HttpGet]
        public async Task<IActionResult> Professional(int id)
        {
            var model = await _reputation.GetProfessionalAsync(id, UserId);
            return model == null ? NotFound() : View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Mine()
        {
            var id = await _reputation.GetProfileIdAsync(UserId);
            return id == null
                ? RedirectToAction("Profile", "Professional")
                : RedirectToAction(nameof(Professional), new { id });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Report(int reviewId, string reason, string? returnUrl)
        {
            TempData["SuccessMessage"] = await _reputation.ReportAsync(reviewId, UserId, reason)
                ? "Gracias. Un administrador revisará la reseña."
                : "No se pudo registrar el reporte (quizá ya la reportaste).";
            return Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl) : RedirectToAction("Index", "Login");
        }

        [HttpGet]
        public async Task<IActionResult> Notifications()
            => View(await _reputation.GetNotificationsAsync(UserId));
    }
}
