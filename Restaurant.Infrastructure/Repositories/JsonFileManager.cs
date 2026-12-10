using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
namespace RestaurantManagementSystem.Infrastructure.Repositories;

public sealed class JsonFileManager(ILogger<JsonFileManager>? logger = null)
{
    readonly ILogger<JsonFileManager> log = logger ?? NullLogger<JsonFileManager>.Instance;
    readonly JsonSerializerOptions options = new() { WriteIndented = true };
    readonly object sync = new(); public T Load<T>(string path, Func<T> fallback)
    {
        lock (sync)
        {
            try
            {
                if (!File.Exists(path)) return fallback();
                return JsonSerializer.Deserialize<T>(File.ReadAllText(path), options) ?? fallback();
            }
            catch (Exception e)
            {
                log.LogError(e, "Could not load JSON file {Path}", path);
                return fallback();
            }
        }
    }
    public void Save<T>(string path, T value)
    {
        lock (sync)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                var temp = path + ".tmp";
                File.WriteAllText(temp, JsonSerializer.Serialize(value, options));
                File.Move(temp, path, true);
            }
            catch (Exception e)
            {
                log.LogError(e, "Could not save JSON file {Path}", path); throw;
            }
        }
    }
}
