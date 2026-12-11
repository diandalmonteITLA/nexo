using System.Security.Claims;
using Core.Application.DTOs.Professional;
using Core.Application.DTOs.Quote;
using Core.Application.Interfaces;
using Core.Application.ViewModels.Professional;
using Core.Application.ViewModels.Quote;
using Core.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers
{
    [Authorize(Roles = nameof(Roles.Professional))]
    public class ProfessionalController : Controller
    {
        private readonly IProfessionalProfileService _profileService;
        private readonly IServiceRequestService _serviceRequestService;
        private readonly IQuoteRequestService _quoteRequestService;

        public ProfessionalController(
            IProfessionalProfileService profileService,
            IServiceRequestService serviceRequestService,
            IQuoteRequestService quoteRequestService)
        {
            _profileService = profileService;
            _serviceRequestService = serviceRequestService;
            _quoteRequestService = quoteRequestService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> ServiceRequests()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Index", "Login");
            }

            return View(await _serviceRequestService.GetProfessionalRequestsAsync(userId));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CompleteService(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Index", "Login");
            }

            if (await _serviceRequestService.CompleteAsync(id, userId))
            {
                TempData["SuccessMessage"] = "Servicio marcado como completado.";
            }
            else
            {
                TempData["ErrorMessage"] = "No pudimos completar esta solicitud. Revisa su estado y vuelve a intentarlo.";
            }

            return RedirectToAction(nameof(ServiceRequests));
        }

        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Index", "Login");
            }

            var response = await _profileService.GetProfileByUserIdAsync(userId);
            if (response.HasError || response.Profile == null)
            {
                TempData["ErrorMessage"] = "No pudimos cargar tu perfil. Intenta abrirlo de nuevo.";
                return RedirectToAction(nameof(Index));
            }

            var viewModel = new ProfessionalProfileViewModel
            {
                UserId = response.Profile.UserId,
                FullName = response.Profile.FullName,
                Email = response.Profile.Email,
                PhoneNumber = response.Profile.PhoneNumber,
                Description = response.Profile.Description,
                Specialty = response.Profile.Specialty,
                Location = response.Profile.Location,
                ApproximateLatitude = response.Profile.ApproximateLatitude,
                ApproximateLongitude = response.Profile.ApproximateLongitude
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(ProfessionalProfileViewModel vm)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Index", "Login");
            }

            if (!ModelState.IsValid)
            {
                var current = await _profileService.GetProfileByUserIdAsync(userId);
                if (current.Profile != null)
                {
                    vm.FullName = current.Profile.FullName;
                    vm.Email = current.Profile.Email;
                    vm.PhoneNumber = current.Profile.PhoneNumber;
                }

                return View(vm);
            }

            var updateDto = new UpdateProfessionalProfileDto
            {
                UserId = userId,
                Description = vm.Description,
                Specialty = vm.Specialty,
                Location = vm.Location,
                ApproximateLatitude = vm.ApproximateLatitude,
                ApproximateLongitude = vm.ApproximateLongitude
            };

            var response = await _profileService.UpdateProfileAsync(updateDto);
            if (response.HasError)
            {
                ModelState.AddModelError(string.Empty, response.Error ?? "No pudimos guardar tu perfil. Intenta de nuevo.");
                return View(vm);
            }

            TempData["SuccessMessage"] = "Guardamos los cambios de tu perfil.";
            return RedirectToAction(nameof(Profile));
        }

        [HttpGet]
        public IActionResult Works()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> QuoteRequests()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Index", "Login");
            }

            var requests = await _quoteRequestService.GetProfessionalRequestsAsync(userId);
            return View(requests);
        }

        [HttpGet]
        public async Task<IActionResult> RespondQuote(int recipientId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Index", "Login");
            }

            var dto = await _quoteRequestService.GetProfessionalRequestAsync(recipientId, userId);
            if (dto == null)
            {
                return this.RequestUnavailable();
            }

            var viewModel = new RespondQuoteViewModel();
            ApplyRequestData(viewModel, dto);
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RespondQuote(RespondQuoteViewModel viewModel)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Index", "Login");
            }

            var dto = await _quoteRequestService.GetProfessionalRequestAsync(viewModel.RecipientId, userId);
            if (dto == null)
            {
                return this.RequestUnavailable();
            }

            ApplyRequestData(viewModel, dto);

            if (dto.Quote != null)
            {
                TempData["ErrorMessage"] = "Ya enviaste una cotización para esta solicitud.";
                return RedirectToAction(nameof(QuoteRequests));
            }

            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            var response = await _quoteRequestService.SubmitQuoteAsync(viewModel.RecipientId, userId, new SubmitQuoteDto
            {
                Amount = viewModel.Amount,
                EstimatedDuration = viewModel.EstimatedDuration,
                Comments = viewModel.Comments
            });

            if (response.HasError)
            {
                ModelState.AddModelError(string.Empty, response.Error ?? "No se pudo enviar la cotización.");
                return View(viewModel);
            }

            TempData["SuccessMessage"] = "Cotización enviada. El cliente podrá compararla con las demás propuestas.";
            return RedirectToAction(nameof(QuoteRequests));
        }

        private static void ApplyRequestData(RespondQuoteViewModel viewModel, ProfessionalQuoteRequestDto dto)
        {
            viewModel.RecipientId = dto.RecipientId;
            viewModel.QuoteRequestId = dto.QuoteRequestId;
            viewModel.ClientName = dto.ClientName;
            viewModel.Specialty = dto.Specialty;
            viewModel.Location = dto.Location;
            viewModel.Description = dto.Description;
            viewModel.CreatedAt = dto.CreatedAt;
            viewModel.Images = dto.Images.Select(image => new QuoteImageViewModel
            {
                FilePath = image.FilePath,
                OriginalFileName = image.OriginalFileName
            }).ToList();
            viewModel.ExistingQuote = dto.Quote;
        }
    }
}
