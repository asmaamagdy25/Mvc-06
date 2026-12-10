using GymManagement.Contexts;
using GymManagement.Entities;
using System.Text.Json;

namespace GymManagement.DataSeeding
{
    public static class GymDataSeeding
    {
        public static async Task SeedAsync(GymDbContext dbContext, string seedPath, CancellationToken ct = default)
        {
            if (!dbContext.Plans.Any())
            {
                var plans = LoadDataFromJsonFile<Plan>("plans.json", seedPath);

                dbContext.Plans.AddRange(plans);

                await dbContext.SaveChangesAsync(ct);
            }

            if (!dbContext.Trainers.Any())
            {
                var trainers = LoadDataFromJsonFile<Trainer>("trainers.json", seedPath);

                dbContext.Trainers.AddRange(trainers);

                await dbContext.SaveChangesAsync(ct);
            }
        }

        private static IEnumerable<T> LoadDataFromJsonFile<T>(string fileName, string folderPath)
        {
            var filePath = Path.Combine(folderPath, fileName);

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Seed File not found: {filePath}");
            }

            var data = File.ReadAllText(filePath);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            return JsonSerializer.Deserialize<IEnumerable<T>>(data, options)
                   ?? Enumerable.Empty<T>();
        }
    }
}
