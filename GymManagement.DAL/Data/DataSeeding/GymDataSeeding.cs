using GymManagement.DAL.Data.DbContexts;
using GymManagement.DAL.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace GymManagement.DAL.Data.DataSeeding
{
    public static class GymDataSeeding
    {
        private static List<T> LoadDataFromJsonFile<T>(string folderPath, string fileName)
        {
            var filePath = Path.Combine(folderPath, fileName);

            if (!File.Exists(filePath))
                throw new FileNotFoundException($"File with path {filePath} not found");

            var data = File.ReadAllText(filePath);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            return JsonSerializer.Deserialize<List<T>>(data, options) ?? [];
        }

        public static async Task SeedDataAsync(GymDbContext dbContext, string folderPath, ILogger logger, CancellationToken ct = default)
        {
            try
            {
                if (await dbContext.Plans.AnyAsync(ct)) return;

                var plans = LoadDataFromJsonFile<Plan>(folderPath, "plans.json");
                if (!plans.Any()) return;

                dbContext.Plans.AddRange(plans);
                await dbContext.SaveChangesAsync(ct);
                logger.LogInformation("Plans seeded with count {Count}", plans.Count);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Gym data seeding failed");
            }
        }
    }
}
