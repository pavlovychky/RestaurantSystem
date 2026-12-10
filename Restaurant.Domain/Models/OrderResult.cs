namespace RestaurantManagementSystem.Models;

public sealed record OrderResult(bool CanOrder, string Reason)
{
    public static OrderResult Allowed() => new(true, "Можна замовити.");
    public static OrderResult Denied(string reason) => new(false, reason);
}
