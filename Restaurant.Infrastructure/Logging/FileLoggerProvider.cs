using Microsoft.Extensions.Logging;
namespace RestaurantManagementSystem.Infrastructure.Logging;

public sealed class FileLoggerProvider(string path) : ILoggerProvider
{
    readonly object gate = new();
    public ILogger CreateLogger(string categoryName) => new Logger(categoryName, path, gate);
    public void Dispose() { }
    sealed class Logger(string category, string path, object gate) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel level) => level >= LogLevel.Information;
        public void Log<TState>(LogLevel level, EventId id, TState state, Exception? ex, Func<TState, Exception?, string>
            formatter)
        {
            if (!IsEnabled(level)) return; lock (gate)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                File.AppendAllText(path, $"{DateTime.Now:O} [{level}] {category}: {formatter(state, ex)} {ex}{Environment.NewLine}");
            }
        }
    }
}
