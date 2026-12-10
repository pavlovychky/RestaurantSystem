using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using RestaurantManagementSystem.Configuration;

namespace RestaurantManagementSystem;
public partial class App:System.Windows.Application {
    ServiceProvider? provider;
    protected override void OnStartup(System.Windows.StartupEventArgs e){
        base.OnStartup(e);
        provider = new ServiceCollection().AddRestaurantManagement().BuildServiceProvider();
        provider.GetRequiredService<ILogger<App>>().LogInformation("Application started");
        provider.GetRequiredService<MainWindow>().Show();
    }
    protected override void OnExit(System.Windows.ExitEventArgs e){
        provider?.GetService<ILogger<App>>()?.LogInformation("Application stopped");
        provider?.Dispose();
        base.OnExit(e);
    }
}
