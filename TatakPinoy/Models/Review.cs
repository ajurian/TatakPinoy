namespace TatakPinoy.Models;

/// <summary>One row of Reviews (SRS Section 9). Unique on OrderItemId; never changes once posted.</summary>
public sealed class Review
{
    public int ReviewId { get; set; }
    public int OrderItemId { get; set; }
    public int ProductId { get; set; }
    public int BuyerUserId { get; set; }
    public int ProductRating { get; set; }
    public int DeliveryRating { get; set; }
    public string Text { get; set; } = "";
    public string? SellerReply { get; set; }
    public DateTime? ReplyAt { get; set; }
    public DateTime CreatedAt { get; set; }
}
