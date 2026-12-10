using RestaurantManagementSystem.Models;
namespace RestaurantManagementSystem.Interfaces;

public interface IOrderRepository
{
    List<Order> Load();
    void Save(IReadOnlyCollection<Order> orders);
}
