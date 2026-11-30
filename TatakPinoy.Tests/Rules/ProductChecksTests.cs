using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.Tests.Rules;

public class ProductChecksTests
{
    private static readonly ProductInput Valid = new(
        "Inabel Throw", "Crafts & Home", 1250m, 12, "Handwoven in Ilocos.", "Cotton",
        "C:/pictures/throw.png", OriginTag.PhMade, "Ilocos Norte", null);

    private static string? ErrorFor(ProductInput input, ProductField field) =>
        ProductChecks.Check(input).Errors.GetValueOrDefault(field);

    // --- Messages: the exact spec text ---

    [Fact]
    public void Messages_match_the_spec()
    {
        Assert.Equal("Enter the product name.", InputChecks.EnterProductName);
        Assert.Equal("Pick a category.", InputChecks.PickCategory);
        Assert.Equal("Enter a price above ₱0.00.", InputChecks.EnterPrice);
        Assert.Equal("Describe the product.", InputChecks.DescribeProduct);
        Assert.Equal("List the materials.", InputChecks.ListMaterials);
        Assert.Equal("Choose a product image.", InputChecks.ChooseProductImage);
        Assert.Equal("Pick an origin tag.", InputChecks.PickOriginTag);
        Assert.Equal("Pick the province where it's made.", InputChecks.PickMadeProvince);
        Assert.Equal("Enter the country where it's made.", InputChecks.EnterMadeCountry);
        Assert.Equal("Pick PH-Made for a product made in the Philippines.", InputChecks.MadeInPhilippines);
        Assert.Equal("Your brand isn't approved right now, so the product wasn't added.", InputChecks.BrandNotApproved);
        Assert.Equal("The product couldn't be saved. Nothing was changed.", InputChecks.ProductSaveFailed);
        Assert.Equal("Couldn't load your products. Select the Products tab again to retry.", InputChecks.ProductsLoadFailed);
        Assert.Equal("Suspended by admin — only the admin can change this.", InputChecks.SuspendedByAdminNote);
        Assert.Equal("You haven't added any products yet.", InputChecks.NoProductsYet);
        Assert.Equal("This product is no longer in the catalog.", InputChecks.ProductNoLongerListed);
        Assert.Equal("This brand is no longer in the catalog.", InputChecks.BrandNoLongerListed);
        Assert.Equal("Couldn't refresh the catalog. Try again.", InputChecks.CatalogRefreshFailed);
        Assert.Equal("No products match these filters", InputChecks.NoProductsMatch);
        Assert.Equal("This brand has no products in the catalog right now.", InputChecks.BrandHasNoProducts);
        Assert.Equal("Search products or brands", InputChecks.SearchPlaceholder);
    }

    [Fact]
    public void Message_methods_name_the_product_and_stock()
    {
        Assert.Equal("The stock changed to 10 while you were editing. Check it and save again.", InputChecks.StockChanged(10));
        Assert.Equal("Inabel Throw added.", InputChecks.ProductAdded("Inabel Throw"));
        Assert.Equal("Inabel Throw saved.", InputChecks.ProductSaved("Inabel Throw"));
        Assert.Equal("Inabel Throw is hidden. Buyers can't see it now.", InputChecks.ProductHidden("Inabel Throw"));
        Assert.Equal("Inabel Throw is no longer hidden.", InputChecks.ProductUnhidden("Inabel Throw"));
        Assert.Equal("Couldn't change Inabel Throw. Try again.", InputChecks.ProductChangeFailed("Inabel Throw"));
    }

    // --- Blank or missing fields ---

