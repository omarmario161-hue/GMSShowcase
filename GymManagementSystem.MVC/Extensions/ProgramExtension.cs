using GymManagementSystem.DAL.Contexts;
using GymManagementSystem.DAL.Data_Seeding.Identity;
using GymManagementSystem.DAL.Data_Seeding.Plan;
using GymManagementSystem.DAL.User;
using GymManagementSystem.MVC;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;

namespace GymManagementSystem.PL.Extensions
{
    public static class ProgramExtension
    {
        public async static Task SeedDataAndApplyPendingMigrations(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var dbcontext = scope.ServiceProvider.GetRequiredService<GymDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

            var pendingmigrations = await dbcontext.Database.GetPendingMigrationsAsync();
            if (!pendingmigrations.Any())
                await dbcontext.Database.MigrateAsync();

            var seedFolderPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "SeedingData");

            await PlanDataSeeder.SeedAsync(dbcontext, seedFolderPath, logger);

            var RoleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var UserManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            await IdentityDataSeeder.SeedIdentityDataAsync(RoleManager, UserManager, logger);
        }
    }
}
