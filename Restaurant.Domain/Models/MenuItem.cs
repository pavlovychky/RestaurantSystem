using System.Text.Json.Serialization;
using RestaurantManagementSystem.Interfaces;
namespace RestaurantManagementSystem.Models;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
[JsonDerivedType(typeof(Dish), "dish")]
[JsonDerivedType(typeof(Drink), "drink")]
[JsonDerivedType(typeof(Dessert), "dessert")]
public abstract class MenuItem : IOrderable
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    [JsonIgnore]
    public string Category => this switch { Dish => "Страва", Drink => "Напій", Dessert => "Десерт", _ => "Інше" };
    [JsonIgnore] public abstract double Calories { get; }
    [JsonIgnore] public abstract string ExtraInfo { get; }
    public abstract string CreateOrderDescrip();
    public abstract OrderResult CanAddToOrder(OrderContext context);
    public virtual void Validate()
    {
        if (string.IsNullOrWhiteSpace(Name))
            throw new ArgumentException("Вкажіть назву позиції.");
        if (Price <= 0) throw new ArgumentException("Ціна має бути більшою за нуль.");
    }
}
