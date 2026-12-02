using Microsoft.Data.SqlClient;
using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.Data;

/// <summary>What happened when the Admin resolved a report.</summary>
public abstract record ResolveResult
{
    /// <summary>Saved. <paramref name="Reports"/> is how many reports the decision resolved.</summary>
    public sealed record Resolved(int Reports) : ResolveResult;

    /// <summary>The report, its product or its brand is no longer what the Admin saw. Nothing was saved.</summary>
    public sealed record Changed : ResolveResult;
}

/// <summary>
/// The Admin's decision on a Rebrand report in one transaction (FR-29, SRS Section 5 "Brand verification states" and
/// "Product visibility"). It locks the report and checks it is still Open, then dismisses that one report, or suspends
/// the product or the brand and resolves every Open report the suspension answers. Any exception rolls back and is
/// rethrown. Reinstating touches one table and no report, so it stays with <see cref="BrandService.Decide"/>.
/// </summary>
public sealed class ReportService(string connectionString)
{
    /// <summary>
    /// Applies <paramref name="decision"/>. The form offers SuspendProduct only on a product report and checks the
    /// reason first, so the opposite is a bug and throws. Only SuspendBrand stores the reason, trimmed.
    /// </summary>
    public ResolveResult Resolve(int reportId, ReportDecision decision, string? reason, DateTime now)
    {
        using var connection = new SqlConnection(connectionString);
        connection.Open();
        // Disposing without Commit rolls back, including after an exception.
        using var transaction = connection.BeginTransaction();

        var report = ReportRepository.ReadForResolve(connection, transaction, reportId);
        if (report.Status != ReportStatus.Open)
            return new ResolveResult.Changed();

        var action = ReportRules.ActionFor(decision);
        var resolved = 1;
        switch (decision)
        {
            case ReportDecision.Dismiss:
                ReportRepository.Dismiss(connection, transaction, reportId, now);
                break;

            case ReportDecision.SuspendProduct:
                if (report.ProductId is not { } productId)
                    throw new InvalidOperationException($"Report {reportId} is about a brand, not a product.");
                if (!ProductRepository.Suspend(connection, transaction, productId))
                    return new ResolveResult.Changed();
                resolved = ReportRepository.ResolveForProduct(connection, transaction, productId, action!.Value, now);
                break;

            case ReportDecision.SuspendBrand:
                var change = BrandStatusRules.Decide(BrandStatus.Approved, BrandDecision.Suspend, reason);
                if (!BrandRepository.ApplyDecision(connection, transaction, report.BrandId, BrandStatus.Approved, change, now))
                    return new ResolveResult.Changed();
                resolved = ReportRepository.ResolveForBrand(connection, transaction, report.BrandId, action!.Value, now);
                break;

            default:
                throw new ArgumentOutOfRangeException(nameof(decision), decision, "Unknown decision.");
        }
        transaction.Commit();
        return new ResolveResult.Resolved(resolved);
    }
}
