namespace TatakPinoy.Models;

/// <summary>
/// The one two-way mapping between <see cref="OriginTag"/> and its database and display text
/// (ADR-0003, SRS Appendix A). Matching is exact.
/// </summary>
public static class OriginTagText
{
    public const string PhMade = "PH-Made";
    public const string PhDesigned = "PH-Designed";
    public const string DisclosedImport = "Disclosed Import";

    /// <summary>The three texts in Appendix A order.</summary>
    public static IReadOnlyList<string> All { get; } = [PhMade, PhDesigned, DisclosedImport];

    public static string ToText(OriginTag tag) => tag switch
    {
        OriginTag.PhMade => PhMade,
        OriginTag.PhDesigned => PhDesigned,
        OriginTag.DisclosedImport => DisclosedImport,
        _ => throw new ArgumentOutOfRangeException(nameof(tag), tag, "Unknown origin tag."),
    };

    public static OriginTag Parse(string text) => text switch
    {
        PhMade => OriginTag.PhMade,
        PhDesigned => OriginTag.PhDesigned,
        DisclosedImport => OriginTag.DisclosedImport,
        _ => throw new ArgumentException($"'{text}' is not an origin tag. Use PH-Made, PH-Designed or Disclosed Import.", nameof(text)),
    };

    public static bool TryParse(string text, out OriginTag tag)
    {
        switch (text)
        {
            case PhMade: tag = OriginTag.PhMade; return true;
            case PhDesigned: tag = OriginTag.PhDesigned; return true;
            case DisclosedImport: tag = OriginTag.DisclosedImport; return true;
            default: tag = default; return false;
        }
    }
}
