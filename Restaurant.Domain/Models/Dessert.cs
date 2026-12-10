namespace RestaurantManagementSystem.Models;

public sealed class Dessert : MenuItem
{
    public double Weight { get; set; } = 150;
    public double Calories100g { get; set; } = 250;
    public bool HaSugar { get; set; } = true;
    public bool HasSugar { get => HaSugar; set => HaSugar = value; }
    public bool RequiresCooling { get; set; }
    public override double Calories => Weight * Calories100g / 100;
    public override string ExtraInfo => $"{Weight:0} г · {(HaSugar ? "з цукром" : "без цукру")}";
    public override string CreateOrderDescrip() => $"{Name} ({Weight:0} г)";
    public override OrderResult CanAddToOrder(OrderContext c)
        => RequiresCooling && c.Delivery && !c.CoolingBag ? OrderResult.Denied("Для доставки десерту потрібна сумка для охолодження.") 
        : OrderResult.Allowed();
    public override void Validate()
    {
        base.Validate();
        if (!double.IsFinite(Weight) || !double.IsFinite(Calories100g) || Weight <= 0 || Calories100g < 0)
            throw new ArgumentException("Перевірте вагу та калорійність.");
    }
}
