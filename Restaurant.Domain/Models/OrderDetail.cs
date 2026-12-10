namespace RestaurantManagementSystem.Models;

public sealed class OrderDetail
{
    public Guid MenuItemId { get; set; }
    public string ItemName { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public double CaloriesEach { get; set; }
    public int Quantity { get; set; }
    public decimal Total => UnitPrice * Quantity;
    public double Calories => CaloriesEach * Quantity;
}
