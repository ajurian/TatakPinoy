using TatakPinoy.Rules;

namespace TatakPinoy.Tests.Rules;

/// <summary>The Checkout preview and the stored numbers (checkout spec, design §1): one Order per Brand, zone shipping.</summary>
public class CheckoutQuoteTests
{
    private static int _nextId;

    private static CartLine Line(string name, int brandId, string brand, decimal price, int quantity = 1,
                                 int stock = 10, bool listed = true, string region = "CAR")
    {
        var id = Interlocked.Increment(ref _nextId);
        return new CartLine(id, 100 + id, name, brandId, brand, region, price, quantity, stock, listed);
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
        Assert.All(quote.Orders, o => Assert.Null(o.Zone));
        Assert.Equal([1200m, 1430m], quote.Orders.Select(o => o.ItemSubtotal));
        Assert.Null(quote.CheckoutTotal);
        Assert.False(quote.CanPlace);
    }

    // --- With a province: the Shipping zone of each Order (FR-36) ---

    // US-04 criterion 5: a Benguet brand (CAR, Luzon) and a Davao del Sur brand (XI, Mindanao).
    [Theory]
    [InlineData("Benguet", ShippingZone.SameRegion, ShippingZone.DifferentIslandGroup, 60, 130, 1260, 1560, 2820)]
    [InlineData("Davao del Sur", ShippingZone.DifferentIslandGroup, ShippingZone.SameRegion, 130, 60, 1330, 1490, 2820)]
    [InlineData("Metro Manila", ShippingZone.SameIslandGroup, ShippingZone.DifferentIslandGroup, 90, 130, 1290, 1560, 2850)]
    public void Each_order_shows_its_own_zone_pays_its_fee_and_the_total_adds_up(
        string province, ShippingZone habiZone, ShippingZone kalinawZone,
        int habiFee, int kalinawFee, int habiTotal, int kalinawTotal, int checkoutTotal)
    {
        var serum = Line("Calendula Serum", 3, "Kalinaw Botanicals", 1430m, region: "XI");

        var quote = CheckoutQuote.For([Throw, serum], province);

        Assert.Equal([habiZone, kalinawZone], quote.Orders.Select(o => o.Zone));
        Assert.Equal([habiFee, kalinawFee], quote.Orders.Select(o => o.Money!.ShippingFee));
        Assert.Equal([habiTotal, kalinawTotal], quote.Orders.Select(o => o.Money!.OrderTotal));
        Assert.Equal(checkoutTotal, quote.CheckoutTotal);
        Assert.True(quote.CanPlace);
    }

    [Fact]
    public void Another_region_of_the_same_island_group_pays_90()
    {
        var order = Assert.Single(CheckoutQuote.For([Throw], "Laguna").Orders);

        Assert.Equal(ShippingZone.SameIslandGroup, order.Zone);
        Assert.Equal(90.00m, order.Money!.ShippingFee);
    }

    [Fact]
    public void Several_items_of_one_brand_pay_shipping_once()
    {
        CartLine Item(string name, decimal price) => Line(name, 3, "Kalinaw Botanicals", price, region: "XI");

        var quote = CheckoutQuote.For([Item("Serum", 100m), Item("Soap", 200m), Item("Balm", 300m)], "Benguet");

        var order = Assert.Single(quote.Orders);
        Assert.Equal(ShippingZone.DifferentIslandGroup, order.Zone);
        var money = order.Money!;
        Assert.Equal((600m, 130m, 730m), (money.ItemSubtotal, money.ShippingFee, money.OrderTotal));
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
        Assert.Equal(FeeCalculator.ForOrder([(250m, 2), (99.50m, 1)], 60m), money);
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
