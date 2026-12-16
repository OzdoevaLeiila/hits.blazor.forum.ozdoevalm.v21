using Microsoft.AspNetCore.Identity;

namespace ForumApp.Data;

public static class SeedData
{

    public static void Initialize(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        if (!roleManager.RoleExistsAsync("Admin").Result)
        {
            roleManager.CreateAsync(new IdentityRole("Admin")).Wait();
        }

        string adminEmail = "admin@forum.local";
        string adminPassword = "Admin123!";

        var admin = userManager.FindByEmailAsync(adminEmail).Result;

        if (admin == null)
        {
            admin = new ApplicationUser
            {
                UserName = adminEmail,       // ← КЛЮЧЕВО: UserName = Email
                Email = adminEmail,
                EmailConfirmed = true        // ← подтверждён
            };

            var result = userManager.CreateAsync(admin, adminPassword).Result;

            if (result.Succeeded)
            {
                userManager.AddToRoleAsync(admin, "Admin").Wait();
            }
            else
            {
                // Для отладки — вывести ошибки
                foreach (var error in result.Errors)
                {
                    Console.WriteLine($"Seed error: {error.Description}");
                }
            }
        }
        else
        {
            // Если пользователь уже есть, но роль не назначена — назначить
            if (!userManager.IsInRoleAsync(admin, "Admin").Result)
            {
                userManager.AddToRoleAsync(admin, "Admin").Wait();
            }
        }
    }
}