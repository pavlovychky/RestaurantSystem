using Microsoft.Extensions.Logging;
namespace RestaurantManagementSystem.Infrastructure.Logging;

public static class LoggingConfiguration
{
    public static ILoggingBuilder AddRestaurantFileLogger
        (this ILoggingBuilder builder, string path)
        => builder.AddProvider(new FileLoggerProvider(path)).SetMinimumLevel(LogLevel.Information);
}
