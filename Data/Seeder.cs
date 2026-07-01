using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProfixApi.Enums;
using ProfixApi.Models;

namespace ProfixApi.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();

        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();

        await context.Database.MigrateAsync();

        await SeedRoles(roleManager);
        await SeedTechnicianTypes(context);
        await SeedSuperAdmin(userManager, roleManager);
    }

    private static async Task SeedRoles(RoleManager<IdentityRole> roleManager)
    {
        string[] roles = { "ادمن", "عميل", "فني" };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
    }
    private static async Task SeedSuperAdmin(
    UserManager<AppUser> userManager,
    RoleManager<IdentityRole> roleManager)
    {
        var email = "admin@profix.com";
        var password = "Admin@123";

        var existingUser = await userManager.FindByEmailAsync(email);

        if (existingUser != null)
            return;

        var user = new AppUser
        {
            UserName = email,
            Email = email,
            FullName = "Super Admin",
            EmailConfirmed = true,
            UserType = UserTypeEnum.SuperAdmin
        };

        var result = await userManager.CreateAsync(user, password);

        if (!result.Succeeded)
            throw new Exception(string.Join(",", result.Errors.Select(e => e.Description)));

        if (!await roleManager.RoleExistsAsync("ادمن"))
            await roleManager.CreateAsync(new IdentityRole("ادمن"));

        await userManager.AddToRoleAsync(user, "ادمن");
    }

    private static async Task SeedTechnicianTypes(AppDbContext context)
    {
        if (await context.TechnicianTypes.AnyAsync())
            return;

        var types = new List<TechnicianType>
        {
            new TechnicianType
            {
                Name = "سباك",
            },
            new TechnicianType
            {
                Name = "كهربائي",
            },
            new TechnicianType
            {
                Name = "نجار",
            },
            new TechnicianType
            {
                Name = "نقاش",
            }
        };

        await context.TechnicianTypes.AddRangeAsync(types);
        await context.SaveChangesAsync();
    }
}