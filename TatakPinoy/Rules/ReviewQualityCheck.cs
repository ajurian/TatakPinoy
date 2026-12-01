using System.Text;

namespace TatakPinoy.Rules;

/// <summary>
/// The Review quality check (FR-25, SRS Section 5): four checks in order, showing the hint of the
/// first that fails. A nudge against padded reviews, not a detector.
/// </summary>
public static class ReviewQualityCheck
{
    /// <summary>Check 1's hint. Callers compare against this to tell a rating failure from a text failure.</summary>
    public const string RateBothHint = "Rate both the product and the delivery.";
    public const string StretchedHint = "Avoid stretched words like 'gandaaaaa'.";
    public const string TellOthersHint = "Tell others about the fit, material or quality.";

    /// <summary>Check 2's minimum trimmed length; ReviewForm's live count names it too.</summary>
    public const int MinLength = 40;
    private const int MaxLetterRun = 4;
    private const int MinRemainingLettersOrDigits = 20;

    // SRS Appendix A starter list: whole phrases only, never single words.
    private static readonly string[] FillerPhrases =
    [
        "mabilis dumating", "mabilis ang delivery", "fast delivery", "fast shipping",
        "maayos packaging", "maayos ang packaging", "well packed",
        "thank you seller", "thank u seller", "ty seller", "salamat seller",
        "salamat po", "salamat rider", "thank you rider",
        "di pa nagagamit", "hindi pa nagagamit", "order received", "item received",
        "will order again", "highly recommended", "legit seller",
    ];

    // Longest first, so "maayos ang packaging" goes before anything shorter could split it.
    private static readonly string[] FillerLongestFirst =
        FillerPhrases.OrderByDescending(p => p.Length).ToArray();

    public static ReviewQualityResult Evaluate(int? productRating, int? deliveryRating, string text)
    {
        if (!IsRating(productRating) || !IsRating(deliveryRating))
            return ReviewQualityResult.Fail(RateBothHint);

        var trimmed = (text ?? "").Trim();
        if (trimmed.Length < MinLength)
            return ReviewQualityResult.Fail($"Write at least {MinLength} characters ({MinLength - trimmed.Length} more).");

        if (HasStretchedLetters(trimmed))
            return ReviewQualityResult.Fail(StretchedHint);

        if (CountLettersAndDigits(RemoveFiller(trimmed)) < MinRemainingLettersOrDigits)
            return ReviewQualityResult.Fail(TellOthersHint);

        return ReviewQualityResult.Pass;
    }

    private static bool IsRating(int? rating) => rating is >= 1 and <= 5;

    /// <summary>True when one letter appears 5 or more times in a row, ignoring case. Digits and punctuation never count.</summary>
    private static bool HasStretchedLetters(string text)
    {
        var run = 0;
        var previous = '\0';
        foreach (var c in text)
        {
            if (!char.IsLetter(c))
            {
                run = 0;
                previous = '\0';
                continue;
            }

            var lower = char.ToLowerInvariant(c);
            run = lower == previous ? run + 1 : 1;
            previous = lower;
            if (run > MaxLetterRun)
                return true;
        }
        return false;
    }

    /// <summary>
    /// Lowercases, turns everything but letters and digits into spaces, collapses spaces, then
    /// removes every filler phrase on word boundaries only.
    /// </summary>
    private static string RemoveFiller(string text)
    {
        var normalized = new StringBuilder(text.Length + 2).Append(' ');
        foreach (var c in text.ToLowerInvariant())
        {
            var mapped = char.IsLetterOrDigit(c) ? c : ' ';
            if (mapped != ' ' || normalized[^1] != ' ')
                normalized.Append(mapped);
        }
        if (normalized[^1] != ' ')
            normalized.Append(' ');

        var result = normalized.ToString();
        foreach (var phrase in FillerLongestFirst)
        {
            var padded = " " + phrase + " ";
            // Repeat until stable: back-to-back phrases share the space between them.
            string before;
            do
            {
                before = result;
                result = result.Replace(padded, " ", StringComparison.Ordinal);
            } while (result.Length != before.Length);
        }
        return result;
    }

    private static int CountLettersAndDigits(string text) => text.Count(char.IsLetterOrDigit);
}
