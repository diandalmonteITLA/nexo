using Core.Application.DTOs.Professional;

using Core.Domain.Enums;

namespace Core.Application.Interfaces
{
    public interface IProfessionalProfileService
    {
        Task<ProfessionalProfileResponseDto> GetProfileByUserIdAsync(string userId);
        Task<ProfessionalProfileResponseDto> UpdateProfileAsync(UpdateProfessionalProfileDto dto);
        Task<List<ProfessionalProfileDto>> GetAllActiveProfilesAsync();
        Task<List<ProfessionalSummaryDto>> SearchSummariesAsync(string? query, Specialty? category);
        Task<Dictionary<int, double>> GetDistancesAsync(double latitude, double longitude, IReadOnlySet<int> profileIds);
    }
}
