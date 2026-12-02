using TatakPinoy.Models;

namespace TatakPinoy.Rules;

/// <summary>One Brand's orders in one Order status: how many, and the sums of their stored amounts (ADR-0004).</summary>
public sealed record StatusTotals(OrderStatus Status, int Orders, decimal ItemSubtotals,
                                  decimal PlatformFees, decimal ShippingFees);

public sealed record StatusCount(OrderStatus Status, int Orders);

/// <summary>A Brand's sales as the Dashboard tab shows them (FR-30).</summary>
public sealed record SalesSummary(IReadOnlyList<StatusCount> OrdersByStatus, decimal TotalSales,
                                  decimal PlatformFees, decimal NetEarnings, decimal ShippingFees)
{
    /// <summary>
    /// Lists all six statuses in order, 0 for a missing one, and sums every status except Cancelled, paid or not.
    /// The fees are the stored ones, never 5% of the sum, and shipping is in neither Total sales nor Net earnings.
    /// </summary>
    public static SalesSummary From(IEnumerable<StatusTotals> totals)
    {
        var all = totals.ToList();
        var counts = Enum.GetValues<OrderStatus>()
            .Select(status => new StatusCount(status, all.Where(t => t.Status == status).Sum(t => t.Orders)))
            .ToList();
        var counted = all.Where(t => t.Status != OrderStatus.Cancelled).ToList();
        var sales = counted.Sum(t => t.ItemSubtotals);
        var fees = counted.Sum(t => t.PlatformFees);
        return new SalesSummary(counts, sales, fees, sales - fees, counted.Sum(t => t.ShippingFees));
    }
}
