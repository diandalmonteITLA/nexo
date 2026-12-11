using System.Security.Claims;
using Core.Application.DTOs.Quote;
using Core.Application.Interfaces;
using Core.Application.ViewModels.Client;
using Core.Application.ViewModels.Quote;
using Core.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using Web.Services;

namespace Web.Controllers
{
    [Authorize(Roles = nameof(Roles.Client))]
    public class ClientController : Controller
    {
        private const int MaxImagesPerRequest = 3;

        private readonly IProfessionalProfileService _professionalProfileService;
        private readonly IQuoteRequestService _quoteRequestService;
        private readonly IImageUploadService _imageUploadService;

        public ClientController(
            IProfessionalProfileService professionalProfileService,
            IQuoteRequestService quoteRequestService,
            IImageUploadService imageUploadService)
        {
            _professionalProfileService = professionalProfileService;
            _quoteRequestService = quoteRequestService;
            _imageUploadService = imageUploadService;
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

        [HttpGet]
        public async Task<IActionResult> CreateQuoteRequest(int? professionalId)
        {
            var profiles = await _professionalProfileService.GetAllActiveProfilesAsync();

            var viewModel = new CreateQuoteRequestViewModel
            {
                Professionals = profiles.Select(profile => new ProfessionalOptionViewModel
                {
                    Id = profile.Id,
                    FullName = profile.FullName,
                    Specialty = profile.Specialty,
                    Location = string.IsNullOrWhiteSpace(profile.Location)
                        ? "Ubicación no especificada"
                        : profile.Location
                }).ToList()
            };

            if (professionalId.HasValue)
            {
                var selected = profiles.FirstOrDefault(profile => profile.Id == professionalId.Value);
                if (selected != null)
                {
                    viewModel.SelectedProfessionalIds.Add(selected.Id);
                    viewModel.Specialty = selected.Specialty;
                    if (!string.IsNullOrWhiteSpace(selected.Location))
                    {
                        viewModel.Location = selected.Location;
                    }
                }
            }

            foreach (var professional in viewModel.Professionals)
            {
                professional.IsSelected = viewModel.SelectedProfessionalIds.Contains(professional.Id);
            }

            LoadSpecialties();
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateQuoteRequest(CreateQuoteRequestViewModel viewModel, List<IFormFile>? images)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Index", "Login");
            }

            await PopulateProfessionalsAsync(viewModel);

            if (viewModel.SelectedProfessionalIds.Count == 0)
            {
                ModelState.AddModelError(nameof(viewModel.SelectedProfessionalIds), "Selecciona al menos un profesional para enviar la solicitud.");
            }

            var validImageCount = images?.Count(image => image != null && image.Length > 0) ?? 0;
            if (validImageCount > MaxImagesPerRequest)
            {
                ModelState.AddModelError(string.Empty, $"Puede adjuntar un máximo de {MaxImagesPerRequest} fotografías.");
            }

            if (!ModelState.IsValid)
            {
                LoadSpecialties();
                return View(viewModel);
            }

            var (savedImages, uploadError) = await _imageUploadService.SaveQuoteRequestImagesAsync(images);
            if (uploadError != null || savedImages == null)
            {
                ModelState.AddModelError(string.Empty, uploadError ?? "No se pudieron guardar las fotografías.");
                LoadSpecialties();
                return View(viewModel);
            }

            var response = await _quoteRequestService.CreateAsync(new CreateQuoteRequestDto
            {
                ClientUserId = userId,
                ProfessionalProfileIds = viewModel.SelectedProfessionalIds,
                Specialty = viewModel.Specialty,
                Location = viewModel.Location,
                Description = viewModel.Description,
                Images = savedImages
            });

            if (response.HasError)
            {
                _imageUploadService.DeleteFiles(savedImages.Select(image => image.FilePath));
                ModelState.AddModelError(string.Empty, response.Error ?? "No se pudo crear la solicitud.");
                LoadSpecialties();
                return View(viewModel);
            }

            TempData["SuccessMessage"] = "Solicitud enviada. Consulta las propuestas en Mis cotizaciones cuando los profesionales respondan.";
            return RedirectToAction(nameof(QuoteRequestDetails), new { id = response.QuoteRequestId });
        }

        [HttpGet]
        public async Task<IActionResult> MyQuoteRequests()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Index", "Login");
            }

