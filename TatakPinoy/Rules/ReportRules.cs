using TatakPinoy.Models;

namespace TatakPinoy.Rules;

/// <summary>What the Admin can decide on an Open report. Dismiss has no <see cref="AdminAction"/> (ADR-0003).</summary>
public enum ReportDecision
{
    Dismiss,
    SuspendProduct,
    SuspendBrand,
}

/// <summary>The state a decision depends on. ProductSuspended is null for a brand report.</summary>
public sealed record ReportFacts(ReportStatus Status, BrandStatus Brand, bool? ProductSuspended);

/// <summary>
/// What a Rebrand report needs and allows (FR-28, FR-29). Whether a brand can be suspended or reinstated stays with
/// <see cref="BrandStatusRules"/>.
/// </summary>
public static class ReportRules
{
    /// <summary>The message beside the Buyer's note, or null when it can be sent.</summary>
    public static string? CheckNote(string? note) =>
        InputChecks.Text(note, FieldLimits.ReportNote, InputChecks.EnterReportNote);

    /// <summary>
    /// Nothing on a resolved report. Dismiss on every Open one, SuspendProduct on a product that isn't Admin-suspended,
    /// SuspendBrand on an Approved brand.
    /// </summary>
    public static bool Allows(ReportFacts report, ReportDecision decision) =>
        report.Status == ReportStatus.Open && decision switch
        {
            ReportDecision.Dismiss => true,
            ReportDecision.SuspendProduct => report.ProductSuspended == false,
            ReportDecision.SuspendBrand => BrandStatusRules.Allows(report.Brand, BrandDecision.Suspend),
            _ => throw new ArgumentOutOfRangeException(nameof(decision), decision, "Unknown decision."),
        };

    /// <summary>
    /// The reason beside a disabled choice on an Open report: null when <see cref="Allows"/> allows it, and for
    /// SuspendProduct on a brand report, which the form hides.
    /// </summary>
    public static string? BlockedNote(ReportFacts report, ReportDecision decision) =>
        report.Status != ReportStatus.Open || Allows(report, decision) ? null : decision switch
        {
            ReportDecision.SuspendProduct when report.ProductSuspended is not null => InputChecks.ProductAlreadySuspended,
            ReportDecision.SuspendBrand => InputChecks.OnlyApprovedSuspended,
            _ => null,
        };

    /// <summary>Only suspending a brand, which the Seller sees the reason for.</summary>
    public static bool RequiresReason(ReportDecision decision) =>
        decision == ReportDecision.SuspendBrand && BrandStatusRules.RequiresReason(BrandDecision.Suspend);

    /// <summary>A resolved report whose brand is Suspended, whatever the report's own decision was.</summary>
    public static bool CanReinstate(ReportFacts report) =>
        report.Status != ReportStatus.Open && BrandStatusRules.Allows(report.Brand, BrandDecision.Reinstate);

    /// <summary>The Reports.AdminAction a decision stores: null for Dismiss.</summary>
    public static AdminAction? ActionFor(ReportDecision decision) => decision switch
    {
        ReportDecision.Dismiss => null,
        ReportDecision.SuspendProduct => AdminAction.SuspendProduct,
        ReportDecision.SuspendBrand => AdminAction.SuspendBrand,
        _ => throw new ArgumentOutOfRangeException(nameof(decision), decision, "Unknown decision."),
    };
}
