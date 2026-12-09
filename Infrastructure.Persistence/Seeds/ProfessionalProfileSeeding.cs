using Core.Domain.Constants;
using Core.Domain.Entities;
using Core.Domain.Enums;
using Infrastructure.Persistence.Context;

namespace Infrastructure.Persistence.Seeds
{
    public static class ProfessionalProfileSeeding
    {
        public static async Task SeedAsync(NexoContext context)
        {
            var existingUserIds = context.ProfessionalProfiles
                .Select(profile => profile.UserId)
                .ToHashSet();

            var profiles = new List<ProfessionalProfile>
            {
                new()
                {
                    UserId = DefaultProfessionalIds.Plumbing,
                    Description = "Plomero con más de 10 años de experiencia en instalaciones, fugas y reparaciones del hogar.",
                    Specialty = Specialty.Plumbing,
                    Location = "Santo Domingo Este",
                    IsActive = true
                },
                new()
                {
                    UserId = DefaultProfessionalIds.Electrical,
                    Description = "Eléctrica certificada especializada en instalaciones residenciales, tableros y mantenimiento preventivo.",
                    Specialty = Specialty.Electrical,
                    Location = "Santo Domingo Norte",
                    IsActive = true
                },
                new()
                {
                    UserId = DefaultProfessionalIds.AutomotiveRepair,
                    Description = "Mecánico automotriz con experiencia en diagnóstico, mantenimiento y reparación de vehículos livianos.",
                    Specialty = Specialty.AutomotiveRepair,
                    Location = "Distrito Nacional",
                    IsActive = true
                }
            };

            var pendingProfiles = profiles
                .Where(profile => !existingUserIds.Contains(profile.UserId))
                .ToList();

            if (pendingProfiles.Count == 0)
            {
                return;
            }

            context.ProfessionalProfiles.AddRange(pendingProfiles);
            await context.SaveChangesAsync();
        }
    }
}
