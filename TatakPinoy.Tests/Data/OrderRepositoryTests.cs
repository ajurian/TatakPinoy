using Microsoft.Data.SqlClient;
using TatakPinoy.Data;
using TatakPinoy.Models;
using TatakPinoy.Rules;
using static TatakPinoy.Tests.Data.ProductTestData;

namespace TatakPinoy.Tests.Data;

/// <summary>
/// OrderRepository, OrderItemRepository and OrderStatusHistoryRepository against TatakPinoy_Test: the writes
/// CheckoutService and OrderStatusService make inside their transaction, the lists My Orders and the
/// Seller's Orders tab read, and the Dashboard tab's totals.
/// </summary>
[Collection("Database")]
public sealed class OrderRepositoryTests(DatabaseFixture db)
{
    private static readonly DateTime Placed = new(2026, 12, 1, 14, 5, 0);

    private readonly OrderRepository _orders = new(db.ConnectionString);

    private static Order NewOrder(int buyer, int brand, DateTime? placedAt = null) => new()
    {
        BuyerUserId = buyer,
        BrandId = brand,
        ShipAddress = "12 Session Road",
        ShipProvince = "Benguet",
        PaymentMethod = PaymentMethod.GCash,
        PaymentStatus = PaymentStatus.Paid,
        Status = OrderStatus.Placed,
        Subtotal = 599.50m,
        ShippingFee = 60m,
        PlatformFee = 29.98m,
        Total = 659.50m,
        PlacedAt = placedAt ?? Placed,
    };

    // Runs one write in its own committed transaction, as a coordinator would.
    private T InTransaction<T>(Func<SqlConnection, SqlTransaction, T> write)
    {
        using var connection = db.Open();
        using var transaction = connection.BeginTransaction();
        var result = write(connection, transaction);
        transaction.Commit();
        return result;
    }

    private void InTransaction(Action<SqlConnection, SqlTransaction> write) =>
        InTransaction((c, t) => { write(c, t); return 0; });

    private int Insert(Order order) => InTransaction((c, t) => OrderRepository.Insert(c, t, order));

    // --- OrderRepository.Insert ---

    [Fact]
    public void Insert_returns_the_new_id_and_stores_every_column()
    {
        var buyer = NewBuyer(db.ConnectionString);
        var brand = NewBrand(db.ConnectionString);

        var id = Insert(NewOrder(buyer, brand));

        using var connection = db.Open();
        using var command = new SqlCommand("""
            SELECT BuyerUserId, BrandId, ShipAddress, ShipProvince, PaymentMethod, PaymentStatus, Status,
                   Subtotal, ShippingFee, PlatformFee, Total, PlacedAt
            FROM Orders WHERE OrderId = @id
            """, connection);
        command.Parameters.AddWithValue("@id", id);
        using var r = command.ExecuteReader();
        Assert.True(r.Read());
        Assert.Equal(buyer, r.GetInt32(0));
        Assert.Equal(brand, r.GetInt32(1));
        Assert.Equal("12 Session Road", r.GetString(2));
        Assert.Equal("Benguet", r.GetString(3));
        Assert.Equal("GCash", r.GetString(4));
        Assert.Equal("Paid", r.GetString(5));
        Assert.Equal("Placed", r.GetString(6));
        Assert.Equal(599.50m, r.GetDecimal(7));
        Assert.Equal(60m, r.GetDecimal(8));
        Assert.Equal(29.98m, r.GetDecimal(9));
        Assert.Equal(659.50m, r.GetDecimal(10));
        Assert.Equal(Placed, r.GetDateTime(11));
    }

    // --- ReadForChange and SetStatus: OrderStatusService's steps inside its transaction ---

    [Fact]
    public void ReadForChange_returns_the_status_payment_method_and_payment_status()
    {
        var order = NewOrder(NewBuyer(db.ConnectionString), NewBrand(db.ConnectionString));
        order.Status = OrderStatus.Shipped;
        order.PaymentMethod = PaymentMethod.COD;
        order.PaymentStatus = PaymentStatus.Unpaid;
        var id = Insert(order);

        var state = InTransaction((c, t) => OrderRepository.ReadForChange(c, t, id));

        Assert.Equal(new OrderForChange(OrderStatus.Shipped, PaymentMethod.COD, PaymentStatus.Unpaid), state);
    }

    [Fact]
    public void ReadForChange_of_an_unknown_order_throws()
    {
        Assert.Throws<InvalidOperationException>(() => InTransaction((c, t) => OrderRepository.ReadForChange(c, t, -1)));
    }

    [Fact]
    public void SetStatus_changes_the_status_and_payment_while_the_order_is_still_at_from()
    {
        var order = NewOrder(NewBuyer(db.ConnectionString), NewBrand(db.ConnectionString));
        order.Status = OrderStatus.Shipped;
        order.PaymentMethod = PaymentMethod.COD;
        order.PaymentStatus = PaymentStatus.Unpaid;
        var id = Insert(order);

        var changed = InTransaction((c, t) =>
            OrderRepository.SetStatus(c, t, id, OrderStatus.Shipped, OrderStatus.Delivered, PaymentStatus.Paid));

        Assert.True(changed);
        Assert.Equal(new OrderForChange(OrderStatus.Delivered, PaymentMethod.COD, PaymentStatus.Paid),
            InTransaction((c, t) => OrderRepository.ReadForChange(c, t, id)));
    }

