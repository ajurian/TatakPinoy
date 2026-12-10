namespace TatakPinoy.Rules;

/// <summary>
/// The Shipping zone and Shipping fee for one order (SRS Section 5, Shipping zones; FR-36).
/// The placeholder rates live here and nowhere else. Checkout and the seed both use <see cref="FeeFor"/> (ADR-0006).
/// </summary>
public static class ShippingZoneCalculator
{
    private const decimal SameRegionFee = 60m;
    private const decimal SameIslandGroupFee = 90m;
    private const decimal DifferentIslandGroupFee = 130m;

    /// <summary>
    /// The zone for a Brand region code and a delivery province. Throws <see cref="ArgumentException"/>
    /// for an unknown region or province, which only a bug can cause.
    /// </summary>
    public static ShippingZone ZoneFor(string brandRegion, string deliveryProvince)
    {
        var brandGroup = Regions.IslandGroupOf(brandRegion);
        var deliveryRegion = Regions.RegionOf(deliveryProvince);

        if (deliveryRegion == brandRegion)
            return ShippingZone.SameRegion;

        return Regions.IslandGroupOf(deliveryRegion) == brandGroup
            ? ShippingZone.SameIslandGroup
            : ShippingZone.DifferentIslandGroup;
    }

    /// <summary>The Shipping fee for one order.</summary>
    public static decimal FeeFor(string brandRegion, string deliveryProvince) =>
        FeeFor(ZoneFor(brandRegion, deliveryProvince));

    /// <summary>The Shipping fee of a zone already worked out, so a caller showing the zone charges its fee.</summary>
    public static decimal FeeFor(ShippingZone zone) => zone switch
    {
        ShippingZone.SameRegion => SameRegionFee,
        ShippingZone.SameIslandGroup => SameIslandGroupFee,
        ShippingZone.DifferentIslandGroup => DifferentIslandGroupFee,
        _ => throw new ArgumentOutOfRangeException(nameof(zone), zone, null),
    };
}
