namespace TatakPinoy.Rules;

/// <summary>How the Buyer sorts the catalog (FR-15).</summary>
public enum CatalogSort
{
    Newest,
    PriceLowToHigh,
    PriceHighToLow,
    HighestRated,
}

/// <summary>
/// The catalog's sort (FR-15, product-catalog spec), over the newest-first list that ProductRepository.Search returns.
/// LINQ's ordering is stable, so every tie stays newest first.
/// </summary>
public static class CatalogSorting
{
    /// <summary>The sort choices with their labels, in the order "Sort by" shows them.</summary>
    public static IReadOnlyList<(CatalogSort Sort, string Label)> Choices { get; } =
    [
        (CatalogSort.Newest, "Newest first"),
        (CatalogSort.PriceLowToHigh, "Price: low to high"),
        (CatalogSort.PriceHighToLow, "Price: high to low"),
        (CatalogSort.HighestRated, "Highest rated"),
    ];

    /// <summary>
    /// The same products in the picked order. "Highest rated" compares the average as the card prints it, with one
    /// decimal, then the buyer count, so the order always agrees with the cards. Products with no reviews come last.
    /// </summary>
    public static IReadOnlyList<CatalogItem> Apply(IReadOnlyList<CatalogItem> newestFirst, CatalogSort sort,
                                                   IReadOnlyDictionary<int, RatingSummary> ratings)
    {
        RatingSummary RatingOf(CatalogItem item) => ratings.GetValueOrDefault(item.ProductId, RatingSummary.None);

        return sort switch
        {
            CatalogSort.Newest => newestFirst,
            CatalogSort.PriceLowToHigh => newestFirst.OrderBy(i => i.Price).ToList(),
            CatalogSort.PriceHighToLow => newestFirst.OrderByDescending(i => i.Price).ToList(),
            CatalogSort.HighestRated => newestFirst
                .OrderByDescending(i => Shown(RatingOf(i).Average))
                .ThenByDescending(i => RatingOf(i).Buyers)
                .ToList(),
            _ => throw new ArgumentOutOfRangeException(nameof(sort), sort, "Unknown sort."),
        };
    }

    // DisplayFormat.Rating prints one decimal, half away from zero. No average sorts below every real one.
    private static decimal Shown(decimal? average) =>
        average is { } value ? Math.Round(value, 1, MidpointRounding.AwayFromZero) : 0m;
}
