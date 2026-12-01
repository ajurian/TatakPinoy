using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.Tests.Rules;

public class OrderStatusRulesTests
{
    [Theory]
    [InlineData(PaymentMethod.COD, PaymentStatus.Unpaid)]
    [InlineData(PaymentMethod.GCash, PaymentStatus.Paid)]
    [InlineData(PaymentMethod.Card, PaymentStatus.Paid)]
    public void New_order_is_placed_with_payment_by_method(PaymentMethod method, PaymentStatus payment)
    {
        var placed = OrderStatusRules.Placed(method);

        Assert.Equal(OrderStatus.Placed, placed.Status);
        Assert.Equal(payment, placed.Payment);
        Assert.False(placed.RestoresStock);
    }

    [Fact]
    public void Seller_advances_one_step_at_a_time_to_delivered()
    {
        var change = OrderStatusRules.Placed(PaymentMethod.GCash);
        var seen = new List<OrderStatus>();
        for (var i = 0; i < 3; i++)
        {
            change = OrderStatusRules.Apply(change.Status, OrderAction.Advance, PaymentMethod.GCash, change.Payment);
            seen.Add(change.Status);
        }

        Assert.Equal([OrderStatus.Packed, OrderStatus.Shipped, OrderStatus.Delivered], seen);
    }

    [Fact]
    public void Seller_cannot_advance_a_delivered_order() =>
        Assert.False(OrderStatusRules.Allows(OrderStatus.Delivered, OrderAction.Advance));

    [Fact]
    public void Cod_becomes_paid_at_delivered()
    {
        var change = OrderStatusRules.Apply(OrderStatus.Shipped, OrderAction.Advance, PaymentMethod.COD, PaymentStatus.Unpaid);

        Assert.Equal(OrderStatus.Delivered, change.Status);
        Assert.Equal(PaymentStatus.Paid, change.Payment);
    }

    [Fact]
    public void Cod_stays_unpaid_when_shipped()
    {
        var change = OrderStatusRules.Apply(OrderStatus.Packed, OrderAction.Advance, PaymentMethod.COD, PaymentStatus.Unpaid);

        Assert.Equal(OrderStatus.Shipped, change.Status);
        Assert.Equal(PaymentStatus.Unpaid, change.Payment);
    }

    [Fact]
    public void Buyer_confirms_receipt_of_a_delivered_order()
    {
        var change = OrderStatusRules.Apply(OrderStatus.Delivered, OrderAction.ConfirmReceived, PaymentMethod.COD, PaymentStatus.Paid);

        Assert.Equal(OrderStatus.Completed, change.Status);
        Assert.Equal(PaymentStatus.Paid, change.Payment);
    }

    [Fact]
    public void Buyer_cannot_confirm_before_delivery() =>
        Assert.False(OrderStatusRules.Allows(OrderStatus.Shipped, OrderAction.ConfirmReceived));

    [Fact]
    public void Cancelling_a_placed_paid_order_keeps_it_paid_and_restores_stock()
    {
        var change = OrderStatusRules.Apply(OrderStatus.Placed, OrderAction.Cancel, PaymentMethod.GCash, PaymentStatus.Paid);

        Assert.Equal(OrderStatus.Cancelled, change.Status);
        Assert.Equal(PaymentStatus.Paid, change.Payment);
        Assert.True(change.RestoresStock);
    }

    [Fact]
    public void Cancelling_a_placed_cod_order_keeps_it_unpaid()
    {
        var change = OrderStatusRules.Apply(OrderStatus.Placed, OrderAction.Cancel, PaymentMethod.COD, PaymentStatus.Unpaid);

        Assert.Equal(PaymentStatus.Unpaid, change.Payment);
    }

    public static TheoryData<OrderStatus, OrderAction> AllPairs()
    {
        var data = new TheoryData<OrderStatus, OrderAction>();
        foreach (var status in Enum.GetValues<OrderStatus>())
            foreach (var action in Enum.GetValues<OrderAction>())
                data.Add(status, action);
        return data;
    }

    [Theory]
    [MemberData(nameof(AllPairs))]
    public void Only_the_section_5_transitions_are_allowed(OrderStatus status, OrderAction action)
    {
        var allowed = (status, action) is
            (OrderStatus.Placed, OrderAction.Advance) or
            (OrderStatus.Packed, OrderAction.Advance) or
            (OrderStatus.Shipped, OrderAction.Advance) or
            (OrderStatus.Placed, OrderAction.Cancel) or
            (OrderStatus.Delivered, OrderAction.ConfirmReceived);

        Assert.Equal(allowed, OrderStatusRules.Allows(status, action));
        if (!allowed)
            Assert.Throws<InvalidOperationException>(() =>
                OrderStatusRules.Apply(status, action, PaymentMethod.COD, PaymentStatus.Unpaid));
    }

    [Theory]
    [InlineData(OrderStatus.Placed, false)]
    [InlineData(OrderStatus.Packed, false)]
    [InlineData(OrderStatus.Shipped, false)]
    [InlineData(OrderStatus.Delivered, false)]
    [InlineData(OrderStatus.Completed, true)]
    [InlineData(OrderStatus.Cancelled, true)]
    public void Only_completed_and_cancelled_are_final(OrderStatus status, bool final)
    {
        Assert.Equal(final, OrderStatusRules.IsFinal(status));
        Assert.Equal(final, Enum.GetValues<OrderAction>().All(action => !OrderStatusRules.Allows(status, action)));
    }
}
