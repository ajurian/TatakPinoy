using TatakPinoy.Rules;

namespace TatakPinoy.Tests.Rules;

public class RegionsTests
{
    [Fact]
    public void Eighteen_regions_in_appendix_a_order() =>
        Assert.Equal(
            ["NCR", "CAR", "I", "II", "III", "IV-A", "MIMAROPA", "V", "VI", "VII", "VIII", "NIR",
             "IX", "X", "XI", "XII", "XIII", "BARMM"],
            Regions.All.Select(r => r.Code));

    [Theory]
    [InlineData("NCR", "National Capital Region", IslandGroup.Luzon)]
    [InlineData("CAR", "Cordillera Administrative Region", IslandGroup.Luzon)]
    [InlineData("IV-A", "CALABARZON", IslandGroup.Luzon)]
    [InlineData("MIMAROPA", "MIMAROPA Region", IslandGroup.Luzon)]
    [InlineData("V", "Bicol Region", IslandGroup.Luzon)]
    [InlineData("VI", "Western Visayas", IslandGroup.Visayas)]
    [InlineData("NIR", "Negros Island Region", IslandGroup.Visayas)]
    [InlineData("IX", "Zamboanga Peninsula", IslandGroup.Mindanao)]
    [InlineData("XI", "Davao Region", IslandGroup.Mindanao)]
    [InlineData("BARMM", "Bangsamoro Autonomous Region in Muslim Mindanao", IslandGroup.Mindanao)]
    public void Region_names_and_island_groups(string code, string name, IslandGroup group)
    {
        Assert.Equal(name, Regions.All.Single(r => r.Code == code).Name);
        Assert.Equal(group, Regions.IslandGroupOf(code));
    }

    [Fact]
    public void Island_group_counts_are_8_luzon_4_visayas_6_mindanao()
    {
        Assert.Equal(8, Regions.All.Count(r => r.IslandGroup == IslandGroup.Luzon));
        Assert.Equal(4, Regions.All.Count(r => r.IslandGroup == IslandGroup.Visayas));
        Assert.Equal(6, Regions.All.Count(r => r.IslandGroup == IslandGroup.Mindanao));
    }

    [Fact]
    public void Eighty_five_unique_provinces()
    {
        Assert.Equal(85, Regions.Provinces.Count);
        Assert.Equal(85, Regions.Provinces.Distinct(StringComparer.Ordinal).Count());
    }

    [Fact]
    public void Provinces_are_ordered_by_region_then_name()
    {
        var regionOrder = Regions.All.Select(r => r.Code).ToList();
        var expected = Regions.Provinces
            .OrderBy(p => regionOrder.IndexOf(Regions.RegionOf(p)))
            .ThenBy(p => p, StringComparer.OrdinalIgnoreCase);
        Assert.Equal(expected, Regions.Provinces);
    }

    [Theory]
    [InlineData("Negros Occidental", "NIR")]
    [InlineData("Negros Oriental", "NIR")]
    [InlineData("Siquijor", "NIR")]
    [InlineData("Sulu", "IX")]
    [InlineData("Metro Manila", "NCR")]
    [InlineData("Isabela", "II")]
    [InlineData("City of Isabela", "IX")]
    [InlineData("Special Geographic Area", "BARMM")]
    [InlineData("Benguet", "CAR")]
    [InlineData("Mountain Province", "CAR")]
    [InlineData("Davao del Sur", "XI")]
    [InlineData("Davao de Oro", "XI")]
    [InlineData("Palawan", "MIMAROPA")]
    public void Province_maps_to_region(string province, string region) =>
        Assert.Equal(region, Regions.RegionOf(province));

    [Fact]
    public void Every_region_has_a_province() =>
        Assert.All(Regions.All, r => Assert.Contains(Regions.Provinces, p => Regions.RegionOf(p) == r.Code));

    [Theory]
    [InlineData("Compostela Valley")]
    [InlineData("North Cotabato")]
    [InlineData("benguet")]
    [InlineData("")]
    public void Unknown_province_is_refused(string name)
    {
        Assert.False(Regions.IsProvince(name));
        Assert.Throws<ArgumentException>(() => Regions.RegionOf(name));
    }

    [Fact]
    public void Unknown_region_is_refused() =>
        Assert.Throws<ArgumentException>(() => Regions.IslandGroupOf("XIV"));
}
