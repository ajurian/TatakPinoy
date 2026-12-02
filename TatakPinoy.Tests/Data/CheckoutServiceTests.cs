using Microsoft.Data.SqlClient;
using TatakPinoy.Data;
using TatakPinoy.Models;
using TatakPinoy.Rules;
using static TatakPinoy.Tests.Data.ProductTestData;

namespace TatakPinoy.Tests.Data;

/// <summary>
/// CheckoutService.PlaceOrder against TatakPinoy_Test (checkout spec, design §2, NFR-07): one transaction that
/// takes the stock, creates one Order per Brand with its items and first history row, and empties the cart, or
/// saves nothing. Each test makes its own Buyer, Brands and products.
/// </summary>
[Collection("Database")]
public sealed class CheckoutServiceTests(DatabaseFixture db)
{
    private static readonly DateTime Now = new(2026, 12, 1, 15, 30, 0);

    private readonly CheckoutService _checkout = new(db.ConnectionString);
    private string Cs => db.ConnectionString;

    private int Product(int brand, string name, decimal price = 100m, int stock = 10, bool hidden = false) =>
        NewProduct(Cs, brand, Draft with { Name = name, Price = price, Stock = stock }, hidden: hidden);

    private void AddToCart(int buyer, int product, int quantity) =>
        Execute(Cs, "INSERT INTO CartItems (BuyerUserId, ProductId, Quantity) VALUES (@b, @p, @q)",
            ("@b", buyer), ("@p", product), ("@q", quantity));

    private PlaceOrderResult Place(int buyer, PaymentMethod method = PaymentMethod.COD, string address = "12 Session Road",
                                   string province = "Benguet") =>
        _checkout.PlaceOrder(buyer, address, province, method, Now);

    private int StockOf(int product) => Scalar<int>(Cs, "SELECT Stock FROM Products WHERE ProductId = @p", ("@p", product));

    private int CartCount(int buyer) =>
        Scalar<int>(Cs, "SELECT COUNT(*) FROM CartItems WHERE BuyerUserId = @b", ("@b", buyer));

    // Everything one Checkout could touch for this Buyer and these products, to compare before and after.
    private string Snapshot(int buyer, params int[] products)
    {
        var stock = string.Join(",", products.Select(StockOf));
        var orders = Scalar<int>(Cs, "SELECT COUNT(*) FROM Orders WHERE BuyerUserId = @b", ("@b", buyer));
        var items = Scalar<int>(Cs, """
            SELECT COUNT(*) FROM OrderItems oi JOIN Orders o ON o.OrderId = oi.OrderId WHERE o.BuyerUserId = @b
            """, ("@b", buyer));
        var history = Scalar<int>(Cs, """
            SELECT COUNT(*) FROM OrderStatusHistory h JOIN Orders o ON o.OrderId = h.OrderId WHERE o.BuyerUserId = @b
            """, ("@b", buyer));
        var cart = string.Join(",", Rows(Cs, "SELECT ProductId, Quantity FROM CartItems WHERE BuyerUserId = @b ORDER BY CartItemId",
            r => $"{r.GetInt32(0)}x{r.GetInt32(1)}", ("@b", buyer)));
        return $"stock {stock}; orders {orders}; items {items}; history {history}; cart {cart}";
    }

    private static List<T> Rows<T>(string cs, string sql, Func<SqlDataReader, T> map, params (string, object)[] parameters)
    {
        using var connection = new SqlConnection(cs);
        connection.Open();
        using var command = new SqlCommand(sql, connection);
        foreach (var (name, value) in parameters)
            command.Parameters.AddWithValue(name, value);
        using var r = command.ExecuteReader();
        var list = new List<T>();
        while (r.Read())
            list.Add(map(r));
        return list;
    }

    private Order StoredOrder(int orderId) => Rows(Cs, """
        SELECT BrandId, ShipAddress, ShipProvince, PaymentMethod, PaymentStatus, Status,
               Subtotal, ShippingFee, PlatformFee, Total, PlacedAt
        FROM Orders WHERE OrderId = @o
        """, r => new Order
    {
        OrderId = orderId, BrandId = r.GetInt32(0), ShipAddress = r.GetString(1), ShipProvince = r.GetString(2),
        PaymentMethod = Enum.Parse<PaymentMethod>(r.GetString(3)), PaymentStatus = Enum.Parse<PaymentStatus>(r.GetString(4)),
        Status = Enum.Parse<OrderStatus>(r.GetString(5)), Subtotal = r.GetDecimal(6), ShippingFee = r.GetDecimal(7),
        PlatformFee = r.GetDecimal(8), Total = r.GetDecimal(9), PlacedAt = r.GetDateTime(10),
    }, ("@o", orderId)).Single();

