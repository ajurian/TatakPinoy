using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.Tests.Rules;

/// <summary>
/// The catalog's sort (FR-15, product-catalog spec). Every list here starts newest first, as
/// ProductRepository.Search returns it, so the ids count down from the newest product.
/// </summary>
public class CatalogSortingTests
{
    private static readonly Dictionary<int, RatingSummary> NoRatings = [];

    private static CatalogItem Item(int id, decimal price = 100m) => new(id, $"TP-{id:000000}", $"Product {id}",
        "Bags", price, 5, "Images/products/x.png", OriginTag.PhMade, "Benguet", 1, "Habi Co.",
        new DateTime(2026, 11, 1).AddDays(id));

    private static IEnumerable<int> Sorted(CatalogSort sort, IReadOnlyList<CatalogItem> newestFirst,
                                           Dictionary<int, RatingSummary>? ratings = null) =>
        CatalogSorting.Apply(newestFirst, sort, ratings ?? NoRatings).Select(i => i.ProductId);

    [Fact]
    public void The_choices_are_the_spec_labels_in_order() =>
        Assert.Equal(
            [
                (CatalogSort.Newest, "Newest first"),
                (CatalogSort.PriceLowToHigh, "Price: low to high"),
                (CatalogSort.PriceHighToLow, "Price: high to low"),
                (CatalogSort.HighestRated, "Highest rated"),
            ],
            CatalogSorting.Choices);

    [Fact]
    public void Newest_keeps_the_newest_first_order() =>
        Assert.Equal([3, 2, 1], Sorted(CatalogSort.Newest, [Item(3, 850m), Item(2, 299m), Item(1, 1250m)]));

    [Fact]
    public void Price_sorts_order_by_price() // 1,250.00, 299.00 and 850.00
    {
        CatalogItem[] items = [Item(3, 1250m), Item(2, 299m), Item(1, 850m)];

        Assert.Equal([2, 1, 3], Sorted(CatalogSort.PriceLowToHigh, items));
        Assert.Equal([3, 1, 2], Sorted(CatalogSort.PriceHighToLow, items));
    }

    [Fact]
    public void Equal_prices_stay_newest_first_in_both_directions()
    {
        CatalogItem[] items = [Item(4, 850m), Item(3, 1250m), Item(2, 850m), Item(1, 299m)];

        Assert.Equal([1, 4, 2, 3], Sorted(CatalogSort.PriceLowToHigh, items));
        Assert.Equal([3, 4, 2, 1], Sorted(CatalogSort.PriceHighToLow, items));
    }

    [Fact]
    public void Highest_rated_orders_by_average_then_buyers_with_unrated_last()
    {
        var ratings = new Dictionary<int, RatingSummary>
        {
            [5] = new(4.5m, 2), [4] = new(5.0m, 1), [2] = new(4.5m, 12),
        };

        Assert.Equal([4, 2, 5, 3], Sorted(CatalogSort.HighestRated, [Item(5), Item(4), Item(3), Item(2)], ratings));
    }

    [Fact]
    public void Averages_the_card_shows_alike_are_ordered_by_buyers() // both read "4.5 ★"
    {
        var ratings = new Dictionary<int, RatingSummary> { [2] = new(4.54m, 2), [1] = new(4.46m, 12) };

        Assert.Equal([1, 2], Sorted(CatalogSort.HighestRated, [Item(2), Item(1)], ratings));
    }

    [Fact]
    public void The_average_rounds_half_away_from_zero_as_the_card_does() // 4.45 reads "4.5 ★", like 4.5
    {
        var ratings = new Dictionary<int, RatingSummary> { [2] = new(4.5m, 2), [1] = new(4.45m, 20) };

        Assert.Equal("4.5 ★ (20 buyers)", DisplayFormat.Rating(4.45m, 20));
        Assert.Equal([1, 2], Sorted(CatalogSort.HighestRated, [Item(2), Item(1)], ratings));
    }

    [Fact]
    public void Unrated_and_equally_rated_products_stay_newest_first()
    {
        var ratings = new Dictionary<int, RatingSummary> { [5] = new(4m, 3), [2] = new(4m, 3) };

        Assert.Equal([5, 2, 4, 3, 1],
            Sorted(CatalogSort.HighestRated, [Item(5), Item(4), Item(3), Item(2), Item(1)], ratings));
    }

    [Theory]
    [InlineData(CatalogSort.Newest)]
    [InlineData(CatalogSort.PriceLowToHigh)]
    [InlineData(CatalogSort.PriceHighToLow)]
    [InlineData(CatalogSort.HighestRated)]
    public void Every_sort_keeps_the_same_products_and_an_empty_list_empty(CatalogSort sort)
    {
        CatalogItem[] items = [Item(3, 5m), Item(2, 9m), Item(1, 7m)];

        Assert.Equal(items.ToHashSet(), CatalogSorting.Apply(items, sort, NoRatings).ToHashSet());
        Assert.Equal(3, CatalogSorting.Apply(items, sort, NoRatings).Count);
        Assert.Empty(CatalogSorting.Apply([], sort, NoRatings));
    }
}
