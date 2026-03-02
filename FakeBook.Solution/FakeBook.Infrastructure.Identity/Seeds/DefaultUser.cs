
using FakeBook.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;

namespace FakeBook.Infrastructure.Identity.Seeds;

public static class DefaultUser
{
    public static async Task SeedAsync(UserManager<UserApp> userManager)
    {
        var defaultUser = new UserApp
        {
            UserName = "Alkeys",
            Email = "natansanchez732@gmail.com",
            Name = "Alna",
            LastName = "Keys",
            EmailConfirmed = true,
            PhoneNumberConfirmed = true
        };

        // Verificar si el usuario ya existe POR EMAIL (más confiable)
        var existingUser = await userManager.FindByEmailAsync(defaultUser.Email);
        
        if (existingUser == null)
        {
            var result = await userManager.CreateAsync(defaultUser, "123Pa$$word!");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(defaultUser, "User");
            }
        }

    }
}