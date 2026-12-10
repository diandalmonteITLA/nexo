using Core.Domain.Enums;
using Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Identity.Seeds
{
    public static class DefaultAdmin
    {
        public static async Task SeedAsync(UserManager<AppUser> userManager)
        {
            const string email = "admin@nexo.com";
            if (await userManager.FindByEmailAsync(email) != null) return;

            var user = new AppUser { Name = "Admin", LastName = "Nexo", Email = email, UserName = email, EmailConfirmed = true };
            var result = await userManager.CreateAsync(user, "12Pa$$word!");
            if (result.Succeeded) await userManager.AddToRoleAsync(user, Roles.Admin.ToString());
        }
    }
}
