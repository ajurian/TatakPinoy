using TatakPinoy.Models;

namespace TatakPinoy.Rules;

/// <summary>
/// What a Seller's save does to the Brand status. On a submission the repository sets the status to
/// Pending, SubmittedAt to now and clears StatusReason.
/// </summary>
public sealed record BrandSave(BrandStatus Status, bool IsSubmission);
