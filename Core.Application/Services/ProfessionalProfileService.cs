using Core.Application.DTOs.Professional;
using Core.Application.Interfaces;
using Core.Domain.Interfaces;
using Core.Domain.Entities;
using Core.Domain.Enums;
using System.Globalization;

namespace Core.Application.Services
{
    public class ProfessionalProfileService : IProfessionalProfileService
    {
        private static readonly CompareInfo SearchComparison = CultureInfo.GetCultureInfo("es-DO").CompareInfo;
        private const CompareOptions SearchOptions = CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace;
        private const double EarthRadiusKm = 6371;

        private readonly IProfessionalProfileRepository _profileRepository;
        private readonly IAccountService _accountService;

        public ProfessionalProfileService(
            IProfessionalProfileRepository profileRepository,
            IAccountService accountService)
        {
            _profileRepository = profileRepository;
            _accountService = accountService;
        }

        public async Task<ProfessionalProfileResponseDto> GetProfileByUserIdAsync(string userId)
        {
            var response = new ProfessionalProfileResponseDto();

            var user = await _accountService.GetUserById(userId);
            if (user == null)
            {
                response.HasError = true;
                response.Error = "No encontramos la cuenta asociada a este perfil.";
                return response;
            }

            var profile = await _profileRepository.GetByUserIdAsync(userId);

            // Auto-create an empty profile record on first visit so it is always ready to edit
            if (profile == null)
            {
                profile = new ProfessionalProfile
                {
                    UserId = userId,
                    Specialty = Specialty.None,
                    IsActive = true
                };

                profile = await _profileRepository.AddAsync(profile);
            }

            response.Profile = new ProfessionalProfileDto
            {
                Id = profile.Id,
                UserId = profile.UserId,
                FullName = $"{user.Name} {user.LastName}".Trim(),
                Email = user.Email ?? string.Empty,
                PhoneNumber = user.Phone ?? "Not provided",
                Description = profile.Description,
                Specialty = profile.Specialty,
                Location = profile.Location,
                ApproximateLatitude = profile.ApproximateLatitude,
                ApproximateLongitude = profile.ApproximateLongitude
            };

            return response;
        }

        public async Task<ProfessionalProfileResponseDto> UpdateProfileAsync(UpdateProfessionalProfileDto dto)
        {
            var response = new ProfessionalProfileResponseDto();

            if (dto.Description != null && dto.Description.Length > 1024)
            {
                response.HasError = true;
                response.Error = "La descripción no puede superar los 1024 caracteres.";
                return response;
            }

            var latitude = dto.ApproximateLatitude;
            var longitude = dto.ApproximateLongitude;
            if ((latitude.HasValue || longitude.HasValue)
                && !(latitude is >= -90 and <= 90 && longitude is >= -180 and <= 180))
            {
                response.HasError = true;
                response.Error = "La ubicación aproximada no es válida.";
                return response;
            }

            var profile = await _profileRepository.GetByUserIdAsync(dto.UserId);
            var isNewProfile = profile == null;
            profile ??= new ProfessionalProfile { UserId = dto.UserId };

            profile.Description = dto.Description?.Trim();
            profile.Specialty = dto.Specialty;
            profile.Location = dto.Location?.Trim();
            profile.ApproximateLatitude = latitude.HasValue ? Math.Round(latitude.Value, 2) : null;
            profile.ApproximateLongitude = longitude.HasValue ? Math.Round(longitude.Value, 2) : null;

            if (isNewProfile)
            {
                await _profileRepository.AddAsync(profile);
            }
            else
            {
                profile.UpdatedAt = DateTime.UtcNow;

                await _profileRepository.UpdateAsync(profile);
            }

            return await GetProfileByUserIdAsync(dto.UserId);
        }

        public async Task<List<ProfessionalProfileDto>> GetAllActiveProfilesAsync()
        {
            var profiles = await _profileRepository.GetAllActiveAsync();
            var result = new List<ProfessionalProfileDto>();

            foreach (var profile in profiles)
            {
                var user = await _accountService.GetUserById(profile.UserId);
                if (user == null) continue;

                result.Add(new ProfessionalProfileDto
                {
                    Id = profile.Id,
                    UserId = profile.UserId,
                    FullName = $"{user.Name} {user.LastName}".Trim(),
                    Email = user.Email ?? string.Empty,
                    PhoneNumber = user.Phone ?? string.Empty,
                    Description = profile.Description,
                    Specialty = profile.Specialty,
                    Location = profile.Location,
                });
            }

            return result;
        }

        public async Task<List<ProfessionalSummaryDto>> SearchSummariesAsync(string? query, Specialty? category)
        {
            var profiles = await _profileRepository.GetAllActiveAsync();
            var keywords = query?.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries) ?? [];
            var summaries = new List<ProfessionalSummaryDto>();

            foreach (var profile in profiles.Where(profile => !category.HasValue || profile.Specialty == category))
            {
                var user = await _accountService.GetUserById(profile.UserId);
                if (user == null) continue;

                var fullName = $"{user.Name} {user.LastName}".Trim();
                var specialty = profile.Specialty.GetDisplayName();
                var description = profile.Description ?? string.Empty;
                if (!keywords.All(keyword => ContainsKeyword(fullName, keyword)
                    || ContainsKeyword(specialty, keyword)
                    || ContainsKeyword(description, keyword)))
                {
                    continue;
                }

                var shortDescription = description.Length > 140
                    ? description[..140].TrimEnd() + "..."
                    : description;

                summaries.Add(new ProfessionalSummaryDto
                {
                    Id = profile.Id,
                    UserId = profile.UserId,
                    FullName = fullName,
                    Specialty = profile.Specialty,
                    Location = string.IsNullOrWhiteSpace(profile.Location) ? "Ubicación no especificada" : profile.Location,
                    ShortDescription = string.IsNullOrWhiteSpace(shortDescription) ? "Sin descripción disponible." : shortDescription,
                    AverageRating = profile.AverageRating,
                    HasApproximateLocation = profile.ApproximateLatitude.HasValue && profile.ApproximateLongitude.HasValue
                });
            }

            return summaries;
        }

        public async Task<Dictionary<int, double>> GetDistancesAsync(double latitude, double longitude, IReadOnlySet<int> profileIds)
        {
            var profiles = await _profileRepository.GetAllActiveAsync();
            var distances = new Dictionary<int, double>();

            foreach (var profile in profiles)
            {
                if (profileIds.Contains(profile.Id)
                    && profile.ApproximateLatitude is double profileLatitude
                    && profile.ApproximateLongitude is double profileLongitude)
                {
                    distances[profile.Id] = DistanceInKilometers(latitude, longitude, profileLatitude, profileLongitude);
                }
            }

            return distances;
        }

        private static bool ContainsKeyword(string value, string keyword)
        {
            return SearchComparison.IndexOf(value, keyword, SearchOptions) >= 0;
        }

        private static double DistanceInKilometers(double latitude, double longitude, double targetLatitude, double targetLongitude)
        {
            var latitudeDifference = double.DegreesToRadians(targetLatitude - latitude);
            var longitudeDifference = double.DegreesToRadians(targetLongitude - longitude);
            var haversine = Math.Pow(Math.Sin(latitudeDifference / 2), 2)
                + Math.Cos(double.DegreesToRadians(latitude)) * Math.Cos(double.DegreesToRadians(targetLatitude))
                * Math.Pow(Math.Sin(longitudeDifference / 2), 2);

            var kilometers = 2 * EarthRadiusKm * Math.Asin(Math.Sqrt(Math.Clamp(haversine, 0, 1)));
            return Math.Round(kilometers, 1);
        }
    }
}
