using RestaurantManagementSystem.Interfaces;using RestaurantManagementSystem.Models;
namespace Restaurant.Tests.Services;
internal sealed class InMemoryMenuRepository:IMenuRepository {public List<MenuItem> Data{get;private set;}=[];public List<MenuItem> Load()=>Data.ToList();public void Save(IReadOnlyCollection<MenuItem> items)=>Data=items.ToList();}
