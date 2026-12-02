namespace TatakPinoy.Rules;

/// <summary>The Dashboard tab's messages, exactly as the margin-calculator spec writes them.</summary>
public static partial class InputChecks
{
    // --- The margin calculator (FR-31) ---
    public const string AmountFormat = "Enter an amount like 1,250.00.";

    /// <summary>Above <see cref="MarginChecks.MaxAmount"/>.</summary>
    public const string AmountTooHigh = "Enter ₱100,000.00 or less.";

    public const string MarginHelp = "Fill in all three amounts. Type 0 if there's no cost.";
    public const string LossAtThisPrice = "Loss at this price";
}
