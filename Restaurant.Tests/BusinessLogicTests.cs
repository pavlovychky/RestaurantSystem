using RestaurantManagementSystem.Models;
using Xunit;
namespace Restaurant.Tests;

public sealed class BusinessLogicTests
{
    [Fact]
    public void DishAllowedWhenTimeWithinLimit()
    {
        var d = new Dish { CookingMinutes = 15 };
        Assert.True(d.CanAddToOrder(new() { KitchLoad = 25, MaxMinutes = 20 }).CanOrder);
    }
    [Fact]
    public void DishRejectedWhenTimeExceeded()
    {
        var d = new Dish { CookingMinutes = 16 };
        Assert.False(d.CanAddToOrder(new() { KitchLoad = 25, MaxMinutes = 20 }).CanOrder);
    }
    [Fact]
    public void DishBoundaryIsAllowed()
    {
        var d = new Dish { CookingMinutes = 15 };
        Assert.True(d.CanAddToOrder(new()
        {
            KitchLoad = 25,
            MaxMinutes = 20
        }).CanOrder);
    }
    [Theory]
    [InlineData(18, true)]
    [InlineData(17, false)]
    public void AlcoholAgeRule(int age, bool allowed)
    {
        var drink = new Drink { IsAlcoholic = true }; Assert.Equal(allowed, drink.CanAddToOrder(new() { CusAge = age }).CanOrder);
    }
    [Fact] public void NonAlcoholicDrinkHasNoAgeRestriction() => Assert.True(new Drink().CanAddToOrder(new() { CusAge = 10 }).CanOrder);
    [Fact]
    public void ChilledDessertNeedsBagOnlyForDelivery()
    {
        var d = new Dessert { RequiresCooling = true };
        Assert.True(d.CanAddToOrder(new() { Delivery = false }).CanOrder);
        Assert.False(d.CanAddToOrder(new() { Delivery = true, CoolingBag = false }).CanOrder);
        Assert.True(d.CanAddToOrder(new() { Delivery = true, CoolingBag = true }).CanOrder);
    }
    [Fact]
    public void CaloriesAndOrderTotalAreCalculated()
    {
        var dish = new Dish { Weight = 200, Calories100g = 150, Price = 120 };
        Assert.Equal(300, dish.Calories);
        var o = new Order { Items = [new() { UnitPrice = 120, Quantity = 2, CaloriesEach = dish.Calories }] };
        Assert.Equal(240, o.Total);
        Assert.Equal(600, o.Calories);
    }
    [Fact]
    public void InvalidMenuInputIsRejected()
    {
        Assert.Throws<ArgumentException>(() => new Dish { Name = " ", Price = 0 }.Validate());
        Assert.Throws<ArgumentException>(() => new Drink { Name = "Tea", Price = 20, Volume = 0 }.Validate());
    }
}