    [Fact]
    public void SetStatus_changes_nothing_and_returns_false_once_the_order_has_moved_on()
    {
        var order = NewOrder(NewBuyer(db.ConnectionString), NewBrand(db.ConnectionString));
        order.Status = OrderStatus.Packed;
        var id = Insert(order);

        var changed = InTransaction((c, t) =>
            OrderRepository.SetStatus(c, t, id, OrderStatus.Placed, OrderStatus.Cancelled, PaymentStatus.Paid));

        Assert.False(changed);
        Assert.Equal(new OrderForChange(OrderStatus.Packed, PaymentMethod.GCash, PaymentStatus.Paid),
            InTransaction((c, t) => OrderRepository.ReadForChange(c, t, id)));
    }

    // --- OrderItemRepository ---

    [Fact]
    public void Order_items_list_the_product_name_quantity_and_stored_price()
    {
        var brand = NewBrand(db.ConnectionString);
        var mat = NewProduct(db.ConnectionString, brand, Draft with { Name = "Banig Mat", Price = 250m });
        var salt = NewProduct(db.ConnectionString, brand, Draft with { Name = "Asin Tibuok", Price = 99.50m });
        var order = Insert(NewOrder(NewBuyer(db.ConnectionString), brand));

        InTransaction((c, t) =>
        {
            OrderItemRepository.Insert(c, t, order, mat, 2, 240m);
            OrderItemRepository.Insert(c, t, order, salt, 1, 99.50m);
        });

        Assert.Equal([("Banig Mat", 2, 240m), ("Asin Tibuok", 1, 99.50m)],
            new OrderItemRepository(db.ConnectionString).ListForOrder(order)
                .Select(l => (l.ProductName, l.Quantity, l.UnitPrice)));
    }

    [Fact]
    public void Order_items_carry_their_ids_image_and_whether_each_is_reviewed()
    {
        var brand = NewBrand(db.ConnectionString);
        var mat = NewProduct(db.ConnectionString, brand,
            Draft with { Name = "Banig Mat", Price = 250m, ImagePath = "Images/products/mat.png" });
        var salt = NewProduct(db.ConnectionString, brand,
            Draft with { Name = "Asin Tibuok", Price = 99.50m, ImagePath = "Images/products/salt.png" });
        var buyer = NewBuyer(db.ConnectionString);
        var completed = NewOrder(buyer, brand);
        completed.Status = OrderStatus.Completed;
        var order = Insert(completed);
        InTransaction((c, t) =>
        {
            OrderItemRepository.Insert(c, t, order, mat, 2, 240m);
            OrderItemRepository.Insert(c, t, order, salt, 1, 99.50m);
        });
        var itemIds = new[] { mat, salt }.Select(product => Scalar<int>(db.ConnectionString,
            "SELECT OrderItemId FROM OrderItems WHERE OrderId = @order AND ProductId = @product",
            ("@order", order), ("@product", product))).ToArray();
        ReviewRepositoryTests.NewReview(db.ConnectionString, itemIds[1], salt, buyer, 5, 4,
            "Maalat at malinis, tamang-tama sa sinigang at inihaw.", Placed.AddDays(5));

        var lines = new OrderItemRepository(db.ConnectionString).ListForOrder(order);

        Assert.Equal(
        [
            new OrderLine(itemIds[0], mat, "Banig Mat", "Images/products/mat.png", 2, 240m, Reviewed: false),
            new OrderLine(itemIds[1], salt, "Asin Tibuok", "Images/products/salt.png", 1, 99.50m, Reviewed: true),
        ], lines);
    }

    // --- OrderStatusHistoryRepository ---

    [Fact]
    public void History_lists_oldest_first()
    {
        var order = Insert(NewOrder(NewBuyer(db.ConnectionString), NewBrand(db.ConnectionString)));

        InTransaction((c, t) =>
        {
            OrderStatusHistoryRepository.Insert(c, t, order, OrderStatus.Packed, Placed.AddHours(2));
            OrderStatusHistoryRepository.Insert(c, t, order, OrderStatus.Placed, Placed);
        });

        var history = new OrderStatusHistoryRepository(db.ConnectionString).ListForOrder(order);
        Assert.Equal([OrderStatus.Placed, OrderStatus.Packed], history.Select(h => h.Status));
        Assert.Equal([Placed, Placed.AddHours(2)], history.Select(h => h.ChangedAt));
        Assert.All(history, h => Assert.Equal(order, h.OrderId));
    }

    // --- ListForBuyer ---

