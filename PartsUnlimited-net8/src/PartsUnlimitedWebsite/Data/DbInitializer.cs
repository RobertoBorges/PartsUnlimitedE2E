using Microsoft.EntityFrameworkCore;
using PartsUnlimitedWebsite.Data.EntityFramework;
using PartsUnlimitedWebsite.Models;

namespace PartsUnlimitedWebsite.Data
{
    public static class DbInitializer
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            using (var scope = serviceProvider.CreateScope())
            {
                var services = scope.ServiceProvider;
                var context = services.GetRequiredService<PartsUnlimitedContext>();
                var logger = services.GetRequiredService<ILogger<Program>>();

                try
                {
                    // Check if the database exists and create it if it doesn't
                    bool databaseExists = await context.Database.CanConnectAsync();
                    
                    if (!databaseExists)
                    {
                        // Apply migrations if they are pending
                        await context.Database.MigrateAsync();
                    }
                    else
                    {
                        // Database already exists, ensure the schema is in sync
                        // This is safer than MigrateAsync which might fail on existing objects
                        await context.Database.EnsureCreatedAsync();
                    }
                    
                    // Seed data
                    await SeedData(context);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "An error occurred while seeding the database.");
                }
            }
        }

        private static async Task SeedData(PartsUnlimitedContext context)
        {
            // Check if there are already categories
            if (await context.Categories.AnyAsync())
            {
                return; // DB has been seeded
            }

            // Add categories
            var categories = new[]
            {
                new Category { Name = "Brakes", Description = "Brake components and systems", ImageUrl = "/images/categories/brakes.jpg" },
                new Category { Name = "Lighting", Description = "Vehicle lighting systems", ImageUrl = "/images/categories/lighting.jpg" },
                new Category { Name = "Engine", Description = "Engine parts and systems", ImageUrl = "/images/categories/engine.jpg" },
                new Category { Name = "Tires", Description = "Tires and wheels", ImageUrl = "/images/categories/tires.jpg" }
            };

            await context.Categories.AddRangeAsync(categories);
            await context.SaveChangesAsync();

            // Add products
            var products = new[]
            {
                new Product 
                { 
                    CategoryId = 1, 
                    Title = "Performance Brake Pads", 
                    Description = "High-performance brake pads for increased stopping power",
                    Price = 89.99m,
                    SkuNumber = "BRK-001",
                    Created = DateTime.Now,
                    ProductDetails = "{\"Material\":\"Ceramic\",\"FitmentType\":\"Direct\",\"Position\":\"Front\"}"
                },
                new Product 
                { 
                    CategoryId = 1, 
                    Title = "Brake Caliper Kit", 
                    Description = "Complete brake caliper rebuild kit",
                    Price = 129.99m,
                    SkuNumber = "BRK-002",
                    Created = DateTime.Now,
                    ProductDetails = "{\"Material\":\"Steel\",\"FitmentType\":\"Direct\",\"Position\":\"Universal\"}"
                },
                new Product 
                { 
                    CategoryId = 2, 
                    Title = "LED Headlight Kit", 
                    Description = "Bright LED headlight conversion kit",
                    Price = 199.99m,
                    SkuNumber = "LGT-001",
                    Created = DateTime.Now,
                    ProductDetails = "{\"Type\":\"LED\",\"Lumens\":\"4000\",\"Color\":\"6000K\"}"
                },
                new Product 
                { 
                    CategoryId = 3, 
                    Title = "Oil Filter", 
                    Description = "Premium engine oil filter",
                    Price = 12.99m,
                    SkuNumber = "ENG-001",
                    Created = DateTime.Now,
                    ProductDetails = "{\"FilterType\":\"Full-Flow\",\"Thread\":\"3/4 inch-16\",\"OilType\":\"Synthetic\"}"
                },
                new Product 
                { 
                    CategoryId = 3, 
                    Title = "Spark Plugs", 
                    Description = "Set of 4 performance spark plugs",
                    Price = 32.99m,
                    SkuNumber = "ENG-002",
                    Created = DateTime.Now,
                    ProductDetails = "{\"Material\":\"Iridium\",\"Gap\":\"0.044 inch\",\"Type\":\"Resistor\"}"
                },
                new Product 
                { 
                    CategoryId = 4, 
                    Title = "All-Season Tires", 
                    Description = "Set of 4 all-season performance tires",
                    Price = 499.99m,
                    SkuNumber = "TIR-001",
                    Created = DateTime.Now,
                    ProductDetails = "{\"Size\":\"225/55R17\",\"SpeedRating\":\"V\",\"Warranty\":\"50,000 miles\"}"
                }
            };

            await context.Products.AddRangeAsync(products);
            await context.SaveChangesAsync();
        }
    }
}