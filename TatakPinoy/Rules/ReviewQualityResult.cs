namespace TatakPinoy.Rules;

/// <summary>The Review quality check's outcome. Hint is null exactly when Passed.</summary>
public sealed record ReviewQualityResult(bool Passed, string? Hint)
{
    public static ReviewQualityResult Pass { get; } = new(true, null);
    public static ReviewQualityResult Fail(string hint) => new(false, hint);
}
