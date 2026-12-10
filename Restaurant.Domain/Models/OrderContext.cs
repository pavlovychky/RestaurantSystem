namespace RestaurantManagementSystem.Models;

public sealed class OrderContext
{
    public int CusAge { get; set; } = 18;
    public int KitchLoad { get; set; }
    public int MaxMinutes { get; set; } = 60;
    public bool Delivery { get; set; }
    public bool CoolingBag
    {
        get; set;
    }
}
