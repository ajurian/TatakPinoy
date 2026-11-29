namespace TatakPinoy.Models;

/// <summary>One row of CartItems (SRS Section 9).</summary>
public sealed class CartItem
{
    public int CartItemId { get; set; }
    public int BuyerUserId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}
