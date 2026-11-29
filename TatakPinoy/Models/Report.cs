namespace TatakPinoy.Models;

/// <summary>One row of Reports (SRS Section 9): a Buyer's Rebrand report.</summary>
public sealed class Report
{
    public int ReportId { get; set; }
    public int ReporterUserId { get; set; }
    public int BrandId { get; set; }
    public int? ProductId { get; set; }
    public string Note { get; set; } = "";
    public ReportStatus Status { get; set; }
    public AdminAction? AdminAction { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ResolvedAt { get; set; }
}
