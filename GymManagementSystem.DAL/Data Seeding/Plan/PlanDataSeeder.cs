using GymManagementSystem.DAL.Contexts;
using GymManagementSystem.DAL.Models;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace GymManagementSystem.DAL.Data_Seeding.Plan
{
    public static class PlanDataSeeder // Do not forget to actually seed this data in the program later!!!
    {
        public async static Task SeedAsync(GymDbContext db, string FilePath, ILogger logger)
        {
            try
            {
                if (!db.Plans.Any())
                {
                    var plans = PlanDataSeeder.ReadJsonFile<Models.Plan>(FilePath, "plans.json");
                    if (plans.Any())
                    {
                        db.Plans.AddRange(plans);
                        logger.LogInformation($"Plans Seeded Successfully, {plans.Count}");
                    }
                    if (db.ChangeTracker.HasChanges())
                    {
                        await db.SaveChangesAsync(); 
                    }
                    else
                        logger.LogInformation("Plans Already Seeded"); // No Changes Found! message instead
                }

            }

            catch (Exception ex)
            {
                {
                    logger.LogError(ex, "Plan Data Seeding Error");
                    throw;
                }
            }
        }

        public static List<t> ReadJsonFile<t>(string folderPath, string filename)
        {
            //D:\GymManagementSystem\GymManagementSystem.MVC\wwwroot\SeedingData\plans.json
            //plans.json

            var path = Path.Combine(folderPath, filename);

            if (!File.Exists(path))
            {
                throw new FileNotFoundException($"Seed Data File Not Found : {path}");
            }

            var data = File.ReadAllText(path);

            var returndata = JsonSerializer.Deserialize<List<t>>(data , new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return returndata ?? [];
        }
    } 
}
