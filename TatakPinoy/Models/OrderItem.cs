namespace TatakPinoy.Models;

/// <summary>One row of OrderItems (SRS Section 9). UnitPrice is the price at Checkout.</summary>
public sealed class OrderItem
{
    public int OrderItemId { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
