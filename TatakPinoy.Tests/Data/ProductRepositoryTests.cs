using TatakPinoy.Data;
using TatakPinoy.Models;
using TatakPinoy.Rules;
using static TatakPinoy.Tests.Data.ProductTestData;

namespace TatakPinoy.Tests.Data;

/// <summary>ProductRepository against TatakPinoy_Test. Each test inserts its own Seller and Brand.</summary>
[Collection("Database")]
public sealed class ProductRepositoryTests(DatabaseFixture db)
{
    private readonly ProductRepository _products = new(db.ConnectionString);

    private Product Stored(int brandId, int productId) =>
        _products.ListByBrand(brandId).Single(p => p.ProductId == productId);

    // --- Seller side: Insert ---

    [Fact]
    public void Insert_for_an_Approved_brand_stores_every_field_with_a_product_code()
    {
        var brand = NewBrand(db.ConnectionString);

        var id = _products.Insert(brand, Draft, Created);

        Assert.NotNull(id);
        var p = Stored(brand, id.Value);
        Assert.Equal(brand, p.BrandId);
        Assert.Equal($"TP-{id.Value:D6}", p.ProductCode);
        Assert.Equal(Draft, new ProductDraft(p.Name, p.Category, p.Price, p.Stock, p.Description, p.Materials,
            p.ImagePath, p.OriginTag, p.MadeIn));
        Assert.False(p.IsHidden);
        Assert.False(p.IsSuspended);
        Assert.Equal(Created, p.CreatedAt);
    }

    [Theory]
    [InlineData(BrandStatus.Pending)]
    [InlineData(BrandStatus.Rejected)]
    [InlineData(BrandStatus.Suspended)]
    public void Insert_for_a_brand_that_isnt_Approved_adds_nothing(BrandStatus status)
    {
        var brand = NewBrand(db.ConnectionString, status);

        Assert.Null(_products.Insert(brand, Draft, Created));
        Assert.Empty(_products.ListByBrand(brand));
    }

    [Fact]
    public void Insert_stores_the_PH_Designed_tag_text()
    {
        var brand = NewBrand(db.ConnectionString);

        var id = _products.Insert(brand, Draft with { OriginTag = OriginTag.PhDesigned, MadeIn = "Vietnam" }, Created)!.Value;

        var p = Stored(brand, id);
        Assert.Equal((OriginTag.PhDesigned, "Vietnam"), (p.OriginTag, p.MadeIn));
    }

    // --- ListByBrand ---

    [Fact]
    public void ListByBrand_returns_only_that_brands_products_newest_first()
    {
        var brand = NewBrand(db.ConnectionString);
        var other = NewBrand(db.ConnectionString);
        var older = NewProduct(db.ConnectionString, brand, createdAt: Created);
        var newer = NewProduct(db.ConnectionString, brand, createdAt: Created.AddHours(1), hidden: true);
        var sameTimeLaterId = NewProduct(db.ConnectionString, brand, createdAt: Created.AddHours(1), suspended: true);
        NewProduct(db.ConnectionString, other);

        var list = _products.ListByBrand(brand);

        Assert.Equal([sameTimeLaterId, newer, older], list.Select(p => p.ProductId));
        Assert.True(list[1].IsHidden);
        Assert.True(list[0].IsSuspended);
    }

    // --- Update ---

    [Fact]
    public void Update_with_the_right_stock_writes_every_field_and_keeps_the_flags_and_CreatedAt()
    {
        var brand = NewBrand(db.ConnectionString);
        var id = NewProduct(db.ConnectionString, brand, hidden: true, suspended: true);
        var after = new ProductDraft("Inabel Runner", "Fashion", 990.50m, 3, "New.", "Abaca",
            "Images/products/new.png", OriginTag.DisclosedImport, "China");

        Assert.True(_products.Update(id, brand, Draft.Stock, after));

        var p = Stored(brand, id);
        Assert.Equal(after, new ProductDraft(p.Name, p.Category, p.Price, p.Stock, p.Description, p.Materials,
            p.ImagePath, p.OriginTag, p.MadeIn));
        Assert.True(p.IsHidden);
        Assert.True(p.IsSuspended);
        Assert.Equal(Created, p.CreatedAt);
    }

    [Fact]
    public void Update_with_a_stale_stock_changes_nothing()
    {
        var brand = NewBrand(db.ConnectionString);
        var id = NewProduct(db.ConnectionString, brand);
        SetStock(db.ConnectionString, id, 10);

        Assert.False(_products.Update(id, brand, 12, Draft with { Name = "Stale", Stock = 12 }));

        var p = Stored(brand, id);
        Assert.Equal(("Inabel Throw", 10), (p.Name, p.Stock));
    }

    [Fact]
    public void Update_with_another_brands_id_changes_nothing()
    {
        var brand = NewBrand(db.ConnectionString);
        var other = NewBrand(db.ConnectionString);
        var id = NewProduct(db.ConnectionString, brand);

        Assert.False(_products.Update(id, other, Draft.Stock, Draft with { Name = "Taken over" }));
        Assert.Equal("Inabel Throw", Stored(brand, id).Name);
    }

    [Fact]
    public void StockOf_returns_the_current_stock_or_null()
    {
        var brand = NewBrand(db.ConnectionString);
        var id = NewProduct(db.ConnectionString, brand);
        SetStock(db.ConnectionString, id, 7);

        Assert.Equal(7, _products.StockOf(id));
        Assert.Null(_products.StockOf(-1));
    }

    // --- SetHidden ---

    [Fact]
    public void SetHidden_sets_and_clears_the_flag()
    {
        var brand = NewBrand(db.ConnectionString);
        var id = NewProduct(db.ConnectionString, brand);

        Assert.True(_products.SetHidden(id, brand, true));
        Assert.True(Stored(brand, id).IsHidden);
        Assert.True(_products.SetHidden(id, brand, false));
        Assert.False(Stored(brand, id).IsHidden);
    }

    [Fact]
    public void SetHidden_refuses_an_Admin_suspended_product()
    {
        var brand = NewBrand(db.ConnectionString);
        var id = NewProduct(db.ConnectionString, brand, suspended: true);

        Assert.False(_products.SetHidden(id, brand, true));
        Assert.False(Stored(brand, id).IsHidden);
    }

    [Fact]
    public void SetHidden_refuses_another_brands_product()
    {
        var brand = NewBrand(db.ConnectionString);
        var other = NewBrand(db.ConnectionString);
        var id = NewProduct(db.ConnectionString, brand);

        Assert.False(_products.SetHidden(id, other, true));
        Assert.False(Stored(brand, id).IsHidden);
    }
}
