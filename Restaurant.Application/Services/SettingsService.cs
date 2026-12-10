using Microsoft.Extensions.Logging;
using RestaurantManagementSystem.Application.Interfaces;
using RestaurantManagementSystem.Interfaces;
using RestaurantManagementSystem.Models;
namespace RestaurantManagementSystem.Application.Services;

public sealed class SettingsService(IRestaurantInfoRepository repository, ILogger<SettingsService> logger)
    : ISettingsService
{
    public RestaurantInfo Info { get; } = repository.Load();
    public void Save()
    {
        repository.Save(Info);
        logger.LogInformation("Restaurant settings saved");
    }
}
