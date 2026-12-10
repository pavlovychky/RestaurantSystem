using Microsoft.Extensions.Logging;
using RestaurantManagementSystem.Interfaces;
using RestaurantManagementSystem.Models;
using RestaurantManagementSystem.Infrastructure.Persistence;
namespace RestaurantManagementSystem.Infrastructure.Repositories;

public sealed class JsonMenuRepository(JsonFileManager files, DataPathProvider paths, ILogger<JsonMenuRepository> logger) : IMenuRepository
{
    public List<MenuItem> Load()
    {
        var items = files.Load(paths.MenuFile, Seed);
        if (!File.Exists(paths.MenuFile)) files.Save(paths.MenuFile, items);
        logger.LogInformation("Loaded {Count} menu items", items.Count);
        return items;
    }
    public void Save(IReadOnlyCollection<MenuItem> items)
    {
        try
        {
            files.Save(paths.MenuFile, items);
        }
        catch (Exception e)
        {
            logger.LogError(e, "Menu JSON save failed");
            throw;
        }
    }
    static List<MenuItem> Seed() =>
        [new Dish {Name = "Паста з грибами", Price = 245, Weight = 320, Calories100g = 185, CookingMinutes = 18 },
        new Dish { Name = "Курячий суп", Price = 165, Weight = 300, Calories100g = 95, CookingMinutes = 12 },
        new Drink { Name = "Лимонад", Price = 85, Volume = 300, Calories100g = 42 },
        new Dessert { Name = "Чізкейк", Price = 135, Weight = 140, Calories100g = 320, RequiresCooling = true }];
}
