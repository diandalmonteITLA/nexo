using System.Security.Claims;
using Core.Application.Interfaces;
using Core.Application.ViewModels.ServiceRequest;
using Core.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers
{
    [Authorize(Roles = nameof(Roles.Client))]
    public class ServiceRequestController : Controller
    {
        private readonly IServiceRequestService _serviceRequestService;

        public ServiceRequestController(IServiceRequestService serviceRequestService)
        {
            _serviceRequestService = serviceRequestService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var clientId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(clientId))
            {
                return RedirectToAction("Index", "Login");
            }

            var requests = await _serviceRequestService.GetClientRequestsAsync(clientId);
            return View(requests);
        }

        [HttpGet]
        public async Task<IActionResult> Create(int? professionalId)
        {
            var vm = new CreateServiceRequestViewModel
            {
                AvailableProfessionals = await _serviceRequestService.GetActiveProfessionalsAsync()
            };

            if (professionalId.HasValue)
            {
                vm.ProfessionalProfileId = professionalId.Value;
            }

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateServiceRequestViewModel vm)
        {
            var clientId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(clientId))
            {
                return RedirectToAction("Index", "Login");
            }

            if (!ModelState.IsValid)
            {
                vm.AvailableProfessionals = await _serviceRequestService.GetActiveProfessionalsAsync();
                return View(vm);
            }

            var result = await _serviceRequestService.CreateAsync(vm, clientId);
            if (result.HasError)
            {
                ModelState.AddModelError(string.Empty, result.Error ?? "Error al agendar el servicio.");
                vm.AvailableProfessionals = await _serviceRequestService.GetActiveProfessionalsAsync();
                return View(vm);
            }

            TempData["SuccessMessage"] = "Enviamos tu solicitud. Puedes consultar su estado aquí.";
            return RedirectToAction(nameof(Index));
        }
    }
}
