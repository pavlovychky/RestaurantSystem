using RestaurantManagementSystem.Models;
namespace RestaurantManagementSystem.Application.Interfaces;
public interface IMenuService { 
    List<MenuItem> Items { get;
    } 
    void Add(MenuItem item); 
    void Update(MenuItem item); 
    void Delete(Guid id); }
