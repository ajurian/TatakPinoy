using TatakPinoy.Models;
using TatakPinoy.Rules;
using TatakPinoy.SeedGenerator;

namespace TatakPinoy.Tests.Seed;

/// <summary>
/// Each rejection in the demo-seed spec, on a small valid inline seed set with one thing broken.
/// A fake hasher keeps these fast; the real one is covered in SeedCoverageTests.
/// </summary>
public class SeedValidationTests
{
    internal static HashedPassword FakeHash(string password) =>
        new(new byte[32], Guid.NewGuid().ToByteArray());

    private static Dictionary<string, string> ValidFiles() => new()
    {
        ["users.csv"] = """
            Email,FullName,Phone,Role,CreatedAt
            admin@tatakpinoy.test,Admin User,09170000000,Admin,2026-10-01T09:00
            habi@tatakpinoy.test,Liza Bautista,09170000001,Seller,2026-10-02T09:00
            rejected@tatakpinoy.test,Ramon Cruz,09170000002,Seller,2026-10-02T09:00
            pending@tatakpinoy.test,Pia Lopez,09170000003,Seller,2026-10-02T09:00
            buyer@tatakpinoy.test,Ana Reyes,09170000004,Buyer,2026-10-03T09:00
            """,
        ["brands.csv"] = """
            BrandName,SellerEmail,OwnerName,Province,Story,DtiBnNo,BirCorNo,Status,StatusReason,SubmittedAt,ReviewedAt,Reverification
            Habi Co.,habi@tatakpinoy.test,Liza Bautista,Benguet,Woven in Benguet.,DTI-1001,BIR-2001,Approved,,2026-10-02T10:00,2026-10-03T10:00,
            Kopya Shop,rejected@tatakpinoy.test,Ramon Cruz,Cebu,Resells.,DTI-1002,BIR-2002,Rejected,Proof image does not show the owner's name.,2026-10-02T10:00,2026-10-03T10:00,
            Bago Pa,pending@tatakpinoy.test,Pia Lopez,Laguna,New brand.,DTI-1003,BIR-2003,Pending,,2026-10-05T10:00,,
            """,
        ["products.csv"] = """
            ProductKey,BrandName,Name,Category,Price,Stock,Description,Materials,OriginTag,MadeIn,IsHidden,IsSuspended,CreatedAt
            habi-bag,Habi Co.,Inabel Tote,Bags & Accessories,850.00,10,A woven tote.,Cotton,PH-Made,Benguet,,,2026-10-04T09:00
            habi-scarf,Habi Co.,Travel Scarf,Fashion,499.50,5,A light scarf.,Cotton blend,PH-Designed,Vietnam,,,2026-10-04T09:00
            kopya-cap,Kopya Shop,Cap,Fashion,150.00,5,A cap.,Polyester,Disclosed Import,China,,,2026-10-04T09:00
            bago-soap,Bago Pa,Soap,Beauty,120.00,5,A soap.,Coconut oil,PH-Made,Laguna,,,2026-10-06T09:00
            """,
        ["orders.csv"] = """
            OrderKey,BuyerEmail,BrandName,ShipAddress,ShipProvince,PaymentMethod,Status,PlacedAt
            o1,buyer@tatakpinoy.test,Habi Co.,1 Session Road,Benguet,COD,Completed,2026-10-10T10:00
            o2,buyer@tatakpinoy.test,Habi Co.,2 Rizal St,Laguna,GCash,Shipped,2026-10-12T10:00
            """,
        ["order_items.csv"] = """
            OrderKey,ProductKey,Quantity,UnitPrice
            o1,habi-bag,1,
            o2,habi-scarf,2,450.00
            """,
        ["reviews.csv"] = """
            OrderKey,ProductKey,ProductRating,DeliveryRating,Text,SellerReply,CreatedAt
            o1,habi-bag,5,4,"Makapal ang tela at maayos ang tahi, sakto sa laptop ko.",Salamat po!,2026-10-20T10:00
            """,
        ["cart_items.csv"] = """
            BuyerEmail,ProductKey,Quantity
            buyer@tatakpinoy.test,bago-soap,1
            """,
        ["reports.csv"] = """
            ReporterEmail,BrandName,ProductKey,Note,Status,AdminAction,CreatedAt
            buyer@tatakpinoy.test,Kopya Shop,kopya-cap,Looks like a rebranded import.,Open,,2026-10-15T10:00
            """,
    };

    private static SeedResult Build(Dictionary<string, string> files) => SeedBuilder.Build(files, FakeHash);

    private static Dictionary<string, string> With(string file, string find, string replace)
    {
        var files = ValidFiles();
        Assert.Contains(find, files[file]);
        files[file] = files[file].Replace(find, replace);
        return files;
    }

