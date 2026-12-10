using Core.Application.DTOs.Quote;

namespace Web.Services
{
    public interface IImageUploadService
    {
        Task<(List<QuoteRequestImageDto>? Images, string? Error)> SaveQuoteRequestImagesAsync(List<IFormFile>? files);
        void DeleteFiles(IEnumerable<string> relativePaths);
    }
}
