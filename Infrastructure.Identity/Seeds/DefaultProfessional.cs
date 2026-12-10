using Core.Domain.Constants;
using Core.Domain.Enums;
using Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Identity.Seeds
{
    public static class DefaultProfessional
    {
        public static async Task SeedAsync(UserManager<AppUser> userManager)
        {
            await CreateProfessionalAsync(
                userManager,
                DefaultProfessionalIds.Plumbing,
                "Luis",
                "Martinez",
                "plomero@nexo.com",
                "809-555-0101");

            await CreateProfessionalAsync(
                userManager,
                DefaultProfessionalIds.Electrical,
                "Ana",
                "Rodriguez",
                "electrica@nexo.com",
                "809-555-0102");

            await CreateProfessionalAsync(
                userManager,
                DefaultProfessionalIds.AutomotiveRepair,
                "Carlos",
                "Perez",
                "mecanico@nexo.com",
                "809-555-0103");
        }

        private static async Task CreateProfessionalAsync(
            UserManager<AppUser> userManager,
            string id,
            string name,
            string lastName,
            string email,
            string phone)
        {
            var existing = await userManager.FindByEmailAsync(email);
            if (existing != null)
            {
                return;
            }

            var user = new AppUser
            {
                Id = id,
                Name = name,
                LastName = lastName,
                Email = email,
                UserName = email,
                PhoneNumber = phone,
                EmailConfirmed = true,
                PhoneNumberConfirmed = true
            };

            var result = await userManager.CreateAsync(user, "12Pa$$word!");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(user, Roles.Professional.ToString());
            }
            else
            {
                Console.WriteLine($"Could not seed professional {email}: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }
        }
    }
}
