using RestaurantManagementSystem.Infrastructure.Persistence;
using RestaurantManagementSystem.Interfaces;
using RestaurantManagementSystem.Models;
namespace RestaurantManagementSystem.Infrastructure.Repositories;

public sealed class JsonRestaurantInfoRepository(JsonFileManager files, DataPathProvider paths)
    : IRestaurantInfoRepository
{
    public RestaurantInfo Load()
    {
        var info = files.Load(paths.SettingsFile, () => new RestaurantInfo());
        if (!File.Exists(paths.SettingsFile)) files.Save(paths.SettingsFile, info);
        return info;
    }
    public void Save(RestaurantInfo info) => files.Save(paths.SettingsFile, info);
}
