using TatakPinoy.Models;

namespace TatakPinoy.Rules;

/// <summary>The rebrand-reports and report-resolution specs' messages, exactly as written there.</summary>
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

    // --- The Admin's Reports tab (FR-29) ---
    public const string NoReports = "No reports yet.";
    public const string ReportsLoadFailed = "Couldn't load the reports. Select the Reports tab again to retry.";

    /// <summary>The claim a report makes, by whether it names a product.</summary>
    public static string ReportClaim(bool isProductReport) =>
        isProductReport ? "The origin tag is false" : "The brand isn't Filipino-owned";

    // --- The Admin's decisions on an Open report ---
    public const string DismissReport = "Dismiss";
    public const string SuspendTheProduct = "Suspend the product";
    public const string SuspendTheBrand = "Suspend the brand";
    public const string ResolveReport = "Resolve report";
    public const string SuspendReasonLabel = "Reason (required to suspend the brand; the seller sees it)";
    public const string EnterSuspendReason = "Enter a reason for suspending this brand.";

    /// <summary>Beside a disabled "Suspend the product".</summary>
    public const string ProductAlreadySuspended = "Already suspended by admin";

    /// <summary>Beside a disabled "Suspend the brand".</summary>
    public const string OnlyApprovedSuspended = "Only an Approved brand can be suspended";

    // --- The two suspension questions ([Cancel] is the default) ---

    /// <summary>"Suspend Espadrille Flats?"</summary>
    public static string SuspendQuestion(string name) => $"Suspend {name}?";

    public const string SuspendProductEffect =
        "Buyers won't see it any more. This can't be undone in the app. Existing orders continue.";
    public const string SuspendProductButton = "Suspend product";
    public const string SuspendBrandEffect =
        "Its products leave the catalog and its badge disappears. Existing orders continue. You can reinstate it later.";
    public const string SuspendBrandButton = "Suspend brand";
    public const string CancelSuspend = "Cancel";

    // --- Reinstating a Suspended brand ---
    public const string ReinstateReasonLabel = "Reason (required to reinstate)";
    public const string EnterReinstateReason = "Enter a reason for reinstating this brand.";

    /// <summary>"Reinstate Lakbay Shades"</summary>
    public static string ReinstateButton(string brandName) => $"Reinstate {brandName}";

    // --- Decision outcomes ---
    public const string ReportDismissed = "Report dismissed.";

    /// <summary>"Espadrille Flats suspended. 2 reports resolved."</summary>
    public static string SuspendedAndResolved(string name, int reports) =>
        $"{name} suspended. {DisplayFormat.Count(reports, "report", "reports")} resolved.";

    /// <summary>"Dismissed 2026-12-02 14:05", "Product suspended …" or "Brand suspended …".</summary>
    public static string ReportOutcome(AdminAction? action, DateTime resolvedAt)
    {
        var outcome = action switch
        {
            null => "Dismissed",
            AdminAction.SuspendProduct => "Product suspended",
            AdminAction.SuspendBrand => "Brand suspended",
            _ => throw new ArgumentOutOfRangeException(nameof(action), action, "Unknown action."),
        };
        return $"{outcome} {DisplayFormat.DateTimeText(resolvedAt)}";
    }

    public const string ReportChanged = "This report or its brand has changed. The list has been refreshed.";
    public const string NoLongerSuspended = "This brand is no longer Suspended. The list has been refreshed.";
    public const string ResolveFailed = "Couldn't resolve the report. Try again.";
}
