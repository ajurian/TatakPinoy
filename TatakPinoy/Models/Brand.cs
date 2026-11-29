namespace TatakPinoy.Models;

/// <summary>One row of Brands (SRS Section 9). Region is always derived from Province.</summary>
public sealed class Brand
{
    public int BrandId { get; set; }
    public int SellerUserId { get; set; }
    public string BrandName { get; set; } = "";
    public string OwnerName { get; set; } = "";
    public string Province { get; set; } = "";
    public string Region { get; set; } = "";
    public string Story { get; set; } = "";
    public string? LogoPath { get; set; }
    public string DtiBnNo { get; set; } = "";
    public string BirCorNo { get; set; } = "";
    public string ProofImagePath { get; set; } = "";
    public string OwnerIdImagePath { get; set; } = "";
    public BrandStatus Status { get; set; }
    public string? StatusReason { get; set; }
    public DateTime SubmittedAt { get; set; }
    public DateTime? ReviewedAt { get; set; }
}