    // --- Placed ---

    [Fact]
    public void Two_brands_become_two_orders_in_cart_order_taking_the_stock_and_emptying_the_cart()
    {
        var buyer = NewBuyer(Cs);
        var habi = NewBrand(Cs, brandName: "Habi Co.");
        var luntian = NewBrand(Cs, brandName: "Luntian");
        var throwId = Product(habi, "Inabel Throw", 1200m, stock: 5);
        var bowl = Product(luntian, "Coco Bowl", 1430m, stock: 4);
        var tote = Product(habi, "Abaca Tote", 300m, stock: 6);
        AddToCart(buyer, throwId, 2);
        AddToCart(buyer, bowl, 1);
        AddToCart(buyer, tote, 3);

        var placed = Assert.IsType<PlaceOrderResult.Placed>(Place(buyer));

        Assert.Equal(["Habi Co.", "Luntian"], placed.Orders.Select(o => o.BrandName));
        Assert.Equal([habi, luntian], placed.Orders.Select(o => StoredOrder(o.OrderId).BrandId));
        Assert.Equal([3, 3, 3], new[] { throwId, bowl, tote }.Select(StockOf));
        Assert.Equal(0, CartCount(buyer));
        foreach (var order in placed.Orders)
        {
            Assert.Equal(Now, StoredOrder(order.OrderId).PlacedAt);
            var history = new OrderStatusHistoryRepository(Cs).ListForOrder(order.OrderId);
            var entry = Assert.Single(history);
            Assert.Equal((OrderStatus.Placed, Now), (entry.Status, entry.ChangedAt));
        }
        Assert.Equal([("Inabel Throw", 2, 1200m), ("Abaca Tote", 3, 300m)],
            new OrderItemRepository(Cs).ListForOrder(placed.Orders[0].OrderId)
                .Select(l => (l.ProductName, l.Quantity, l.UnitPrice)));
    }

    [Theory]
    [InlineData(PaymentMethod.COD, PaymentStatus.Unpaid)]
    [InlineData(PaymentMethod.GCash, PaymentStatus.Paid)]
    [InlineData(PaymentMethod.Card, PaymentStatus.Paid)]
    public void Payment_status_follows_the_method(PaymentMethod method, PaymentStatus expected)
    {
        var buyer = NewBuyer(Cs);
        AddToCart(buyer, Product(NewBrand(Cs), "Banig Mat"), 1);

        var placed = Assert.IsType<PlaceOrderResult.Placed>(Place(buyer, method));

        var order = Assert.Single(placed.Orders);
        Assert.Equal(expected, order.Payment);
        var stored = StoredOrder(order.OrderId);
        Assert.Equal((method, expected, OrderStatus.Placed), (stored.PaymentMethod, stored.PaymentStatus, stored.Status));
    }

    [Fact]
    public void Stored_money_equals_the_quote_and_Placed_returns_it()
    {
        var buyer = NewBuyer(Cs);
        var lala = NewBrand(Cs, brandName: "Lala");
        var luntian = NewBrand(Cs, brandName: "Luntian");
        AddToCart(buyer, Product(lala, "Banig Mat", 250m), 2);
        AddToCart(buyer, Product(lala, "Asin Tibuok", 99.50m), 1);
        AddToCart(buyer, Product(luntian, "Coco Bowl", 1430m), 1);
        var quote = CheckoutQuote.For(new CartItemRepository(Cs).ListForBuyer(buyer), "Benguet");

        var placed = Assert.IsType<PlaceOrderResult.Placed>(Place(buyer, PaymentMethod.GCash));

        for (var i = 0; i < 2; i++)
        {
            var money = quote.Orders[i].Money!;
            var stored = StoredOrder(placed.Orders[i].OrderId);
            Assert.Equal((money.ItemSubtotal, money.ShippingFee, money.PlatformFee, money.OrderTotal),
                (stored.Subtotal, stored.ShippingFee, stored.PlatformFee, stored.Total));
            Assert.Equal(money.OrderTotal, placed.Orders[i].OrderTotal);
        }
        Assert.Equal((599.50m, 60m, 29.98m, 659.50m), (quote.Orders[0].Money!.ItemSubtotal,
            quote.Orders[0].Money!.ShippingFee, quote.Orders[0].Money!.PlatformFee, quote.Orders[0].Money!.OrderTotal));
        Assert.Equal(quote.CheckoutTotal, placed.CheckoutTotal);
        Assert.Equal(2149.50m, placed.CheckoutTotal);
    }

