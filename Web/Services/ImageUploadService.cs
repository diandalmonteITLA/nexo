using Core.Application.DTOs.Quote;

namespace Web.Services
{
    public class ImageUploadService : IImageUploadService
    {
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        private const long MaxFileSize = 5 * 1024 * 1024;
        private const int MaxFiles = 3;

        private readonly IWebHostEnvironment _environment;

        public ImageUploadService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public async Task<(List<QuoteRequestImageDto>? Images, string? Error)> SaveQuoteRequestImagesAsync(List<IFormFile>? files)
        {
            var validFiles = files?
                .Where(file => file != null && file.Length > 0)
                .ToList() ?? new List<IFormFile>();

            if (validFiles.Count == 0)
            {
                return (new List<QuoteRequestImageDto>(), null);
            }

            if (validFiles.Count > MaxFiles)
            {
                return (null, $"Puede adjuntar un máximo de {MaxFiles} fotografías.");
            }

            foreach (var file in validFiles)
            {
                var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
                if (!AllowedExtensions.Contains(extension))
                {
                    return (null, "Solo se permiten imágenes en formato JPG, JPEG, PNG o WEBP.");
                }

                if (file.Length > MaxFileSize)
                {
                    return (null, "Cada fotografía debe pesar como máximo 5 MB.");
                }
            }

            var uploadRoot = Path.Combine(_environment.WebRootPath, "uploads", "quote-requests");
            Directory.CreateDirectory(uploadRoot);

            var saved = new List<QuoteRequestImageDto>();

            try
            {
                foreach (var file in validFiles)
                {
                    var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
                    var storedName = $"{Guid.NewGuid():N}{extension}";
                    var fullPath = Path.Combine(uploadRoot, storedName);

                    await using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    saved.Add(new QuoteRequestImageDto
                    {
                        FilePath = $"/uploads/quote-requests/{storedName}",
                        OriginalFileName = Path.GetFileName(file.FileName)
                    });
                }
            }
            catch
            {
                DeleteFiles(saved.Select(image => image.FilePath));
                return (null, "No se pudieron guardar las fotografías. Intente nuevamente.");
            }

            return (saved, null);
        }

        public void DeleteFiles(IEnumerable<string> relativePaths)
        {
            foreach (var relativePath in relativePaths)
            {
                if (string.IsNullOrWhiteSpace(relativePath))
                {
                    continue;
                }

                var relative = relativePath
                    .TrimStart('/', '\\')
                    .Replace('/', Path.DirectorySeparatorChar);
                var fullPath = Path.Combine(_environment.WebRootPath, relative);

                if (!File.Exists(fullPath))
                {
                    continue;
                }

                try
                {
                    File.Delete(fullPath);
                }
                catch
                {
                    // Best effort cleanup: a leftover file should not break the request.
                }
            }
        }
    }
}
