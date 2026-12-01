using TatakPinoy.Data;
using TatakPinoy.Models;
using TatakPinoy.Rules;
using static TatakPinoy.Tests.Data.ProductTestData;

namespace TatakPinoy.Tests.Data;

/// <summary>
/// OrderStatusService.Change against TatakPinoy_Test (order-tracking spec, design §4): one guarded step in one
/// transaction, with its history row and, for Cancel, the stock back; or NotAllowed and nothing changed. Each test
/// places its own order through CheckoutService.
/// </summary>
[Collection("Database")]
public sealed class OrderStatusServiceTests(DatabaseFixture db)
{
    private static readonly DateTime Placed = new(2026, 12, 1, 15, 30, 0);

    private readonly OrderStatusService _service = new(db.ConnectionString);
    private string Cs => db.ConnectionString;

    // One Brand's order of 2 Banig Mats (10 in stock) and 1 Asin Tibuok (5 in stock), placed for real.
    private (int Order, int Mat, int Salt) PlaceOrder(PaymentMethod method)
    {
        var buyer = NewBuyer(Cs);
        var brand = NewBrand(Cs);
        var mat = NewProduct(Cs, brand, Draft with { Name = "Banig Mat", Price = 250m, Stock = 10 });
        var salt = NewProduct(Cs, brand, Draft with { Name = "Asin Tibuok", Price = 99.50m, Stock = 5 });
        Execute(Cs, "INSERT INTO CartItems (BuyerUserId, ProductId, Quantity) VALUES (@b, @m, 2), (@b, @s, 1)",
            ("@b", buyer), ("@m", mat), ("@s", salt));
        var placed = Assert.IsType<PlaceOrderResult.Placed>(
            new CheckoutService(Cs).PlaceOrder(buyer, "12 Session Road", "Benguet", method, Placed));
        return (placed.Orders.Single().OrderId, mat, salt);
    }

    private OrderChangeResult Change(int order, OrderStatus expected, OrderAction action, DateTime now) =>
        _service.Change(order, expected, action, now);

    private string StateOf(int order) =>
        Scalar<string>(Cs, "SELECT Status + '/' + PaymentStatus FROM Orders WHERE OrderId = @o", ("@o", order));

    private List<(OrderStatus, DateTime)> HistoryOf(int order) =>
        new OrderStatusHistoryRepository(Cs).ListForOrder(order).Select(h => (h.Status, h.ChangedAt)).ToList();

    private int StockOf(int product) => Scalar<int>(Cs, "SELECT Stock FROM Products WHERE ProductId = @p", ("@p", product));

    private void ForceStatus(int order, OrderStatus status) =>
        Execute(Cs, "UPDATE Orders SET Status = @s WHERE OrderId = @o", ("@s", status.ToString()), ("@o", order));

    // Everything a change could touch, to compare before and after a refusal.
    private string Snapshot(int order, int mat, int salt) =>
        $"{StateOf(order)}; stock {StockOf(mat)},{StockOf(salt)}; history {HistoryOf(order).Count}";

    [Fact]
    public void Three_advances_take_a_cod_order_to_delivered_and_paid_with_one_history_row_per_step()
    {
        var (order, _, _) = PlaceOrder(PaymentMethod.COD);

        var packed = Change(order, OrderStatus.Placed, OrderAction.Advance, Placed.AddHours(1));
        var shipped = Change(order, OrderStatus.Packed, OrderAction.Advance, Placed.AddHours(5));
        var delivered = Change(order, OrderStatus.Shipped, OrderAction.Advance, Placed.AddDays(2));

        Assert.Equal(new OrderChangeResult.Changed(OrderStatus.Packed, PaymentStatus.Unpaid), packed);
        Assert.Equal(new OrderChangeResult.Changed(OrderStatus.Shipped, PaymentStatus.Unpaid), shipped);
        Assert.Equal(new OrderChangeResult.Changed(OrderStatus.Delivered, PaymentStatus.Paid), delivered);
        Assert.Equal("Delivered/Paid", StateOf(order));
        Assert.Equal([(OrderStatus.Placed, Placed), (OrderStatus.Packed, Placed.AddHours(1)),
                      (OrderStatus.Shipped, Placed.AddHours(5)), (OrderStatus.Delivered, Placed.AddDays(2))],
            HistoryOf(order));
    }

