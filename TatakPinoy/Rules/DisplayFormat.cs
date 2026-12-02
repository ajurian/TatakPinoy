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

    // U+2212, the minus sign, as wide as a digit; a hyphen is easy to miss beside one.
    private const string Minus = "−";

    /// <summary>"₱1,250.00", or "−₱25.00" below zero.</summary>
    public static string Money(decimal amount) =>
        (amount < 0 ? Minus : "") + "₱" + Math.Abs(amount).ToString("#,##0.00", Invariant);

    /// <summary>An em dash while the amount is unknown (Checkout before a province is picked).</summary>
    public static string MoneyOrDash(decimal? amount) => amount is { } value ? Money(value) : "—";

    /// <summary>
    /// "43.8%", "−25.0%", or an em dash while unknown. Rounded first, half away from zero, so −0.04 reads "0.0%".
    /// </summary>
    public static string Percent(decimal? percent)
    {
        if (percent is not { } value)
            return "—";

        var rounded = Math.Round(value, 1, MidpointRounding.AwayFromZero);
        return (rounded < 0 ? Minus : "") + Math.Abs(rounded).ToString("0.0", Invariant) + "%";
    }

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

    /// <summary>The rating as a screen reader says it: "4.5 stars from 12 buyers", or "No reviews yet".</summary>
    public static string RatingSpoken(decimal? average, int buyers)
    {
        if (average is not { } value)
            return "No reviews yet";

        var noun = buyers == 1 ? "buyer" : "buyers";
        return $"{value.ToString("0.0", Invariant)} stars from {buyers.ToString(Invariant)} {noun}";
    }

    /// <summary>"12 in stock", "1 in stock", or "Out of stock" at 0 (FR-11). Stated as a fact (NFR-09).</summary>
    public static string Stock(int stock) =>
        stock <= 0 ? "Out of stock" : $"{stock.ToString("#,##0", Invariant)} in stock";

    /// <summary>"24 products", "1 product": a number and a noun, singular for 1.</summary>
    public static string Count(int count, string singular, string plural) =>
        $"{count.ToString("#,##0", Invariant)} {(count == 1 ? singular : plural)}";

    /// <summary>"Cordillera Administrative Region (CAR)".</summary>
    public static string RegionLabel(Region region) => $"{region.Name} ({region.Code})";

    /// <summary>"Based in Benguet, Cordillera Administrative Region (CAR)". Throws for an unknown region code.</summary>
    public static string BasedIn(string province, string regionCode)
    {
        var region = Regions.All.SingleOrDefault(r => r.Code == regionCode)
                     ?? throw new ArgumentException($"'{regionCode}' is not a region code.", nameof(regionCode));
        return $"Based in {province}, {RegionLabel(region)}";
    }
}
