using Microsoft.Data.SqlClient;
using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.Data;

/// <summary>What happened when a Buyer or Seller tried to change an Order's status.</summary>
public abstract record OrderChangeResult
{
    /// <summary>The Order is now at <paramref name="Status"/>, with this payment status (COD turns Paid at Delivered).</summary>
    public sealed record Changed(OrderStatus Status, PaymentStatus Payment) : OrderChangeResult;

    /// <summary>
    /// The Order is at <paramref name="Current"/>, which isn't the status the screen showed, or doesn't allow the
    /// action. Nothing was changed.
    /// </summary>
    public sealed record NotAllowed(OrderStatus Current) : OrderChangeResult;
}

/// <summary>
/// Changes one Order's status by one step in one transaction (FR-21, FR-22, SRS Section 5 "Order status"). It locks
/// the Orders row, checks it is still at the status the screen showed (<c>expected</c>, so a double click or a stale
/// row can't move it twice), applies OrderStatusRules, writes the history row at <c>now</c>, and for Cancel adds each
/// item's quantity back to stock. Lock order: the Orders row, then Products. Any exception rolls back and is rethrown.
/// </summary>
public sealed class OrderStatusService(string connectionString)
{
    public OrderChangeResult Change(int orderId, OrderStatus expected, OrderAction action, DateTime now)
    {
        using var connection = new SqlConnection(connectionString);
        connection.Open();
        // Disposing without Commit rolls back, including after an exception.
        using var transaction = connection.BeginTransaction();

        var current = OrderRepository.ReadForChange(connection, transaction, orderId);
        if (current.Status != expected || !OrderStatusRules.Allows(current.Status, action))
        {
            transaction.Rollback();
            return new OrderChangeResult.NotAllowed(current.Status);
        }

        var change = OrderStatusRules.Apply(current.Status, action, current.Method, current.Payment);
        // The update lock from ReadForChange makes a miss impossible; if one happened anyway, report the fresh status.
        if (!OrderRepository.SetStatus(connection, transaction, orderId, current.Status, change.Status, change.Payment))
        {
            transaction.Rollback();
            using var fresh = connection.BeginTransaction();
            return new OrderChangeResult.NotAllowed(OrderRepository.ReadForChange(connection, fresh, orderId).Status);
        }

        OrderStatusHistoryRepository.Insert(connection, transaction, orderId, change.Status, now);
        if (change.RestoresStock)
            ProductRepository.ReturnStock(connection, transaction, orderId);
        transaction.Commit();
        return new OrderChangeResult.Changed(change.Status, change.Payment);
    }
}
