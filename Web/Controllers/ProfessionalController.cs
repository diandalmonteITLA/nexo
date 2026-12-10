using System.Security.Claims;
using Core.Application.DTOs.Professional;
using Core.Application.Interfaces;
using Core.Application.ViewModels.Professional;
using Core.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers
{
    [Authorize(Roles = nameof(Roles.Professional))]
    public class ProfessionalController : Controller
    {
        private readonly IProfessionalProfileService _profileService;

        public ProfessionalController(IProfessionalProfileService profileService)
        {
            _profileService = profileService;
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
                TempData["ErrorMessage"] = response.Error ?? "Unable to load profile.";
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
                // Re-populate read-only identity fields if validation fails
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
                ModelState.AddModelError(string.Empty, response.Error ?? "Error updating profile.");
                return View(vm);
            }

            TempData["SuccessMessage"] = "Your profile has been updated successfully.";
            return RedirectToAction(nameof(Profile));
        }
    }
}
