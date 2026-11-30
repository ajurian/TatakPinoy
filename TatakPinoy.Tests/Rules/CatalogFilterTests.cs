using TatakPinoy.Rules;

namespace TatakPinoy.Tests.Rules;

public class CatalogFilterTests
{
    [Fact]
    public void Default_is_empty_search_any_category_region_and_tag_and_0_to_100000()
    {
        var d = CatalogFilter.Default;

        Assert.Equal("", d.Search);
        Assert.Null(d.Category);
        Assert.Null(d.RegionCode);
        Assert.Empty(d.OriginTags);
        Assert.Equal(0m, d.MinPrice);
        Assert.Equal(100_000m, d.MaxPrice);
        Assert.Equal(100_000m, CatalogFilter.PriceCeiling);
    }

    [Fact]
    public void Minimum_raised_above_the_maximum_raises_the_maximum() =>
        Assert.Equal((1500m, 1500m), CatalogFilter.AdjustRange(1500m, 1000m, minChanged: true));

    [Fact]
    public void Maximum_lowered_below_the_minimum_lowers_the_minimum() =>
        Assert.Equal((500m, 500m), CatalogFilter.AdjustRange(1500m, 500m, minChanged: false));

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void A_valid_range_is_left_alone(bool minChanged) =>
        Assert.Equal((800m, 1300m), CatalogFilter.AdjustRange(800m, 1300m, minChanged));

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void An_equal_range_is_valid(bool minChanged) =>
        Assert.Equal((900m, 900m), CatalogFilter.AdjustRange(900m, 900m, minChanged));

    [Theory]
    [InlineData("  Habi ", "%Habi%")]
    [InlineData("habi co.", "%habi co.%")]
    [InlineData("%", "%[%]%")]
    [InlineData("_", "%[_]%")]
    [InlineData("[", "%[[]%")]
    [InlineData("50% [off]_now", "%50[%] [[]off][_]now%")]
    public void LikePattern_trims_escapes_and_wraps(string search, string expected) =>
        Assert.Equal(expected, CatalogFilter.LikePattern(search));
}
