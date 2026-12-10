using RestaurantManagementSystem.Models;
using Xunit;
namespace Restaurant.Tests.Domain;

public sealed class OrderWorkflowTests
{
    [Fact]
    public void AddAndRemoveOrderLineUpdatesTotal()
    {
        var order = new Order();
        var line = new OrderDetail
        {
            MenuItemId = Guid.NewGuid(),
            ItemName = "Soup",
            UnitPrice = 100,
            Quantity = 2,
            CaloriesEach = 150
        };
        order.AddItem(line);
        Assert.Equal(200, order.Total);
        Assert.True(order.RemoveItem(line.MenuItemId));
        Assert.Empty(order.Items); Assert.Equal(0, order.Total);
    }
    [Fact]
    public void OrderStatusUsesAllowedTransitions()
    {
        var order = new Order(); order.ChangeStatus("Preparing");
        order.ChangeStatus("Ready");
        order.ChangeStatus("Completed");
        Assert.Equal("Completed", order.Status);
        Assert.Throws<InvalidOperationException>(() => order.ChangeStatus("New"));
    }
    [Fact]
    public void CancelledOrderCannotBeReopened()
    {
        var order = new Order();
        order.ChangeStatus("Cancelled");
        Assert.Throws<InvalidOperationException>(() => order.ChangeStatus("Preparing"));
    }
}
