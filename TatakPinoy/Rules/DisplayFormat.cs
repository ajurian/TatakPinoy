using System.Globalization;

namespace TatakPinoy.Rules;

/// <summary>
/// The app's display text for money, dates and ratings (docs/ui-guidelines.md Section 10), always in
/// the invariant culture. Forms reach it through Theme's format helpers; the seed generator and the
/// origin card can use it without WinForms.
/// </summary>
public static class DisplayFormat
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    /// <summary>"₱1,250.00".</summary>
    public static string Money(decimal amount) => "₱" + amount.ToString("#,##0.00", Invariant);

    /// <summary>An em dash while the amount is unknown (Checkout before a province is picked).</summary>
    public static string MoneyOrDash(decimal? amount) => amount is { } value ? Money(value) : "—";

    /// <summary>"2026-12-03 14:05", 24-hour.</summary>
    public static string DateTimeText(DateTime time) => time.ToString("yyyy-MM-dd HH:mm", Invariant);

    /// <summary>"2026-12-03".</summary>
    public static string DateText(DateOnly date) => date.ToString("yyyy-MM-dd", Invariant);

    /// <summary>"4.5 ★ (12 buyers)", "5.0 ★ (1 buyer)", or "No reviews yet" when there is no average.</summary>
    public static string Rating(decimal? average, int buyers)
    {
        if (average is not { } value)
            return "No reviews yet";

        var noun = buyers == 1 ? "buyer" : "buyers";
        return $"{value.ToString("0.0", Invariant)} ★ ({buyers.ToString(Invariant)} {noun})";
    }
}
