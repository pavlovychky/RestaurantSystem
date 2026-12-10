using RestaurantManagementSystem.Models;
namespace RestaurantManagementSystem.Interfaces;

public interface IRestaurantInfoRepository
{
    RestaurantInfo Load();
    void Save(RestaurantInfo info);
}
