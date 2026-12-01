using Microsoft.Data.SqlClient;

namespace TatakPinoy.Tests.Data;

/// <summary>
/// Checks schema.sql against SRS Section 9 using raw parameterized SQL (there are no repositories
/// yet). Each test inserts its own rows with unique emails and asserts only on those (ADR-0005).
/// </summary>
[Collection("Database")]
public sealed class SchemaTests(DatabaseFixture db)
{
    private const int CheckViolation = 547;     // CHECK and FOREIGN KEY conflicts
    private const int UniqueViolation = 2627;   // UNIQUE / PRIMARY KEY constraint
    private const int UniqueIndexViolation = 2601;  // UNIQUE index

    // --- Tables and columns (SRS Section 9, in order) ---

    public static TheoryData<string, string[]> Section9Tables() => new()
    {
        { "Users", ["UserId", "FullName", "Email", "PasswordHash", "Salt", "Phone", "Role", "CreatedAt"] },
        { "Brands", ["BrandId", "SellerUserId", "BrandName", "OwnerName", "Province", "Region", "Story", "LogoPath",
                     "DtiBnNo", "BirCorNo", "ProofImagePath", "OwnerIdImagePath", "Status", "StatusReason",
                     "SubmittedAt", "ReviewedAt"] },
        { "Products", ["ProductId", "BrandId", "ProductCode", "Name", "Category", "Price", "Stock", "Description",
                       "ImagePath", "Materials", "OriginTag", "MadeIn", "IsHidden", "IsSuspended", "CreatedAt"] },
        { "CartItems", ["CartItemId", "BuyerUserId", "ProductId", "Quantity"] },
        { "Orders", ["OrderId", "BuyerUserId", "BrandId", "ShipAddress", "ShipProvince", "PaymentMethod",
                     "PaymentStatus", "Status", "Subtotal", "ShippingFee", "PlatformFee", "Total", "PlacedAt"] },
        { "OrderItems", ["OrderItemId", "OrderId", "ProductId", "Quantity", "UnitPrice"] },
        { "OrderStatusHistory", ["HistoryId", "OrderId", "Status", "ChangedAt"] },
        { "Reviews", ["ReviewId", "OrderItemId", "ProductId", "BuyerUserId", "ProductRating", "DeliveryRating",
                      "Text", "SellerReply", "ReplyAt", "CreatedAt"] },
        { "Reports", ["ReportId", "ReporterUserId", "BrandId", "ProductId", "Note", "Status", "AdminAction",
                      "CreatedAt", "ResolvedAt"] },
    };

    [Theory]
    [MemberData(nameof(Section9Tables))]
    public void Table_has_the_section_9_columns_in_order(string table, string[] columns)
    {
        var actual = QueryStrings(
            "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @t ORDER BY ORDINAL_POSITION",
            ("@t", table));

        Assert.Equal(columns, actual);
    }

    [Fact]
    public void Exactly_nine_tables() =>
        Assert.Equal(9, QueryScalar<int>("SELECT COUNT(*) FROM sys.tables"));

    [Fact]
    public void Ids_are_identity_money_is_decimal_and_dates_are_datetime2()
    {
        Assert.Equal(9, QueryScalar<int>("""
            SELECT COUNT(*) FROM sys.identity_columns ic
            JOIN sys.tables t ON t.object_id = ic.object_id
            WHERE t.is_ms_shipped = 0
            """));
        Assert.Empty(QueryStrings("""
            SELECT TABLE_NAME + '.' + COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS
            WHERE COLUMN_NAME IN ('Price', 'UnitPrice', 'Subtotal', 'ShippingFee', 'PlatformFee', 'Total')
              AND NOT (DATA_TYPE = 'decimal' AND NUMERIC_PRECISION = 10 AND NUMERIC_SCALE = 2)
            """));
        Assert.Empty(QueryStrings("""
            SELECT TABLE_NAME + '.' + COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS
            WHERE (COLUMN_NAME LIKE '%At') AND DATA_TYPE <> 'datetime2'
            """));
    }

