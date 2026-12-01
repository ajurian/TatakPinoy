using TatakPinoy.Models;

namespace TatakPinoy.Rules;

/// <summary>
/// The SRS Section 5 Order rules: one step forward at a time, never backwards; GCash and Card are
/// Paid at Checkout and COD at Delivered; Cancel only from Placed, restoring stock and never
/// changing Payment status; nothing leaves Completed or Cancelled.
/// </summary>
public static class OrderStatusRules
{
    public static OrderChange Placed(PaymentMethod method) =>
        new(OrderStatus.Placed,
            method == PaymentMethod.COD ? PaymentStatus.Unpaid : PaymentStatus.Paid,
            RestoresStock: false);

    public static bool Allows(OrderStatus current, OrderAction action) => Next(current, action) is not null;

    /// <summary>Completed and Cancelled are final: no action leaves them, so My Orders hides its order buttons.</summary>
    public static bool IsFinal(OrderStatus status) => status is OrderStatus.Completed or OrderStatus.Cancelled;

    /// <summary>Applies an allowed change. Throws <see cref="InvalidOperationException"/> when <see cref="Allows"/> is false.</summary>
    public static OrderChange Apply(OrderStatus current, OrderAction action, PaymentMethod method, PaymentStatus payment)
    {
        var next = Next(current, action)
            ?? throw new InvalidOperationException($"An order that is {current} can't {action}.");

        var newPayment = next == OrderStatus.Delivered && method == PaymentMethod.COD ? PaymentStatus.Paid : payment;
        return new OrderChange(next, newPayment, RestoresStock: action == OrderAction.Cancel);
    }

    private static OrderStatus? Next(OrderStatus current, OrderAction action) => (current, action) switch
    {
        (OrderStatus.Placed, OrderAction.Advance) => OrderStatus.Packed,
        (OrderStatus.Packed, OrderAction.Advance) => OrderStatus.Shipped,
        (OrderStatus.Shipped, OrderAction.Advance) => OrderStatus.Delivered,
        (OrderStatus.Delivered, OrderAction.ConfirmReceived) => OrderStatus.Completed,
        (OrderStatus.Placed, OrderAction.Cancel) => OrderStatus.Cancelled,
        _ => null,
    };
}