    // US-04 criterion 5, stored: a Benguet and a Davao del Sur brand delivered to Benguet (FR-36).
    [Fact]
    public void Each_order_stores_its_zone_fee_and_keeps_it_when_the_brand_moves()
    {
        var buyer = NewBuyer(Cs);
        var habi = NewBrand(Cs, brandName: "Habi Co.");
        var kalinaw = NewBrand(Cs, brandName: "Kalinaw Botanicals", province: "Davao del Sur");
        AddToCart(buyer, Product(habi, "Inabel Throw", 1200m), 1);
        AddToCart(buyer, Product(kalinaw, "Calendula Serum", 1430m), 1);

        var placed = Assert.IsType<PlaceOrderResult.Placed>(Place(buyer));

        Assert.Equal([1260m, 1560m], placed.Orders.Select(o => o.OrderTotal));
        Assert.Equal(2820m, placed.CheckoutTotal);
        Assert.Equal([60m, 130m], placed.Orders.Select(o => StoredOrder(o.OrderId).ShippingFee));

        var brands = new BrandRepository(Cs);
        var moved = BrandRepository.ProfileOf(brands.FindById(habi)!) with { Province = "Davao del Sur" };
        Assert.True(brands.Update(habi, BrandStatus.Approved, moved, new BrandSave(BrandStatus.Pending, true), Now));
        Assert.Equal("XI", brands.FindById(habi)!.Region);
        Assert.Equal((60m, 1260m), (StoredOrder(placed.Orders[0].OrderId).ShippingFee, StoredOrder(placed.Orders[0].OrderId).Total));
    }

    [Fact]
    public void An_order_item_stores_the_current_price_after_a_price_change()
    {
        var buyer = NewBuyer(Cs);
        var product = Product(NewBrand(Cs), "Inabel Throw", 1200m);
        AddToCart(buyer, product, 1);
        Execute(Cs, "UPDATE Products SET Price = 1250 WHERE ProductId = @p", ("@p", product));

        var placed = Assert.IsType<PlaceOrderResult.Placed>(Place(buyer));

        Assert.Equal(1250m, new OrderItemRepository(Cs).ListForOrder(placed.Orders[0].OrderId).Single().UnitPrice);
        Assert.Equal(1310m, placed.Orders[0].OrderTotal);
    }

    [Fact]
    public void The_address_is_stored_trimmed()
    {
        var buyer = NewBuyer(Cs);
        AddToCart(buyer, Product(NewBrand(Cs), "Banig Mat"), 1);

        var placed = Assert.IsType<PlaceOrderResult.Placed>(Place(buyer, address: "  12 Session Road \r\n"));

        Assert.Equal("12 Session Road", StoredOrder(placed.Orders[0].OrderId).ShipAddress);
    }

    // --- Blocked and Short save nothing ---

    [Fact]
    public void Unlisted_items_return_Blocked_naming_them_in_cart_order_and_nothing_changes()
    {
        var buyer = NewBuyer(Cs);
        var fine = Product(NewBrand(Cs), "Inabel Throw");
        var suspendedBrandItem = Product(NewBrand(Cs, BrandStatus.Suspended), "Abaca Tote");
        var hidden = Product(NewBrand(Cs), "Coco Bowl", hidden: true);
        AddToCart(buyer, fine, 1);
        AddToCart(buyer, suspendedBrandItem, 1);
        AddToCart(buyer, hidden, 1);
        var before = Snapshot(buyer, fine, suspendedBrandItem, hidden);

        var result = Place(buyer);

        var blocked = Assert.IsType<PlaceOrderResult.Blocked>(result);
        Assert.Equal(["Abaca Tote", "Coco Bowl"], blocked.ProductNames);
        Assert.Equal(before, Snapshot(buyer, fine, suspendedBrandItem, hidden));
    }

