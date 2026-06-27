using GymManagementSystem.DAL.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.DAL.Data.DataSeeding
{
    public static class IdentityDataSeeding
    {
        public static async Task SeedIdentityDataAsync(RoleManager<IdentityRole> roleManager,
            UserManager<ApplicationUser> userManager,
            ILogger logger,
            CancellationToken ct = default)
        {
            try
            {
                bool hasUsers = await userManager.Users.AnyAsync(ct);
                bool hasRoles = await roleManager.Roles.AnyAsync(ct);
                if (hasUsers && hasRoles) return;

                if (!hasRoles)
                {
                    var roles = new List<IdentityRole>()
                    {
                    new IdentityRole("SuperAdmin"),
                    new IdentityRole("Admin")
                };

                    foreach (var role in roles)
                    {
                        if (!await roleManager.RoleExistsAsync(role.Name))
                        {
                            var roleResult = await roleManager.CreateAsync(role);
                            if (!roleResult.Succeeded)
                            {
                                //Log error
                                logger.LogError($"Failed To Create Role {role.Name} : {string.Join(" ; ", roleResult.Errors.Select(e => e.Description))}");
                            }
                        }
                    }
                    if (!hasUsers)
                    {
                        var mainAdmin = new ApplicationUser()
                        {
                            FirstName = "Super",
                            LastName = "Admin",
                            Email = "super@admin.com",
                            UserName = "superadmin01",
                            PhoneNumber = "01068850694"


                        };

                        await userManager.CreateAsync(mainAdmin, "P@ssw0rd");
                        await userManager.AddToRoleAsync(mainAdmin, "SuperAdmin");

                        var admin = new ApplicationUser()
                        {
                            FirstName = "admin",
                            LastName = "admin",
                            Email = "admin@admin.com",
                            UserName = "admin01",
                            PhoneNumber = "01234567890"


                        };

                        await userManager.CreateAsync(admin, "P@ssw0rd");
                        await userManager.AddToRoleAsync(admin, "Admin");

                        logger.LogInformation("Identity Data Seeded");

                    }

                    return;
                }
            }
            catch (Exception ex)
            {
                {
                    logger.LogError(ex, "Identity Seeding Failed");
                    return;
                }
            }
        }
    }
}
