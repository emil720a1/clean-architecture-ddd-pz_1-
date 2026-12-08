using Shop.Domain.Orders;
using Xunit;

namespace Shop.Domain.Tests;

public sealed class OrderTests
{
    [Fact]
    public void Cannot_confirm_empty_order()
    {
        var order = Order.Create(Guid.NewGuid());
        Assert.Throws<InvalidOperationException>(() => order.Confirm());
    }

    [Fact]
    public void Confirmed_order_cannot_be_modified()
    {
        var order = Order.Create(Guid.NewGuid());
        order.AddItem(Guid.NewGuid(), "Товар", 100, 1);
        order.Confirm();

        Assert.Throws<InvalidOperationException>(() => order.AddItem(Guid.NewGuid(), "Інший товар", 50, 1));
    }

    [Fact]
    public void Total_is_calculated_from_items()
    {
        var order = Order.Create(Guid.NewGuid());
        order.AddItem(Guid.NewGuid(), "Товар", 125.50m, 2);

        Assert.Equal(251m, order.Total);
    }
}
