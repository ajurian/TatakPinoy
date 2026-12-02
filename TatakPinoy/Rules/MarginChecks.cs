using System.Globalization;

namespace TatakPinoy.Rules;

/// <summary>Each box's error, or null, and the Result once all three amounts are filled in and valid.</summary>
public sealed record MarginCheck(string? PriceError, string? ProductCostError, string? PackagingCostError,
                                 MarginResult? Result);

/// <summary>Reads the margin calculator's three text boxes on every keystroke (FR-31, NFR-06).</summary>
public static class MarginChecks
{
    /// <summary>The highest price a product can have. The costs share it, so there is one message.</summary>
    public const decimal MaxAmount = ProductChecks.MaxPrice;

    /// <summary>A blank box is not an error: it only holds the Result back.</summary>
    public static MarginCheck Check(string? price, string? productCost, string? packagingCost)
    {
        var (priceAmount, priceError) = Read(price);
        var (productAmount, productError) = Read(productCost);
        var (packagingAmount, packagingError) = Read(packagingCost);
        var result = priceAmount is { } p && productAmount is { } c && packagingAmount is { } k
            ? FeeCalculator.ForMargin(p, c, k)
            : null;
        return new MarginCheck(priceError, productError, packagingError, result);
    }

    // "₱", commas and spaces are ignored. AllowDecimalPoint alone refuses signs, exponents and letters.
    private static (decimal? Amount, string? Error) Read(string? text)
    {
        var typed = string.Concat((text ?? "").Where(c => c is not ('₱' or ',') && !char.IsWhiteSpace(c)));
        if (typed.Length == 0)
            return (null, null);
        if (!decimal.TryParse(typed, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var amount)
            || decimal.Round(amount, 2) != amount)
            return (null, InputChecks.AmountFormat);
        return amount > MaxAmount ? (null, InputChecks.AmountTooHigh) : (amount, null);
    }
}
