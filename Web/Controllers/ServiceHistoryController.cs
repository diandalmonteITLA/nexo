using System.Security.Claims;
using Core.Application.Interfaces;
using Core.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.ViewModels;

namespace Web.Controllers
{
    [Authorize(Roles = $"{nameof(Roles.Client)},{nameof(Roles.Professional)}")]
    public class ServiceHistoryController : Controller
    {
        private readonly IServiceRequestService _requests;

        public ServiceHistoryController(IServiceRequestService requests) => _requests = requests;

        [HttpGet]
        public async Task<IActionResult> Index(
            ServiceRequestStatus? status, Specialty? category, DateTime? dateFrom, DateTime? dateTo)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Index", "Login");
            }

            var model = new ServiceHistoryViewModel
            {
                IsProfessional = User.IsInRole(nameof(Roles.Professional)),
                Status = status,
                Category = category,
                DateFrom = dateFrom,
                DateTo = dateTo
            };

            if (status.HasValue && status is not (ServiceRequestStatus.Completed or ServiceRequestStatus.Cancelled))
            {
                ModelState.AddModelError(nameof(status), "Selecciona Completadas o Canceladas para filtrar el historial.");
            }

            if (category == Specialty.None)
            {
                ModelState.AddModelError(nameof(category), "Selecciona una categoría del listado.");
            }

            if (dateFrom.HasValue && dateTo.HasValue && dateFrom.Value.Date > dateTo.Value.Date)
            {
                ModelState.AddModelError(string.Empty, "La fecha inicial debe ser igual o anterior a la fecha final.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var requests = model.IsProfessional
                ? await _requests.GetProfessionalRequestsAsync(userId)
                : await _requests.GetClientRequestsAsync(userId);

            model.Requests = requests
                .Where(request => request.Status is ServiceRequestStatus.Completed or ServiceRequestStatus.Cancelled)
                .Where(request => !status.HasValue || request.Status == status)
                .Where(request => !category.HasValue || request.ProfessionalSpecialty == category.Value.ToString())
                .Where(request => !dateFrom.HasValue || request.ScheduledDate.Date >= dateFrom.Value.Date)
                .Where(request => !dateTo.HasValue || request.ScheduledDate.Date <= dateTo.Value.Date)
                .OrderByDescending(request => request.ScheduledDate)
                .ThenByDescending(request => request.CreatedAt)
                .ToList();
            return View(model);
        }
    }
}
