namespace RestaurantManagementSystem.Infrastructure.Persistence;

public sealed class DataPathProvider
{
    public string RootDirectory { get; }
    public string DataDirectory => Path.Combine(RootDirectory, "Data");
    public string MenuFile => Path.Combine(DataDirectory, "menu.json");
    public string OrdersFile => Path.Combine(DataDirectory, "orders.json");
    public string SettingsFile => Path.Combine(DataDirectory, "settings.json");
    public string LogFile => Path.Combine(RootDirectory, "Logs", "app.log");
    public DataPathProvider(string? rootDirectory = null)
    {
        RootDirectory = rootDirectory ?? Path.Combine(Environment.GetFolderPath
            (Environment.SpecialFolder.LocalApplicationData), "RestaurantManagementSystem");
    }
}
