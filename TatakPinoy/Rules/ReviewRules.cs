using TatakPinoy.Models;

namespace TatakPinoy.Rules;

/// <summary>What an order item's Review cell in My Orders shows (FR-23, US05-D1).</summary>
public enum ReviewCell
{
    /// <summary>An empty cell: the order isn't Completed.</summary>
    None,

    /// <summary>The [Review] button.</summary>
    Review,

    /// <summary>The grey label "Reviewed".</summary>
    Reviewed,
}

/// <summary>
/// A review as the Seller's Reviews tab lists it (FR-26): the product, the buyer's full name, both
/// ratings, the text, the reply and the posting time. It never carries the buyer's email or phone (NFR-05).
/// </summary>
public sealed record BrandReview(int ReviewId, string ProductName, string BuyerName, int ProductRating,
                                 int DeliveryRating, string Text, string? SellerReply, DateTime CreatedAt);

/// <summary>
/// The pure decisions around a review (review-posting and review-replies specs): whether an item shows
/// [Review], whether cancelling asks first, the reply check and filter, and StarRating's value steps.
/// </summary>
public static class ReviewRules
{
    private const int MinStars = 1;
    private const int MaxStars = 5;

    /// <summary>[Review] or "Reviewed" for a Completed order's item; nothing for any other status (US-05 criterion 1).</summary>
    public static ReviewCell CellFor(OrderStatus status, bool reviewed) =>
        status != OrderStatus.Completed ? ReviewCell.None
        : reviewed ? ReviewCell.Reviewed
        : ReviewCell.Review;

    /// <summary>True when cancelling the ReviewForm must ask "Discard this review?": a rating is chosen or the text isn't blank.</summary>
    public static bool HasEntries(int? productRating, int? deliveryRating, string text) =>
        productRating is not null || deliveryRating is not null || !string.IsNullOrWhiteSpace(text);

    /// <summary>"Write a reply before posting." for a reply that is blank after trimming; otherwise null.</summary>
    public static string? CheckReply(string reply) =>
        string.IsNullOrWhiteSpace(reply) ? InputChecks.WriteAReply : null;

    /// <summary>[Reply] is enabled only while the review has no reply (FR-26).</summary>
    public static bool CanReply(BrandReview review) => review.SellerReply is null;

    /// <summary>
    /// The reviews to list, in their given order; only those without a reply when the filter is ticked. The review
    /// <paramref name="keepId"/> stays in its place even with a reply, so a reply just posted under the ticked filter
    /// still shows under its review (review-replies spec).
    /// </summary>
    public static IReadOnlyList<BrandReview> Filter(IEnumerable<BrandReview> reviews, bool onlyUnanswered, int? keepId = null) =>
        reviews.Where(r => !onlyUnanswered || r.SellerReply is null || r.ReviewId == keepId).ToList();

    /// <summary>The text up to its first line break, trimmed: the grid's Text column.</summary>
    public static string FirstLine(string text)
    {
        var lineBreak = text.IndexOfAny(['\r', '\n']);
        return (lineBreak < 0 ? text : text[..lineBreak]).Trim();
    }

    /// <summary>A click on a star chooses it; clicking the chosen star again clears the rating.</summary>
    public static int? Click(int? current, int star) => current == star ? null : Math.Clamp(star, MinStars, MaxStars);

    /// <summary>
    /// An arrow key's step, clamped to 1–5. From unrated either arrow gives 1, so an arrow never clears a
    /// rating; only Delete, Backspace or clicking the chosen star does.
    /// </summary>
    public static int? Step(int? current, int delta) =>
        current is null ? MinStars : Math.Clamp(current.Value + delta, MinStars, MaxStars);
}
