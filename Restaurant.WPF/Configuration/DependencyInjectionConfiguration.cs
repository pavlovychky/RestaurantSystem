using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using RestaurantManagementSystem.Application.Interfaces;
using RestaurantManagementSystem.Application.Services;
using RestaurantManagementSystem.Infrastructure.Logging;
using RestaurantManagementSystem.Infrastructure.Persistence;
using RestaurantManagementSystem.Infrastructure.Repositories;
using RestaurantManagementSystem.Interfaces;
using RestaurantManagementSystem.Managers;
using RestaurantManagementSystem.ViewModels;
namespace RestaurantManagementSystem.Configuration;

public static class DependencyInjectionConfiguration
{
    public static IServiceCollection AddRestaurantManagement(this IServiceCollection services)
    {
        services.AddSingleton<DataPathProvider>();
        services.AddSingleton<JsonFileManager>();
        services.AddSingleton<IMenuRepository, JsonMenuRepository>();
        services.AddSingleton<IOrderRepository, JsonOrderRepository>();
        services.AddSingleton<IRestaurantInfoRepository, JsonRestaurantInfoRepository>();
        services.AddSingleton<IEventLogReader, FileEventLogReader>();
        services.AddSingleton<MenuService>();
        services.AddSingleton<OrderService>();
        services.AddSingleton<ISettingsService, SettingsService>();
        services.AddSingleton<DialogManager>();
        services.AddSingleton<MainViewModel>();
        services.AddSingleton<MainWindow>();
        services.AddLogging(builder => builder.AddRestaurantFileLogger(new DataPathProvider().LogFile));
        return services;
    }
}
