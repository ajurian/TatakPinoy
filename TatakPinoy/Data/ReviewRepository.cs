using System.Data;
using Microsoft.Data.SqlClient;
using TatakPinoy.Rules;

namespace TatakPinoy.Data;

/// <summary>A review the ReviewForm posts for one order item. The product comes from the item, never from here.</summary>
public sealed record ReviewDraft(int OrderItemId, int BuyerUserId, int ProductRating, int DeliveryRating, string Text);

/// <summary>What happened when the ReviewForm posted a review.</summary>
public abstract record PostReviewResult
{
    public sealed record Posted(int ReviewId) : PostReviewResult;

    /// <summary>The order item already has its review (UQ_Reviews_OrderItemId); nothing was saved.</summary>
    public sealed record AlreadyReviewed : PostReviewResult;
}

/// <summary>
/// Reads and writes Reviews with parameterized SQL (ADR-0002, NFR-04). A review is only ever inserted, once
/// per order item, and only its Seller reply is ever set, once. No query reads the reviewer's email or
/// phone (NFR-05).
/// </summary>
public sealed class ReviewRepository(string connectionString)
{
    private const string ListForProductSql = """
        SELECT ReviewId, ProductId, BuyerUserId, ProductRating, DeliveryRating, Text, SellerReply, CreatedAt
        FROM Reviews
        WHERE ProductId = @product
        ORDER BY CreatedAt DESC, ReviewId DESC
        """;

    /// <summary>Every review's five rating fields, for the catalog's card averages (ProductRatings.ByProduct).</summary>
    public IReadOnlyList<ReviewFact> ListFacts()
    {
        using var connection = Open();
        using var command = new SqlCommand(
            "SELECT ReviewId, ProductId, BuyerUserId, ProductRating, CreatedAt FROM Reviews", connection);
        using var reader = command.ExecuteReader();
        var facts = new List<ReviewFact>();
        while (reader.Read())
            facts.Add(new ReviewFact(reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2), reader.GetInt32(3),
                reader.GetDateTime(4)));
        return facts;
    }

    /// <summary>Every review of exactly this product, newest first (FR-16, FR-27).</summary>
    public IReadOnlyList<ProductReview> ListForProduct(int productId)
    {
        using var connection = Open();
        using var command = new SqlCommand(ListForProductSql, connection);
        command.Parameters.Add("@product", SqlDbType.Int).Value = productId;
        using var reader = command.ExecuteReader();
        var reviews = new List<ProductReview>();
        while (reader.Read())
            reviews.Add(new ProductReview(reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2), reader.GetInt32(3),
                reader.GetInt32(4), reader.GetString(5), reader.IsDBNull(6) ? null : reader.GetString(6),
                reader.GetDateTime(7)));
        return reviews;
    }

    /// <summary>
    /// Posts a review of the order item's own product (FR-23, FR-27), only for the Buyer's own Completed
    /// order, with the trimmed text. The quality check and the length limit run again first as a backstop
    /// (ADR-0006); a draft that fails either throws <see cref="ArgumentException"/>, since the form never
    /// sends one. An item that isn't the Buyer's or isn't Completed throws <see cref="InvalidOperationException"/>,
    /// since My Orders never offers [Review] for one.
    /// </summary>
    public PostReviewResult Post(ReviewDraft draft, DateTime now)
    {
        var text = draft.Text.Trim();
        var check = ReviewQualityCheck.Evaluate(draft.ProductRating, draft.DeliveryRating, text);
        if (!check.Passed)
            throw new ArgumentException($"The review fails the quality check: {check.Hint}", nameof(draft));
        if (text.Length > FieldLimits.ReviewText)
            throw new ArgumentException(
                $"The review is {text.Length} characters; at most {FieldLimits.ReviewText} are allowed.", nameof(draft));

        using var connection = Open();
        using var command = new SqlCommand("""
            INSERT INTO Reviews (OrderItemId, ProductId, BuyerUserId, ProductRating, DeliveryRating, Text, CreatedAt)
            OUTPUT INSERTED.ReviewId
            SELECT oi.OrderItemId, oi.ProductId, o.BuyerUserId, @productRating, @deliveryRating, @text, @now
            FROM OrderItems oi JOIN Orders o ON o.OrderId = oi.OrderId
            WHERE oi.OrderItemId = @item AND o.BuyerUserId = @buyer AND o.Status = N'Completed'
            """, connection);
        command.Parameters.Add("@item", SqlDbType.Int).Value = draft.OrderItemId;
        command.Parameters.Add("@buyer", SqlDbType.Int).Value = draft.BuyerUserId;
        command.Parameters.Add("@productRating", SqlDbType.Int).Value = draft.ProductRating;
        command.Parameters.Add("@deliveryRating", SqlDbType.Int).Value = draft.DeliveryRating;
        command.Parameters.Add("@text", SqlDbType.NVarChar, FieldLimits.ReviewText).Value = text;
        command.Parameters.Add("@now", SqlDbType.DateTime2).Value = now;
        try
        {
            return command.ExecuteScalar() is int id
                ? new PostReviewResult.Posted(id)
                : throw new InvalidOperationException(
                    $"Order item {draft.OrderItemId} isn't in a Completed order of buyer {draft.BuyerUserId}.");
        }
        catch (SqlException ex) when (SqlErrors.IsUniqueViolation(ex))
        {
            return new PostReviewResult.AlreadyReviewed();
        }
    }

    private SqlConnection Open()
    {
        var connection = new SqlConnection(connectionString);
        connection.Open();
        return connection;
    }
}
