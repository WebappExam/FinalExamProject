using Microsoft.AspNetCore.Identity;
using StudyRoomBooking.Mvc.DAL;
using StudyRoomBooking.Mvc.Models;

namespace StudyRoomBooking.Mvc.Extensions;

/// <summary>
/// Authentication and role setup for the MVC application.
/// Keeps Identity registration out of Program.cs and uses the existing DbContext.
/// </summary>
public static class StudyRoomIdentityExtensions
{
    public static IServiceCollection AddStudyRoomIdentity(this IServiceCollection services)
    {
        // The default Identity Login/Register/Logout UI uses Razor Pages.
        services.AddRazorPages();

        services.AddDefaultIdentity<ApplicationUser>(options =>
        {
            // MVP: no email confirmation provider is configured yet.
            options.SignIn.RequireConfirmedAccount = false;
        })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>();

        return services;
    }

    public static async Task EnsureStudyRoomRolesAsync(this WebApplication app)
    {
        // Create a service scope to access the role manager.
        using var scope = app.Services.CreateScope();
        var roleManager = scope.ServiceProvider
            .GetRequiredService<RoleManager<IdentityRole>>();

        // Create the required roles only if they do not already exist.
        foreach (var roleName in new[] { "User", "Admin" })
        {
            if (await roleManager.RoleExistsAsync(roleName))
            {
                continue;
            }

            var result = await roleManager.CreateAsync(new IdentityRole(roleName));

            // Stop application startup if role creation fails.
            if (!result.Succeeded)
            {
                var errors = string.Join("; ",
                    result.Errors.Select(error => error.Description));
                throw new InvalidOperationException(
                    $"Could not create Identity role '{roleName}': {errors}");
            }
        }
    }

    public static async Task EnsureStudyRoomAdminAsync(this WebApplication app)
    {
        //Creating demonstration account only for local development
        if (!app.Environment.IsDevelopment())
        {
            return;
        }

        var email = app.Configuration["DemoAdmin:Email"];
        var password = app.Configuration["DemoAdmin:Password"];

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException("Configure DemoAdmin:Email and DemoAdmin:Password must be configured");
        }
        using var scope = app.Services.CreateScope();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();

        var user = await userManager.FindByEmailAsync(email);

        // Create the account only if it does not already exist
        if (user == null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FirstName = "Demo",
                LastName = "Administrator"
            };

            var createResult = await userManager.CreateAsync(user, password);

            if (!createResult.Succeeded)
            {
                var errors = string.Join(
                    "; ",
                    createResult.Errors.Select(error => error.Description));

                throw new InvalidOperationException(
                    $"Could not create the demo administrator: {errors}");
            }
        }

        // Optional local password reset. Disabled during normal startup
        if (app.Configuration.GetValue<bool>("DemoAdmin:ResetPasswordOnStartup"))
        {
            var token = await userManager.GeneratePasswordResetTokenAsync(user);

            var resetResult = await userManager.ResetPasswordAsync(
                user,
                token,
                password);

            if (!resetResult.Succeeded)
            {
                var errors = string.Join(
                    "; ",
                    resetResult.Errors.Select(error => error.Description));

                throw new InvalidOperationException(
                    $"Could not reset the demo administrator password: {errors}");
            }
        }



        // Assigning the Admin role if it is missing
        if (!await userManager.IsInRoleAsync(user, "Admin"))
        {
            var roleResult = await userManager.AddToRoleAsync(user, "Admin");

            if (!roleResult.Succeeded)
            {
                var errors = string.Join(
                    "; ",
                    roleResult.Errors.Select(error => error.Description));

                throw new InvalidOperationException(
                    $"Could not assign the Admin role: {errors}");
            }
        }
    }
}
