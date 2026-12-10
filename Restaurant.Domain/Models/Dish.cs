namespace RestaurantManagementSystem.Models;

public sealed class Dish : MenuItem
{
    public double Weight { get; set; } = 250;
    public double Calories100g { get; set; } = 100;
    public int CookingMinutes { get; set; } = 15;
    public override double Calories => Weight * Calories100g / 100;
    public override string ExtraInfo => $"{Weight:0} г · {CookingMinutes} хв";
    public override string CreateOrderDescrip() => $"{Name} ({Weight:0} г)";
    public override OrderResult CanAddToOrder(OrderContext c)
    {
        var t = CookingMinutes + c.KitchLoad / 5.0;
        return t <= c.MaxMinutes ? OrderResult.Allowed() :
            OrderResult.Denied($"Час приготування {t:0.#} хв перевищує ліміт {c.MaxMinutes} хв.");
    }
    public override void Validate()
    {
        base.Validate();
        if (!double.IsFinite(Weight) || !double.IsFinite(Calories100g) || Weight <= 0 || Calories100g < 0 || CookingMinutes < 0)
            throw new ArgumentException("Перевірте вагу, калорійність і час приготування.");
    }
}
