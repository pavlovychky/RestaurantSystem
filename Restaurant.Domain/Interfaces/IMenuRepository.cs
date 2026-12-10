using RestaurantManagementSystem.Models;
namespace RestaurantManagementSystem.Interfaces;

public interface IMenuRepository
{
    List<MenuItem> Load();
    void Save(IReadOnlyCollection<MenuItem> items);
}