    [Theory]
    [InlineData("PasswordHash", 32)]
    [InlineData("Salt", 16)]
    public void Password_columns_are_fixed_size_varbinary(string column, int length)
    {
        var (type, max) = QueryRow(
            "SELECT DATA_TYPE, CHARACTER_MAXIMUM_LENGTH FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Users' AND COLUMN_NAME = @c",
            r => (r.GetString(0), r.GetInt32(1)), ("@c", column));

        Assert.Equal("varbinary", type);
        Assert.Equal(length, max);
    }

    // --- Listed-value CHECK constraints ---

    public static TheoryData<string, string[]> ListedValueChecks() => new()
    {
        { "CK_Users_Role", ["Buyer", "Seller", "Admin"] },
        { "CK_Brands_Status", ["Pending", "Approved", "Rejected", "Suspended"] },
        { "CK_Products_OriginTag", ["PH-Made", "PH-Designed", "Disclosed Import"] },
        { "CK_Orders_PaymentMethod", ["COD", "GCash", "Card"] },
        { "CK_Orders_PaymentStatus", ["Unpaid", "Paid"] },
        { "CK_Orders_Status", ["Placed", "Packed", "Shipped", "Delivered", "Completed", "Cancelled"] },
        { "CK_OrderStatusHistory_Status", ["Placed", "Packed", "Shipped", "Delivered", "Completed", "Cancelled"] },
        { "CK_Reports_Status", ["Open", "Dismissed", "Actioned"] },
        { "CK_Reports_AdminAction", ["SuspendProduct", "SuspendBrand"] },
    };

    [Theory]
    [MemberData(nameof(ListedValueChecks))]
    public void Check_constraint_lists_exactly_the_srs_values(string constraint, string[] values)
    {
        var definition = QueryScalar<string>("SELECT definition FROM sys.check_constraints WHERE name = @n", ("@n", constraint));

        foreach (var value in values)
            Assert.Contains($"N'{value}'", definition);
        Assert.Equal(values.Length, definition.Split("N'").Length - 1);
    }

    [Fact]
    public void Listed_value_is_accepted()
    {
        var seller = InsertUser("Seller");

        var brandId = InsertBrand(seller, "Approved");

        Assert.True(brandId > 0);
    }

    [Fact]
    public void Unlisted_brand_status_is_refused()
    {
        var seller = InsertUser("Seller");

        AssertFails(CheckViolation, () => InsertBrand(seller, "Verified"));
    }

    [Fact]
    public void Origin_tag_spelling_is_enforced()
    {
        var brand = InsertBrand(InsertUser("Seller"), "Approved");

        AssertFails(CheckViolation, () => InsertProduct(brand, originTag: "PH Made"));
    }

    [Theory]
    [InlineData(0, 3)]
    [InlineData(6, 3)]
    [InlineData(5, 0)]
    [InlineData(5, 6)]
    public void Ratings_outside_1_to_5_are_refused(int productRating, int deliveryRating)
    {
        var (orderItemId, productId, buyerId) = InsertOrderItem();

        AssertFails(CheckViolation, () => InsertReview(orderItemId, productId, buyerId, productRating, deliveryRating));
    }

    // --- Product code ---

    [Fact]
    public void Product_code_is_computed_from_the_id()
    {
        var brand = InsertBrand(InsertUser("Seller"), "Approved");
        using var conn = db.Open();
        Exec(conn, """
            SET IDENTITY_INSERT Products ON;
            INSERT INTO Products (ProductId, BrandId, Name, Category, Price, Stock, Description, ImagePath, Materials, OriginTag, MadeIn)
            VALUES (123, @b, N'Code test', N'Fashion', 100, 1, N'd', N'Images/products/x.png', N'cotton', N'PH-Made', N'Benguet');
            SET IDENTITY_INSERT Products OFF;
            """, ("@b", brand));

        Assert.Equal("TP-000123", QueryScalar<string>("SELECT ProductCode FROM Products WHERE ProductId = 123"));
    }

