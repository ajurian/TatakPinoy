using System.Security.Cryptography;
using Microsoft.Data.SqlClient;
using TatakPinoy.Data;
using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.Tests.Data;

/// <summary>BrandRepository against TatakPinoy_Test. Each test inserts its own Seller.</summary>
[Collection("Database")]
public sealed class BrandRepositoryTests(DatabaseFixture db)
{
    private readonly BrandRepository _brands = new(db.ConnectionString);

    private static readonly DateTime Submitted = new(2026, 11, 29, 9, 0, 0);
    private static readonly DateTime Later = new(2026, 11, 30, 15, 30, 0);

    internal static readonly BrandProfile Profile = new(
        "Habi Co.", "Liza Bautista", "Benguet", "Woven in La Trinidad.", "Images/logos/a.png",
        "DTI-BN-2024-118204", "BIR-COR-104-552-781-000", "Images/proofs/a.png", "Images/ids/a.png");

    internal static int NewSeller(string connectionString) =>
        new UserRepository(connectionString).Insert("Liza Bautista", $"seller-{Guid.NewGuid():N}@example.com",
            "09171230001", Role.Seller,
            new HashedPassword(RandomNumberGenerator.GetBytes(32), RandomNumberGenerator.GetBytes(16)),
            Submitted)!.Value;

    /// <summary>Arranges a status the seller side can't reach (the Admin's decisions).</summary>
    internal static void SetStatus(string connectionString, int brandId, BrandStatus status, string? reason)
    {
        using var connection = new SqlConnection(connectionString);
        connection.Open();
        using var command = new SqlCommand(
            "UPDATE Brands SET Status = @status, StatusReason = @reason, ReviewedAt = @at WHERE BrandId = @id",
            connection);
        command.Parameters.AddWithValue("@status", status.ToString());
        command.Parameters.AddWithValue("@reason", (object?)reason ?? DBNull.Value);
        command.Parameters.AddWithValue("@at", Submitted.AddHours(2));
        command.Parameters.AddWithValue("@id", brandId);
        command.ExecuteNonQuery();
    }

    private (int SellerId, int BrandId) NewBrand(BrandProfile? profile = null)
    {
        var seller = NewSeller(db.ConnectionString);
        return (seller, _brands.Insert(seller, profile ?? Profile, Submitted)!.Value);
    }

    // --- Insert and FindBySeller ---

    [Fact]
    public void Insert_stores_a_Pending_brand_with_its_profile_and_derived_region()
    {
        var (seller, id) = NewBrand();

        var brand = _brands.FindBySeller(seller)!;

        Assert.Equal(id, brand.BrandId);
        Assert.Equal(seller, brand.SellerUserId);
        Assert.Equal(BrandStatus.Pending, brand.Status);
        Assert.Equal(Submitted, brand.SubmittedAt);
        Assert.Null(brand.StatusReason);
        Assert.Null(brand.ReviewedAt);
        Assert.Equal("CAR", brand.Region);
        Assert.Equal(Profile, BrandRepository.ProfileOf(brand));
    }

    [Fact]
    public void Negros_Occidental_gives_NIR()
    {
        var (seller, _) = NewBrand(Profile with { Province = "Negros Occidental" });

        Assert.Equal("NIR", _brands.FindBySeller(seller)!.Region);
    }

    [Fact]
    public void Missing_logo_is_stored_as_null()
    {
        var (seller, _) = NewBrand(Profile with { LogoPath = null });

        Assert.Null(_brands.FindBySeller(seller)!.LogoPath);
    }

    [Fact]
    public void A_second_brand_for_the_same_seller_is_refused()
    {
        var (seller, id) = NewBrand();

        Assert.Null(_brands.Insert(seller, Profile with { BrandName = "Second" }, Later));
        Assert.Equal(id, _brands.FindBySeller(seller)!.BrandId);
        Assert.Equal("Habi Co.", _brands.FindBySeller(seller)!.BrandName);
    }

