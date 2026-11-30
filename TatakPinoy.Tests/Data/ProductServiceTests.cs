using Microsoft.Data.SqlClient;
using TatakPinoy.Data;
using TatakPinoy.Models;
using TatakPinoy.Rules;
using static TatakPinoy.Tests.Data.ProductTestData;

namespace TatakPinoy.Tests.Data;

/// <summary>
/// ProductService against TatakPinoy_Test, with an ImageStore on a temp folder and temp source images.
/// Each test inserts its own Seller and Brand.
/// </summary>
[Collection("Database")]
public sealed class ProductServiceTests : IDisposable
{
    private readonly DatabaseFixture _db;
    private readonly string _appDir = Directory.CreateTempSubdirectory("tp-app-").FullName;
    private readonly string _sourceDir = Directory.CreateTempSubdirectory("tp-src-").FullName;
    private readonly ImageStore _images;
    private readonly ProductService _service;
    private readonly ProductRepository _products;

    public ProductServiceTests(DatabaseFixture db)
    {
        _db = db;
        _images = new ImageStore(_appDir);
        _service = new ProductService(db.ConnectionString, _images);
        _products = new ProductRepository(db.ConnectionString);
    }

    public void Dispose()
    {
        Directory.Delete(_appDir, recursive: true);
        Directory.Delete(_sourceDir, recursive: true);
    }

    private string Source(string name, string content = "image bytes")
    {
        var path = Path.Combine(_sourceDir, name);
        File.WriteAllText(path, content);
        return path;
    }

    private int StoredImageCount() =>
        Directory.Exists(Path.Combine(_appDir, "Images"))
            ? Directory.EnumerateFiles(Path.Combine(_appDir, "Images"), "*", SearchOption.AllDirectories).Count()
            : 0;

    private Product Stored(int brandId, int productId) =>
        _products.ListByBrand(brandId).Single(p => p.ProductId == productId);

    /// <summary>An Approved brand with one product added through the service, as the form would load it.</summary>
    private Product AddedProduct()
    {
        var brand = NewBrand(_db.ConnectionString);
        var result = (ProductSaveResult.Added)_service.Add(brand, Draft with { ImagePath = Source("throw.png", "throw") }, Created);
        return Stored(brand, result.ProductId);
    }

    // --- Add ---

    [Fact]
    public void Add_copies_the_image_and_stores_its_relative_path()
    {
        var brand = NewBrand(_db.ConnectionString);

        var result = _service.Add(brand, Draft with { ImagePath = Source("throw.png", "throw") }, Created);

        var added = Assert.IsType<ProductSaveResult.Added>(result);
        var p = Stored(brand, added.ProductId);
        Assert.StartsWith("Images/products/", p.ImagePath);
        Assert.Equal("throw", File.ReadAllText(_images.Resolve(p.ImagePath)));
        Assert.Equal(Created, p.CreatedAt);
    }

    [Fact]
    public void Add_for_a_Pending_brand_returns_BrandNotApproved_and_leaves_no_file()
    {
        var brand = NewBrand(_db.ConnectionString, BrandStatus.Pending);

        var result = _service.Add(brand, Draft with { ImagePath = Source("throw.png") }, Created);

        Assert.IsType<ProductSaveResult.BrandNotApproved>(result);
        Assert.Equal(0, StoredImageCount());
        Assert.Empty(_products.ListByBrand(brand));
    }

    // --- Edit ---

    [Fact]
    public void Edit_with_an_unchanged_image_keeps_the_path_and_copies_nothing()
    {
        var current = AddedProduct();
        var copies = StoredImageCount();

        var result = _service.Edit(current, Draft with { ImagePath = current.ImagePath, Price = 990m });

        Assert.IsType<ProductSaveResult.Saved>(result);
        var p = Stored(current.BrandId, current.ProductId);
        Assert.Equal(current.ImagePath, p.ImagePath);
        Assert.Equal(990m, p.Price);
        Assert.Equal(copies, StoredImageCount());
    }

    [Fact]
    public void Edit_with_a_new_image_stores_the_new_copy()
    {
        var current = AddedProduct();

        var result = _service.Edit(current, Draft with { ImagePath = Source("new.jpg", "new") });

        Assert.IsType<ProductSaveResult.Saved>(result);
        var p = Stored(current.BrandId, current.ProductId);
        Assert.NotEqual(current.ImagePath, p.ImagePath);
        Assert.StartsWith("Images/products/", p.ImagePath);
        Assert.Equal("new", File.ReadAllText(_images.Resolve(p.ImagePath)));
    }

    [Fact]
    public void Edit_after_the_stock_changed_returns_StockChanged_and_changes_nothing()
    {
        var current = AddedProduct();
        SetStock(_db.ConnectionString, current.ProductId, 10);
        var copies = StoredImageCount();

        var result = _service.Edit(current, Draft with { ImagePath = Source("new.png"), Price = 990m });

        Assert.Equal(new ProductSaveResult.StockChanged(10), result);
        var p = Stored(current.BrandId, current.ProductId);
        Assert.Equal((current.Price, current.ImagePath, 10), (p.Price, p.ImagePath, p.Stock));
        Assert.Equal(copies, StoredImageCount());
    }

    [Fact]
    public void A_failing_write_rethrows_deletes_the_copy_and_leaves_the_row_unchanged()
    {
        var current = AddedProduct();
        var copies = StoredImageCount();
        var tooLong = Draft with { Name = new string('a', 101), ImagePath = Source("new.png") };

        Assert.Throws<SqlException>(() => _service.Edit(current, tooLong));

        Assert.Equal(copies, StoredImageCount());
        var p = Stored(current.BrandId, current.ProductId);
        Assert.Equal((current.Name, current.ImagePath), (p.Name, p.ImagePath));
    }

    [Fact]
    public void A_failing_add_rethrows_and_deletes_the_copy()
    {
        var brand = NewBrand(_db.ConnectionString);

        Assert.Throws<SqlException>(() =>
            _service.Add(brand, Draft with { Name = new string('a', 101), ImagePath = Source("new.png") }, Created));

        Assert.Equal(0, StoredImageCount());
        Assert.Empty(_products.ListByBrand(brand));
    }
}
