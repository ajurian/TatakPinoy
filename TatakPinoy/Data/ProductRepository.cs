using System.Data;
using Microsoft.Data.SqlClient;
using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.Data;

/// <summary>A listed product as a catalog card shows it (FR-12), with its brand's name.</summary>
public sealed record CatalogItem(int ProductId, string ProductCode, string Name, string Category, decimal Price,
                                 int Stock, string ImagePath, OriginTag OriginTag, string MadeIn,
                                 int BrandId, string BrandName, DateTime CreatedAt);

/// <summary>
/// A listed product as its product page shows it (FR-16), with the brand's region code for the origin
/// card (FR-32). The brand page re-reads the Brand with BrandRepository.FindById, because it must re-check
/// the brand's status anyway.
/// </summary>
public sealed record ProductPage(CatalogItem Item, string Description, string Materials, string BrandRegion);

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
    public const string ListedCondition =
        $"p.IsHidden = 0 AND p.IsSuspended = 0 AND b.Status = N'{nameof(BrandStatus.Approved)}'";

    private const string Columns = """
        p.ProductId, p.BrandId, p.ProductCode, p.Name, p.Category, p.Price, p.Stock, p.Description, p.ImagePath,
        p.Materials, p.OriginTag, p.MadeIn, p.IsHidden, p.IsSuspended, p.CreatedAt
        """;

    private const string CatalogColumns = """
        p.ProductId, p.ProductCode, p.Name, p.Category, p.Price, p.Stock, p.ImagePath, p.OriginTag, p.MadeIn,
        p.BrandId, b.BrandName, p.CreatedAt
        """;

    // --- Buyer side: listed products only ---

    /// <summary>
    /// The catalog query (FR-12 to FR-14, US03-P1): listed products matching every filter, newest first.
    /// The search matches the product or brand name (the database collation ignores case); the tags
    /// combine with OR and the filter groups with AND.
    /// </summary>
    public IReadOnlyList<CatalogItem> Search(CatalogFilter filter)
    {
        var search = filter.Search.Trim();
        using var connection = Open();
        using var command = new SqlCommand($"""
            SELECT {CatalogColumns}
            FROM Products p JOIN Brands b ON b.BrandId = p.BrandId
            WHERE {ListedCondition}
              AND (@pattern IS NULL OR p.Name LIKE @pattern OR b.BrandName LIKE @pattern)
              AND (@category IS NULL OR p.Category = @category)
              AND (@region IS NULL OR b.Region = @region)
              AND (@anyTag = 1 OR (@phMade = 1 AND p.OriginTag = @phMadeText)
                               OR (@phDesigned = 1 AND p.OriginTag = @phDesignedText)
                               OR (@import = 1 AND p.OriginTag = @importText))
              AND p.Price BETWEEN @min AND @max
            ORDER BY p.CreatedAt DESC, p.ProductId DESC
            """, connection);
        command.Parameters.Add("@pattern", SqlDbType.NVarChar).Value =
            search.Length == 0 ? DBNull.Value : CatalogFilter.LikePattern(search);
        command.Parameters.Add("@category", SqlDbType.NVarChar).Value = (object?)filter.Category ?? DBNull.Value;
        command.Parameters.Add("@region", SqlDbType.NVarChar).Value = (object?)filter.RegionCode ?? DBNull.Value;
        command.Parameters.Add("@anyTag", SqlDbType.Bit).Value = filter.OriginTags.Count == 0;
        command.Parameters.Add("@phMade", SqlDbType.Bit).Value = filter.OriginTags.Contains(OriginTag.PhMade);
        command.Parameters.Add("@phDesigned", SqlDbType.Bit).Value = filter.OriginTags.Contains(OriginTag.PhDesigned);
        command.Parameters.Add("@import", SqlDbType.Bit).Value = filter.OriginTags.Contains(OriginTag.DisclosedImport);
        command.Parameters.Add("@phMadeText", SqlDbType.NVarChar).Value = OriginTagText.PhMade;
        command.Parameters.Add("@phDesignedText", SqlDbType.NVarChar).Value = OriginTagText.PhDesigned;
        command.Parameters.Add("@importText", SqlDbType.NVarChar).Value = OriginTagText.DisclosedImport;
        AddPrice(command, "@min", filter.MinPrice);
        AddPrice(command, "@max", filter.MaxPrice);
        return ReadCatalog(command);
    }

    /// <summary>The brand story page's cards: the brand's listed products, newest first (FR-16).</summary>
    public IReadOnlyList<CatalogItem> ListListedByBrand(int brandId)
    {
        using var connection = Open();
        using var command = new SqlCommand($"""
            SELECT {CatalogColumns}
            FROM Products p JOIN Brands b ON b.BrandId = p.BrandId
            WHERE {ListedCondition} AND p.BrandId = @brand
            ORDER BY p.CreatedAt DESC, p.ProductId DESC
            """, connection);
        command.Parameters.Add("@brand", SqlDbType.Int).Value = brandId;
        return ReadCatalog(command);
    }

    /// <summary>The product page's facts, or null when the product isn't listed (any more).</summary>
    public ProductPage? FindListed(int productId)
    {
        using var connection = Open();
        using var command = new SqlCommand($"""
            SELECT {CatalogColumns}, p.Description, p.Materials, b.Region
            FROM Products p JOIN Brands b ON b.BrandId = p.BrandId
            WHERE {ListedCondition} AND p.ProductId = @id
            """, connection);
        command.Parameters.Add("@id", SqlDbType.Int).Value = productId;
        using var r = command.ExecuteReader();
        if (!r.Read())
            return null;
        return new ProductPage(ReadCatalogItem(r), r.GetString(12), r.GetString(13), r.GetString(14));
    }

    // --- Anyone: the origin card lookup ---

    /// <summary>
    /// The origin card facts for <paramref name="productCode"/>, or null when no product has it (FR-34). It
    /// deliberately skips <see cref="ListedCondition"/>: a Hidden product, or one whose brand isn't
    /// Approved, still has a card that shows the brand's real status (US06-P2). The code is matched as given;
    /// the database collation ignores case, and the caller only trims.
    /// </summary>
    public OriginCardFacts? FindOriginCard(string productCode)
    {
        using var connection = Open();
        using var command = new SqlCommand("""
            SELECT p.ProductCode, b.BrandName, b.Status, p.OriginTag, p.MadeIn, b.Region
            FROM Products p JOIN Brands b ON b.BrandId = p.BrandId
            WHERE p.ProductCode = @code
            """, connection);
        // VARCHAR like the computed ProductCode, so the lookup can seek its unique index.
        command.Parameters.Add("@code", SqlDbType.VarChar, 20).Value = productCode;
        using var r = command.ExecuteReader();
        if (!r.Read())
            return null;
        return new OriginCardFacts(r.GetString(0), r.GetString(1), Enum.Parse<BrandStatus>(r.GetString(2)),
            OriginTagText.Parse(r.GetString(3)), r.GetString(4), r.GetString(5));
    }

    private static IReadOnlyList<CatalogItem> ReadCatalog(SqlCommand command)
    {
        using var reader = command.ExecuteReader();
        var items = new List<CatalogItem>();
        while (reader.Read())
            items.Add(ReadCatalogItem(reader));
        return items;
    }

    private static CatalogItem ReadCatalogItem(SqlDataReader r) => new(
        r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetString(3), r.GetDecimal(4), r.GetInt32(5), r.GetString(6),
        OriginTagText.Parse(r.GetString(7)), r.GetString(8), r.GetInt32(9), r.GetString(10), r.GetDateTime(11));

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

    // --- Checkout and Cancel: inside the coordinator's transaction (ADR-0002) ---

    /// <summary>
    /// Locks every product in the Buyer's cart, in ProductId order, until the transaction ends. Checkout takes
    /// these before it reads the cart, the same order as CartItemRepository.Add, so the two can't deadlock.
    /// </summary>
    public static void LockForCart(SqlConnection connection, SqlTransaction transaction, int buyerUserId)
    {
        using var command = new SqlCommand("""
            SELECT p.ProductId FROM Products p WITH (UPDLOCK, ROWLOCK)
            WHERE p.ProductId IN (SELECT ProductId FROM CartItems WHERE BuyerUserId = @buyer)
            ORDER BY p.ProductId
            """, connection, transaction);
        command.Parameters.Add("@buyer", SqlDbType.Int).Value = buyerUserId;
        using var r = command.ExecuteReader();
        while (r.Read())
        {
            // Reading every row takes every lock.
        }
    }

    /// <summary>
    /// The SRS Section 5 guarded statement: takes <paramref name="quantity"/> from the stock only while that many
    /// remain. Returns false, changing nothing, when they don't.
    /// </summary>
    public static bool TakeStock(SqlConnection connection, SqlTransaction transaction, int productId, int quantity)
    {
        using var command = new SqlCommand(
            "UPDATE Products SET Stock = Stock - @qty WHERE ProductId = @id AND Stock >= @qty", connection, transaction);
        command.Parameters.Add("@qty", SqlDbType.Int).Value = quantity;
        command.Parameters.Add("@id", SqlDbType.Int).Value = productId;
        return command.ExecuteNonQuery() == 1;
    }

    /// <summary>The product's stock as the transaction sees it.</summary>
    public static int StockOf(SqlConnection connection, SqlTransaction transaction, int productId)
    {
        using var command = new SqlCommand("SELECT Stock FROM Products WHERE ProductId = @id", connection, transaction);
        command.Parameters.Add("@id", SqlDbType.Int).Value = productId;
        return (int)command.ExecuteScalar();
    }

    /// <summary>
    /// Adds each of the Order's item quantities back to its product's stock (FR-11, Cancel). It applies whatever
    /// the product's flags: stock is a count, and ListedCondition decides visibility separately.
    /// </summary>
    public static void ReturnStock(SqlConnection connection, SqlTransaction transaction, int orderId)
    {
        using var command = new SqlCommand("""
            UPDATE p SET Stock = p.Stock + oi.Quantity
            FROM Products p JOIN OrderItems oi ON oi.ProductId = p.ProductId
            WHERE oi.OrderId = @order
            """, connection, transaction);
        command.Parameters.Add("@order", SqlDbType.Int).Value = orderId;
        command.ExecuteNonQuery();
    }

    // --- Resolving a Rebrand report: inside ReportService's transaction (ADR-0002) ---

    /// <summary>
    /// Takes the product off the catalog as the Admin (FR-29) and leaves its Hidden flag alone (Section 5). Nothing in
    /// the app lifts it again. Returns false, changing nothing, when it was already Admin-suspended.
    /// </summary>
    public static bool Suspend(SqlConnection connection, SqlTransaction transaction, int productId)
    {
        using var command = new SqlCommand(
            "UPDATE Products SET IsSuspended = 1 WHERE ProductId = @id AND IsSuspended = 0", connection, transaction);
        command.Parameters.Add("@id", SqlDbType.Int).Value = productId;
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
        AddPrice(command, "@price", d.Price);
        command.Parameters.Add("@stock", SqlDbType.Int).Value = d.Stock;
        command.Parameters.Add("@description", SqlDbType.NVarChar).Value = d.Description;
        command.Parameters.Add("@image", SqlDbType.NVarChar).Value = d.ImagePath;
        command.Parameters.Add("@materials", SqlDbType.NVarChar).Value = d.Materials;
        command.Parameters.Add("@tag", SqlDbType.NVarChar).Value = OriginTagText.ToText(d.OriginTag);
        command.Parameters.Add("@madeIn", SqlDbType.NVarChar).Value = d.MadeIn;
    }

    private static void AddPrice(SqlCommand command, string name, decimal value)
    {
        var price = command.Parameters.Add(name, SqlDbType.Decimal);
        price.Precision = 10;
        price.Scale = 2;
        price.Value = value;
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
