using MVC.Contexts;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using MVC.Entities;
using Microsoft.Extensions.Logging;
namespace MVC.DataSeeding
{
    public static class GymDataSeeding
    {
        public static async Task SeedAsync(this GymDbContext dbcontext, string seedFilePath,ILogger logger,CancellationToken ct = default)
        {
            try
            {
                if (!await dbcontext.Plans.AnyAsync(ct))
                {
                    var Plans = LoadDataFromJsonFile<Plan>("plans.json", seedFilePath);
                    if (Plans.Count > 0)
                    {
                        dbcontext.Plans.AddRange(Plans);
                        logger.LogInformation($"Seeded {Plans.Count} plans.");

                    }

                }

                if (dbcontext.ChangeTracker.HasChanges())
                {
                    await dbcontext.SaveChangesAsync(ct);
                }
            }

            catch (Exception ex)
            {
                logger.LogError(ex, "Gym Data Seeding Failed.");
            }
        }

        private static List<T> LoadDataFromJsonFile <T>(string fileName, string folderPath)
        {
            var filePath = Path.Combine(folderPath, fileName);
            
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Seed data file not found:{filePath}");
            }
            var data = File.ReadAllText(filePath);
            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };
            options.Converters.Add(new JsonStringEnumConverter());
            return JsonSerializer.Deserialize<List<T>>(data, options);
        
        }
    } 
}
