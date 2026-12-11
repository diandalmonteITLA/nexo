using System.Security.Claims;
using Core.Application.Interfaces;
using Core.Application.ViewModels.ServiceRequest;
using Core.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers
{
    /// <summary>
    /// HU11: gestión de servicios solicitados (vista del profesional).
    /// </summary>
    [Authorize(Roles = nameof(Roles.Professional))]
    public class ProfessionalRequestController : Controller
    {
        private readonly IServiceRequestManagementService _managementService;

        public ProfessionalRequestController(IServiceRequestManagementService managementService)
        {
            _managementService = managementService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(ServiceRequestStatus? status, string? search, DateTime? dateFrom, DateTime? dateTo)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Index", "Login");
            }

            var vm = new ManageRequestsFilterViewModel
            {
                Status = status,
                Search = search,
                DateFrom = dateFrom,
                DateTo = dateTo
            };

            if (dateFrom.HasValue && dateTo.HasValue && dateFrom.Value.Date > dateTo.Value.Date)
            {
                ModelState.AddModelError(string.Empty, "La fecha inicial debe ser igual o anterior a la fecha final.");
            }

            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            vm.Requests = await _managementService.GetProfessionalRequestsAsync(userId, status, search, dateFrom, dateTo);
            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> Detail(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Index", "Login");
            }

            var detail = await _managementService.GetRequestDetailAsync(userId, id);
            if (detail == null)
            {
                TempData["ErrorMessage"] = "La solicitud no existe o no está asignada a ti.";
                return RedirectToAction(nameof(Index));
            }

            return View(detail);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(ChangeServiceRequestStatusViewModel vm)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Index", "Login");
            }

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .FirstOrDefault(m => !string.IsNullOrWhiteSpace(m))
                    ?? "Los datos enviados no son válidos.";
                return RedirectToAction(nameof(Detail), new { id = vm.Id });
            }

            var result = await _managementService.ChangeStatusAsync(userId, vm);
            if (result.HasError)
            {
                TempData["ErrorMessage"] = result.Error ?? "No se pudo actualizar el estado de la solicitud.";
            }
            else
            {
                TempData["SuccessMessage"] = "El estado de la solicitud se actualizó correctamente y se notificó al cliente.";
            }

            return RedirectToAction(nameof(Detail), new { id = vm.Id });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Index", "Login");
            }

            var detail = await _managementService.GetRequestDetailAsync(userId, id);
            if (detail == null)
            {
                TempData["ErrorMessage"] = "La solicitud no existe o no está asignada a ti.";
                return RedirectToAction(nameof(Index));
            }

            if (!detail.CanEdit)
            {
                TempData["ErrorMessage"] = "La solicitud ya no puede modificarse.";
                return RedirectToAction(nameof(Detail), new { id });
            }

            return View(new EditManagedServiceRequestViewModel
            {
                Id = detail.Id,
                ScheduledDate = detail.ScheduledDate,
                ScheduledTime = detail.ScheduledTime,
                Observations = detail.Observations
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditManagedServiceRequestViewModel vm)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Index", "Login");
            }

            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var result = await _managementService.UpdateRequestAsync(userId, vm);
            if (result.HasError)
            {
                ModelState.AddModelError(string.Empty, result.Error ?? "No se pudo actualizar la solicitud.");
                return View(vm);
            }

            TempData["SuccessMessage"] = "La solicitud se actualizó correctamente.";
            return RedirectToAction(nameof(Detail), new { id = vm.Id });
        }
    }
}
