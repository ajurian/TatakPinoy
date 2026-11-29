namespace TatakPinoy.Rules;

/// <summary>One order's money (SRS Section 5, Money). All values are stored on the order at Checkout.</summary>
public sealed record OrderMoney(decimal ItemSubtotal, decimal PlatformFee, decimal NetEarnings,
                                decimal ShippingFee, decimal OrderTotal);