    // --- Uniqueness ---

    [Fact]
    public void Second_brand_for_one_seller_is_refused()
    {
        var seller = InsertUser("Seller");
        InsertBrand(seller, "Pending");

        AssertFails(UniqueViolation, () => InsertBrand(seller, "Pending"));
    }

    [Fact]
    public void Second_review_of_one_order_item_is_refused()
    {
        var (orderItemId, productId, buyerId) = InsertOrderItem();
        InsertReview(orderItemId, productId, buyerId, 5, 5);

        AssertFails(UniqueViolation, () => InsertReview(orderItemId, productId, buyerId, 4, 4));
    }

    [Fact]
    public void Duplicate_email_is_refused()
    {
        var email = UniqueEmail();
        InsertUser("Buyer", email);

        AssertFails(UniqueViolation, () => InsertUser("Buyer", email));
    }

    [Fact]
    public void Second_cart_line_for_one_product_is_refused()
    {
        var buyer = InsertUser("Buyer");
        var product = InsertProduct(InsertBrand(InsertUser("Seller"), "Approved"));
        InsertCartItem(buyer, product);

        AssertFails(UniqueIndexViolation, () => InsertCartItem(buyer, product));
    }

    [Fact]
    public void Same_product_in_two_buyers_carts_is_accepted()
    {
        var product = InsertProduct(InsertBrand(InsertUser("Seller"), "Approved"));
        InsertCartItem(InsertUser("Buyer"), product);

        Assert.True(InsertCartItem(InsertUser("Buyer"), product) > 0);
    }

    // --- Stock and quantities ---

    [Fact]
    public void Negative_stock_is_refused_and_stock_is_unchanged()
    {
        var product = InsertProduct(InsertBrand(InsertUser("Seller"), "Approved"), stock: 2);

        AssertFails(CheckViolation, () =>
        {
            using var conn = db.Open();
            Exec(conn, "UPDATE Products SET Stock = Stock - 3 WHERE ProductId = @p", ("@p", product));
        });
        Assert.Equal(2, QueryScalar<int>("SELECT Stock FROM Products WHERE ProductId = @p", ("@p", product)));
    }

    [Fact]
    public void Zero_price_is_refused()
    {
        var brand = InsertBrand(InsertUser("Seller"), "Approved");

        AssertFails(CheckViolation, () => InsertProduct(brand, price: 0m));
    }

    // --- Helpers ---

    private static string UniqueEmail() => $"schema-{Guid.NewGuid():N}@tatakpinoy.test";

    private int InsertUser(string role, string? email = null) => Insert("""
        INSERT INTO Users (FullName, Email, PasswordHash, Salt, Phone, Role)
        OUTPUT INSERTED.UserId
        VALUES (N'Schema Test', @e, 0x00, 0x00, N'09170000000', @r)
        """, ("@e", email ?? UniqueEmail()), ("@r", role));

    private int InsertBrand(int sellerUserId, string status) => Insert("""
        INSERT INTO Brands (SellerUserId, BrandName, OwnerName, Province, Region, Story, DtiBnNo, BirCorNo,
                            ProofImagePath, OwnerIdImagePath, Status, SubmittedAt)
        OUTPUT INSERTED.BrandId
        VALUES (@s, N'Schema Brand', N'Owner', N'Benguet', N'CAR', N'Story', N'DTI-1', N'BIR-1',
                N'Images/proofs/p.png', N'Images/ids/i.png', @st, SYSDATETIME())
        """, ("@s", sellerUserId), ("@st", status));

    private int InsertProduct(int brandId, string originTag = "PH-Made", int stock = 5, decimal price = 100m) => Insert("""
        INSERT INTO Products (BrandId, Name, Category, Price, Stock, Description, ImagePath, Materials, OriginTag, MadeIn)
        OUTPUT INSERTED.ProductId
        VALUES (@b, N'Schema Product', N'Fashion', @price, @stock, N'Desc', N'Images/products/x.png', N'cotton', @o, N'Benguet')
        """, ("@b", brandId), ("@price", price), ("@stock", stock), ("@o", originTag));

