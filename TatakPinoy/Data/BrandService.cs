using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.Data;

public abstract record BrandSaveResult
{
    public sealed record Saved(BrandStatus Status) : BrandSaveResult;

    /// <summary>The form was out of date: the status changed, or a first brand already exists.</summary>
    public sealed record StatusChanged : BrandSaveResult;
}

public abstract record BrandDecisionResult
{
    public sealed record Applied(BrandStatus Status) : BrandDecisionResult;

    /// <summary>The brand no longer had the status the Admin's list showed.</summary>
    public sealed record StatusChanged : BrandDecisionResult;
}

/// <summary>
/// The Seller's brand save with its images, and the Admin's decisions (FR-05 to FR-09). Both write
/// only if the Brand still has the status the form loaded, so a stale form changes nothing. Expected
/// outcomes come back as results; real faults throw (ADR-0006).
/// </summary>
public sealed class BrandService(string connectionString, ImageStore images)
{
    private readonly BrandRepository _brands = new(connectionString);

    /// <summary>
    /// Saves <paramref name="after"/> for the Seller. Each image field holds either the stored relative
    /// path (unchanged) or a newly chosen source file, which is copied into the Images folder. An
    /// Approved or Suspended brand with no changes is not written. Copies are deleted again if the
    /// write is refused or fails, and the Brand row is left as it was.
    /// </summary>
    public BrandSaveResult Save(int sellerUserId, Brand? current, BrandProfile after, DateTime now)
    {
        var before = current is null ? null : BrandRepository.ProfileOf(current);
        var save = BrandStatusRules.Save(current?.Status, before, after);
        if (!save.IsSubmission && BrandStatusRules.ChangedFields(before!, after).Count == 0)
            return new BrandSaveResult.Saved(current!.Status);

        var copies = new List<string>();
        try
        {
            var stored = after with
            {
                LogoPath = string.IsNullOrWhiteSpace(after.LogoPath)
                    ? null
                    : Store(after.LogoPath, before?.LogoPath, ImageKind.Logo, copies),
                ProofImagePath = Store(after.ProofImagePath, before?.ProofImagePath, ImageKind.Proof, copies),
                OwnerIdImagePath = Store(after.OwnerIdImagePath, before?.OwnerIdImagePath, ImageKind.OwnerId, copies),
            };

            var written = current is null
                ? _brands.Insert(sellerUserId, stored, now) is not null
                : _brands.Update(current.BrandId, current.Status, stored, save, now);
            if (written)
                return new BrandSaveResult.Saved(save.Status);

            DeleteAll(copies);
            return new BrandSaveResult.StatusChanged();
        }
        catch
        {
            DeleteAll(copies);
            throw;
        }
    }

    /// <summary>
    /// Applies an Admin decision, only while the Brand is still <paramref name="expected"/>. The form
    /// checks <see cref="BrandStatusRules.RequiresReason"/> first, so a blank reason here is a bug and
    /// throws. The Reports tab reinstates with it; a suspension goes through <see cref="ReportService"/>,
    /// which resolves the reports in the same transaction.
    /// </summary>
    public BrandDecisionResult Decide(int brandId, BrandStatus expected, BrandDecision decision, string? reason,
                                      DateTime now)
    {
        var change = BrandStatusRules.Decide(expected, decision, reason);
        return _brands.ApplyDecision(brandId, expected, change, now)
            ? new BrandDecisionResult.Applied(change.Status)
            : new BrandDecisionResult.StatusChanged();
    }

    // The stored path when unchanged; otherwise a copy of the chosen file, remembered for cleanup.
    private string Store(string path, string? storedPath, ImageKind kind, List<string> copies)
    {
        if (storedPath is not null && string.Equals(path.Trim(), storedPath.Trim(), StringComparison.Ordinal))
            return storedPath;

        var relative = images.Save(path.Trim(), kind);
        copies.Add(relative);
        return relative;
    }

    private void DeleteAll(List<string> copies)
    {
        foreach (var relative in copies)
        {
            try
            {
                File.Delete(images.Resolve(relative));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // An unused file left in Images is harmless (design: Risks).
            }
        }
    }
}
