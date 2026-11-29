using TatakPinoy.Rules;

namespace TatakPinoy.Tests.Rules;

public class FeeCalculatorTests
{
    [Fact]
    public void Item_subtotal_is_price_times_quantity_and_excludes_shipping()
    {
        var money = FeeCalculator.ForOrder([(250.00m, 2), (99.50m, 1)], shippingFee: 90m);

        Assert.Equal(599.50m, money.ItemSubtotal);
        Assert.Equal(29.98m, money.PlatformFee);
        Assert.Equal(90m, money.ShippingFee);
    }

    [Fact]
    public void Platform_fee_rounds_half_away_from_zero()
    {
        // 10.10 × 5% = 0.505. Banker's rounding would give 0.50; SQL ROUND gives 0.51 (ADR-0004).
        var money = FeeCalculator.ForOrder([(10.10m, 1)], shippingFee: 60m);

        Assert.Equal(0.51m, money.PlatformFee);
    }

    [Fact]
    public void Net_earnings_exclude_shipping_and_total_adds_it_without_the_fee()
    {
        var money = FeeCalculator.ForOrder([(500.00m, 2)], shippingFee: 130m);

        Assert.Equal(1000.00m, money.ItemSubtotal);
        Assert.Equal(50.00m, money.PlatformFee);
        Assert.Equal(950.00m, money.NetEarnings);
        Assert.Equal(1130.00m, money.OrderTotal);
    }

    [Fact]
    public void Platform_rate_is_5_percent() => Assert.Equal(0.05m, FeeCalculator.PlatformRate);

    [Fact]
    public void Quantity_below_1_is_refused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => FeeCalculator.ForOrder([(100m, 0)], 60m));

    [Fact]
    public void Negative_price_is_refused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => FeeCalculator.ForOrder([(-1m, 1)], 60m));

    [Fact]
    public void Negative_shipping_is_refused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => FeeCalculator.ForOrder([(100m, 1)], -60m));

    [Fact]
    public void Order_with_no_items_is_refused() =>
        Assert.Throws<ArgumentException>(() => FeeCalculator.ForOrder([], 60m));
}