    [Fact]
    public void ListForBuyer_returns_only_that_buyers_orders_newest_checkout_first_then_in_checkout_order()
    {
        var buyer = NewBuyer(db.ConnectionString);
        var habi = NewBrand(db.ConnectionString, brandName: "Habi Co.");
        var luntian = NewBrand(db.ConnectionString, brandName: "Luntian");
        var yesterday = Insert(NewOrder(buyer, habi, Placed.AddDays(-1)));
        var first = Insert(NewOrder(buyer, habi));
        var second = Insert(NewOrder(buyer, luntian));
        Insert(NewOrder(NewBuyer(db.ConnectionString), habi));

        var list = _orders.ListForBuyer(buyer);

        Assert.Equal([first, second, yesterday], list.Select(o => o.OrderId));
        Assert.Equal(["Habi Co.", "Luntian", "Habi Co."], list.Select(o => o.BrandName));
        var top = list[0];
        Assert.Equal(new OrderListItem(first, habi, "Habi Co.", "", Placed, OrderStatus.Placed, PaymentMethod.GCash,
            PaymentStatus.Paid, "12 Session Road", "Benguet", 599.50m, 60m, 659.50m), top);
    }

    // --- ListForBrand ---

    [Fact]
    public void ListForBrand_returns_only_that_brands_orders_with_the_buyers_full_name()
    {
        var brand = NewBrand(db.ConnectionString);
        var other = NewBrand(db.ConnectionString);
        var ana = NewBuyer(db.ConnectionString, "Ana Reyes");
        var ben = NewBuyer(db.ConnectionString, "Ben Santos");
        var older = Insert(NewOrder(ana, brand, Placed.AddHours(-3)));
        var newer = Insert(NewOrder(ben, brand));
        Insert(NewOrder(ana, other));

        var list = _orders.ListForBrand(brand);

        Assert.Equal([newer, older], list.Select(o => o.OrderId));
        Assert.Equal(["Ben Santos", "Ana Reyes"], list.Select(o => o.BuyerName));
    }

    [Fact]
    public void The_seller_side_list_carries_no_email_or_phone()
    {
        // NFR-05: the record has no field that could hold them, so ListForBrand can't hand them to the tab.
        var fields = typeof(OrderListItem).GetProperties().Select(p => p.Name).ToList();

        Assert.DoesNotContain(fields, f => f.Contains("Email") || f.Contains("Phone"));
    }

    // --- TotalsByStatus: the Dashboard tab's figures (FR-30) ---

    private void InsertSale(int buyer, int brand, OrderStatus status, decimal subtotal, decimal fee, decimal shipping)
    {
        var order = NewOrder(buyer, brand);
        order.Status = status;
        order.Subtotal = subtotal;
        order.PlatformFee = fee;
        order.ShippingFee = shipping;
        order.Total = subtotal + shipping;
        Insert(order);
    }

    [Fact]
    public void TotalsByStatus_gives_one_row_per_status_with_the_count_and_the_three_sums()
    {
        var buyer = NewBuyer(db.ConnectionString);
        var brand = NewBrand(db.ConnectionString);
        InsertSale(buyer, brand, OrderStatus.Completed, 2140m, 107m, 60m);
        InsertSale(buyer, brand, OrderStatus.Placed, 499.50m, 24.98m, 90m);
        InsertSale(buyer, brand, OrderStatus.Completed, 1150m, 57.50m, 130m);
        InsertSale(buyer, brand, OrderStatus.Cancelled, 890m, 44.50m, 60m);

        var totals = _orders.TotalsByStatus(brand);

        Assert.Equal(
            [
                new StatusTotals(OrderStatus.Placed, 1, 499.50m, 24.98m, 90m),
                new StatusTotals(OrderStatus.Completed, 2, 3290m, 164.50m, 190m),
                new StatusTotals(OrderStatus.Cancelled, 1, 890m, 44.50m, 60m),
            ],
            totals.OrderBy(t => t.Status));
    }

    [Fact]
    public void TotalsByStatus_leaves_out_other_brands_orders()
    {
        var buyer = NewBuyer(db.ConnectionString);
        var brand = NewBrand(db.ConnectionString);
        InsertSale(buyer, brand, OrderStatus.Placed, 1000m, 50m, 130m);
        InsertSale(buyer, NewBrand(db.ConnectionString), OrderStatus.Placed, 840m, 42m, 60m);

        Assert.Equal([new StatusTotals(OrderStatus.Placed, 1, 1000m, 50m, 130m)], _orders.TotalsByStatus(brand));
    }

    [Fact]
    public void TotalsByStatus_of_a_brand_with_no_orders_is_empty() =>
        Assert.Empty(_orders.TotalsByStatus(NewBrand(db.ConnectionString)));

    [Fact]
    public void TotalsByStatus_adds_the_stored_fees_and_keeps_each_orders_rounding()
    {
        // 5% of the ₱20.20 sum is ₱1.01; the two stored fees are ₱0.51 each (ADR-0004).
        var buyer = NewBuyer(db.ConnectionString);
        var brand = NewBrand(db.ConnectionString);
        InsertSale(buyer, brand, OrderStatus.Placed, 10.10m, 0.51m, 60m);
        InsertSale(buyer, brand, OrderStatus.Placed, 10.10m, 0.51m, 60m);

        Assert.Equal([new StatusTotals(OrderStatus.Placed, 2, 20.20m, 1.02m, 120m)], _orders.TotalsByStatus(brand));
    }
}
