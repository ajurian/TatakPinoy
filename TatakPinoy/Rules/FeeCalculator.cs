namespace TatakPinoy.Rules;

/// <summary>
/// The Section 5 Money rules: Item subtotal, the 5% Platform fee, Net earnings and Order total.
/// The fee is the only rounding step, half away from zero to match SQL ROUND (ADR-0004).
/// </summary>
public static class FeeCalculator
{
    public const decimal PlatformRate = 0.05m;

    public static OrderMoney ForOrder(IEnumerable<(decimal UnitPrice, int Quantity)> items, decimal shippingFee)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(shippingFee);

        var subtotal = 0m;
        var any = false;
        foreach (var (unitPrice, quantity) in items)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(unitPrice, nameof(items));
            ArgumentOutOfRangeException.ThrowIfLessThan(quantity, 1, nameof(items));
            subtotal += unitPrice * quantity;
            any = true;
        }

        if (!any)
            throw new ArgumentException("An order needs at least one item.", nameof(items));

        var fee = PlatformFee(subtotal);
        return new OrderMoney(
            ItemSubtotal: subtotal,
            PlatformFee: fee,
            NetEarnings: subtotal - fee,
            ShippingFee: shippingFee,
            OrderTotal: subtotal + shippingFee);
    }

    /// <summary>
    /// What one product sold at <paramref name="price"/> leaves the Seller after the Platform fee and both costs
    /// (FR-31). Shipping is never part of it.
    /// </summary>
    public static MarginResult ForMargin(decimal price, decimal productCost, decimal packagingCost)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(price);
        ArgumentOutOfRangeException.ThrowIfNegative(productCost);
        ArgumentOutOfRangeException.ThrowIfNegative(packagingCost);

        var fee = PlatformFee(price);
        var profit = price - fee - productCost - packagingCost;
        return new MarginResult(fee, profit, price == 0 ? null : profit / price * 100);
    }

    private static decimal PlatformFee(decimal amount) =>
        Math.Round(amount * PlatformRate, 2, MidpointRounding.AwayFromZero);
}
