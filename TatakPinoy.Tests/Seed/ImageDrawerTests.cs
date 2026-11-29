using TatakPinoy.Models;
using TatakPinoy.SeedGenerator;

namespace TatakPinoy.Tests.Seed;

public sealed class ImageDrawerTests : IDisposable
{
    private readonly string _appDir = Directory.CreateTempSubdirectory("tp-draw-").FullName;

    public void Dispose() => Directory.Delete(_appDir, recursive: true);

    private static Brand SampleBrand() => new()
    {
        BrandId = 1, BrandName = "Habi Co.", OwnerName = "Liza Bautista", Province = "Benguet",
        DtiBnNo = "DTI-1001", BirCorNo = "BIR-2001",
        LogoPath = SeedBuilder.LogoPath(1), ProofImagePath = SeedBuilder.ProofPath(1), OwnerIdImagePath = SeedBuilder.OwnerIdPath(1),
    };

    private static Product SampleProduct() => new()
    {
        ProductId = 1, BrandId = 1, ProductCode = "TP-000001", Name = "Piña Inabel Tote", Category = "Bags & Accessories",
        ImagePath = "Images/products/seed-TP-000001.png",
    };

    [Fact]
    public void Drawing_twice_gives_identical_png_bytes()
    {
        var brand = SampleBrand();

        Assert.Equal(ImageDrawer.OwnerId(brand), ImageDrawer.OwnerId(brand));
        Assert.Equal(ImageDrawer.Proof(brand), ImageDrawer.Proof(brand));
        Assert.Equal(ImageDrawer.Logo(brand), ImageDrawer.Logo(brand));
        Assert.Equal(ImageDrawer.Product(SampleProduct(), "Habi Co."), ImageDrawer.Product(SampleProduct(), "Habi Co."));
    }

    [Theory]
    [InlineData("Fashion")]
    [InlineData("Bags & Accessories")]
    [InlineData("Footwear")]
    [InlineData("Beauty")]
    [InlineData("Crafts & Home")]
    public void Every_category_draws_a_png(string category)
    {
        var product = SampleProduct();
        product.Category = category;

        var png = ImageDrawer.Product(product, "Habi Co.");

        Assert.Equal([0x89, 0x50, 0x4E, 0x47], png[..4]);
    }

    [Fact]
    public void DrawAll_replaces_only_seed_files()
    {
        var data = new SeedData();
        data.Brands.Add(SampleBrand());
        data.Products.Add(SampleProduct());
        var productsDir = Path.Combine(_appDir, "Images", "products");
        Directory.CreateDirectory(productsDir);
        File.WriteAllText(Path.Combine(productsDir, "seed-TP-999999.png"), "stale seed image");
        File.WriteAllText(Path.Combine(productsDir, "uploaded.png"), "a seller's upload");

        var count = ImageDrawer.DrawAll(data, _appDir);

        Assert.Equal(4, count);
        Assert.False(File.Exists(Path.Combine(productsDir, "seed-TP-999999.png")));
        Assert.True(File.Exists(Path.Combine(productsDir, "uploaded.png")));
        Assert.True(File.Exists(Path.Combine(productsDir, "seed-TP-000001.png")));
        Assert.True(File.Exists(Path.Combine(_appDir, "Images", "ids", "seed-brand-01-id.png")));
        Assert.True(File.Exists(Path.Combine(_appDir, "Images", "logos", "seed-brand-01-logo.png")));
        Assert.True(File.Exists(Path.Combine(_appDir, "Images", "proofs", "seed-brand-01-proof.png")));
    }
}
