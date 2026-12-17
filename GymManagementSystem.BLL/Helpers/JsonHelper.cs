using GymManagementSystem.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Abstractions;
using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GymManagementSystem.DAL.Helpers
{
    public static class JsonHelper
    {
        public async static Task<List<T>> ReadJson<T>(string filePath, string fileName) where T : BaseEntity, new()
        {
            if (filePath == null || fileName == null)
            {
                
                return null;
            }

            var fileUrl = Path.Combine(filePath, fileName);

            if (!File.Exists(fileUrl))
            {
                throw new FileNotFoundException();
            }

            var ReadFile = await File.ReadAllTextAsync(fileUrl);

            var returndata = JsonSerializer.Deserialize<List<T>>(ReadFile, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return returndata;
        }

        public static async Task<int> SeedJson<t>(DbContext db, string FilePath, string FileName, t Entity, ILogger logger) where t : BaseEntity, new()
        {
            var SeedFile = await ReadJson<t>(FilePath, FileName);

            if(db.Set<t>().Any())
            {
                return 0;
            }

            if (db.ChangeTracker.HasChanges())
            {
                await db.SaveChangesAsync();
            }

            await db.Set<t>().AddRangeAsync(SeedFile);
            logger.LogInformation($"{Entity} Seeded Successfully {SeedFile.Count}");

            var result = await db.SaveChangesAsync() > 0;
            if(result)
            {
                return 1;
            }
            else {
                return 0;
            }
        }
    }
}
