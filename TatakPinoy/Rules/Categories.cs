namespace TatakPinoy.Rules;

/// <summary>The fixed product categories from SRS Appendix A, matched exactly (ADR-0003).</summary>
public static class Categories
{
    public static IReadOnlyList<string> All { get; } =
        ["Fashion", "Bags & Accessories", "Footwear", "Beauty", "Crafts & Home"];

    public static bool IsCategory(string name) => All.Contains(name, StringComparer.Ordinal);
}
