using Microsoft.Extensions.Logging;
using RestaurantManagementSystem.Application.Interfaces;
using RestaurantManagementSystem.Interfaces;
using RestaurantManagementSystem.Models;
namespace RestaurantManagementSystem.Application.Services;

public sealed class MenuService(IMenuRepository repository, ILogger<MenuService> logger) : IMenuService
{
    public List<MenuItem> Items { get; } = repository.Load();
    public void Add(MenuItem item)
    {
        item.Validate(); Items.Add(item); repository.Save(Items);
        logger.LogInformation("Menu item added: {Name}", item.Name);
    }
    public void Update(MenuItem item)
    {
        var index = Items.FindIndex(x => x.Id == item.Id);
        if (index < 0) throw new InvalidOperationException("Позицію меню не знайдено.");
        item.Validate(); Items[index] = item;
        repository.Save(Items); logger.LogInformation("Menu item updated: {Name}", item.Name);
    }
    public void Delete(Guid id)
    {
        var item = Items.FirstOrDefault(x => x.Id == id) ??
            throw new InvalidOperationException("Позицію меню не знайдено.");
        Items.Remove(item); repository.Save(Items);
        logger.LogInformation("Menu item deleted: {Name}", item.Name);
    }
}