    private int InsertCartItem(int buyerUserId, int productId) => Insert("""
        INSERT INTO CartItems (BuyerUserId, ProductId, Quantity)
        OUTPUT INSERTED.CartItemId
        VALUES (@u, @p, 1)
        """, ("@u", buyerUserId), ("@p", productId));

    private (int OrderItemId, int ProductId, int BuyerId) InsertOrderItem()
    {
        var buyer = InsertUser("Buyer");
        var brand = InsertBrand(InsertUser("Seller"), "Approved");
        var product = InsertProduct(brand);
        var order = Insert("""
            INSERT INTO Orders (BuyerUserId, BrandId, ShipAddress, ShipProvince, PaymentMethod, PaymentStatus, Status,
                                Subtotal, ShippingFee, PlatformFee, Total, PlacedAt)
            OUTPUT INSERTED.OrderId
            VALUES (@u, @b, N'1 Street', N'Benguet', N'COD', N'Paid', N'Completed', 100, 60, 5, 160, SYSDATETIME())
            """, ("@u", buyer), ("@b", brand));
        var item = Insert("""
            INSERT INTO OrderItems (OrderId, ProductId, Quantity, UnitPrice)
            OUTPUT INSERTED.OrderItemId
            VALUES (@o, @p, 1, 100)
            """, ("@o", order), ("@p", product));
        return (item, product, buyer);
    }

    private int InsertReview(int orderItemId, int productId, int buyerId, int productRating, int deliveryRating) => Insert("""
        INSERT INTO Reviews (OrderItemId, ProductId, BuyerUserId, ProductRating, DeliveryRating, Text, CreatedAt)
        OUTPUT INSERTED.ReviewId
        VALUES (@oi, @p, @u, @pr, @dr, N'Makapal ang tela at maayos ang tahi nito.', SYSDATETIME())
        """, ("@oi", orderItemId), ("@p", productId), ("@u", buyerId), ("@pr", productRating), ("@dr", deliveryRating));

    private int Insert(string sql, params (string Name, object Value)[] parameters) => QueryScalar<int>(sql, parameters);

    private T QueryScalar<T>(string sql, params (string Name, object Value)[] parameters)
    {
        using var conn = db.Open();
        using var cmd = Command(conn, sql, parameters);
        return (T)cmd.ExecuteScalar()!;
    }

    private List<string> QueryStrings(string sql, params (string Name, object Value)[] parameters)
    {
        using var conn = db.Open();
        using var cmd = Command(conn, sql, parameters);
        using var reader = cmd.ExecuteReader();
        var list = new List<string>();
        while (reader.Read())
            list.Add(reader.GetString(0));
        return list;
    }

    private T QueryRow<T>(string sql, Func<SqlDataReader, T> map, params (string Name, object Value)[] parameters)
    {
        using var conn = db.Open();
        using var cmd = Command(conn, sql, parameters);
        using var reader = cmd.ExecuteReader();
        Assert.True(reader.Read());
        return map(reader);
    }

    private static void Exec(SqlConnection conn, string sql, params (string Name, object Value)[] parameters)
    {
        using var cmd = Command(conn, sql, parameters);
        cmd.ExecuteNonQuery();
    }

    private static SqlCommand Command(SqlConnection conn, string sql, (string Name, object Value)[] parameters)
    {
        var cmd = new SqlCommand(sql, conn);
        foreach (var (name, value) in parameters)
            cmd.Parameters.AddWithValue(name, value);
        return cmd;
    }

    private static void AssertFails(int sqlErrorNumber, Action action)
    {
        var ex = Assert.Throws<SqlException>(action);
        Assert.Equal(sqlErrorNumber, ex.Number);
    }

    private static void AssertFails(int sqlErrorNumber, Func<int> action) => AssertFails(sqlErrorNumber, () => { action(); });
}
