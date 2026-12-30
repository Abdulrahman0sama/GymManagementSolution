using GymManagement.DAL.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace GymManagement.DAL.Data.DataSeeding
{
    public static class IdentityDataSeeding
    {
        public static async Task SeedIdentityDataAsync(
            RoleManager<IdentityRole> roleManager,
            UserManager<ApplicationUser> userManager,
            ILogger logger,
            CancellationToken ct = default)
        {
            try
            {
                bool hasUsers = await userManager.Users.AnyAsync(ct);
                bool hasRoles = await roleManager.Roles.AnyAsync(ct);
                if (hasUsers && hasRoles) return;

                var roles = new List<IdentityRole>
                {
                    new("SuperAdmin"),
                    new("Admin")
                };

                foreach (var role in roles)
                {
                    if (!await roleManager.RoleExistsAsync(role.Name!))
                    {
                        var roleResult = await roleManager.CreateAsync(role);
                        if (!roleResult.Succeeded)
                        {
                            logger.LogError("Failed to create role {Role}: {Errors}",
                                role.Name, string.Join(", ", roleResult.Errors.Select(e => e.Description)));
                        }
                    }
                }

                if (!hasUsers)
                {
                    var mainAdmin = new ApplicationUser
                    {
                        FirstName = "Abdulrahman",
                        LastName = "Osama",
                        Email = "superadmin@gym.com",
                        UserName = "SuperAdmin",
                        PhoneNumber = "01000000001",
                        EmailConfirmed = true
                    };

                    var createMainAdminResult = await userManager.CreateAsync(mainAdmin, "P@ssw0rd");
                    if (createMainAdminResult.Succeeded)
                    {
                        var addMainAdminRoleResult = await userManager.AddToRoleAsync(mainAdmin, "SuperAdmin");
                        if (!addMainAdminRoleResult.Succeeded)
                        {
                            logger.LogError("Failed to assign SuperAdmin role: {Errors}",
                                string.Join(", ", addMainAdminRoleResult.Errors.Select(e => e.Description)));
                        }
                    }
                    else
                    {
                        logger.LogError("Failed to create SuperAdmin user: {Errors}",
                            string.Join(", ", createMainAdminResult.Errors.Select(e => e.Description)));
                    }

                    var admin = new ApplicationUser
                    {
                        FirstName = "Gym",
                        LastName = "Admin",
                        Email = "admin@gym.com",
                        UserName = "GymAdmin",
                        PhoneNumber = "01000000002",
                        EmailConfirmed = true
                    };

                    var createAdminResult = await userManager.CreateAsync(admin, "P@ssw0rd");
                    if (createAdminResult.Succeeded)
                    {
                        var addAdminRoleResult = await userManager.AddToRoleAsync(admin, "Admin");
                        if (!addAdminRoleResult.Succeeded)
                        {
                            logger.LogError("Failed to assign Admin role: {Errors}",
                                string.Join(", ", addAdminRoleResult.Errors.Select(e => e.Description)));
                        }
                    }
                    else
                    {
                        logger.LogError("Failed to create Admin user: {Errors}",
                            string.Join(", ", createAdminResult.Errors.Select(e => e.Description)));
                    }

                    logger.LogInformation("Identity data seeded successfully");
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Identity seeding failed");
            }
        }
    }
}
