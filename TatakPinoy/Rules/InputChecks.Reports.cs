using TatakPinoy.Models;

namespace TatakPinoy.Rules;

/// <summary>The rebrand-reports spec's messages, exactly as written there.</summary>
public static partial class InputChecks
{
    // --- The Buyer's report dialog (FR-28) ---
    public const string ReportButton = "Report…";
    public const string ReportTitle = "Report a suspected rebrand";
    public const string ReportClaimGroup = "What's false?";

    /// <summary>"The origin tag of Espadrille Flats": the choice that reports the product.</summary>
    public static string ReportOriginTag(string productName) => $"The origin tag of {productName}";

    /// <summary>"Bakya Lab being Filipino-owned": the choice that reports the brand.</summary>
    public static string ReportOwnership(string brandName) => $"{brandName} being Filipino-owned";

    /// <summary>"Tagged: PH-Made — Laguna"</summary>
    public static string ReportTagged(OriginTag tag, string madeIn) => $"Tagged: {ProductRules.OriginLine(tag, madeIn)}";

    public const string ReportTagHelp =
        "An honestly tagged Disclosed Import is allowed. Report a tag only if it's false.";
    public const string ReportNoteLabel = "Note";
    public const string ReportPrivate = "Only the admin sees your report.";
    public const string SendReport = "Send report";

    // --- Send outcomes ---
    public const string EnterReportNote = "Tell the admin what you noticed.";
    public const string ReportSent = "Report sent. The admin will check it.";
    public const string SendReportFailed = "Couldn't send your report. Try again.";

    /// <summary>"You already reported Espadrille Flats. The admin hasn't decided yet."</summary>
    public static string AlreadyReported(string name) =>
        $"You already reported {EndSentence(name)} The admin hasn't decided yet.";
}
