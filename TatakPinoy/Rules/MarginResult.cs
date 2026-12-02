namespace TatakPinoy.Rules;

/// <summary>
/// What one product leaves its Seller (FR-31). MarginPercent is the Net profit as a percentage of the price,
/// unrounded, and null at price 0.
/// </summary>
public sealed record MarginResult(decimal PlatformFee, decimal NetProfit, decimal? MarginPercent)
{
    /// <summary>Below zero only: break-even is not a loss.</summary>
    public bool IsLoss => NetProfit < 0;
}