            var requests = await _quoteRequestService.GetClientRequestsAsync(userId);
            return View(requests);
        }

        [HttpGet]
        public async Task<IActionResult> QuoteRequestDetails(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Index", "Login");
            }

            var detail = await _quoteRequestService.GetClientRequestAsync(id, userId);
            if (detail == null)
            {
                return this.RequestUnavailable();
            }

            return View(MapDetails(detail));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AcceptQuote(int quoteId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Index", "Login");
            }

            var response = await _quoteRequestService.AcceptQuoteAsync(quoteId, userId);
            if (response.HasError)
            {
                TempData["ErrorMessage"] = response.Error;
                return RedirectToRequest(response.QuoteRequestId);
            }

            TempData["SuccessMessage"] = "Cotización aceptada. Ya puedes coordinar el servicio con el profesional.";
            return RedirectToRequest(response.QuoteRequestId);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectQuote(int quoteId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Index", "Login");
            }

            var response = await _quoteRequestService.RejectQuoteAsync(quoteId, userId);
            if (response.HasError)
            {
                TempData["ErrorMessage"] = response.Error;
                return RedirectToRequest(response.QuoteRequestId);
            }

            TempData["SuccessMessage"] = "Cotización rechazada.";
            return RedirectToRequest(response.QuoteRequestId);
        }

        private IActionResult RedirectToRequest(int quoteRequestId)
        {
            return quoteRequestId > 0
                ? RedirectToAction(nameof(QuoteRequestDetails), new { id = quoteRequestId })
                : RedirectToAction(nameof(MyQuoteRequests));
        }

        private async Task PopulateProfessionalsAsync(CreateQuoteRequestViewModel viewModel)
        {
            var profiles = await _professionalProfileService.GetAllActiveProfilesAsync();

            viewModel.Professionals = profiles.Select(profile => new ProfessionalOptionViewModel
            {
                Id = profile.Id,
                FullName = profile.FullName,
                Specialty = profile.Specialty,
                Location = string.IsNullOrWhiteSpace(profile.Location)
                    ? "Ubicación no especificada"
                    : profile.Location,
                IsSelected = viewModel.SelectedProfessionalIds.Contains(profile.Id)
            }).ToList();

            var validIds = viewModel.Professionals.Select(profile => profile.Id).ToHashSet();
            if (viewModel.SelectedProfessionalIds.Any(id => !validIds.Contains(id)))
            {
                ModelState.AddModelError(
                    nameof(viewModel.SelectedProfessionalIds),
                    "Uno de los profesionales seleccionados ya no está disponible.");
            }
        }

        private void LoadSpecialties()
        {
            ViewBag.Specialties = Enum.GetValues<Specialty>()
                .Where(specialty => specialty != Specialty.None)
                .Select(specialty => new SelectListItem(
                    specialty.GetDisplayName(),
                    ((int)specialty).ToString()))
                .ToList();
        }

        private static QuoteRequestDetailsViewModel MapDetails(QuoteRequestDetailDto detail)
        {
            return new QuoteRequestDetailsViewModel
            {
                Id = detail.Id,
                Description = detail.Description,
                Specialty = detail.Specialty,
                Location = detail.Location,
                Status = detail.Status,
                CreatedAt = detail.CreatedAt,
                Images = detail.Images.Select(image => new QuoteImageViewModel
                {
                    FilePath = image.FilePath,
                    OriginalFileName = image.OriginalFileName
                }).ToList(),
                HasAcceptedQuote = detail.HasAcceptedQuote,
                AcceptedProfessionalName = detail.AcceptedProfessionalName,
                AcceptedAmount = detail.AcceptedAmount,
                Items = detail.Recipients.Select(recipient => new QuoteComparisonItemViewModel
                {
                    RecipientId = recipient.RecipientId,
                    ProfessionalProfileId = recipient.ProfessionalProfileId,
                    ProfessionalName = recipient.ProfessionalName,
                    ProfessionalPhone = recipient.ProfessionalPhone,
                    Specialty = recipient.Specialty,
                    RecipientStatus = recipient.Status,
                    Quote = recipient.Quote,
                    CanDecide = !detail.HasAcceptedQuote
                        && detail.Status != QuoteRequestStatus.Cancelled
                        && recipient.Quote != null
                        && recipient.Quote.Status == QuoteStatus.Pending
                }).ToList()
            };
        }
    }
}
