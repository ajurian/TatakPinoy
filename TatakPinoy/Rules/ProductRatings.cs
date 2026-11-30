namespace TatakPinoy.Rules;

/// <summary>The five review fields the average needs: no text, no Delivery rating.</summary>
public sealed record ReviewFact(int ReviewId, int ProductId, int BuyerUserId, int ProductRating, DateTime CreatedAt);

/// <summary>A product's average Product rating and its buyer count. Average is null when Buyers is 0.</summary>
public sealed record RatingSummary(decimal? Average, int Buyers)
{
    public static RatingSummary None { get; } = new(null, 0);
}

/// <summary>
/// A review as the product page lists it (FR-16): both ratings, the text, the Seller reply and the
/// posting time. It never carries the reviewer's email or phone (NFR-05).
/// </summary>
public sealed record ProductReview(int ReviewId, int ProductId, int BuyerUserId, int ProductRating, int DeliveryRating,
                                   string Text, string? SellerReply, DateTime CreatedAt)
{
    public ReviewFact ToFact() => new(ReviewId, ProductId, BuyerUserId, ProductRating, CreatedAt);
}

/// <summary>
/// SRS Section 5 "Reviews" and FR-24: a product's average counts each buyer once, through their Latest
/// review of that product, the one with the greatest (CreatedAt, ReviewId). Older reviews stay listed as
/// "Earlier review". Delivery ratings never count. The card and the product page both use this class.
/// </summary>
public static class ProductRatings
{
    /// <summary>The average over each buyer's Latest review of one product, not rounded here.</summary>
    public static RatingSummary Summarize(IEnumerable<ReviewFact> reviewsOfOneProduct)
    {
        var latest = Latest(reviewsOfOneProduct).ToList();
        return latest.Count == 0
            ? RatingSummary.None
            : new RatingSummary((decimal)latest.Sum(r => r.ProductRating) / latest.Count, latest.Count);
    }

    /// <summary>Each reviewed product's summary, keyed by ProductId. Products without reviews are absent.</summary>
    public static IReadOnlyDictionary<int, RatingSummary> ByProduct(IEnumerable<ReviewFact> reviews) =>
        reviews.GroupBy(r => r.ProductId).ToDictionary(g => g.Key, g => Summarize(g));

    /// <summary>Every review of one product that isn't its buyer's Latest review.</summary>
    public static IReadOnlySet<int> EarlierReviewIds(IEnumerable<ReviewFact> reviewsOfOneProduct)
    {
        var all = reviewsOfOneProduct.ToList();
        var latest = Latest(all).Select(r => r.ReviewId).ToHashSet();
        return all.Select(r => r.ReviewId).Where(id => !latest.Contains(id)).ToHashSet();
    }

    private static IEnumerable<ReviewFact> Latest(IEnumerable<ReviewFact> reviews) =>
        reviews.GroupBy(r => r.BuyerUserId)
               .Select(g => g.OrderByDescending(r => r.CreatedAt).ThenByDescending(r => r.ReviewId).First());
}
