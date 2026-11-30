using TatakPinoy.Models;

namespace TatakPinoy.Rules;

/// <summary>An Admin decision's result: the new status and the reason to store (null for Approve).</summary>
public sealed record BrandStatusChange(BrandStatus Status, string? Reason);
