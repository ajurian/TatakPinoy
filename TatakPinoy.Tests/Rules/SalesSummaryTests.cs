using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.Tests.Rules;

/// <summary>
/// What counts toward a Brand's sales on the Dashboard tab (FR-30, SRS Section 5 "Money"). Expected amounts are
/// copied from the seller-dashboard spec.
/// </summary>
public class SalesSummaryTests
{
    [Fact]
    public void No_orders_gives_the_six_statuses_in_order_and_zero_amounts()
    {
        var summary = SalesSummary.From([]);

        Assert.Equal(
            [
                new StatusCount(OrderStatus.Placed, 0), new StatusCount(OrderStatus.Packed, 0),
                new StatusCount(OrderStatus.Shipped, 0), new StatusCount(OrderStatus.Delivered, 0),
                new StatusCount(OrderStatus.Completed, 0), new StatusCount(OrderStatus.Cancelled, 0),
            ],
            summary.OrdersByStatus);
        Assert.Equal((0m, 0m, 0m, 0m),
            (summary.TotalSales, summary.PlatformFees, summary.NetEarnings, summary.ShippingFees));
    }

    [Fact]
    public void Habi_Co_sales_are_the_sums_of_the_stored_amounts()
    {
        var summary = SalesSummary.From(
        [
            new StatusTotals(OrderStatus.Completed, 2, 3290m, 164.50m, 120m),
            new StatusTotals(OrderStatus.Placed, 1, 499.50m, 24.98m, 60m),
            new StatusTotals(OrderStatus.Delivered, 1, 890m, 44.50m, 130m),
        ]);

        Assert.Equal([1, 0, 0, 1, 2, 0], summary.OrdersByStatus.Select(s => s.Orders));
        Assert.Equal(4679.50m, summary.TotalSales);
        Assert.Equal(233.98m, summary.PlatformFees);
        Assert.Equal(4445.52m, summary.NetEarnings);
        Assert.Equal(310m, summary.ShippingFees);
    }

    [Fact]
    public void A_Cancelled_order_is_counted_but_adds_to_no_amount()
    {
        var summary = SalesSummary.From(
        [
            new StatusTotals(OrderStatus.Completed, 1, 850m, 42.50m, 60m),
            new StatusTotals(OrderStatus.Cancelled, 1, 2490m, 124.50m, 130m),
        ]);

        Assert.Equal([0, 0, 0, 0, 1, 1], summary.OrdersByStatus.Select(s => s.Orders));
        Assert.Equal((850m, 42.50m, 807.50m, 60m),
            (summary.TotalSales, summary.PlatformFees, summary.NetEarnings, summary.ShippingFees));
    }

    [Theory]
    [InlineData(OrderStatus.Placed)]
    [InlineData(OrderStatus.Packed)]
    [InlineData(OrderStatus.Shipped)]
    [InlineData(OrderStatus.Delivered)]
    [InlineData(OrderStatus.Completed)]
    public void Every_status_except_Cancelled_counts_and_shipping_is_never_earned(OrderStatus status)
    {
        var summary = SalesSummary.From([new StatusTotals(status, 1, 1000m, 50m, 130m)]);

        Assert.Equal(new StatusCount(status, 1), Assert.Single(summary.OrdersByStatus, s => s.Orders > 0));
        Assert.Equal((1000m, 50m, 950m, 130m),
            (summary.TotalSales, summary.PlatformFees, summary.NetEarnings, summary.ShippingFees));
    }
}
