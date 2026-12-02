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

    // --- ForMargin: the margin-calculator spec's worked examples (FR-31) ---

    [Fact]
    public void Margin_takes_the_fee_and_both_costs_from_the_price() =>
        Assert.Equal(new MarginResult(62.50m, 547.50m, 43.8m), FeeCalculator.ForMargin(1250m, 600m, 40m));

    [Fact]
    public void Margin_fee_rounds_half_away_from_zero()
    {
        var margin = FeeCalculator.ForMargin(10.10m, 0m, 0m);

        Assert.Equal(0.51m, margin.PlatformFee);
        Assert.Equal(9.59m, margin.NetProfit);
    }

    [Fact]
    public void Margin_is_negative_at_a_loss() =>
        Assert.Equal(new MarginResult(5m, -25m, -25m), FeeCalculator.ForMargin(100m, 100m, 20m));

    [Fact]
    public void Margin_is_zero_at_break_even() =>
        Assert.Equal(new MarginResult(5m, 0m, 0m), FeeCalculator.ForMargin(100m, 90m, 5m));

    [Theory]
    [InlineData(100, 100, true)]
    [InlineData(100, 95, false)]
    [InlineData(100, 90, false)]
    [InlineData(0, 10, true)]
    public void Only_a_Net_profit_below_zero_is_a_loss(int price, int productCost, bool loss) =>
        Assert.Equal(loss, FeeCalculator.ForMargin(price, productCost, 0m).IsLoss);

    [Fact]
    public void Margin_percent_is_unknown_at_price_0() =>
        Assert.Equal(new MarginResult(0m, -10m, null), FeeCalculator.ForMargin(0m, 10m, 0m));

    [Theory]
    [InlineData(-1, 0, 0)]
    [InlineData(100, -1, 0)]
    [InlineData(100, 0, -1)]
    public void Margin_refuses_a_negative_amount(int price, int productCost, int packagingCost) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => FeeCalculator.ForMargin(price, productCost, packagingCost));
}