    [Fact]
    public void A_short_item_returns_Short_with_the_count_left_and_nothing_changes()
    {
        var buyer = NewBuyer(Cs);
        var barong = Product(NewBrand(Cs), "Piña Barong", stock: 5);
        AddToCart(buyer, barong, 5);
        SetStock(Cs, barong, 3);
        var before = Snapshot(buyer, barong);

        Assert.Equal(new PlaceOrderResult.Short("Piña Barong", 3), Place(buyer));
        Assert.Equal(before, Snapshot(buyer, barong));
    }

    [Fact]
    public void A_short_second_item_leaves_the_first_items_stock_unchanged()
    {
        var buyer = NewBuyer(Cs);
        var brand = NewBrand(Cs);
        var first = Product(brand, "Inabel Throw", stock: 10);
        var second = Product(brand, "Piña Barong", stock: 5);
        AddToCart(buyer, first, 2);
        AddToCart(buyer, second, 5);
        SetStock(Cs, second, 1);
        var before = Snapshot(buyer, first, second);

        Assert.Equal(new PlaceOrderResult.Short("Piña Barong", 1), Place(buyer));
        Assert.Equal(10, StockOf(first));
        Assert.Equal(before, Snapshot(buyer, first, second));
    }

    [Fact]
    public void A_sold_out_item_returns_Short_with_zero_left()
    {
        var buyer = NewBuyer(Cs);
        var bowl = Product(NewBrand(Cs), "Coco Bowl", stock: 2);
        AddToCart(buyer, bowl, 2);
        SetStock(Cs, bowl, 0);

        Assert.Equal(new PlaceOrderResult.Short("Coco Bowl", 0), Place(buyer));
    }

    // --- NFR-07: a fault at the last write saves nothing ---

    [Fact]
    public void A_fault_after_the_stock_was_taken_rolls_everything_back()
    {
        var buyer = NewBuyer(Cs);
        var habi = NewBrand(Cs);
        var first = Product(habi, "Inabel Throw", stock: 5);
        var second = Product(NewBrand(Cs), "Coco Bowl", stock: 5);
        AddToCart(buyer, first, 2);
        AddToCart(buyer, second, 1);
        var before = Snapshot(buyer, first, second);
        var trigger = $"TR_Test_FailCartDelete_{Guid.NewGuid():N}";
        // The Buyer's id is an int from the database, so formatting it into the DDL is safe.
        Execute(Cs, $"""
            CREATE TRIGGER {trigger} ON CartItems AFTER DELETE AS
            IF EXISTS (SELECT 1 FROM deleted WHERE BuyerUserId = {buyer})
                THROW 50001, N'Forced fault for the rollback test.', 1;
            """);
        try
        {
            Assert.Throws<SqlException>(() => Place(buyer));
        }
        finally
        {
            Execute(Cs, $"DROP TRIGGER {trigger}");
        }

        Assert.Equal(before, Snapshot(buyer, first, second));
    }

    // --- Backstops: a form bug, never a user mistake ---

    [Fact]
    public void An_empty_cart_throws()
    {
        Assert.Throws<InvalidOperationException>(() => Place(NewBuyer(Cs)));
    }

    private const string TooLong = "<201 characters>";

    [Theory]
    [InlineData("   ", "Benguet")]
    [InlineData(TooLong, "Benguet")]
    [InlineData("12 Session Road", "Atlantis")]
    [InlineData("12 Session Road", "")]
    public void A_bad_address_or_province_throws_before_any_write(string address, string province)
    {
        var buyer = NewBuyer(Cs);
        var product = Product(NewBrand(Cs), "Banig Mat", stock: 5);
        AddToCart(buyer, product, 1);
        var before = Snapshot(buyer, product);
        if (address == TooLong)
            address = new string('x', FieldLimits.ShipAddress + 1);

        Assert.Throws<ArgumentException>(() => Place(buyer, address: address, province: province));
        Assert.Equal(before, Snapshot(buyer, product));
    }
}
