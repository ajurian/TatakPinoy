using TatakPinoy.Models;

namespace TatakPinoy.Rules;

/// <summary>The order-tracking spec's messages, exactly as written there and in ui-guidelines Section 11.2.</summary>
public static partial class InputChecks
{
    // --- My Orders (FR-21, FR-22) ---
    public const string NoOrdersYet = "You haven't placed any orders yet.";

    /// <summary>The one note under [Cancel order] and [Confirm received]; null when the buttons are hidden.</summary>
    public static string? BuyerOrderNote(OrderStatus status) => status switch
    {
        OrderStatus.Placed => "You can cancel until the brand packs it.",
        OrderStatus.Packed or OrderStatus.Shipped => "Confirm received once it's Delivered.",
        OrderStatus.Delivered => "Got everything? Confirm to complete the order and review it.",
        _ => null,
    };

    // --- The cancel question (ui-guidelines 11.4: [Keep order] is the default) ---
    public const string CancelOrder = "Cancel order";
    public const string KeepOrder = "Keep order";

    /// <summary>"Cancel order #1042 from Habi Co.?"</summary>
    public static string CancelOrderQuestion(int orderId, string brandName) => $"Cancel order #{orderId} from {brandName}?";

    /// <summary>What cancelling does, adding "Refunds happen outside the app." for a Paid order (SRS Section 5).</summary>
    public static string CancelOrderDetail(PaymentStatus payment) =>
        "The brand won't ship it, and its items go back on sale. This can't be undone." +
        (payment == PaymentStatus.Paid ? " Refunds happen outside the app." : "");

    // --- The Seller's Orders tab ---
    public const string SellerNoOrders = "No orders yet.";
    public const string SellerNoOrdersHelp = "Orders for your products show here.";
    public const string NextStatusIdle = "Next status";

    /// <summary>"Mark as Packed": the next-status button, named for the step it takes (Packed, Shipped or Delivered).</summary>
    public static string MarkAs(OrderStatus next) => next is OrderStatus.Packed or OrderStatus.Shipped or OrderStatus.Delivered
        ? $"Mark as {next}"
        : throw new ArgumentException($"A Seller never marks an order as {next}.", nameof(next));

    /// <summary>Why "Next status" is disabled at Delivered, Completed and Cancelled; null while the Seller can advance.</summary>
    public static string? SellerWaitNote(OrderStatus status) => status switch
    {
        OrderStatus.Delivered => "Waiting for the buyer to confirm receipt.",
        OrderStatus.Completed => "Order completed.",
        OrderStatus.Cancelled => "Order cancelled.",
        _ => null,
    };

    // --- Status lines ---

    /// <summary>"This order is now Packed.": a change refused because the screen was stale.</summary>
    public static string OrderNowIs(OrderStatus status) => $"This order is now {status}.";

    public static string OrderCancelled(int orderId) => $"Order #{orderId} cancelled.";
    public static string OrderCompleted(int orderId) => $"Order #{orderId} completed.";

    /// <summary>"Order #1042 marked as Packed."</summary>
    public static string OrderMarked(int orderId, OrderStatus status) => $"Order #{orderId} marked as {status}.";

    public const string OrdersLoadFailed = "Couldn't load your orders. Try again.";
    public const string OrderUpdateFailed = "Couldn't update the order. Try again.";
}