    [Fact]
    public void FindBySeller_returns_null_for_a_seller_with_no_brand() =>
        Assert.Null(_brands.FindBySeller(NewSeller(db.ConnectionString)));

    [Fact]
    public void FindById_returns_the_brand_with_its_status()
    {
        var (seller, id) = NewBrand();
        SetStatus(db.ConnectionString, id, BrandStatus.Suspended, "Rebrand report confirmed");

        var brand = _brands.FindById(id)!;

        Assert.Equal((id, seller, BrandStatus.Suspended), (brand.BrandId, brand.SellerUserId, brand.Status));
        Assert.Equal(Profile, BrandRepository.ProfileOf(brand));
    }

    [Fact]
    public void FindById_returns_null_for_an_unknown_id() => Assert.Null(_brands.FindById(-1));

    // --- Update ---

    [Fact]
    public void Submission_from_Rejected_makes_it_Pending_with_a_new_SubmittedAt_and_no_reason()
    {
        var (seller, id) = NewBrand();
        SetStatus(db.ConnectionString, id, BrandStatus.Rejected, "Proof image is unreadable");

        var changed = _brands.Update(id, BrandStatus.Rejected, Profile with { Story = "New story." },
            new BrandSave(BrandStatus.Pending, IsSubmission: true), Later);

        Assert.True(changed);
        var brand = _brands.FindBySeller(seller)!;
        Assert.Equal(BrandStatus.Pending, brand.Status);
        Assert.Equal(Later, brand.SubmittedAt);
        Assert.Null(brand.StatusReason);
        Assert.Equal("New story.", brand.Story);
    }

    [Fact]
    public void Non_submission_keeps_the_status_SubmittedAt_and_reason_and_rederives_the_region()
    {
        var (seller, id) = NewBrand();
        SetStatus(db.ConnectionString, id, BrandStatus.Approved, "Proof re-checked");

        var changed = _brands.Update(id, BrandStatus.Approved, Profile with { Province = "Negros Occidental", Story = "New." },
            new BrandSave(BrandStatus.Approved, IsSubmission: false), Later);

        Assert.True(changed);
        var brand = _brands.FindBySeller(seller)!;
        Assert.Equal(BrandStatus.Approved, brand.Status);
        Assert.Equal(Submitted, brand.SubmittedAt);
        Assert.Equal("Proof re-checked", brand.StatusReason);
        Assert.Equal("Negros Occidental", brand.Province);
        Assert.Equal("NIR", brand.Region);
        Assert.Equal("New.", brand.Story);
    }

    [Fact]
    public void Update_with_a_stale_expected_status_changes_nothing()
    {
        var (seller, id) = NewBrand();
        SetStatus(db.ConnectionString, id, BrandStatus.Approved, null);

        var changed = _brands.Update(id, BrandStatus.Pending, Profile with { Story = "Stale edit." },
            new BrandSave(BrandStatus.Pending, IsSubmission: true), Later);

        Assert.False(changed);
        var brand = _brands.FindBySeller(seller)!;
        Assert.Equal(BrandStatus.Approved, brand.Status);
        Assert.Equal(Profile.Story, brand.Story);
        Assert.Equal(Submitted, brand.SubmittedAt);
    }

    // --- Admin side: ListPending and ApplyDecision ---

