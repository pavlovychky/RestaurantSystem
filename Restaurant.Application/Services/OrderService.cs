using Microsoft.Extensions.Logging;
using RestaurantManagementSystem.Application.Interfaces;
using RestaurantManagementSystem.Interfaces;
using RestaurantManagementSystem.Models;
namespace RestaurantManagementSystem.Application.Services;

public sealed class OrderService(IOrderRepository repository, ILogger<OrderService> logger) : IOrderService
{
    public static readonly string[] Statuses = ["New", "Preparing", "Ready", "Completed", "Cancelled"];
    public List<Order> Orders { get; } = repository.Load();
    public void Add(Order order)
    {
        if (order.Items.Count == 0 || order.Items.Any(x => x.Quantity <= 0 || x.UnitPrice < 0))
            throw new ArgumentException("Замовлення має містити позиції з додатною кількістю.");
        Orders.Insert(0, order);
        repository.Save(Orders);
        logger.LogInformation("Created order {Number}", order.Number);
    }
    public void ChangeStatus(Guid id, string status)
    {
        var order = Orders.FirstOrDefault(x => x.Id == id) ??
               throw new InvalidOperationException("Замовлення не знайдено.");
        order.ChangeStatus(status);
        repository.Save(Orders); logger.LogInformation("Order {Number} status changed to {Status}", order.Number, status);
    }
}
