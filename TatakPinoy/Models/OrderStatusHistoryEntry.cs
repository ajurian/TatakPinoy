namespace TatakPinoy.Models;

/// <summary>One row of OrderStatusHistory (SRS Section 9).</summary>
public sealed class OrderStatusHistoryEntry
{
    public int HistoryId { get; set; }
    public int OrderId { get; set; }
    public OrderStatus Status { get; set; }
    public DateTime ChangedAt { get; set; }
}
