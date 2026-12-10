namespace RestaurantManagementSystem.Models;

public sealed class Drink : MenuItem
{
    public double Volume { get; set; } = 250;
    public double Calories100g { get; set; }
    public bool IsAlcoholic { get; set; }
    public override double Calories => Calories100g * Volume / 100;
    public override string ExtraInfo => $"{Volume:0} мл · {(IsAlcoholic ? "алкогольний" : "безалкогольний")}";
    public override string CreateOrderDescrip() => $"{Name} ({Volume:0} мл)";
    public override OrderResult CanAddToOrder(OrderContext c) => IsAlcoholic && c.CusAge < 18 ?
        OrderResult.Denied("Алкогольні напої дозволені лише з 18 років.") : OrderResult.Allowed();
    public override void Validate()
    {
        base.Validate();
        if (!double.IsFinite(Volume) || !double.IsFinite(Calories100g) || Volume <= 0 || Calories100g < 0)
            throw new ArgumentException("Перевірте об’єм і калорійність.");
    }
}
