using System.Data;
using Microsoft.Data.SqlClient;
using TatakPinoy.Rules;

namespace TatakPinoy.Data;

/// <summary>
/// Reads Reviews with parameterized SQL (ADR-0002, NFR-04). Change 6 adds posting reviews and replies.
/// No query reads the reviewer's email or phone (NFR-05).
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

    private SqlConnection Open()
    {
        var connection = new SqlConnection(connectionString);
        connection.Open();
        return connection;
    }
}
