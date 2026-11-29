namespace TatakPinoy.Models;

/// <summary>Orders.Status and OrderStatusHistory.Status. Member names equal the database CHECK values (ADR-0003).</summary>
public enum OrderStatus
{
    Placed,
    Packed,
    Shipped,
    Delivered,
    Completed,
    Cancelled,
}
