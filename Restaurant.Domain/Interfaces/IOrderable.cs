using RestaurantManagementSystem.Models;
namespace RestaurantManagementSystem.Interfaces;

public interface IOrderable
{
    string CreateOrderDescrip();
    OrderResult CanAddToOrder(OrderContext context);
}
