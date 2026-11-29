namespace TatakPinoy.Rules;

/// <summary>
/// The Section 5 Money rules: Item subtotal, the 5% Platform fee, Net earnings and Order total.
/// The fee is the only rounding step, half away from zero to match SQL ROUND (ADR-0004).
/// ForMargin (FR-31) arrives in change 7.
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

        var fee = Math.Round(subtotal * PlatformRate, 2, MidpointRounding.AwayFromZero);
        return new OrderMoney(
            ItemSubtotal: subtotal,
            PlatformFee: fee,
            NetEarnings: subtotal - fee,
            ShippingFee: shippingFee,
            OrderTotal: subtotal + shippingFee);
    }
}
