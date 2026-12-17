using GymManagementSystem.DAL.User;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.DAL.Data_Seeding.Identity
{
    public class IdentityDataSeeder
    {
        public static async Task SeedIdentityDataAsync(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager, ILogger logger)
        {
            var hasUsers = await userManager.Users.AnyAsync();
            var hasRoles = await roleManager.Roles.AnyAsync();


            if (hasUsers && hasRoles)
                return;

            if (!hasRoles)
            {
                var roles = new List<IdentityRole>() 
                {
                    new IdentityRole("SuperAdmin"),
                    new IdentityRole("Admin") // Make Enum Later
                };

                foreach (var role in roles)
                {
                    if(! await roleManager.RoleExistsAsync(role.Name!))
                    {
                        var roleResult = await roleManager.CreateAsync(role);

                        if (!roleResult.Succeeded)
                        {
                            logger.LogError("Failed To Create Role!");
                        }
                    }
                }
            }

            if (!hasUsers)
            {
                var MainAdmin = new ApplicationUser()
                {
                    FirstName = "Omar",
                    LastName = "Hain",
                    Email = "Omar.Hain@gmail.com",
                    UserName = "Omar.Hain",
                    PhoneNumber = "01151388155"
                };

                var Admin = new ApplicationUser()
                {
                    FirstName = "Ahmed",
                    LastName = "Mostafa",
                    Email = "Ahmed.Mostafa@gmail.com",
                    UserName = "Ahmed.Mostafa",
                    PhoneNumber = "01151388144",
                };

                await userManager.CreateAsync(MainAdmin,"P@ssw0rd");
                await userManager.CreateAsync(Admin, "P@ssw0rd");
                await userManager.AddToRoleAsync(Admin, "Admin");
                await userManager.AddToRoleAsync(MainAdmin, "SuperAdmin");
            }
        }
    }
}