    [Fact]
    public void Valid_input_has_no_errors_and_a_draft()
    {
        var check = ProductChecks.Check(Valid);

        Assert.Empty(check.Errors);
        Assert.NotNull(check.Draft);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Blank_name(string? name) =>
        Assert.Equal(InputChecks.EnterProductName, ErrorFor(Valid with { Name = name }, ProductField.Name));

    [Theory]
    [InlineData(null)]
    [InlineData("Toys")]
    public void Missing_or_unknown_category(string? category) =>
        Assert.Equal(InputChecks.PickCategory, ErrorFor(Valid with { Category = category }, ProductField.Category));

    [Fact]
    public void Price_zero() =>
        Assert.Equal(InputChecks.EnterPrice, ErrorFor(Valid with { Price = 0m }, ProductField.Price));

    [Fact]
    public void Price_one_centavo_is_fine() =>
        Assert.Null(ErrorFor(Valid with { Price = 0.01m }, ProductField.Price));

    [Fact]
    public void Blank_description() =>
        Assert.Equal(InputChecks.DescribeProduct, ErrorFor(Valid with { Description = " " }, ProductField.Description));

    [Fact]
    public void Blank_materials() =>
        Assert.Equal(InputChecks.ListMaterials, ErrorFor(Valid with { Materials = null }, ProductField.Materials));

    [Fact]
    public void Missing_image() =>
        Assert.Equal(InputChecks.ChooseProductImage, ErrorFor(Valid with { ImagePath = null }, ProductField.Image));

    [Fact]
    public void Missing_origin_tag() =>
        Assert.Equal(InputChecks.PickOriginTag, ErrorFor(Valid with { OriginTag = null }, ProductField.OriginTag));

    [Theory]
    [InlineData(null)]
    [InlineData("Atlantis")]
    public void PH_Made_needs_a_listed_province(string? province) =>
        Assert.Equal(InputChecks.PickMadeProvince, ErrorFor(Valid with { Province = province }, ProductField.Province));

    [Theory]
    [InlineData(OriginTag.PhDesigned)]
    [InlineData(OriginTag.DisclosedImport)]
    public void Import_tags_need_a_country(OriginTag tag) =>
        Assert.Equal(InputChecks.EnterMadeCountry,
            ErrorFor(Valid with { OriginTag = tag, Country = "  " }, ProductField.Country));

    [Fact]
    public void Stock_zero_is_allowed() =>
        Assert.Empty(ProductChecks.Check(Valid with { Stock = 0 }).Errors);

    // --- Limits: one over each ---

    [Fact]
    public void Name_over_100()
    {
        Assert.Null(ErrorFor(Valid with { Name = new string('a', 100) }, ProductField.Name));
        Assert.Equal("Use at most 100 characters.", ErrorFor(Valid with { Name = new string('a', 101) }, ProductField.Name));
    }

    [Fact]
    public void Description_over_2000()
    {
        Assert.Null(ErrorFor(Valid with { Description = new string('a', 2000) }, ProductField.Description));
        Assert.Equal("Use at most 2000 characters.",
            ErrorFor(Valid with { Description = new string('a', 2001) }, ProductField.Description));
    }

    [Fact]
    public void Materials_over_200()
    {
        Assert.Null(ErrorFor(Valid with { Materials = new string('a', 200) }, ProductField.Materials));
        Assert.Equal("Use at most 200 characters.",
            ErrorFor(Valid with { Materials = new string('a', 201) }, ProductField.Materials));
    }

    [Fact]
    public void Country_over_60()
    {
        var imported = Valid with { OriginTag = OriginTag.PhDesigned };
        Assert.Null(ErrorFor(imported with { Country = new string('a', 60) }, ProductField.Country));
        Assert.Equal("Use at most 60 characters.",
            ErrorFor(imported with { Country = new string('a', 61) }, ProductField.Country));
    }

    [Theory]
    [InlineData(100_000.01)]
    [InlineData(-1)]
    [InlineData(10.005)]
    public void Price_outside_the_control_range_is_a_bug(double price) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => ProductChecks.Check(Valid with { Price = (decimal)price }));

    [Theory]
    [InlineData(-1)]
    [InlineData(10_001)]
    public void Stock_outside_the_control_range_is_a_bug(int stock) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => ProductChecks.Check(Valid with { Stock = stock }));

    // --- Made in ---

    [Theory]
    [InlineData(OriginTag.PhDesigned, "philippines")]
    [InlineData(OriginTag.DisclosedImport, "The Philippines")]
    [InlineData(OriginTag.DisclosedImport, "Republic of the Philippines")]
    [InlineData(OriginTag.DisclosedImport, "PH")]
    [InlineData(OriginTag.DisclosedImport, "Pilipinas")]
    public void The_Philippines_is_refused_for_import_tags(OriginTag tag, string country) =>
        Assert.Equal(InputChecks.MadeInPhilippines,
            ErrorFor(Valid with { OriginTag = tag, Country = country }, ProductField.Country));

    [Fact]
    public void PH_Made_stores_the_province_and_ignores_the_country()
    {
        var draft = ProductChecks.Check(Valid with { Province = "Benguet", Country = "philippines" }).Draft!;

        Assert.Equal(OriginTag.PhMade, draft.OriginTag);
        Assert.Equal("Benguet", draft.MadeIn);
    }

    [Fact]
    public void Import_tags_store_the_trimmed_country_and_ignore_the_province()
    {
        var check = ProductChecks.Check(Valid with { OriginTag = OriginTag.PhDesigned, Province = null, Country = " Vietnam " });

        Assert.Empty(check.Errors);
        Assert.Equal(OriginTag.PhDesigned, check.Draft!.OriginTag);
        Assert.Equal("Vietnam", check.Draft.MadeIn);
    }

    // --- All at once ---

    [Fact]
    public void Every_failure_comes_back_at_once_with_no_draft()
    {
        var check = ProductChecks.Check(new ProductInput(" ", null, 0m, 0, null, null, null, null, null, null));

        Assert.Null(check.Draft);
        Assert.Equal(
            [ProductField.Name, ProductField.Category, ProductField.Price, ProductField.Description,
             ProductField.Materials, ProductField.Image, ProductField.OriginTag],
            check.Errors.Keys.Order());
    }

    [Fact]
    public void Name_blank_and_no_origin_tag_both_show()
    {
        var check = ProductChecks.Check(Valid with { Name = "", OriginTag = null });

        Assert.Equal(InputChecks.EnterProductName, check.Errors[ProductField.Name]);
        Assert.Equal(InputChecks.PickOriginTag, check.Errors[ProductField.OriginTag]);
        Assert.Equal(2, check.Errors.Count);
        Assert.Null(check.Draft);
    }

    [Fact]
    public void Draft_holds_trimmed_values()
    {
        var draft = ProductChecks.Check(Valid with
        {
            Name = "  Inabel Throw ", Description = " Handwoven. ", Materials = " Cotton ", ImagePath = " C:/a.png ",
        }).Draft!;

        Assert.Equal(new ProductDraft("Inabel Throw", "Crafts & Home", 1250m, 12, "Handwoven.", "Cotton",
            "C:/a.png", OriginTag.PhMade, "Ilocos Norte"), draft);
    }
}
