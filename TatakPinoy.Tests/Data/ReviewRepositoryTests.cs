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
        return (buyer, OrderFor(connectionString, buyer, brandId, "Completed", productIds));
    }

    /// <summary>An order of the brand for <paramref name="buyer"/> in <paramref name="status"/>, one item per product; returns the item ids.</summary>
    internal static int[] OrderFor(string connectionString, int buyer, int brandId, string status, params int[] productIds)
    {
        using var connection = new SqlConnection(connectionString);
        connection.Open();
        using var order = new SqlCommand("""
            INSERT INTO Orders (BuyerUserId, BrandId, ShipAddress, ShipProvince, PaymentMethod, PaymentStatus, Status,
                                Subtotal, ShippingFee, PlatformFee, Total, PlacedAt)
            OUTPUT INSERTED.OrderId
            VALUES (@buyer, @brand, N'1 Street', N'Benguet', N'COD', N'Paid', @status, 1250, 60, 62.50, 1310, @at)
            """, connection);
        order.Parameters.AddWithValue("@buyer", buyer);
        order.Parameters.AddWithValue("@status", status);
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
        return items;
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

    // --- Post (design §3) ---

    private const string Honest = "Maganda ang tela, makapal at hindi kumukupas pagkalaba.";
    private static readonly DateTime Dec1 = new(2026, 12, 1, 15, 30, 0);

    private int ReviewCount(int orderItemId) => Scalar<int>(db.ConnectionString,
        "SELECT COUNT(*) FROM Reviews WHERE OrderItemId = @item", ("@item", orderItemId));

    [Fact]
    public void Post_saves_a_passing_review_of_the_items_own_product_with_trimmed_text()
    {
        var brand = NewBrand(db.ConnectionString);
        var product = NewProduct(db.ConnectionString, brand);
        var (buyer, items) = CompletedOrder(db.ConnectionString, brand, product);

        var result = _reviews.Post(new ReviewDraft(items[0], buyer, 5, 4, "  " + Honest + "\r\n"), Dec1);

        var posted = Assert.IsType<PostReviewResult.Posted>(result);
        Assert.Equal(new ProductReview(posted.ReviewId, product, buyer, 5, 4, Honest, null, Dec1),
            _reviews.ListForProduct(product).Single());
        Assert.Equal(items[0], Scalar<int>(db.ConnectionString,
            "SELECT OrderItemId FROM Reviews WHERE ReviewId = @id", ("@id", posted.ReviewId)));
    }

    [Fact]
    public void A_second_post_for_the_same_order_item_is_refused()
    {
        var brand = NewBrand(db.ConnectionString);
        var product = NewProduct(db.ConnectionString, brand);
        var (buyer, items) = CompletedOrder(db.ConnectionString, brand, product);
        _reviews.Post(new ReviewDraft(items[0], buyer, 5, 4, Honest), Dec1);

        var result = _reviews.Post(new ReviewDraft(items[0], buyer, 2, 2, Honest + " Pero medyo manipis na."), Dec1);

        Assert.IsType<PostReviewResult.AlreadyReviewed>(result);
        Assert.Equal(1, ReviewCount(items[0]));
    }

    [Fact]
    public void The_same_product_from_a_second_order_posts_and_only_the_newer_counts()
    {
        var brand = NewBrand(db.ConnectionString);
        var product = NewProduct(db.ConnectionString, brand);
        var (buyer, first) = CompletedOrder(db.ConnectionString, brand, product);
        var second = OrderFor(db.ConnectionString, buyer, brand, "Completed", product);

        var older = Assert.IsType<PostReviewResult.Posted>(
            _reviews.Post(new ReviewDraft(first[0], buyer, 2, 4, Honest), Dec1)).ReviewId;
        var newer = Assert.IsType<PostReviewResult.Posted>(
            _reviews.Post(new ReviewDraft(second[0], buyer, 5, 4, Honest), Dec1.AddDays(3))).ReviewId;

        var facts = _reviews.ListFacts().Where(f => f.ProductId == product).ToList();
        Assert.Equal(new RatingSummary(5m, 1), ProductRatings.Summarize(facts));
        Assert.Equal([older], ProductRatings.EarlierReviewIds(facts));
        Assert.NotEqual(older, newer);
    }

    [Fact]
    public void Post_throws_for_an_item_of_an_order_that_is_not_completed()
    {
        var brand = NewBrand(db.ConnectionString);
        var product = NewProduct(db.ConnectionString, brand);
        var buyer = NewBuyer(db.ConnectionString);
        var items = OrderFor(db.ConnectionString, buyer, brand, "Delivered", product);

        Assert.Throws<InvalidOperationException>(() =>
            _reviews.Post(new ReviewDraft(items[0], buyer, 5, 4, Honest), Dec1));
        Assert.Equal(0, ReviewCount(items[0]));
    }

    [Fact]
    public void Post_throws_for_an_item_of_another_buyers_order()
    {
        var brand = NewBrand(db.ConnectionString);
        var product = NewProduct(db.ConnectionString, brand);
        var (_, items) = CompletedOrder(db.ConnectionString, brand, product);
        var stranger = NewBuyer(db.ConnectionString);

        Assert.Throws<InvalidOperationException>(() =>
            _reviews.Post(new ReviewDraft(items[0], stranger, 5, 4, Honest), Dec1));
        Assert.Equal(0, ReviewCount(items[0]));
    }

    public static TheoryData<int, string> FailingDrafts() => new()
    {
        { 5, "mabilis dumating, maayos packaging, salamat rider!" },
        { 0, Honest },
        { 5, string.Join(" ", Enumerable.Repeat("tela", 250))[..1001] },
    };

    [Theory]
    [MemberData(nameof(FailingDrafts))]
    public void Post_throws_before_any_insert_for_a_draft_the_form_would_never_send(int productRating, string text)
    {
        var brand = NewBrand(db.ConnectionString);
        var product = NewProduct(db.ConnectionString, brand);
        var (buyer, items) = CompletedOrder(db.ConnectionString, brand, product);

        Assert.Throws<ArgumentException>(() =>
            _reviews.Post(new ReviewDraft(items[0], buyer, productRating, 4, text), Dec1));
        Assert.Equal(0, ReviewCount(items[0]));
    }

    // --- ListForBrand (design §5) ---

    [Fact]
    public void ListForBrand_returns_only_the_brands_reviews_newest_first_with_names_and_replies()
    {
        var brand = NewBrand(db.ConnectionString);
        var other = NewBrand(db.ConnectionString);
        var shown = NewProduct(db.ConnectionString, brand, Draft with { Name = "Inabel Throw" });
        var hidden = NewProduct(db.ConnectionString, brand, Draft with { Name = "Abaca Tote" }, hidden: true);
        var elsewhere = NewProduct(db.ConnectionString, other);
        var ana = NewBuyer(db.ConnectionString, "Ana Reyes");
        var ben = NewBuyer(db.ConnectionString, "Ben Santos");
        var anaItems = OrderFor(db.ConnectionString, ana, brand, "Completed", shown, hidden);
        var benItems = OrderFor(db.ConnectionString, ben, brand, "Completed", shown);
        var otherItems = OrderFor(db.ConnectionString, ana, other, "Completed", elsewhere);
        var oldest = NewReview(db.ConnectionString, anaItems[0], shown, ana, 4, 5, "Sturdy and well made.", Oct10,
            reply: "Salamat, Ana!");
        var tieFirst = NewReview(db.ConnectionString, anaItems[1], hidden, ana, 5, 3, "Line one" + Environment.NewLine + "Line two", Oct13);
        var tieSecond = NewReview(db.ConnectionString, benItems[0], shown, ben, 2, 2, "Colour faded after one wash.", Oct13);
        NewReview(db.ConnectionString, otherItems[0], elsewhere, ana, 5, 5, "Another brand's review.", Oct13);

        var reviews = _reviews.ListForBrand(brand);

        Assert.Equal([tieSecond, tieFirst, oldest], reviews.Select(r => r.ReviewId));
        Assert.Equal(new BrandReview(oldest, "Inabel Throw", "Ana Reyes", 4, 5, "Sturdy and well made.", "Salamat, Ana!", Oct10),
            reviews[2]);
        Assert.Equal(("Abaca Tote", "Ana Reyes", "Line one" + Environment.NewLine + "Line two", (string?)null),
            (reviews[1].ProductName, reviews[1].BuyerName, reviews[1].Text, reviews[1].SellerReply));
        Assert.Equal("Ben Santos", reviews[0].BuyerName);
    }

    [Fact]
    public void ListForBrand_is_empty_for_a_brand_without_reviews() =>
        Assert.Empty(_reviews.ListForBrand(NewBrand(db.ConnectionString)));

    // --- Reply (design §4) ---

    private (int Brand, int Product, int Review) ReviewedProduct()
    {
        var brand = NewBrand(db.ConnectionString, brandName: $"Habi {Guid.NewGuid():N}"[..20]);
        var product = NewProduct(db.ConnectionString, brand);
        var (buyer, items) = CompletedOrder(db.ConnectionString, brand, product);
        return (brand, product, NewReview(db.ConnectionString, items[0], product, buyer, 4, 5, "Sturdy and well made.", Oct10));
    }

    private (string? Reply, DateTime? At) StoredReply(int reviewId)
    {
        using var connection = new SqlConnection(db.ConnectionString);
        connection.Open();
        using var command = new SqlCommand("SELECT SellerReply, ReplyAt FROM Reviews WHERE ReviewId = @id", connection);
        command.Parameters.AddWithValue("@id", reviewId);
        using var r = command.ExecuteReader();
        r.Read();
        return (r.IsDBNull(0) ? null : r.GetString(0), r.IsDBNull(1) ? null : r.GetDateTime(1));
    }

    [Fact]
    public void Reply_saves_the_trimmed_reply_and_its_time_once()
    {
        var (brand, product, review) = ReviewedProduct();

        var result = _reviews.Reply(review, brand, "  Salamat po! We're making the pocket deeper.  ", Dec1);

        Assert.Equal(ReplyResult.Replied, result);
        Assert.Equal(("Salamat po! We're making the pocket deeper.", (DateTime?)Dec1), StoredReply(review));
        Assert.Equal("Salamat po! We're making the pocket deeper.", _reviews.ListForProduct(product).Single().SellerReply);
    }

    [Fact]
    public void A_second_reply_is_refused_and_keeps_the_first()
    {
        var (brand, _, review) = ReviewedProduct();
        _reviews.Reply(review, brand, "First reply.", Dec1);

        var result = _reviews.Reply(review, brand, "Second reply.", Dec1.AddHours(1));

        Assert.Equal(ReplyResult.AlreadyReplied, result);
        Assert.Equal(("First reply.", (DateTime?)Dec1), StoredReply(review));
    }

    [Fact]
    public void Reply_throws_for_another_brands_review_and_changes_nothing()
    {
        var (_, _, review) = ReviewedProduct();
        var otherBrand = NewBrand(db.ConnectionString);

        Assert.Throws<InvalidOperationException>(() => _reviews.Reply(review, otherBrand, "Not mine.", Dec1));
        Assert.Equal((null, null), StoredReply(review));
    }

    [Fact]
    public void Reply_throws_for_a_review_that_does_not_exist()
    {
        var brand = NewBrand(db.ConnectionString);

        Assert.Throws<InvalidOperationException>(() => _reviews.Reply(int.MaxValue, brand, "Salamat!", Dec1));
    }

    public static TheoryData<string> RefusedReplies() => new()
    {
        "   ",                  // blank after trimming
        new string('a', 501),   // one more than FieldLimits.SellerReply
    };

    [Theory]
    [MemberData(nameof(RefusedReplies))]
    public void Reply_throws_before_any_update_for_a_blank_or_too_long_reply(string reply)
    {
        var (brand, _, review) = ReviewedProduct();

        Assert.Throws<ArgumentException>(() => _reviews.Reply(review, brand, reply, Dec1));
        Assert.Equal((null, null), StoredReply(review));
    }
}