    [Fact]
    public void ListPending_returns_only_Pending_brands_oldest_first_then_by_id()
    {
        var seller1 = NewSeller(db.ConnectionString);
        var seller2 = NewSeller(db.ConnectionString);
        var seller3 = NewSeller(db.ConnectionString);
        var seller4 = NewSeller(db.ConnectionString);
        var newest = _brands.Insert(seller1, Profile with { BrandName = "Newest" }, new DateTime(2026, 11, 3))!.Value;
        var oldest = _brands.Insert(seller2, Profile with { BrandName = "Oldest" }, new DateTime(2026, 11, 1))!.Value;
        var tieLater = _brands.Insert(seller3, Profile with { BrandName = "Tie" }, new DateTime(2026, 11, 2))!.Value;
        var approved = _brands.Insert(seller4, Profile with { BrandName = "Approved" }, new DateTime(2026, 10, 1))!.Value;
        SetStatus(db.ConnectionString, approved, BrandStatus.Approved, null);
        var tieFirstSeller = NewSeller(db.ConnectionString);
        var tieSecond = _brands.Insert(tieFirstSeller, Profile with { BrandName = "Tie 2" }, new DateTime(2026, 11, 2))!.Value;

        var pending = _brands.ListPending();

        Assert.All(pending, b => Assert.Equal(BrandStatus.Pending, b.Status));
        var mine = pending.Select(b => b.BrandId).Where(id => id == newest || id == oldest || id == tieLater || id == tieSecond || id == approved);
        Assert.Equal([oldest, tieLater, tieSecond, newest], mine);
    }

    [Fact]
    public void Approve_sets_Approved_clears_the_reason_and_sets_ReviewedAt()
    {
        var (seller, id) = NewBrand();

        var changed = _brands.ApplyDecision(id, BrandStatus.Pending, new BrandStatusChange(BrandStatus.Approved, null), Later);

        Assert.True(changed);
        var brand = _brands.FindBySeller(seller)!;
        Assert.Equal(BrandStatus.Approved, brand.Status);
        Assert.Null(brand.StatusReason);
        Assert.Equal(Later, brand.ReviewedAt);
        Assert.Equal(Submitted, brand.SubmittedAt);
    }

    [Fact]
    public void Reject_stores_the_reason()
    {
        var (seller, id) = NewBrand();

        _brands.ApplyDecision(id, BrandStatus.Pending,
            new BrandStatusChange(BrandStatus.Rejected, "Proof image is unreadable"), Later);

        var brand = _brands.FindBySeller(seller)!;
        Assert.Equal(BrandStatus.Rejected, brand.Status);
        Assert.Equal("Proof image is unreadable", brand.StatusReason);
        Assert.Equal(Later, brand.ReviewedAt);
    }

    [Fact]
    public void Decision_on_a_brand_no_longer_in_the_expected_status_changes_nothing()
    {
        var (seller, id) = NewBrand();
        SetStatus(db.ConnectionString, id, BrandStatus.Approved, null);
        var before = _brands.FindBySeller(seller)!;

        var changed = _brands.ApplyDecision(id, BrandStatus.Pending,
            new BrandStatusChange(BrandStatus.Rejected, "Too late"), Later);

        Assert.False(changed);
        var brand = _brands.FindBySeller(seller)!;
        Assert.Equal(BrandStatus.Approved, brand.Status);
        Assert.Null(brand.StatusReason);
        Assert.Equal(before.ReviewedAt, brand.ReviewedAt);
    }

    [Fact]
    public void Suspend_and_Reinstate_store_their_reasons_in_turn()
    {
        var (seller, id) = NewBrand();
        _brands.ApplyDecision(id, BrandStatus.Pending, new BrandStatusChange(BrandStatus.Approved, null), Submitted);

        Assert.True(_brands.ApplyDecision(id, BrandStatus.Approved,
            new BrandStatusChange(BrandStatus.Suspended, "Rebrand report confirmed"), Later));
        Assert.Equal((BrandStatus.Suspended, "Rebrand report confirmed"),
            (_brands.FindBySeller(seller)!.Status, _brands.FindBySeller(seller)!.StatusReason));

        Assert.True(_brands.ApplyDecision(id, BrandStatus.Suspended,
            new BrandStatusChange(BrandStatus.Approved, "Proof re-checked"), Later.AddDays(1)));
        var brand = _brands.FindBySeller(seller)!;
        Assert.Equal((BrandStatus.Approved, "Proof re-checked"), (brand.Status, brand.StatusReason));
        Assert.Equal(Later.AddDays(1), brand.ReviewedAt);
    }
}
