using Microsoft.AspNetCore.Identity;
using MyTenants.Domain.Entities;

namespace MyTenants.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        // Crear roles si no existen
        string[] roles = { "SuperAdmin", "Blogger" };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        // Crear SuperAdmin por defecto si no existe
        const string adminEmail = "admin@mytenants.com";

        if (await userManager.FindByEmailAsync(adminEmail) is null)
        {
            var admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                DisplayName = "Super Admin",
                CreatedAt = DateTime.UtcNow,
                EmailConfirmed = true
            };

            await userManager.CreateAsync(admin, "Admin1234!");
            await userManager.AddToRoleAsync(admin, "SuperAdmin");
        }
    }
}