using RestaurantManagementSystem.Models;
namespace RestaurantManagementSystem.Application.Interfaces;
public interface IOrderService {
    List<Order> Orders { get; } 
    void Add(Order order); 
    void ChangeStatus(Guid id,string status); }
