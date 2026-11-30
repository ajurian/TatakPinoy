using TatakPinoy.Models;

namespace TatakPinoy.Rules;

/// <summary>
/// The Brand verification states of SRS Section 5 (FR-05 to FR-09, FR-29): which fields are
/// Verified fields, what a Seller's save does to the Brand status, and which Admin decisions are
/// allowed (ADR-0006). A refused call throws: the forms prevent each one, so it can only be a bug.
/// </summary>
public static class BrandStatusRules
{
    /// <summary>
    /// What saving <paramref name="after"/> does. A new brand (<paramref name="current"/> null) and a
    /// Pending or Rejected brand are always submitted. An Approved brand is resubmitted only when a
    /// Verified field changed. A Suspended brand keeps its status and throws if a Verified field changed.
    /// </summary>
    public static BrandSave Save(BrandStatus? current, BrandProfile? before, BrandProfile after)
    {
        if (current is not { } status)
            return new BrandSave(BrandStatus.Pending, IsSubmission: true);
        if (before is null)
            throw new ArgumentNullException(nameof(before), "An existing brand needs its saved profile.");

        switch (status)
        {
            case BrandStatus.Pending:
            case BrandStatus.Rejected:
                return new BrandSave(BrandStatus.Pending, IsSubmission: true);

            case BrandStatus.Approved:
                return ChangedFields(before, after).Any(IsVerified)
                    ? new BrandSave(BrandStatus.Pending, IsSubmission: true)
                    : new BrandSave(BrandStatus.Approved, IsSubmission: false);

            case BrandStatus.Suspended:
                if (ChangedFields(before, after).Any(IsVerified))
                    throw new InvalidOperationException("A Suspended brand's Verified fields are locked.");
                return new BrandSave(BrandStatus.Suspended, IsSubmission: false);

            default:
                throw new ArgumentOutOfRangeException(nameof(current), status, "Unknown Brand status.");
        }
    }

    /// <summary>
    /// The fields that differ, in <see cref="BrandField"/> order. Text and image paths are compared
    /// after trimming, and a missing logo equals a blank one. A newly chosen image carries its source
    /// path, so it always counts as a change.
    /// </summary>
    public static IReadOnlyList<BrandField> ChangedFields(BrandProfile before, BrandProfile after) =>
        Enum.GetValues<BrandField>()
            .Where(field => !string.Equals(ValueOf(before, field), ValueOf(after, field), StringComparison.Ordinal))
            .ToList();

    /// <summary>True for the seven fields the Admin checks; false for the story and logo (GLOSSARY).</summary>
    public static bool IsVerified(BrandField field) => field is not (BrandField.Story or BrandField.Logo);

    /// <summary>
    /// The fields as the re-verification dialog names them: "province", "province and proof image",
    /// "brand name, province and proof image".
    /// </summary>
    public static string DescribeChanges(IEnumerable<BrandField> fields)
    {
        var names = fields.Select(DisplayName).ToList();
        return names.Count <= 1
            ? string.Concat(names)
            : string.Join(", ", names.Take(names.Count - 1)) + " and " + names[^1];
    }

    /// <summary>False only while Suspended: then the form shows the Verified fields read-only.</summary>
    public static bool CanEditVerifiedFields(BrandStatus current) => current != BrandStatus.Suspended;

    /// <summary>Pending → Approve or Reject, Approved → Suspend, Suspended → Reinstate.</summary>
    public static bool Allows(BrandStatus current, BrandDecision decision) => (current, decision) switch
    {
        (BrandStatus.Pending, BrandDecision.Approve) => true,
        (BrandStatus.Pending, BrandDecision.Reject) => true,
        (BrandStatus.Approved, BrandDecision.Suspend) => true,
        (BrandStatus.Suspended, BrandDecision.Reinstate) => true,
        _ => false,
    };

    /// <summary>Rejecting, suspending and reinstating each need a reason; approving doesn't.</summary>
    public static bool RequiresReason(BrandDecision decision) => decision != BrandDecision.Approve;

    /// <summary>
    /// The new status and the reason to store: null for Approve, the trimmed reason otherwise. Throws
    /// <see cref="InvalidOperationException"/> for a decision <see cref="Allows"/> refuses and
    /// <see cref="ArgumentException"/> for a missing reason.
    /// </summary>
    public static BrandStatusChange Decide(BrandStatus current, BrandDecision decision, string? reason)
    {
        if (!Allows(current, decision))
            throw new InvalidOperationException($"{decision} is not allowed for a {current} brand.");
        if (RequiresReason(decision) && string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException($"{decision} needs a reason.", nameof(reason));

        return decision switch
        {
            BrandDecision.Approve => new BrandStatusChange(BrandStatus.Approved, null),
            BrandDecision.Reject => new BrandStatusChange(BrandStatus.Rejected, reason!.Trim()),
            BrandDecision.Suspend => new BrandStatusChange(BrandStatus.Suspended, reason!.Trim()),
            BrandDecision.Reinstate => new BrandStatusChange(BrandStatus.Approved, reason!.Trim()),
            _ => throw new ArgumentOutOfRangeException(nameof(decision), decision, "Unknown decision."),
        };
    }

    private static string ValueOf(BrandProfile p, BrandField field) => (field switch
    {
        BrandField.BrandName => p.BrandName,
        BrandField.OwnerName => p.OwnerName,
        BrandField.Province => p.Province,
        BrandField.Story => p.Story,
        BrandField.Logo => p.LogoPath,
        BrandField.DtiBnNo => p.DtiBnNo,
        BrandField.BirCorNo => p.BirCorNo,
        BrandField.ProofImage => p.ProofImagePath,
        BrandField.OwnerIdImage => p.OwnerIdImagePath,
        _ => throw new ArgumentOutOfRangeException(nameof(field), field, "Unknown field."),
    } ?? "").Trim();

    private static string DisplayName(BrandField field) => field switch
    {
        BrandField.BrandName => "brand name",
        BrandField.OwnerName => "owner name",
        BrandField.Province => "province",
        BrandField.Story => "story",
        BrandField.Logo => "logo",
        BrandField.DtiBnNo => "DTI no.",
        BrandField.BirCorNo => "BIR COR no.",
        BrandField.ProofImage => "proof image",
        BrandField.OwnerIdImage => "owner-ID image",
        _ => throw new ArgumentOutOfRangeException(nameof(field), field, "Unknown field."),
    };
}
