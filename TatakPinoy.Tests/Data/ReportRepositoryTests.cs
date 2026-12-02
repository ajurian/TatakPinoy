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

    // --- ListAll (FR-29) ---

    // Other tests share the database, so each test looks at its own brand's rows, still in the list's order.
    private List<ReportListItem> Listed(params int[] brands) =>
        _reports.ListAll().Where(r => brands.Contains(r.BrandId)).ToList();

    [Fact]
    public void Open_reports_come_first_oldest_first_then_resolved_ones_latest_resolved_first()
    {
        var brand = NewBrand(Cs);
        var buyer = NewBuyer(Cs);
        int Resolved(int created, int resolved, ReportStatus status, AdminAction? action) => NewReport(Cs, buyer, brand,
            createdAt: Created.AddDays(created), status: status, action: action, resolvedAt: Created.AddDays(resolved));
        var dismissed = Resolved(1, 9, ReportStatus.Dismissed, null);
        var newerOpen = NewReport(Cs, buyer, brand, NewProduct(Cs, brand), createdAt: Created.AddDays(4));
        var actioned = Resolved(0, 10, ReportStatus.Actioned, AdminAction.SuspendBrand);
        var olderOpen = NewReport(Cs, buyer, brand, createdAt: Created.AddDays(3));
        var first = Resolved(2, 5, ReportStatus.Dismissed, null);

        Assert.Equal([olderOpen, newerOpen, actioned, dismissed, first], Listed(brand).Select(r => r.ReportId));
    }

    [Fact]
    public void A_product_report_carries_its_product_brand_and_reporter()
    {
        var brand = NewBrand(Cs, brandName: "Bakya Lab");
        var product = NewProduct(Cs, brand, Draft with
        {
            Name = "Espadrille Flats", OriginTag = OriginTag.DisclosedImport, MadeIn = "China",
        }, hidden: true, suspended: true);
        var report = NewReport(Cs, NewBuyer(Cs, "Gina Torres"), brand, product, note: "Looks imported.");

        var item = Assert.Single(Listed(brand));

        Assert.Equal((report, ReportStatus.Open, null, "Looks imported.", Created, null),
            (item.ReportId, item.Status, item.Action, item.Note, item.CreatedAt, item.ResolvedAt));
        Assert.Equal(("Gina Torres", "Bakya Lab", BrandStatus.Approved, null),
            (item.ReporterName, item.BrandName, item.BrandStatus, item.BrandReason));
        var code = Scalar<string>(Cs, "SELECT ProductCode FROM Products WHERE ProductId = @p", ("@p", product));
        Assert.Equal(new ReportedProduct(product, code, "Espadrille Flats", OriginTag.DisclosedImport, "China", true, true),
            item.Product);
    }

    [Fact]
    public void A_brand_report_has_no_product_and_carries_the_brands_status_and_reason()
    {
        var brand = NewBrand(Cs);
        BrandRepositoryTests.SetStatus(Cs, brand, BrandStatus.Suspended, "Foreign owner");
        NewReport(Cs, NewBuyer(Cs), brand, status: ReportStatus.Actioned, action: AdminAction.SuspendBrand,
            resolvedAt: Now);

        var item = Assert.Single(Listed(brand));

        Assert.Null(item.Product);
        Assert.Equal((BrandStatus.Suspended, "Foreign owner"), (item.BrandStatus, item.BrandReason));
        Assert.Equal((ReportStatus.Actioned, AdminAction.SuspendBrand, Now), (item.Status, item.Action, item.ResolvedAt));
    }
}
