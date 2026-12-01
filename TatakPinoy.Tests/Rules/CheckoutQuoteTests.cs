using TatakPinoy.Rules;

namespace TatakPinoy.Tests.Rules;

/// <summary>The Checkout preview and the stored numbers (checkout spec, design §1): one Order per Brand, flat shipping.</summary>
public class CheckoutQuoteTests
{
    private static int _nextId;

    private static CartLine Line(string name, int brandId, string brand, decimal price, int quantity = 1,
                                 int stock = 10, bool listed = true)
    {
        var id = Interlocked.Increment(ref _nextId);
        return new CartLine(id, 100 + id, name, brandId, brand, "CAR", price, quantity, stock, listed);
    }

    private static readonly CartLine Throw = Line("Inabel Throw", 1, "Habi Co.", 1200m);
    private static readonly CartLine Bowl = Line("Coco Bowl", 2, "Luntian", 1430m);

    // --- Grouping ---

    [Fact]
    public void Two_brands_give_two_orders_in_the_order_each_brand_first_appears()
    {
        var tote = Line("Abaca Tote", 1, "Habi Co.", 300m);
        CartLine[] lines = [Bowl, Throw, tote];

        var quote = CheckoutQuote.For(lines, null);

        Assert.Equal(["Luntian", "Habi Co."], quote.Orders.Select(o => o.BrandName));
        Assert.Equal([2, 1], quote.Orders.Select(o => o.BrandId));
        Assert.Equal([Throw, tote], quote.Orders[1].Lines);
        Assert.Equal(CartRules.Summarize(lines).Lines, quote.Orders.SelectMany(o => o.Lines));
    }

    // --- No province ---

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void With_no_province_money_and_total_are_null_and_it_cannot_place(string? province)
    {
        var quote = CheckoutQuote.For([Throw, Bowl], province);

        Assert.All(quote.Orders, o => Assert.Null(o.Money));
        Assert.Equal([1200m, 1430m], quote.Orders.Select(o => o.ItemSubtotal));
        Assert.Null(quote.CheckoutTotal);
        Assert.False(quote.CanPlace);
    }

    // --- With a province: flat shipping until change 8 ---

    [Fact]
    public void With_a_province_each_order_pays_flat_shipping_and_the_total_adds_up()
    {
        var quote = CheckoutQuote.For([Throw, Bowl], "Benguet");

        Assert.All(quote.Orders, o => Assert.Equal(60.00m, o.Money!.ShippingFee));
        Assert.Equal([1260.00m, 1490.00m], quote.Orders.Select(o => o.Money!.OrderTotal));
        Assert.Equal(2750.00m, quote.CheckoutTotal);
        Assert.True(quote.CanPlace);
    }

    [Fact]
    public void Platform_fee_comes_from_FeeCalculator_and_is_never_in_the_order_total()
    {
        var quote = CheckoutQuote.For(
            [Line("Banig Mat", 3, "Lala", 250m, quantity: 2), Line("Salt", 3, "Lala", 99.50m)], "Benguet");

        var money = Assert.Single(quote.Orders).Money!;
        Assert.Equal(599.50m, money.ItemSubtotal);
        Assert.Equal(29.98m, money.PlatformFee);
        Assert.Equal(659.50m, money.OrderTotal);
        Assert.Equal(FeeCalculator.ForOrder([(250m, 2), (99.50m, 1)], ShippingZoneCalculator.FlatFee), money);
    }

    // --- Unavailable ---

    [Fact]
    public void Unlisted_lines_go_into_Unavailable_in_cart_order_and_block_placing()
    {
        var gone1 = Line("Abaca Tote", 1, "Habi Co.", 300m, listed: false);
        var gone2 = Line("Piña Barong", 2, "Luntian", 900m, listed: false);

        var quote = CheckoutQuote.For([gone1, Throw, gone2, Bowl], "Benguet");

        Assert.Equal([gone1, gone2], quote.Unavailable);
        Assert.DoesNotContain(quote.Orders.SelectMany(o => o.Lines), l => !l.IsListed);
        Assert.False(quote.CanPlace);
    }

    [Fact]
    public void A_brand_whose_lines_are_all_unlisted_makes_no_order()
    {
        var gone = Line("Piña Barong", 2, "Luntian", 900m, listed: false);

        var quote = CheckoutQuote.For([Throw, gone], "Benguet");

        Assert.Equal(["Habi Co."], quote.Orders.Select(o => o.BrandName));
    }

    // --- Edges ---

    [Fact]
    public void An_empty_cart_gives_no_orders_and_cannot_place()
    {
        var quote = CheckoutQuote.For([], "Benguet");

        Assert.Empty(quote.Orders);
        Assert.False(quote.CanPlace);
    }

    [Fact]
    public void An_unknown_province_throws()
    {
        Assert.Throws<ArgumentException>(() => CheckoutQuote.For([Throw], "Atlantis"));
    }

    [Fact]
    public void CartItemId_and_stock_do_not_affect_the_quote()
    {
        var over = Line("Inabel Throw", 1, "Habi Co.", 1200m, quantity: 5, stock: 3);

        var quote = CheckoutQuote.For([over with { CartItemId = 9999 }], "Benguet");

        var order = Assert.Single(quote.Orders);
        Assert.Equal(6000m, order.ItemSubtotal);
        Assert.True(quote.CanPlace);
    }
}
