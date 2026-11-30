using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.Tests.Rules;

public class ProductRulesTests
{
    // Every Brand status × Hidden × Admin-suspended, with the product-management catalog-state table's label.
    public static TheoryData<BrandStatus, bool, bool, CatalogState> States() => new()
    {
        { BrandStatus.Approved, false, false, CatalogState.InCatalog },
        { BrandStatus.Approved, true, false, CatalogState.Hidden },
        { BrandStatus.Approved, false, true, CatalogState.SuspendedByAdmin },
        { BrandStatus.Approved, true, true, CatalogState.SuspendedByAdmin },
        { BrandStatus.Pending, false, false, CatalogState.NotInCatalog },
        { BrandStatus.Pending, true, false, CatalogState.Hidden },
        { BrandStatus.Pending, false, true, CatalogState.SuspendedByAdmin },
        { BrandStatus.Pending, true, true, CatalogState.SuspendedByAdmin },
        { BrandStatus.Rejected, false, false, CatalogState.NotInCatalog },
        { BrandStatus.Rejected, true, false, CatalogState.Hidden },
        { BrandStatus.Rejected, false, true, CatalogState.SuspendedByAdmin },
        { BrandStatus.Rejected, true, true, CatalogState.SuspendedByAdmin },
        { BrandStatus.Suspended, false, false, CatalogState.NotInCatalog },
        { BrandStatus.Suspended, true, false, CatalogState.Hidden },
        { BrandStatus.Suspended, false, true, CatalogState.SuspendedByAdmin },
        { BrandStatus.Suspended, true, true, CatalogState.SuspendedByAdmin },
    };

    [Theory]
    [MemberData(nameof(States))]
    public void StateFor_follows_the_catalog_state_table(BrandStatus brand, bool hidden, bool suspended, CatalogState expected) =>
        Assert.Equal(expected, ProductRules.StateFor(brand, hidden, suspended));

    [Theory]
    [MemberData(nameof(States))]
    public void IsListed_exactly_when_In_catalog(BrandStatus brand, bool hidden, bool suspended, CatalogState state) =>
        Assert.Equal(state == CatalogState.InCatalog, ProductRules.IsListed(brand, hidden, suspended));

    [Theory]
    [InlineData(CatalogState.InCatalog, "In catalog")]
    [InlineData(CatalogState.Hidden, "Hidden")]
    [InlineData(CatalogState.NotInCatalog, "Not in catalog")]
    [InlineData(CatalogState.SuspendedByAdmin, "Suspended by admin")]
    public void Label_for_each_state(CatalogState state, string expected) =>
        Assert.Equal(expected, ProductRules.Label(state));

    [Theory]
    [InlineData(null, "Waiting for verification")]
    [InlineData(BrandStatus.Pending, "Waiting for verification")]
    [InlineData(BrandStatus.Rejected, "Brand rejected — see the Brand tab")]
    [InlineData(BrandStatus.Suspended, "Brand suspended by admin — see the Brand tab")]
    [InlineData(BrandStatus.Approved, null)]
    public void AddProductNote_for_each_Brand_status(BrandStatus? brand, string? expected) =>
        Assert.Equal(expected, ProductRules.AddProductNote(brand));

    [Theory]
    [InlineData("philippines")]
    [InlineData("The Philippines")]
    [InlineData("Republic of the Philippines")]
    [InlineData("Pilipinas")]
    [InlineData("Filipinas")]
    [InlineData("PH")]
    [InlineData("P.H.")]
    [InlineData("PHL")]
    [InlineData("RP")]
    [InlineData("  PHILIPPINES! ")]
    public void IsPhilippines_accepts_the_spellings(string country) =>
        Assert.True(ProductRules.IsPhilippines(country));

    [Theory]
    [InlineData("Vietnam")]
    [InlineData("China")]
    [InlineData("Phuket")]
    [InlineData("")]
    public void IsPhilippines_refuses_other_places(string country) =>
        Assert.False(ProductRules.IsPhilippines(country));

    [Theory]
    [InlineData(OriginTag.PhMade, "Benguet", "PH-Made — Benguet")]
    [InlineData(OriginTag.PhDesigned, "Vietnam", "PH-Designed — Made in Vietnam")]
    [InlineData(OriginTag.DisclosedImport, "China", "Disclosed Import — Made in China")]
    public void OriginLine_names_the_tag_and_place(OriginTag tag, string madeIn, string expected) =>
        Assert.Equal(expected, ProductRules.OriginLine(tag, madeIn));

    [Theory]
    [InlineData(OriginTag.PhMade, "Made in the Philippines, by the brand or by any local partner or workshop")]
    [InlineData(OriginTag.PhDesigned, "Designed by the brand, made outside the Philippines by a partner manufacturer")]
    [InlineData(OriginTag.DisclosedImport, "Not designed by the brand; bought finished from abroad and resold")]
    public void Meaning_is_the_Section_5_text(OriginTag tag, string expected) =>
        Assert.Equal(expected, ProductRules.Meaning(tag));
}
