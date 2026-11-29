namespace TatakPinoy.Models;

/// <summary>
/// Products.OriginTag. The database text ("PH-Made", "PH-Designed", "Disclosed Import") isn't a
/// legal C# name, so <see cref="OriginTagText"/> maps between the two (ADR-0003).
/// </summary>
public enum OriginTag
{
    PhMade,
    PhDesigned,
    DisclosedImport,
}
