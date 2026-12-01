using TatakPinoy.Rules;

namespace TatakPinoy.Tests.Rules;

/// <summary>The cart's limits, line states, totals and blocked note, with the shopping-cart spec's exact text.</summary>
public class CartRulesTests
{
    private static int _nextId;

    private static CartLine Line(string name = "Inabel Throw", int brandId = 1, string brand = "Habi Co.",
                                 decimal price = 1200m, int quantity = 1, int stock = 10, bool listed = true)
    {
        var id = Interlocked.Increment(ref _nextId);
        return new CartLine(id, 100 + id, name, brandId, brand, "CAR", price, quantity, stock, listed);
    }

    // --- AddLimitFor and Addable ---

    [Theory]
    [InlineData(12, 0, 12, null)]
    [InlineData(12, 10, 2, null)]
    [InlineData(12, 12, 0, "All 12 are already in your cart")]
    [InlineData(0, 0, 0, null)]
    public void AddLimitFor_caps_at_the_stock_left(int stock, int inCart, int max, string? note)
    {
        Assert.Equal(new AddLimit(max, note), CartRules.AddLimitFor(stock, inCart));
    }

    [Fact]
    public void AddLimitFor_never_goes_below_zero_when_the_stock_fell_under_the_cart()
    {
        Assert.Equal(new AddLimit(0, "All 2 are already in your cart"), CartRules.AddLimitFor(2, 5));
    }

    [Theory]
    [InlineData(2, 12, 0, 2)]
    [InlineData(3, 12, 10, 2)]
    [InlineData(3, 2, 0, 2)]
    [InlineData(1, 12, 12, 0)]
    [InlineData(1, 2, 5, 0)]
    [InlineData(1, 0, 0, 0)]
    public void Addable_caps_at_stock_minus_the_cart(int requested, int stock, int inCart, int expected)
    {
        Assert.Equal(expected, CartRules.Addable(requested, stock, inCart));
    }

    // --- CheckQuantity ---

    [Theory]
    [InlineData(null)]
    [InlineData(0)]
    [InlineData(-1)]
    public void CheckQuantity_refuses_below_1(int? quantity)
    {
        Assert.Equal("Quantity must be at least 1. Use Remove to take it out.",
            CartRules.CheckQuantity(quantity, 3, "Piña Barong"));
    }

    [Fact]
    public void CheckQuantity_refuses_above_stock_with_the_stock_left() =>
        Assert.Equal("Only 3 left of Piña Barong.", CartRules.CheckQuantity(4, 3, "Piña Barong"));

    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    public void CheckQuantity_accepts_1_to_the_stock(int quantity) =>
        Assert.Null(CartRules.CheckQuantity(quantity, 3, "Piña Barong"));

    // --- StateOf, LineTotal, StockMark ---

    [Fact]
    public void StateOf_an_Unlisted_line_is_Unavailable_whatever_the_stock()
    {
        Assert.Equal(CartLineState.Unavailable, CartRules.StateOf(Line(listed: false, stock: 10, quantity: 1)));
        Assert.Equal(CartLineState.Unavailable, CartRules.StateOf(Line(listed: false, stock: 0)));
        Assert.Equal(CartLineState.Unavailable, CartRules.StateOf(Line(listed: false, stock: 1, quantity: 5)));
    }

    [Fact]
    public void StateOf_a_listed_line()
    {
        Assert.Equal(CartLineState.OutOfStock, CartRules.StateOf(Line(stock: 0, quantity: 1)));
        Assert.Equal(CartLineState.OverStock, CartRules.StateOf(Line(stock: 3, quantity: 5)));
        Assert.Equal(CartLineState.Ok, CartRules.StateOf(Line(stock: 3, quantity: 3)));
    }

    [Fact]
    public void LineTotal_is_null_when_Unavailable_and_otherwise_price_times_quantity()
    {
        Assert.Null(CartRules.LineTotal(Line(price: 1200m, quantity: 2, listed: false)));
        Assert.Equal(2400m, CartRules.LineTotal(Line(price: 1200m, quantity: 2)));
        Assert.Equal(400m, CartRules.LineTotal(Line(price: 80m, quantity: 5, stock: 3)));
    }

    [Fact]
    public void StockMark_marks_over_stock_and_sold_out_lines()
    {
        Assert.Equal("Only 3 left", CartRules.StockMark(Line(stock: 3, quantity: 5)));
        Assert.Equal("Out of stock", CartRules.StockMark(Line(stock: 0, quantity: 1)));
        Assert.Null(CartRules.StockMark(Line(stock: 3, quantity: 3)));
        Assert.Null(CartRules.StockMark(Line(stock: 0, listed: false)));
    }

