using System.Text;
using TatakPinoy.Models;

namespace TatakPinoy.Rules;

/// <summary>
/// The catalog's filter values (FR-13, FR-14). An empty OriginTags set means all three tags; a null
/// Category or RegionCode means any. RegionCode is the Brand region, not where the product was made.
/// </summary>
public sealed record CatalogFilter(string Search, string? Category, string? RegionCode,
                                   IReadOnlySet<OriginTag> OriginTags, decimal MinPrice, decimal MaxPrice)
{
    /// <summary>The top of the price filter, equal to the highest price a product can have.</summary>
    public const decimal PriceCeiling = 100_000m;

    /// <summary>The catalog as BuyerMainForm opens it: every listed product.</summary>
    public static CatalogFilter Default { get; } =
        new("", null, null, new HashSet<OriginTag>(), 0m, PriceCeiling);

    /// <summary>
    /// Keeps the range valid: when the minimum changed and passed the maximum, the maximum rises to it;
    /// when the maximum changed and dropped below the minimum, the minimum falls to it.
    /// </summary>
    public static (decimal Min, decimal Max) AdjustRange(decimal min, decimal max, bool minChanged)
    {
        if (min <= max)
            return (min, max);
        return minChanged ? (min, min) : (max, max);
    }

    /// <summary>
    /// The trimmed search as a T-SQL LIKE "contains" pattern, with [, % and _ escaped by brackets so they
    /// match themselves. Used with no ESCAPE clause.
    /// </summary>
    public static string LikePattern(string search)
    {
        var pattern = new StringBuilder("%");
        foreach (var c in search.Trim())
        {
            pattern.Append(c switch
            {
                '[' => "[[]",
                '%' => "[%]",
                '_' => "[_]",
                _ => c.ToString(),
            });
        }
        return pattern.Append('%').ToString();
    }
}
