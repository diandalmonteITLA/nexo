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
        private readonly IServiceReviewService _serviceReviewService;
        private readonly INotificationService _notificationService;

        public ServiceRequestController(
            IServiceRequestService serviceRequestService,
            IServiceReviewService serviceReviewService,
            INotificationService notificationService)
        {
            _serviceRequestService = serviceRequestService;
            _serviceReviewService = serviceReviewService;
            _notificationService = notificationService;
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
            ViewData["Notifications"] = await _notificationService.GetUnreadAndMarkAsReadAsync(clientId);
            return View(requests);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var clientId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(clientId))
            {
                return RedirectToAction("Index", "Login");
            }

            var page = await _serviceReviewService.GetReviewPageAsync(id, clientId);
            return page == null || page.Request.ClientId != clientId ? this.RequestUnavailable() : View(page);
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