    private static SeedError SingleError(SeedResult result, string file, string column)
    {
        Assert.False(result.Succeeded);
        Assert.Null(result.Data);
        return Assert.Single(result.Errors, e => e.File == file && e.Column == column);
    }

    [Fact]
    public void Valid_set_builds()
    {
        var result = Build(ValidFiles());

        Assert.Empty(result.Errors);
        Assert.True(result.Succeeded);
        Assert.Equal(5, result.Data!.Users.Count);
    }

    [Fact]
    public void Valid_set_derives_region_money_payment_and_history()
    {
        var data = Build(ValidFiles()).Data!;

        Assert.Equal("CAR", data.Brands.Single(b => b.BrandName == "Habi Co.").Region);

        var o1 = data.Orders[0];
        Assert.Equal(850.00m, o1.Subtotal);
        Assert.Equal(60m, o1.ShippingFee);           // CAR brand, Benguet delivery
        Assert.Equal(42.50m, o1.PlatformFee);
        Assert.Equal(910.00m, o1.Total);
        Assert.Equal(PaymentStatus.Paid, o1.PaymentStatus);   // COD, paid at Delivered
        Assert.Equal(
            [OrderStatus.Placed, OrderStatus.Packed, OrderStatus.Shipped, OrderStatus.Delivered, OrderStatus.Completed],
            data.History.Where(h => h.OrderId == o1.OrderId).Select(h => h.Status));

        var o2 = data.Orders[1];
        Assert.Equal(900.00m, o2.Subtotal);          // explicit UnitPrice 450.00 × 2
        Assert.Equal(90m, o2.ShippingFee);           // CAR brand, Laguna (IV-A) delivery
        Assert.Equal(PaymentStatus.Paid, o2.PaymentStatus);

        var review = Assert.Single(data.Reviews);
        Assert.Equal(o1.BuyerUserId, review.BuyerUserId);
        Assert.Equal(review.CreatedAt.AddDays(1), review.ReplyAt);
        Assert.Equal("TP-000001", data.Products[0].ProductCode);
        Assert.Equal("Images/products/seed-TP-000001.png", data.Products[0].ImagePath);
    }

    [Fact]
    public void Unknown_category_is_rejected()
    {
        var error = SingleError(Build(With("products.csv", "Bags & Accessories", "Accessories")), "products.csv", "Category");

        Assert.Equal(2, error.Row);
        Assert.Equal("Accessories", error.Value);
    }

    [Fact]
    public void Old_province_name_is_rejected()
    {
        var error = SingleError(Build(With("brands.csv", "Habi Co.,habi@tatakpinoy.test,Liza Bautista,Benguet",
            "Habi Co.,habi@tatakpinoy.test,Liza Bautista,Compostela Valley")), "brands.csv", "Province");

        Assert.Equal(2, error.Row);
        Assert.Equal("Compostela Valley", error.Value);
    }

    [Fact]
    public void Ph_designed_made_in_the_philippines_is_rejected()
    {
        var error = SingleError(Build(With("products.csv", "PH-Designed,Vietnam", "PH-Designed,Philippines")), "products.csv", "MadeIn");

        Assert.Equal(3, error.Row);
        Assert.Equal("Philippines", error.Value);
    }

    [Fact]
    public void Ph_made_with_a_country_is_rejected()
    {
        var error = SingleError(Build(With("products.csv", "PH-Made,Benguet", "PH-Made,Vietnam")), "products.csv", "MadeIn");

        Assert.Equal("Vietnam", error.Value);
    }

    [Fact]
    public void Review_on_a_non_completed_order_is_rejected()
    {
        var files = ValidFiles();
        files["reviews.csv"] += "\no2,habi-scarf,5,5,\"Magaan at malambot ang tela, bagay sa biyahe.\",,2026-10-20T10:00";

        var error = SingleError(Build(files), "reviews.csv", "OrderKey");

        Assert.Equal(3, error.Row);
        Assert.Equal("o2", error.Value);
    }

    [Fact]
    public void Padded_review_text_is_rejected_with_the_hint()
    {
        var error = SingleError(Build(With("reviews.csv",
            "\"Makapal ang tela at maayos ang tahi, sakto sa laptop ko.\"",
            "\"mabilis dumating, maayos packaging, salamat rider!\"")), "reviews.csv", "Text");

        Assert.Contains("Tell others about the fit, material or quality.", error.Message);
    }

    [Fact]
    public void Order_on_a_rejected_brand_is_rejected()
    {
        var files = ValidFiles();
        files["orders.csv"] += "\no3,buyer@tatakpinoy.test,Kopya Shop,3 Colon St,Cebu,COD,Placed,2026-10-12T10:00";
        files["order_items.csv"] += "\no3,kopya-cap,1,";

        var error = SingleError(Build(files), "orders.csv", "BrandName");

        Assert.Equal(4, error.Row);
        Assert.Equal("Kopya Shop", error.Value);
    }

