using Microsoft.Data.SqlClient;
using TatakPinoy.Data;
using TatakPinoy.Rules;
using static TatakPinoy.Tests.Data.ProductTestData;

namespace TatakPinoy.Tests.Data;

/// <summary>ReviewRepository against TatakPinoy_Test. Each test inserts a buyer, a Completed order and reviews.</summary>
[Collection("Database")]
public sealed class ReviewRepositoryTests(DatabaseFixture db)
{
    private readonly ReviewRepository _reviews = new(db.ConnectionString);

    private static readonly DateTime Oct10 = new(2026, 10, 10, 9, 0, 0);
    private static readonly DateTime Oct13 = new(2026, 10, 13, 9, 0, 0);

    /// <summary>A Completed order of the brand for a new buyer, with one item per product; returns the item ids.</summary>
    internal static (int Buyer, int[] Items) CompletedOrder(string connectionString, int brandId, params int[] productIds)
    {
        var buyer = BrandRepositoryTests.NewSeller(connectionString); // any user works as the buyer here
        using var connection = new SqlConnection(connectionString);
        connection.Open();
        using var order = new SqlCommand("""
            INSERT INTO Orders (BuyerUserId, BrandId, ShipAddress, ShipProvince, PaymentMethod, PaymentStatus, Status,
                                Subtotal, ShippingFee, PlatformFee, Total, PlacedAt)
            OUTPUT INSERTED.OrderId
            VALUES (@buyer, @brand, N'1 Street', N'Benguet', N'COD', N'Paid', N'Completed', 1250, 60, 62.50, 1310, @at)
            """, connection);
        order.Parameters.AddWithValue("@buyer", buyer);
        order.Parameters.AddWithValue("@brand", brandId);
        order.Parameters.AddWithValue("@at", Oct10.AddDays(-5));
        var orderId = (int)order.ExecuteScalar();

        var items = productIds.Select(productId =>
        {
            using var item = new SqlCommand("""
                INSERT INTO OrderItems (OrderId, ProductId, Quantity, UnitPrice) OUTPUT INSERTED.OrderItemId
                VALUES (@order, @product, 1, 1250)
                """, connection);
            item.Parameters.AddWithValue("@order", orderId);
            item.Parameters.AddWithValue("@product", productId);
            return (int)item.ExecuteScalar();
        }).ToArray();
        return (buyer, items);
    }

    internal static int NewReview(string connectionString, int orderItemId, int productId, int buyer, int productRating,
                                  int deliveryRating, string text, DateTime at, string? reply = null)
    {
        using var connection = new SqlConnection(connectionString);
        connection.Open();
        using var command = new SqlCommand("""
            INSERT INTO Reviews (OrderItemId, ProductId, BuyerUserId, ProductRating, DeliveryRating, Text,
                                 SellerReply, ReplyAt, CreatedAt)
            OUTPUT INSERTED.ReviewId
            VALUES (@item, @product, @buyer, @pr, @dr, @text, @reply, @replyAt, @at)
            """, connection);
        command.Parameters.AddWithValue("@item", orderItemId);
        command.Parameters.AddWithValue("@product", productId);
        command.Parameters.AddWithValue("@buyer", buyer);
        command.Parameters.AddWithValue("@pr", productRating);
        command.Parameters.AddWithValue("@dr", deliveryRating);
        command.Parameters.AddWithValue("@text", text);
        command.Parameters.AddWithValue("@reply", (object?)reply ?? DBNull.Value);
        command.Parameters.AddWithValue("@replyAt", reply is null ? DBNull.Value : at.AddDays(1));
        command.Parameters.AddWithValue("@at", at);
        return (int)command.ExecuteScalar();
    }

    [Fact]
    public void ListFacts_returns_each_reviews_five_fields()
    {
        var brand = NewBrand(db.ConnectionString);
        var product = NewProduct(db.ConnectionString, brand);
        var (buyer, items) = CompletedOrder(db.ConnectionString, brand, product);
        var id = NewReview(db.ConnectionString, items[0], product, buyer, 4, 2, "Good weave, slow courier.", Oct10);

        var fact = _reviews.ListFacts().Single(f => f.ReviewId == id);

        Assert.Equal(new ReviewFact(id, product, buyer, 4, Oct10), fact);
    }

    [Fact]
    public void ListForProduct_returns_only_that_products_reviews_newest_first_with_the_reply()
    {
        var brand = NewBrand(db.ConnectionString);
        var product = NewProduct(db.ConnectionString, brand);
        var other = NewProduct(db.ConnectionString, brand);
        var (buyer, items) = CompletedOrder(db.ConnectionString, brand, product, other);
        var (buyer2, items2) = CompletedOrder(db.ConnectionString, brand, product);
        var older = NewReview(db.ConnectionString, items[0], product, buyer, 4, 5, "Sturdy and well made.", Oct10,
            reply: "Salamat, Ana! We're making the inner pocket deeper in the next batch.");
        var newer = NewReview(db.ConnectionString, items2[0], product, buyer2, 2, 3, "Colour faded after one wash.", Oct13);
        NewReview(db.ConnectionString, items[1], other, buyer, 5, 5, "Other product's review.", Oct13);

        var reviews = _reviews.ListForProduct(product);

        Assert.Equal([newer, older], reviews.Select(r => r.ReviewId));
        Assert.Equal(new ProductReview(older, product, buyer, 4, 5, "Sturdy and well made.",
            "Salamat, Ana! We're making the inner pocket deeper in the next batch.", Oct10), reviews[1]);
        Assert.Null(reviews[0].SellerReply);
        Assert.Equal((2, 3, Oct13), (reviews[0].ProductRating, reviews[0].DeliveryRating, reviews[0].CreatedAt));
    }

    [Fact]
    public void ListForProduct_shares_a_time_by_newest_ReviewId_first()
    {
        var brand = NewBrand(db.ConnectionString);
        var product = NewProduct(db.ConnectionString, brand);
        var (buyer, items) = CompletedOrder(db.ConnectionString, brand, product, product);
        var first = NewReview(db.ConnectionString, items[0], product, buyer, 4, 5, "First.", Oct10);
        var second = NewReview(db.ConnectionString, items[1], product, buyer, 5, 5, "Second.", Oct10);

        Assert.Equal([second, first], _reviews.ListForProduct(product).Select(r => r.ReviewId));
    }

    [Fact]
    public void A_listed_review_has_no_email_or_phone() =>
        Assert.DoesNotContain(typeof(ProductReview).GetProperties(),
            p => p.Name.Contains("Email") || p.Name.Contains("Phone"));
}
