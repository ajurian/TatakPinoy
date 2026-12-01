using TatakPinoy.Models;

namespace TatakPinoy.Rules;

/// <summary>What the origin card states about one product. BrandRegion is the region code ("CAR").</summary>
public sealed record OriginCardFacts(string ProductCode, string BrandName, BrandStatus BrandStatus,
                                     OriginTag OriginTag, string MadeIn, string BrandRegion);

/// <summary>
/// The origin card text in the fixed SRS Section 5 format (FR-32, FR-34, ADR-0006): seven lines joined
/// with "\n", the date always yyyy-MM-dd. The QR, the product page and the "Origin card" dialog all show it.
/// </summary>
public static class OriginCardFormatter
{
    public static string Format(OriginCardFacts facts, DateOnly statusAsOf) => string.Join("\n",
        "TATAK PINOY ORIGIN CARD",
        $"Code: {facts.ProductCode}",
        $"Brand: {facts.BrandName} — {StatusText(facts.BrandStatus)}",
        $"Origin: {ProductRules.OriginLine(facts.OriginTag, facts.MadeIn)}",
        $"Brand region: {facts.BrandRegion}",
        $"Status as of: {DisplayFormat.DateText(statusAsOf)}",
        "Check this code in the Tatak Pinoy app for the current status.");

    /// <summary>"No product has the code TP-000999.", with the code as entered after trimming.</summary>
    public static string NotFound(string enteredCode) => $"No product has the code {enteredCode}.";

    /// <summary>The Brand line's status: "Verified Filipino-Owned", "Pending verification", "Rejected" or "Suspended".</summary>
    public static string StatusText(BrandStatus status) => status switch
    {
        BrandStatus.Approved => "Verified Filipino-Owned",
        BrandStatus.Pending => "Pending verification",
        BrandStatus.Rejected => "Rejected",
        BrandStatus.Suspended => "Suspended",
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, "Unknown brand status."),
    };
}