    [Fact]
    public void Order_on_a_pending_brand_needs_reverification()
    {
        var files = ValidFiles();
        files["orders.csv"] += "\no3,buyer@tatakpinoy.test,Bago Pa,3 Rizal St,Laguna,COD,Placed,2026-10-12T10:00";
        files["order_items.csv"] += "\no3,bago-soap,1,";

        var error = SingleError(Build(files), "orders.csv", "BrandName");
        Assert.Equal("Bago Pa", error.Value);

        files["brands.csv"] = files["brands.csv"].Replace("Pending,,2026-10-05T10:00,,", "Pending,,2026-10-05T10:00,,yes");
        Assert.True(Build(files).Succeeded);
    }

    [Fact]
    public void All_errors_are_collected_before_stopping()
    {
        var files = With("products.csv", "Bags & Accessories", "Accessories");
        files["brands.csv"] = files["brands.csv"].Replace(",Benguet,Woven", ",Compostela Valley,Woven");

        var result = Build(files);

        Assert.False(result.Succeeded);
        Assert.Contains(result.Errors, e => e.Column == "Category");
        Assert.Contains(result.Errors, e => e.Column == "Province");
    }

    [Fact]
    public void Error_text_names_file_row_and_value()
    {
        var error = SingleError(Build(With("products.csv", "Bags & Accessories", "Accessories")), "products.csv", "Category");

        Assert.StartsWith("products.csv row 2, Category 'Accessories':", error.ToString());
    }

    [Fact]
    public void Second_admin_is_rejected()
    {
        var files = ValidFiles();
        files["users.csv"] += "\nadmin2@tatakpinoy.test,Second Admin,09170000009,Admin,2026-10-01T09:00";

        Assert.Single(Build(files).Errors, e => e.File == "users.csv" && e.Column == "Role");
    }

    [Fact]
    public void Rejected_brand_needs_a_reason()
    {
        var files = With("brands.csv", "Rejected,Proof image does not show the owner's name.,", "Rejected,,");

        SingleError(Build(files), "brands.csv", "StatusReason");
    }

    [Fact]
    public void Item_from_another_brand_is_rejected()
    {
        var files = With("order_items.csv", "o1,habi-bag,1,", "o1,habi-bag,1,\no1,kopya-cap,1,");

        SingleError(Build(files), "order_items.csv", "ProductKey");
    }

    [Fact]
    public void Text_longer_than_its_column_is_rejected()
    {
        var phone = new string('9', 21); // Users.Phone is NVARCHAR(20)
        var error = SingleError(Build(With("users.csv", "09170000004,Buyer", phone + ",Buyer")), "users.csv", "Phone");

        Assert.Equal(6, error.Row);
        Assert.Contains("20", error.Message);
    }

    [Fact]
    public void Text_exactly_at_its_column_length_is_accepted() =>
        Assert.True(Build(With("users.csv", "09170000004,Buyer", new string('9', 20) + ",Buyer")).Succeeded);

    [Fact]
    public void Over_long_review_text_is_rejected()
    {
        var files = ValidFiles();
        var longText = string.Join(" ", Enumerable.Repeat("Makapal ang tela at maayos ang tahi.", 60)); // over 2,000
        files["reviews.csv"] = files["reviews.csv"].Replace(
            "\"Makapal ang tela at maayos ang tahi, sakto sa laptop ko.\"", $"\"{longText}\"");

        SingleError(Build(files), "reviews.csv", "Text");
    }

    [Fact]
    public void Missing_review_rating_is_reported_against_the_rating_column()
    {
        var error = SingleError(Build(With("reviews.csv", "o1,habi-bag,5,4,", "o1,habi-bag,5,,")),
            "reviews.csv", "ProductRating");

        Assert.Contains(ReviewQualityCheck.RateBothHint, error.Message);
    }

    [Fact]
    public void Second_cart_line_for_one_buyer_and_product_is_rejected()
    {
        var error = SingleError(Build(With("cart_items.csv", "buyer@tatakpinoy.test,bago-soap,1",
            "buyer@tatakpinoy.test,bago-soap,1\nbuyer@tatakpinoy.test,bago-soap,2")), "cart_items.csv", "ProductKey");

        Assert.Equal(3, error.Row);
        Assert.Contains("buyer@tatakpinoy.test", error.Message);
        Assert.Contains("bago-soap", error.Message);
    }

    [Fact]
    public void Missing_file_is_an_error()
    {
        var files = ValidFiles();
        files.Remove("reports.csv");

        Assert.Contains(Build(files).Errors, e => e.File == "reports.csv");
    }
}
