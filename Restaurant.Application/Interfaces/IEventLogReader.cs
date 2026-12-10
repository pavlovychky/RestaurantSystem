namespace RestaurantManagementSystem.Application.Interfaces;

public interface IEventLogReader
{
    IReadOnlyList<string> ReadLatestFirst();
}
