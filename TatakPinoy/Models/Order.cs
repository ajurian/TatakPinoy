namespace TatakPinoy.Models;

/// <summary>
/// One row of Orders (SRS Section 9): one Buyer's purchase from one Brand. The money columns are
/// computed once at Checkout and stored; SQL never recomputes them (ADR-0004).
/// </summary>
public sealed class Order
{
    public int OrderId { get; set; }
    public int BuyerUserId { get; set; }
    public int BrandId { get; set; }
    public string ShipAddress { get; set; } = "";
    public string ShipProvince { get; set; } = "";
    public PaymentMethod PaymentMethod { get; set; }
    public PaymentStatus PaymentStatus { get; set; }
    public OrderStatus Status { get; set; }
    public decimal Subtotal { get; set; }
    public decimal ShippingFee { get; set; }
    public decimal PlatformFee { get; set; }
    public decimal Total { get; set; }
    public DateTime PlacedAt { get; set; }
}
