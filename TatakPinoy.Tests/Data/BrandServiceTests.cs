using Microsoft.Data.SqlClient;
using TatakPinoy.Data;
using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.Tests.Data;

/// <summary>
/// BrandService against TatakPinoy_Test, with an ImageStore on a temp folder and temp source images.
/// Each test inserts its own Seller.
/// </summary>
[Collection("Database")]
public sealed class BrandServiceTests : IDisposable
{
    private readonly DatabaseFixture _db;
    private readonly string _appDir = Directory.CreateTempSubdirectory("tp-app-").FullName;
    private readonly string _sourceDir = Directory.CreateTempSubdirectory("tp-src-").FullName;
    private readonly ImageStore _images;
    private readonly BrandService _service;
    private readonly BrandRepository _brands;

    private static readonly DateTime Submitted = new(2026, 11, 29, 9, 0, 0);
    private static readonly DateTime Later = new(2026, 11, 30, 15, 30, 0);

    public BrandServiceTests(DatabaseFixture db)
    {
        _db = db;
        _images = new ImageStore(_appDir);
        _service = new BrandService(db.ConnectionString, _images);
        _brands = new BrandRepository(db.ConnectionString);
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

    private BrandProfile NewProfile() => new(
        "Habi Co.", "Liza Bautista", "Benguet", "Woven in La Trinidad.", Source("logo.png", "logo"),
        "DTI-BN-2024-118204", "BIR-COR-104-552-781-000", Source("proof.jpg", "proof"), Source("id.png", "id"));

    /// <summary>A Seller with a saved brand in <paramref name="status"/>, as the form would load it.</summary>
    private (int Seller, Brand Brand) SavedBrand(BrandStatus status = BrandStatus.Pending)
    {
        var seller = BrandRepositoryTests.NewSeller(_db.ConnectionString);
        _service.Save(seller, null, NewProfile(), Submitted);
        var id = _brands.FindBySeller(seller)!.BrandId;
        if (status != BrandStatus.Pending)
            BrandRepositoryTests.SetStatus(_db.ConnectionString, id, status, null);
        return (seller, _brands.FindBySeller(seller)!);
    }

    private void SetStory(int brandId, string story)
    {
        using var connection = _db.Open();
        using var command = new SqlCommand("UPDATE Brands SET Story = @story WHERE BrandId = @id", connection);
        command.Parameters.AddWithValue("@story", story);
        command.Parameters.AddWithValue("@id", brandId);
        command.ExecuteNonQuery();
    }

    // --- Save ---

    [Fact]
    public void New_brand_copies_its_images_and_stores_their_relative_paths()
    {
        var seller = BrandRepositoryTests.NewSeller(_db.ConnectionString);

        var result = _service.Save(seller, null, NewProfile(), Later);

        Assert.Equal(new BrandSaveResult.Saved(BrandStatus.Pending), result);
        var brand = _brands.FindBySeller(seller)!;
        Assert.StartsWith("Images/proofs/", brand.ProofImagePath);
        Assert.StartsWith("Images/ids/", brand.OwnerIdImagePath);
        Assert.StartsWith("Images/logos/", brand.LogoPath);
        Assert.Equal("proof", File.ReadAllText(_images.Resolve(brand.ProofImagePath)));
        Assert.Equal("id", File.ReadAllText(_images.Resolve(brand.OwnerIdImagePath)));
        Assert.Equal("logo", File.ReadAllText(_images.Resolve(brand.LogoPath!)));
        Assert.Equal(Later, brand.SubmittedAt);
        Assert.Equal("CAR", brand.Region);
    }

    [Fact]
    public void Unchanged_images_keep_their_stored_paths_and_nothing_is_copied()
    {
        var (seller, brand) = SavedBrand();
        var copies = StoredImageCount();

        var result = _service.Save(seller, brand, BrandRepository.ProfileOf(brand) with { Story = "New story." }, Later);

        Assert.Equal(new BrandSaveResult.Saved(BrandStatus.Pending), result);
        var saved = _brands.FindBySeller(seller)!;
        Assert.Equal(brand.ProofImagePath, saved.ProofImagePath);
        Assert.Equal(brand.OwnerIdImagePath, saved.OwnerIdImagePath);
        Assert.Equal(brand.LogoPath, saved.LogoPath);
        Assert.Equal("New story.", saved.Story);
        Assert.Equal(Later, saved.SubmittedAt);
        Assert.Equal(copies, StoredImageCount());
    }

    [Fact]
    public void Story_only_edit_keeps_Approved_and_SubmittedAt()
    {
        var (seller, brand) = SavedBrand(BrandStatus.Approved);

        var result = _service.Save(seller, brand, BrandRepository.ProfileOf(brand) with { Story = "New story." }, Later);

        Assert.Equal(new BrandSaveResult.Saved(BrandStatus.Approved), result);
        var saved = _brands.FindBySeller(seller)!;
        Assert.Equal(BrandStatus.Approved, saved.Status);
        Assert.Equal(Submitted, saved.SubmittedAt);
        Assert.Equal("New story.", saved.Story);
    }

    [Fact]
    public void A_new_logo_on_an_Approved_brand_is_copied_and_keeps_Approved()
    {
        var (seller, brand) = SavedBrand(BrandStatus.Approved);

        var result = _service.Save(seller, brand,
            BrandRepository.ProfileOf(brand) with { LogoPath = Source("new-logo.png", "new logo") }, Later);

        Assert.Equal(new BrandSaveResult.Saved(BrandStatus.Approved), result);
        var saved = _brands.FindBySeller(seller)!;
        Assert.NotEqual(brand.LogoPath, saved.LogoPath);
        Assert.Equal("new logo", File.ReadAllText(_images.Resolve(saved.LogoPath!)));
    }

    [Fact]
    public void Approved_brand_saved_with_no_changes_writes_nothing()
    {
        var (seller, brand) = SavedBrand(BrandStatus.Approved);
        SetStory(brand.BrandId, "Changed elsewhere.");

        var result = _service.Save(seller, brand, BrandRepository.ProfileOf(brand), Later);

        Assert.Equal(new BrandSaveResult.Saved(BrandStatus.Approved), result);
        Assert.Equal("Changed elsewhere.", _brands.FindBySeller(seller)!.Story);
    }

    [Fact]
    public void Stale_form_returns_StatusChanged_and_changes_nothing()
    {
        var (seller, brand) = SavedBrand();
        BrandRepositoryTests.SetStatus(_db.ConnectionString, brand.BrandId, BrandStatus.Approved, null);
        var copies = StoredImageCount();

        var result = _service.Save(seller, brand,
            BrandRepository.ProfileOf(brand) with { Story = "Stale edit.", ProofImagePath = Source("proof2.png") }, Later);

        Assert.IsType<BrandSaveResult.StatusChanged>(result);
        var saved = _brands.FindBySeller(seller)!;
        Assert.Equal(BrandStatus.Approved, saved.Status);
        Assert.Equal(brand.Story, saved.Story);
        Assert.Equal(brand.ProofImagePath, saved.ProofImagePath);
        Assert.Equal(copies, StoredImageCount());
    }

    [Fact]
    public void First_submission_sent_twice_returns_StatusChanged_and_keeps_one_brand()
    {
        var (seller, brand) = SavedBrand();
        var copies = StoredImageCount();

        var result = _service.Save(seller, null, NewProfile() with { BrandName = "Second Try" }, Later);

        Assert.IsType<BrandSaveResult.StatusChanged>(result);
        Assert.Equal(brand.BrandId, _brands.FindBySeller(seller)!.BrandId);
        Assert.Equal("Habi Co.", _brands.FindBySeller(seller)!.BrandName);
        Assert.Equal(copies, StoredImageCount());
    }

    [Fact]
    public void Failed_write_rethrows_deletes_the_copies_and_leaves_the_row_unchanged()
    {
        var (seller, brand) = SavedBrand();
        var copies = StoredImageCount();
        var tooLong = BrandRepository.ProfileOf(brand) with
        {
            BrandName = new string('a', 101), ProofImagePath = Source("proof3.png"),
        };

        Assert.Throws<SqlException>(() => _service.Save(seller, brand, tooLong, Later));

        Assert.Equal(copies, StoredImageCount());
        var saved = _brands.FindBySeller(seller)!;
        Assert.Equal(brand.BrandName, saved.BrandName);
        Assert.Equal(brand.ProofImagePath, saved.ProofImagePath);
        Assert.Equal(Submitted, saved.SubmittedAt);
    }

    // --- Decide ---

    [Fact]
    public void Approve_returns_Applied_Approved()
    {
        var (seller, brand) = SavedBrand();

        var result = _service.Decide(brand.BrandId, BrandStatus.Pending, BrandDecision.Approve, null, Later);

        Assert.Equal(new BrandDecisionResult.Applied(BrandStatus.Approved), result);
        var saved = _brands.FindBySeller(seller)!;
        Assert.Equal(BrandStatus.Approved, saved.Status);
        Assert.Equal(Later, saved.ReviewedAt);
    }

    [Fact]
    public void Reject_stores_the_trimmed_reason()
    {
        var (seller, brand) = SavedBrand();

        var result = _service.Decide(brand.BrandId, BrandStatus.Pending, BrandDecision.Reject,
            "  Proof image is unreadable ", Later);

        Assert.Equal(new BrandDecisionResult.Applied(BrandStatus.Rejected), result);
        var saved = _brands.FindBySeller(seller)!;
        Assert.Equal(BrandStatus.Rejected, saved.Status);
        Assert.Equal("Proof image is unreadable", saved.StatusReason);
    }

    [Fact]
    public void Brand_no_longer_Pending_returns_StatusChanged_and_is_unchanged()
    {
        var (seller, brand) = SavedBrand();
        BrandRepositoryTests.SetStatus(_db.ConnectionString, brand.BrandId, BrandStatus.Rejected, "Earlier decision");

        var result = _service.Decide(brand.BrandId, BrandStatus.Pending, BrandDecision.Approve, null, Later);

        Assert.IsType<BrandDecisionResult.StatusChanged>(result);
        var saved = _brands.FindBySeller(seller)!;
        Assert.Equal(BrandStatus.Rejected, saved.Status);
        Assert.Equal("Earlier decision", saved.StatusReason);
    }

    // --- Reinstate (FR-29, Section 5) ---

    [Fact]
    public void Reinstate_returns_Applied_Approved_with_the_trimmed_reason_and_lists_its_products_again()
    {
        var (seller, brand) = SavedBrand(BrandStatus.Suspended);
        var listed = ProductTestData.NewProduct(_db.ConnectionString, brand.BrandId);
        var hidden = ProductTestData.NewProduct(_db.ConnectionString, brand.BrandId, hidden: true);
        var adminSuspended = ProductTestData.NewProduct(_db.ConnectionString, brand.BrandId, suspended: true);
        ReportTestData.NewReport(_db.ConnectionString, ProductTestData.NewBuyer(_db.ConnectionString), brand.BrandId,
            status: ReportStatus.Actioned, action: AdminAction.SuspendBrand, resolvedAt: Submitted);

        var result = _service.Decide(brand.BrandId, BrandStatus.Suspended, BrandDecision.Reinstate,
            "  Listing corrected ", Later);

        Assert.Equal(new BrandDecisionResult.Applied(BrandStatus.Approved), result);
        var saved = _brands.FindBySeller(seller)!;
        Assert.Equal((BrandStatus.Approved, "Listing corrected", Later),
            (saved.Status, saved.StatusReason, saved.ReviewedAt));
        var catalog = new ProductRepository(_db.ConnectionString).Search(CatalogFilter.Default).Select(i => i.ProductId).ToList();
        Assert.Contains(listed, catalog);
        Assert.DoesNotContain(hidden, catalog);
        Assert.DoesNotContain(adminSuspended, catalog);
        var report = Assert.Single(ReportTestData.ReportsOf(_db.ConnectionString, brand.BrandId));
        Assert.Equal((ReportStatus.Actioned, AdminAction.SuspendBrand, Submitted),
            (report.Status, report.AdminAction, report.ResolvedAt));
    }

    [Fact]
    public void Reinstating_a_brand_that_is_no_longer_Suspended_returns_StatusChanged_and_is_unchanged()
    {
        var (seller, brand) = SavedBrand(BrandStatus.Approved);

        var result = _service.Decide(brand.BrandId, BrandStatus.Suspended, BrandDecision.Reinstate, "Reason", Later);

        Assert.IsType<BrandDecisionResult.StatusChanged>(result);
        var saved = _brands.FindBySeller(seller)!;
        Assert.Equal((BrandStatus.Approved, brand.StatusReason, brand.ReviewedAt),
            (saved.Status, saved.StatusReason, saved.ReviewedAt));
    }
}
