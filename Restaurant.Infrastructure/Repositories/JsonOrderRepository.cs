using Microsoft.Extensions.Logging;
using RestaurantManagementSystem.Interfaces;
using RestaurantManagementSystem.Models;
using RestaurantManagementSystem.Infrastructure.Persistence;
namespace RestaurantManagementSystem.Infrastructure.Repositories;

public sealed class JsonOrderRepository(JsonFileManager files, DataPathProvider paths, ILogger<JsonOrderRepository> logger)
    : IOrderRepository
{
    public List<Order> Load()
    {
        var orders = files.Load(paths.OrdersFile, () => new List<Order>());
        if (!File.Exists(paths.OrdersFile)) files.Save(paths.OrdersFile, orders);
        logger.LogInformation("Loaded {Count} orders", orders.Count);
        return orders;
    }
    public void Save(IReadOnlyCollection<Order> orders)
    {
        try
        {
            files.Save(paths.OrdersFile, orders);
        }
        catch (Exception e)
        {
            logger.LogError(e, "Order JSON save failed");
            throw;
        }
    }
}
