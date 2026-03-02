
using FakeBook.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;

namespace FakeBook.Infrastructure.Identity.Seeds;

public static class DefaultAdminUser
{
    public static async Task SeedAsync(UserManager<UserApp> userManager)
    {
        var defaultAdmin = new UserApp
        {
            UserName = "ALNAKEYS",
            Email = "Albinlopez435@gmail.com",
            Name = "Albin",
            LastName = "Lopez",
            EmailConfirmed = true,
            PhoneNumberConfirmed = true
        };

        // Verificar si el usuario ya existe POR EMAIL
        var existingAdmin = await userManager.FindByEmailAsync(defaultAdmin.Email);
        
        if (existingAdmin == null)
        {
            var result = await userManager.CreateAsync(defaultAdmin, "123Pa$$word!");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(defaultAdmin, "SuperAdmin");
                await userManager.AddToRoleAsync(defaultAdmin, "Admin");
                await userManager.AddToRoleAsync(defaultAdmin, "User");
            }
        }
    }
}