namespace TatakPinoy.Rules;

/// <summary>How far an order travels: Brand region against the delivery province's region (SRS Section 5).</summary>
public enum ShippingZone
{
    SameRegion,
    SameIslandGroup,
    DifferentIslandGroup,
}
