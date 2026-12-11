using System.Security.Claims;
using Core.Application.Interfaces;
using Core.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.ViewModels.Review;

namespace Web.Controllers
{
    [Authorize(Roles = $"{nameof(Roles.Client)},{nameof(Roles.Professional)}")]
    public class ReviewController : Controller
    {
        private const int MaxPhotos = 5;
        private const long MaxPhotoSize = 5 * 1024 * 1024;
        private readonly IServiceReviewService _reviewService;
        private readonly IWebHostEnvironment _environment;

        public ReviewController(IServiceReviewService reviewService, IWebHostEnvironment environment)
        {
            _reviewService = reviewService;
            _environment = environment;
        }

        [HttpGet]
        public async Task<IActionResult> Create(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Index", "Login");
            }

            var page = await _reviewService.GetReviewPageAsync(id, userId);
            if (page == null)
            {
                return this.RequestUnavailable();
            }

            return View(new SubmitServiceReviewViewModel
            {
                ServiceRequestId = id,
                Page = page
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(MaxPhotos * MaxPhotoSize + 1024 * 1024)]
        public async Task<IActionResult> Create(SubmitServiceReviewViewModel model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Index", "Login");
            }

            var page = await _reviewService.GetReviewPageAsync(model.ServiceRequestId, userId);
            if (page == null)
            {
                return this.RequestUnavailable();
            }

            model.Page = page;
            var reviewerIsClient = page.Request.ClientId == userId;
            if (!page.CanReview)
            {
                ModelState.AddModelError(string.Empty, "No puedes calificar esta solicitud.");
            }

            if (model.Photos.Count > MaxPhotos)
            {
                ModelState.AddModelError(nameof(model.Photos), $"Puedes adjuntar hasta {MaxPhotos} fotografías.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var (photoUrls, photoError) = await SavePhotosAsync(model.Photos);
            if (photoError != null)
            {
                ModelState.AddModelError(nameof(model.Photos), photoError);
                return View(model);
            }

            var persisted = false;
            try
            {
                var result = await _reviewService.CreateAsync(
                    model.ServiceRequestId,
                    userId,
                    model.Rating,
                    model.Comment,
                    photoUrls);

                if (result.HasError)
                {
                    var latestPage = await _reviewService.GetReviewPageAsync(model.ServiceRequestId, userId);
                    if (latestPage != null)
                    {
                        model.Page = latestPage;
                    }

                    ModelState.AddModelError(string.Empty, result.Error ?? "No se pudo guardar la calificación.");
                    return View(model);
                }

                persisted = true;
                TempData["SuccessMessage"] = "Tu calificación se guardó correctamente.";
                return reviewerIsClient
                    ? RedirectToAction("Details", "ServiceRequest", new { id = model.ServiceRequestId })
                    : RedirectToAction("ServiceRequests", "Professional");
            }
            finally
            {
                if (!persisted)
                {
                    DeletePhotos(photoUrls);
                }
            }
        }

        private async Task<(List<string> PhotoUrls, string? Error)> SavePhotosAsync(IReadOnlyCollection<IFormFile> photos)
        {
            var files = photos.Where(photo => photo.Length > 0).ToList();
            if (files.Count > MaxPhotos)
            {
                return ([], $"Puedes adjuntar hasta {MaxPhotos} fotografías.");
            }

            var validatedFiles = new List<(IFormFile File, string Extension)>();
            foreach (var file in files)
            {
                if (file.Length > MaxPhotoSize)
                {
                    return ([], "Cada fotografía debe pesar 5 MB o menos.");
                }

                var extension = await DetectImageExtensionAsync(file);
                if (extension == null)
                {
                    return ([], "Solo se permiten fotografías JPG, PNG o WebP válidas.");
                }

                validatedFiles.Add((file, extension));
            }

            var directory = Path.Combine(_environment.WebRootPath, "uploads", "reviews");
            Directory.CreateDirectory(directory);

            var photoUrls = new List<string>();
            var completed = false;
            try
            {
                foreach (var (file, extension) in validatedFiles)
                {
                    var fileName = $"{Guid.NewGuid():N}.{extension}";
                    var path = Path.Combine(directory, fileName);
                    await using var target = System.IO.File.Create(path);
                    await file.CopyToAsync(target);
                    photoUrls.Add($"/uploads/reviews/{fileName}");
                }

                completed = true;
                return (photoUrls, null);
            }
            finally
            {
                if (!completed)
                {
                    DeletePhotos(photoUrls);
                }
            }
        }

        private static async Task<string?> DetectImageExtensionAsync(IFormFile file)
        {
            var header = new byte[12];
            await using var stream = file.OpenReadStream();
            var bytesRead = await stream.ReadAsync(header);

            if (bytesRead >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF)
            {
                return "jpg";
            }

            if (bytesRead >= 8
                && header.AsSpan(0, 8).SequenceEqual(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }))
            {
                return "png";
            }

            if (bytesRead >= 12
                && header.AsSpan(0, 4).SequenceEqual("RIFF"u8)
                && header.AsSpan(8, 4).SequenceEqual("WEBP"u8))
            {
                return "webp";
            }

            return null;
        }

        private void DeletePhotos(IEnumerable<string> photoUrls)
        {
            var directory = Path.Combine(_environment.WebRootPath, "uploads", "reviews");
            foreach (var photoUrl in photoUrls)
            {
                var fileName = Path.GetFileName(photoUrl);
                var path = Path.Combine(directory, fileName);
                if (System.IO.File.Exists(path))
                {
                    System.IO.File.Delete(path);
                }
            }
        }
    }
}