    [Fact]
    public void Cancel_on_a_placed_paid_gcash_order_stays_paid_returns_the_stock_and_writes_cancelled()
    {
        var (order, mat, salt) = PlaceOrder(PaymentMethod.GCash);
        // A Hidden product's stock comes back too: stock is a count; IsHidden decides visibility separately.
        Execute(Cs, "UPDATE Products SET IsHidden = 1 WHERE ProductId = @p", ("@p", salt));

        var result = Change(order, OrderStatus.Placed, OrderAction.Cancel, Placed.AddMinutes(10));

        Assert.Equal(new OrderChangeResult.Changed(OrderStatus.Cancelled, PaymentStatus.Paid), result);
        Assert.Equal("Cancelled/Paid", StateOf(order));
        Assert.Equal(10, StockOf(mat));
        Assert.Equal(5, StockOf(salt));
        Assert.Equal((OrderStatus.Cancelled, Placed.AddMinutes(10)), HistoryOf(order).Last());
    }

    [Fact]
    public void Confirm_received_on_a_delivered_order_completes_it()
    {
        var (order, _, _) = PlaceOrder(PaymentMethod.Card);
        ForceStatus(order, OrderStatus.Delivered);

        var result = Change(order, OrderStatus.Delivered, OrderAction.ConfirmReceived, Placed.AddDays(3));

        Assert.Equal(new OrderChangeResult.Changed(OrderStatus.Completed, PaymentStatus.Paid), result);
        Assert.Equal("Completed/Paid", StateOf(order));
        Assert.Equal((OrderStatus.Completed, Placed.AddDays(3)), HistoryOf(order).Last());
    }

    [Fact]
    public void Cancel_on_a_packed_order_is_not_allowed_and_changes_nothing()
    {
        var (order, mat, salt) = PlaceOrder(PaymentMethod.GCash);
        Change(order, OrderStatus.Placed, OrderAction.Advance, Placed.AddHours(1));
        var before = Snapshot(order, mat, salt);

        var result = Change(order, OrderStatus.Packed, OrderAction.Cancel, Placed.AddHours(2));

        Assert.Equal(new OrderChangeResult.NotAllowed(OrderStatus.Packed), result);
        Assert.Equal(before, Snapshot(order, mat, salt));
    }

    [Theory]
    [InlineData(OrderAction.Advance)]
    [InlineData(OrderAction.Cancel)]
    public void A_stale_expected_status_is_not_allowed_and_changes_nothing(OrderAction action)
    {
        // The double click: the screen still shows Placed, but the first click already made it Packed.
        var (order, mat, salt) = PlaceOrder(PaymentMethod.COD);
        Change(order, OrderStatus.Placed, OrderAction.Advance, Placed.AddHours(1));
        var before = Snapshot(order, mat, salt);

        var result = Change(order, OrderStatus.Placed, action, Placed.AddHours(1));

        Assert.Equal(new OrderChangeResult.NotAllowed(OrderStatus.Packed), result);
        Assert.Equal(before, Snapshot(order, mat, salt));
    }

    [Theory]
    [InlineData(OrderStatus.Completed, OrderAction.Advance)]
    [InlineData(OrderStatus.Completed, OrderAction.Cancel)]
    [InlineData(OrderStatus.Completed, OrderAction.ConfirmReceived)]
    [InlineData(OrderStatus.Cancelled, OrderAction.Advance)]
    [InlineData(OrderStatus.Cancelled, OrderAction.Cancel)]
    [InlineData(OrderStatus.Cancelled, OrderAction.ConfirmReceived)]
    public void Nothing_leaves_completed_or_cancelled(OrderStatus final, OrderAction action)
    {
        var (order, mat, salt) = PlaceOrder(PaymentMethod.GCash);
        ForceStatus(order, final);
        var before = Snapshot(order, mat, salt);

        var result = Change(order, final, action, Placed.AddDays(5));

        Assert.Equal(new OrderChangeResult.NotAllowed(final), result);
        Assert.Equal(before, Snapshot(order, mat, salt));
    }

    [Fact]
    public void An_unknown_order_throws()
    {
        Assert.Throws<InvalidOperationException>(() => Change(-1, OrderStatus.Placed, OrderAction.Advance, Placed));
    }
}
