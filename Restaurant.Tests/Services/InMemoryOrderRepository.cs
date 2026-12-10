using RestaurantManagementSystem.Interfaces;using RestaurantManagementSystem.Models;
namespace Restaurant.Tests.Services;
internal sealed class InMemoryOrderRepository:IOrderRepository {public List<Order> Data{get;private set;}=[];public List<Order> Load()=>Data.ToList();public void Save(IReadOnlyCollection<Order> orders)=>Data=orders.ToList();}
