using System.Data;
using Microsoft.Data.SqlClient;
using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.Data;

/// <summary>
/// Reads and writes Products with parameterized SQL (ADR-0002, NFR-04). It owns the one definition of a
/// listed product (SRS Section 5, ADR-0006): <see cref="ListedCondition"/>. Every Buyer-facing query puts
/// it in its WHERE, so an Unlisted product can never reach a Buyer.
/// </summary>
public sealed class ProductRepository(string connectionString)
{
    /// <summary>
    /// A product is listed exactly when this holds. Use with Products aliased p and Brands aliased b.
    /// ProductRules.IsListed is its pure mirror; ProductRepositoryTests checks they agree.
    /// </summary>
    public const string ListedCondition = "p.IsHidden = 0 AND p.IsSuspended = 0 AND b.Status = N'Approved'";

    private const string Columns = """
        p.ProductId, p.BrandId, p.ProductCode, p.Name, p.Category, p.Price, p.Stock, p.Description, p.ImagePath,
        p.Materials, p.OriginTag, p.MadeIn, p.IsHidden, p.IsSuspended, p.CreatedAt
        """;

    // --- Seller side ---

    /// <summary>Every product of the Brand, whatever its flags, newest first.</summary>
    public IReadOnlyList<Product> ListByBrand(int brandId)
    {
        using var connection = Open();
        using var command = new SqlCommand($"""
            SELECT {Columns} FROM Products p
            WHERE p.BrandId = @brand
            ORDER BY p.CreatedAt DESC, p.ProductId DESC
            """, connection);
        command.Parameters.Add("@brand", SqlDbType.Int).Value = brandId;
        using var reader = command.ExecuteReader();
        var products = new List<Product>();
        while (reader.Read())
            products.Add(ReadProduct(reader));
        return products;
    }

    /// <summary>
    /// Inserts a product with CreatedAt = <paramref name="now"/>, visible and not suspended, only while
    /// the Brand is Approved (FR-06). Returns the new ProductId, or null when the Brand isn't Approved.
    /// </summary>
    public int? Insert(int brandId, ProductDraft draft, DateTime now)
    {
        using var connection = Open();
        using var command = new SqlCommand("""
            INSERT INTO Products (BrandId, Name, Category, Price, Stock, Description, ImagePath, Materials,
                                  OriginTag, MadeIn, CreatedAt)
            OUTPUT INSERTED.ProductId
            SELECT @brand, @name, @category, @price, @stock, @description, @image, @materials, @tag, @madeIn, @now
            WHERE EXISTS (SELECT 1 FROM Brands WHERE BrandId = @brand AND Status = @approved)
            """, connection);
        command.Parameters.Add("@brand", SqlDbType.Int).Value = brandId;
        command.Parameters.Add("@approved", SqlDbType.NVarChar).Value = BrandStatus.Approved.ToString();
        AddDraft(command, draft);
        command.Parameters.Add("@now", SqlDbType.DateTime2).Value = now;
        return command.ExecuteScalar() is int id ? id : null;
    }

    /// <summary>
    /// Writes every draft field, only while the product belongs to <paramref name="brandId"/> and its stock
    /// is still <paramref name="expectedStock"/>, so an edit can't undo a sale made meanwhile. Hidden,
    /// Admin-suspended and CreatedAt are never touched. Returns false when nothing was written.
    /// </summary>
    public bool Update(int productId, int brandId, int expectedStock, ProductDraft draft)
    {
        using var connection = Open();
        using var command = new SqlCommand("""
            UPDATE Products
            SET Name = @name, Category = @category, Price = @price, Stock = @stock, Description = @description,
                ImagePath = @image, Materials = @materials, OriginTag = @tag, MadeIn = @madeIn
            WHERE ProductId = @id AND BrandId = @brand AND Stock = @expectedStock
            """, connection);
        command.Parameters.Add("@id", SqlDbType.Int).Value = productId;
        command.Parameters.Add("@brand", SqlDbType.Int).Value = brandId;
        command.Parameters.Add("@expectedStock", SqlDbType.Int).Value = expectedStock;
        AddDraft(command, draft);
        return command.ExecuteNonQuery() == 1;
    }

    /// <summary>The product's current stock, or null when there is no such product.</summary>
    public int? StockOf(int productId)
    {
        using var connection = Open();
        using var command = new SqlCommand("SELECT Stock FROM Products WHERE ProductId = @id", connection);
        command.Parameters.Add("@id", SqlDbType.Int).Value = productId;
        return command.ExecuteScalar() is int stock ? stock : null;
    }

    /// <summary>
    /// Hides or unhides the Brand's product. Only the Seller changes this flag, and never on an
    /// Admin-suspended product (Section 5): returns false then, and for another Brand's product.
    /// </summary>
    public bool SetHidden(int productId, int brandId, bool hidden)
    {
        using var connection = Open();
        using var command = new SqlCommand("""
            UPDATE Products SET IsHidden = @hidden
            WHERE ProductId = @id AND BrandId = @brand AND IsSuspended = 0
            """, connection);
        command.Parameters.Add("@hidden", SqlDbType.Bit).Value = hidden;
        command.Parameters.Add("@id", SqlDbType.Int).Value = productId;
        command.Parameters.Add("@brand", SqlDbType.Int).Value = brandId;
        return command.ExecuteNonQuery() == 1;
    }

    private SqlConnection Open()
    {
        var connection = new SqlConnection(connectionString);
        connection.Open();
        return connection;
    }

    // Text parameters carry no Size, so SQL Server refuses an over-long value instead of SqlClient
    // truncating it silently (as in BrandRepository).
    private static void AddDraft(SqlCommand command, ProductDraft d)
    {
        command.Parameters.Add("@name", SqlDbType.NVarChar).Value = d.Name;
        command.Parameters.Add("@category", SqlDbType.NVarChar).Value = d.Category;
        var price = command.Parameters.Add("@price", SqlDbType.Decimal);
        price.Precision = 10;
        price.Scale = 2;
        price.Value = d.Price;
        command.Parameters.Add("@stock", SqlDbType.Int).Value = d.Stock;
        command.Parameters.Add("@description", SqlDbType.NVarChar).Value = d.Description;
        command.Parameters.Add("@image", SqlDbType.NVarChar).Value = d.ImagePath;
        command.Parameters.Add("@materials", SqlDbType.NVarChar).Value = d.Materials;
        command.Parameters.Add("@tag", SqlDbType.NVarChar).Value = OriginTagText.ToText(d.OriginTag);
        command.Parameters.Add("@madeIn", SqlDbType.NVarChar).Value = d.MadeIn;
    }

    private static Product ReadProduct(SqlDataReader r) => new()
    {
        ProductId = r.GetInt32(0),
        BrandId = r.GetInt32(1),
        ProductCode = r.GetString(2),
        Name = r.GetString(3),
        Category = r.GetString(4),
        Price = r.GetDecimal(5),
        Stock = r.GetInt32(6),
        Description = r.GetString(7),
        ImagePath = r.GetString(8),
        Materials = r.GetString(9),
        OriginTag = OriginTagText.Parse(r.GetString(10)),
        MadeIn = r.GetString(11),
        IsHidden = r.GetBoolean(12),
        IsSuspended = r.GetBoolean(13),
        CreatedAt = r.GetDateTime(14),
    };
}
