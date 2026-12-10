using Microsoft.Extensions.Logging.Abstractions;
using RestaurantManagementSystem.Infrastructure.Persistence;
using RestaurantManagementSystem.Infrastructure.Repositories;
using RestaurantManagementSystem.Models;
using Xunit;
namespace Restaurant.Tests.Repositories;

public sealed class JsonRepositoryTests
{
    [Fact]
    public void MenuRepositoryPersistsItemsInItsOwnTemporaryDirectory()
    {
        var root = Path.Combine(Path.GetTempPath(), "RestaurantTests", Guid.NewGuid().ToString("N"));
        try
        {
            var paths = new DataPathProvider(root);
            var files = new JsonFileManager();
            var repository = new JsonMenuRepository(files, paths, NullLogger<JsonMenuRepository>.Instance);
            var dish = new Dish { Name = "Test soup", Price = 50 };
            repository.Save([dish]);
            var loaded = repository.Load();
            Assert.Single(loaded);
            Assert.Equal(dish.Id, loaded[0].Id);
            Assert.Equal("Test soup", loaded[0].Name);
        }
        finally
        {
            if (Directory.Exists(root)) Directory.Delete(root, true);
        }
    }
    [Fact]
    public void OrderRepositoryLoadsSavedOrders()
    {
        var root = Path.Combine(Path.GetTempPath(), "RestaurantTests", Guid.NewGuid().ToString("N"));
        try
        {
            var paths = new DataPathProvider(root);
            var files = new JsonFileManager();
            var writer = new JsonOrderRepository(files, paths, NullLogger<JsonOrderRepository>.Instance);
            var order = new Order { Items = [new() { ItemName = "Tea", UnitPrice = 20, Quantity = 2 }] };
            writer.Save([order]);
            var loaded = new JsonOrderRepository(files, paths, NullLogger<JsonOrderRepository>.Instance).Load();
            Assert.Single(loaded);
            Assert.Equal(order.Id, loaded[0].Id); Assert.Equal(40, loaded[0].Total);
        }
        finally
        {
            if (Directory.Exists(root)) Directory.Delete(root, true);
        }
    }
}
