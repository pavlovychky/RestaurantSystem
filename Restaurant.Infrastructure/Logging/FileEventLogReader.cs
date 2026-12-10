using System.Globalization;
using RestaurantManagementSystem.Application.Interfaces;
using RestaurantManagementSystem.Infrastructure.Persistence;

namespace RestaurantManagementSystem.Infrastructure.Logging;

public sealed class FileEventLogReader(DataPathProvider paths) : IEventLogReader
{
    public IReadOnlyList<string> ReadLatestFirst()
    {
        if (!File.Exists(paths.LogFile))
            return [];

        var entries = new List<string>();
        foreach (var line in File.ReadLines(paths.LogFile))
        {
            if (StartsLogEntry(line) || entries.Count == 0)
                entries.Add(line);
            else
                entries[^1] += Environment.NewLine + line;
        }

        entries.Reverse();
        return entries;
    }

    static bool StartsLogEntry(string line) =>
        line.Length >= 33 &&
        DateTimeOffset.TryParse(line[..33], CultureInfo.InvariantCulture,
            DateTimeStyles.None, out _);
}
