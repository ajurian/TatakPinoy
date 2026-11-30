using TatakPinoy.Rules;

namespace TatakPinoy.Tests.Rules;

public class ProductRatingsTests
{
    private const int Product = 7;
    private static readonly DateTime Day = new(2026, 10, 10, 9, 0, 0);

    private static ReviewFact Review(int id, int buyer, int rating, DateTime at, int product = Product) =>
        new(id, product, buyer, rating, at);

    [Fact]
    public void Two_buyers_rating_4_and_5_give_4_5_from_2_buyers()
    {
        var summary = ProductRatings.Summarize([Review(1, 100, 4, Day), Review(2, 200, 5, Day)]);

        Assert.Equal(new RatingSummary(4.5m, 2), summary);
        Assert.Equal("4.5 ★ (2 buyers)", DisplayFormat.Rating(summary.Average, summary.Buyers));
    }

    [Fact]
    public void A_buyers_newer_review_replaces_their_older_one()
    {
        var summary = ProductRatings.Summarize(
        [
            Review(1, 100, 2, Day),
            Review(2, 100, 5, Day.AddDays(3)),
            Review(3, 200, 4, Day.AddDays(1)),
        ]);

        Assert.Equal(new RatingSummary(4.5m, 2), summary);
    }

    [Fact]
    public void The_order_of_the_input_doesnt_matter()
    {
        var summary = ProductRatings.Summarize([Review(2, 100, 5, Day.AddDays(3)), Review(1, 100, 2, Day)]);

        Assert.Equal(new RatingSummary(5m, 1), summary);
    }

    [Fact]
    public void The_delivery_rating_is_ignored()
    {
        // ReviewFact carries only the Product rating, so a review's Delivery rating can't reach the average.
        var review = new ProductReview(1, Product, 100, ProductRating: 5, DeliveryRating: 1, "Text", null, Day);

        var summary = ProductRatings.Summarize([review.ToFact()]);

        Assert.Equal("5.0 ★ (1 buyer)", DisplayFormat.Rating(summary.Average, summary.Buyers));
    }

    [Fact]
    public void Four_four_and_five_show_as_4_3()
    {
        var summary = ProductRatings.Summarize([Review(1, 1, 4, Day), Review(2, 2, 4, Day), Review(3, 3, 5, Day)]);

        Assert.Equal(13m / 3m, summary.Average);
        Assert.Equal("4.3 ★ (3 buyers)", DisplayFormat.Rating(summary.Average, summary.Buyers));
    }

    [Fact]
    public void The_same_CreatedAt_falls_back_to_the_higher_ReviewId()
    {
        var summary = ProductRatings.Summarize([Review(9, 100, 1, Day), Review(4, 100, 5, Day)]);

        Assert.Equal(new RatingSummary(1m, 1), summary);
    }

    [Fact]
    public void No_reviews_give_no_average_and_no_buyers()
    {
        var summary = ProductRatings.Summarize([]);

        Assert.Equal(new RatingSummary(null, 0), summary);
        Assert.Equal("No reviews yet", DisplayFormat.Rating(summary.Average, summary.Buyers));
    }

    [Fact]
    public void ByProduct_keeps_products_apart()
    {
        var byProduct = ProductRatings.ByProduct(
        [
            Review(1, 100, 5, Day, product: 1),
            Review(2, 100, 1, Day.AddDays(1), product: 2),
            Review(3, 200, 4, Day, product: 1),
        ]);

        Assert.Equal(new RatingSummary(4.5m, 2), byProduct[1]);
        Assert.Equal(new RatingSummary(1m, 1), byProduct[2]);
        Assert.False(byProduct.ContainsKey(3));
    }

    [Fact]
    public void EarlierReviewIds_hold_exactly_the_non_latest_reviews()
    {
        var earlier = ProductRatings.EarlierReviewIds(
        [
            Review(1, 100, 2, Day),
            Review(2, 100, 3, Day.AddDays(1)),
            Review(3, 100, 5, Day.AddDays(2)),
            Review(4, 200, 4, Day),
            Review(5, 300, 4, Day),
            Review(6, 300, 1, Day),
        ]);

        Assert.Equal([1, 2, 5], earlier.Order());
    }

    [Fact]
    public void EarlierReviewIds_is_empty_with_one_review_per_buyer() =>
        Assert.Empty(ProductRatings.EarlierReviewIds([Review(1, 100, 2, Day), Review(2, 200, 4, Day)]));
}
