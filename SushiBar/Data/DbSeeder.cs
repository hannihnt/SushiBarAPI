using System.Text.Json;
using SushiBarAPI.Models;


namespace SushiBarAPI.Data
{
    public static class DbSeeder
    {
        public static void Seed(AppDbContext context)
        {
            if (!context.Sushis.Any())
            {
                var jsonData = File.ReadAllText("db.json");
                var jsonDoc = JsonDocument.Parse(jsonData);
                var sushis = jsonDoc.RootElement.GetProperty("sushis")
                    .Deserialize<List<Sushi>>(new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (sushis != null)
                {
                    // Remove IDs so SQL Server can auto-generate them
                    foreach (var sushi in sushis)
                    {
                        sushi.Id = 0;
                    }

                    context.Sushis.AddRange(sushis);
                    context.SaveChanges();
                }
            }
        }
    }
}
