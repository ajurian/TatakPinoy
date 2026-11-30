using TatakPinoy.Models;

namespace TatakPinoy.Rules;

/// <summary>Where a product stands for Buyers, as the Seller's Products tab labels it.</summary>
public enum CatalogState
{
    InCatalog,
    Hidden,
    NotInCatalog,
    SuspendedByAdmin,
}

/// <summary>
/// The product display rules of SRS Section 5 "Product visibility" and "Origin tags". <see cref="IsListed"/>
/// is the pure mirror of <c>ProductRepository.ListedCondition</c>; ProductRepositoryTests checks they agree.
/// </summary>
public static class ProductRules
{
    /// <summary>Listed exactly when not Hidden, not Admin-suspended and the Brand is Approved.</summary>
    public static bool IsListed(BrandStatus brand, bool isHidden, bool isSuspended) =>
        !isHidden && !isSuspended && brand == BrandStatus.Approved;

    /// <summary>Admin-suspended wins, then Hidden, then a Brand that isn't Approved.</summary>
    public static CatalogState StateFor(BrandStatus brand, bool isHidden, bool isSuspended) =>
        isSuspended ? CatalogState.SuspendedByAdmin
        : isHidden ? CatalogState.Hidden
        : brand != BrandStatus.Approved ? CatalogState.NotInCatalog
        : CatalogState.InCatalog;

    public static string Label(CatalogState state) => state switch
    {
        CatalogState.InCatalog => "In catalog",
        CatalogState.Hidden => "Hidden",
        CatalogState.NotInCatalog => "Not in catalog",
        CatalogState.SuspendedByAdmin => "Suspended by admin",
        _ => throw new ArgumentOutOfRangeException(nameof(state), state, "Unknown catalog state."),
    };

    /// <summary>The US01-S4 note beside a disabled [Add Product]; null exactly when the Brand is Approved.</summary>
    public static string? AddProductNote(BrandStatus? brand) => brand switch
    {
        BrandStatus.Approved => null,
        BrandStatus.Rejected => "Brand rejected — see the Brand tab",
        BrandStatus.Suspended => "Brand suspended by admin — see the Brand tab",
        _ => "Waiting for verification",
    };

    private static readonly HashSet<string> PhilippineNames =
        new(["philippines", "thephilippines", "republicofthephilippines", "pilipinas", "filipinas", "ph", "phl", "rp"],
            StringComparer.Ordinal);

    /// <summary>
    /// True when <paramref name="country"/> names the Philippines, ignoring case, spaces and punctuation
    /// ("The Philippines", "P.H.", "RP"). PH-Designed and Disclosed Import can't be made there.
    /// </summary>
    public static bool IsPhilippines(string country)
    {
        var letters = new string(country.Where(char.IsLetter).Select(char.ToLowerInvariant).ToArray());
        return PhilippineNames.Contains(letters);
    }

    /// <summary>"PH-Made — Benguet" or "PH-Designed — Made in Vietnam". The product page prefixes "Origin: ".</summary>
    public static string OriginLine(OriginTag tag, string madeIn) =>
        tag == OriginTag.PhMade
            ? $"{OriginTagText.ToText(tag)} — {madeIn}"
            : $"{OriginTagText.ToText(tag)} — Made in {madeIn}";

    /// <summary>The tag's meaning from SRS Section 5, shown under ProductEditForm's Origin tag.</summary>
    public static string Meaning(OriginTag tag) => tag switch
    {
        OriginTag.PhMade => "Made in the Philippines, by the brand or by any local partner or workshop",
        OriginTag.PhDesigned => "Designed by the brand, made outside the Philippines by a partner manufacturer",
        OriginTag.DisclosedImport => "Not designed by the brand; bought finished from abroad and resold",
        _ => throw new ArgumentOutOfRangeException(nameof(tag), tag, "Unknown origin tag."),
    };
}
