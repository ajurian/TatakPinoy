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
}
