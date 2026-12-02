using TatakPinoy.Data;
using TatakPinoy.Models;
using static TatakPinoy.Tests.Data.ProductTestData;
using static TatakPinoy.Tests.Data.ReportTestData;

namespace TatakPinoy.Tests.Data;

/// <summary>
/// ReportRepository against TatakPinoy_Test (rebrand-reports and report-resolution specs). Each test makes its own
/// Buyers, Brands and products.
/// </summary>
[Collection("Database")]
public sealed class ReportRepositoryTests(DatabaseFixture db)
{
    private static readonly DateTime Now = new(2026, 12, 2, 10, 15, 0);

    private readonly ReportRepository _reports = new(db.ConnectionString);
    private string Cs => db.ConnectionString;

    // --- Send (FR-28) ---

    [Fact]
    public void A_product_report_is_stored_Open_with_its_Buyer_brand_product_and_trimmed_note()
    {
        var buyer = NewBuyer(Cs);
        var brand = NewBrand(Cs);
        var product = NewProduct(Cs, brand);

        var result = _reports.Send(buyer, brand, product, "  Sole says Made in Vietnam. ", Now);

        Assert.Equal(SendReportResult.Sent, result);
        var stored = Assert.Single(ReportsOf(Cs, brand));
        Assert.Equal((buyer, brand, product, "Sole says Made in Vietnam."),
            (stored.ReporterUserId, stored.BrandId, stored.ProductId!.Value, stored.Note));
        Assert.Equal((ReportStatus.Open, null, Now, null),
            (stored.Status, stored.AdminAction, stored.CreatedAt, stored.ResolvedAt));
    }

    [Fact]
    public void A_brand_report_stores_no_product()
    {
        var brand = NewBrand(Cs);

        Assert.Equal(SendReportResult.Sent, _reports.Send(NewBuyer(Cs), brand, null, "Foreign owner.", Now));

        Assert.Null(Assert.Single(ReportsOf(Cs, brand)).ProductId);
    }

    [Fact]
    public void A_second_report_by_the_same_Buyer_on_the_same_target_is_AlreadyOpen_and_adds_no_row()
    {
        var buyer = NewBuyer(Cs);
        var brand = NewBrand(Cs);
        var product = NewProduct(Cs, brand);
        _reports.Send(buyer, brand, product, "First.", Now);
        _reports.Send(buyer, brand, null, "First.", Now);

        Assert.Equal(SendReportResult.AlreadyOpen, _reports.Send(buyer, brand, product, "Second.", Now));
        Assert.Equal(SendReportResult.AlreadyOpen, _reports.Send(buyer, brand, null, "Second.", Now));

        Assert.Equal(["First.", "First."], ReportsOf(Cs, brand).Select(r => r.Note));
    }

    [Fact]
    public void Another_target_and_another_Buyer_can_report_while_the_first_is_Open()
    {
        var buyer = NewBuyer(Cs);
        var brand = NewBrand(Cs);
        var product = NewProduct(Cs, brand);
        _reports.Send(buyer, brand, product, "First.", Now);

        Assert.Equal(SendReportResult.Sent, _reports.Send(buyer, brand, null, "The brand.", Now));
        Assert.Equal(SendReportResult.Sent, _reports.Send(buyer, brand, NewProduct(Cs, brand), "Another product.", Now));
        Assert.Equal(SendReportResult.Sent, _reports.Send(NewBuyer(Cs), brand, product, "Another Buyer.", Now));
        Assert.Equal(4, ReportsOf(Cs, brand).Count);
    }

    [Theory]
    [InlineData(ReportStatus.Dismissed, null)]
    [InlineData(ReportStatus.Actioned, AdminAction.SuspendProduct)]
    public void The_same_Buyer_can_report_again_after_the_first_is_resolved(ReportStatus status, AdminAction? action)
    {
        var buyer = NewBuyer(Cs);
        var brand = NewBrand(Cs);
        var product = NewProduct(Cs, brand);
        NewReport(Cs, buyer, brand, product, status: status, action: action, resolvedAt: Created.AddHours(1));

        Assert.Equal(SendReportResult.Sent, _reports.Send(buyer, brand, product, "Still false.", Now));

        Assert.Equal([status, ReportStatus.Open], ReportsOf(Cs, brand).Select(r => r.Status));
    }

    [Fact]
    public void A_product_that_left_the_catalog_can_still_be_reported()
    {
        var approved = NewBrand(Cs);
        var suspended = NewBrand(Cs, BrandStatus.Suspended);

        Assert.Equal(SendReportResult.Sent,
            _reports.Send(NewBuyer(Cs), approved, NewProduct(Cs, approved, hidden: true), "Hidden now.", Now));
        Assert.Equal(SendReportResult.Sent,
            _reports.Send(NewBuyer(Cs), suspended, NewProduct(Cs, suspended), "Suspended now.", Now));
    }

    // --- Backstops: a form bug, never a user mistake ---

    [Fact]
    public void A_product_of_another_brand_throws_and_saves_nothing()
    {
        var brand = NewBrand(Cs);
        var other = NewProduct(Cs, NewBrand(Cs));

        Assert.Throws<InvalidOperationException>(() => _reports.Send(NewBuyer(Cs), brand, other, "Mixed up.", Now));
        Assert.Empty(ReportsOf(Cs, brand));
    }

    [Fact]
    public void A_blank_or_too_long_note_throws_and_saves_nothing()
    {
        var buyer = NewBuyer(Cs);
        var brand = NewBrand(Cs);

        Assert.Throws<ArgumentException>(() => _reports.Send(buyer, brand, null, "   ", Now));
        Assert.Throws<ArgumentException>(() => _reports.Send(buyer, brand, null, new string('x', 1001), Now));
        Assert.Empty(ReportsOf(Cs, brand));
        Assert.Equal(SendReportResult.Sent, _reports.Send(buyer, brand, null, new string('x', 1000), Now));
    }
}