    // --- Summarize ---

    [Fact]
    public void Summarize_orders_brands_by_their_first_line_keeping_the_added_order()
    {
        var habi1 = Line("Inabel Throw", 1, "Habi Co.");
        var luntian = Line("Abaca Tote", 2, "Luntian");
        var habi2 = Line("Piña Barong", 1, "Habi Co.");
        var luntian2 = Line("Coco Bowl", 2, "Luntian");

        var summary = CartRules.Summarize([habi1, luntian, habi2, luntian2]);

        Assert.Equal([habi1, habi2, luntian, luntian2], summary.Lines);
    }

    [Fact]
    public void Summarize_totals_leave_out_Unavailable_lines()
    {
        var summary = CartRules.Summarize([
            Line(price: 1200m, quantity: 2),
            Line(price: 80m, quantity: 1, brandId: 2),
            Line(price: 999m, quantity: 4, listed: false),
        ]);

        Assert.Equal(2480m, summary.ItemsTotal);
        Assert.Equal("₱2,480.00", DisplayFormat.Money(summary.ItemsTotal));
    }

    [Fact]
    public void Summarize_ItemCount_sums_every_quantity()
    {
        var summary = CartRules.Summarize([Line(quantity: 2), Line(quantity: 1, listed: false), Line(quantity: 5, stock: 3)]);

        Assert.Equal(8, summary.ItemCount);
    }

    [Fact]
    public void Summarize_of_an_empty_cart()
    {
        var summary = CartRules.Summarize([]);

        Assert.Empty(summary.Lines);
        Assert.Equal((0m, 0, (string?)null), (summary.ItemsTotal, summary.ItemCount, summary.BlockedNote));
    }

    [Fact]
    public void BlockedNote_is_null_when_nothing_is_blocked() =>
        Assert.Null(CartRules.Summarize([Line(quantity: 3, stock: 3)]).BlockedNote);

    [Fact]
    public void BlockedNote_names_Unavailable_items_in_cart_order() =>
        Assert.Equal("Remove unavailable items to check out: Inabel Throw, Abaca Tote.",
            CartRules.Summarize([Line("Inabel Throw", listed: false), Line("Abaca Tote", listed: false)]).BlockedNote);

    [Fact]
    public void BlockedNote_names_out_of_stock_items() =>
        Assert.Equal("Remove items that are out of stock: Coco Bowl.",
            CartRules.Summarize([Line("Coco Bowl", stock: 0), Line("Inabel Throw")]).BlockedNote);

    [Fact]
    public void BlockedNote_names_over_stock_items_with_their_stock() =>
        Assert.Equal("Lower the quantity of: Piña Barong (only 3 left).",
            CartRules.Summarize([Line("Piña Barong", quantity: 5, stock: 3)]).BlockedNote);

    [Fact]
    public void BlockedNote_joins_several_over_stock_items() =>
        Assert.Equal("Lower the quantity of: Piña Barong (only 3 left), Abaca Tote (only 1 left).",
            CartRules.Summarize([Line("Piña Barong", quantity: 5, stock: 3), Line("Abaca Tote", quantity: 2, stock: 1)])
                .BlockedNote);

    [Fact]
    public void BlockedNote_puts_all_three_kinds_in_the_fixed_order()
    {
        // Added in the reverse of the note's order, all one brand, so cart order is the added order.
        var summary = CartRules.Summarize([
            Line("Piña Barong", quantity: 5, stock: 3),
            Line("Coco Bowl", stock: 0),
            Line("Inabel Throw", listed: false),
            Line("Abaca Tote", listed: false),
        ]);

        Assert.Equal(
            "Remove unavailable items to check out: Inabel Throw, Abaca Tote. " +
            "Remove items that are out of stock: Coco Bowl. " +
            "Lower the quantity of: Piña Barong (only 3 left).",
            summary.BlockedNote);
    }

    [Fact]
    public void BlockedNote_follows_the_grouped_cart_order()
    {
        var summary = CartRules.Summarize([
            Line("Inabel Throw", 1, "Habi Co.", listed: false),
            Line("Abaca Tote", 2, "Luntian", listed: false),
            Line("Piña Barong", 1, "Habi Co.", listed: false),
        ]);

        Assert.Equal("Remove unavailable items to check out: Inabel Throw, Piña Barong, Abaca Tote.", summary.BlockedNote);
    }
}
