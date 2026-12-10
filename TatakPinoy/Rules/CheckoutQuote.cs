namespace TatakPinoy.Rules;

/// <summary>
/// One Order of a Checkout: one Brand's listed lines, its Item subtotal, and, once a province is picked, its money
/// and the Shipping zone that set its Shipping fee. Money and Zone are null together.
/// </summary>
public sealed record OrderQuote(int BrandId, string BrandName, IReadOnlyList<CartLine> Lines,
                                decimal ItemSubtotal, OrderMoney? Money, ShippingZone? Zone);

/// <summary>
/// The Checkout preview and the numbers CheckoutService stores (FR-18, FR-36, ADR-0006): one Order per Brand in
/// the order each brand first appears in the cart, Unlisted lines pulled out into <see cref="Unavailable"/>, each
/// Order's money and the Checkout total. It does not check stock: the cart caps quantities and CheckoutService's
/// guarded UPDATE is the real check.
/// </summary>
public sealed record CheckoutQuote(IReadOnlyList<OrderQuote> Orders, IReadOnlyList<CartLine> Unavailable,
                                   decimal? CheckoutTotal, bool CanPlace)
{
    /// <summary>
    /// Quotes <paramref name="lines"/> (in cart order) for <paramref name="deliveryProvince"/>. With no province
    /// (null or blank) each Order's Money and Zone and the Checkout total are null. Throws <see cref="ArgumentException"/>
    /// for a province that isn't on the list, which only a bug can cause.
    /// </summary>
    public static CheckoutQuote For(IReadOnlyList<CartLine> lines, string? deliveryProvince)
    {
        var province = string.IsNullOrWhiteSpace(deliveryProvince) ? null : deliveryProvince;
        if (province is not null && !Regions.IsProvince(province))
            throw new ArgumentException($"'{province}' is not a province.", nameof(deliveryProvince));

        // GroupBy keeps the order of first appearance and the order within each group, as CartRules.Summarize.
        var orders = lines.Where(l => l.IsListed)
            .GroupBy(l => l.BrandId)
            .Select(g => Quote(g.ToList(), province))
            .ToList();
        var unavailable = lines.Where(l => !l.IsListed).ToList();

        var checkoutTotal = province is null ? (decimal?)null : orders.Sum(o => o.Money!.OrderTotal);
        var canPlace = province is not null && unavailable.Count == 0 && orders.Count > 0;
        return new CheckoutQuote(orders, unavailable, checkoutTotal, canPlace);
    }

    private static OrderQuote Quote(IReadOnlyList<CartLine> lines, string? province)
    {
        var subtotal = lines.Sum(l => l.UnitPrice * l.Quantity);
        // Every line of an Order has the same brand, so the first line's region is the Order's (FR-36).
        // One zone lookup gives both the zone shown and the fee charged, so they can't disagree.
        ShippingZone? zone = province is null ? null : ShippingZoneCalculator.ZoneFor(lines[0].BrandRegion, province);
        var money = zone is null
            ? null
            : FeeCalculator.ForOrder(lines.Select(l => (l.UnitPrice, l.Quantity)), ShippingZoneCalculator.FeeFor(zone.Value));
        return new OrderQuote(lines[0].BrandId, lines[0].BrandName, lines, subtotal, money, zone);
    }
}
