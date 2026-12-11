

using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Entities.Common;
using E_Commerce.Domain.Entities.Orders;
using E_Commerce.Infrastructure.Data.Contexts;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace E_Commerce.Infrastructure.DataSeeding
{
    public class CatalogDataSeeder(ECommerceDbContext dbContext) : IDataSeeder
    {
        public async Task SeedDataAsync()
        {
            try
            {
                //1-pending Migration
                var pendingMigrations = await dbContext.Database.GetPendingMigrationsAsync();
                //2-If there are any pending migrations, apply them
                if (pendingMigrations.Any())  await dbContext.Database.MigrateAsync();
                //3-reed the data from the json file 
                var seed = Path.Combine(AppContext.BaseDirectory, "DataSeed");
                var dbName = dbContext.Database.GetDbConnection().Database;
                Console.WriteLine($"Current Database: {dbName}");
                //call method 
                //خلي بالك من الترتيب لل call
                await seedIfEmpty<ProductBrand, int>(seed, "brands.json");
                await seedIfEmpty<ProductType, int>(seed, "types.json");
                await seedIfEmpty<Product, int>(seed, "products.json");
                await seedIfEmpty<DeliveryMethod, int>(seed, "DeliveryMethods.json");
                
                await dbContext.SaveChangesAsync();



            }
            catch (Exception ex)
            {
                //add log
                Console.WriteLine($"Seeding Error: {ex.Message}");
                Console.WriteLine($"Inner Exception: {ex.InnerException?.Message}");
                throw; 
            }
        }
        private async Task seedIfEmpty<T, TKey>(string rootPath, string fileName) where T : BaseEntity<TKey>
        {

            //1-Check if the table is empty
            if (await dbContext.Set<T>().AnyAsync()) return;

            //2-Read the data from the json file
            var filePath = Path.Combine(rootPath, fileName);

            //read the data from the json file using Deserialize
            //but we will read using stream reader and then deserialize it using System.Text.Json
            using var fileStream = File.OpenRead(filePath);
            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };
            var items = await JsonSerializer.DeserializeAsync<List<T>>(fileStream, options);

            if (items?.Any() ?? false)
            {
                await dbContext.Set<T>().AddRangeAsync(items);
                await dbContext.SaveChangesAsync();

            }
        }
    }
}
