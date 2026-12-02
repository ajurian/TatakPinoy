using Microsoft.Data.SqlClient;
using TatakPinoy.Data;
using TatakPinoy.Models;
using TatakPinoy.Rules;
using static TatakPinoy.Tests.Data.ProductTestData;
using static TatakPinoy.Tests.Data.ReportTestData;

namespace TatakPinoy.Tests.Data;

/// <summary>
/// ReportService.Resolve against TatakPinoy_Test (report-resolution spec, FR-29): one transaction that suspends the
/// product or the brand and resolves every Open report it answers, or saves nothing.
/// </summary>
[Collection("Database")]
public sealed class ReportServiceTests(DatabaseFixture db)
{
    private static readonly DateTime Now = new(2026, 12, 2, 11, 45, 0);
    private static readonly DateTime Earlier = new(2026, 12, 1, 9, 0, 0);

    private readonly ReportService _service = new(db.ConnectionString);
    private string Cs => db.ConnectionString;

    private ResolveResult Resolve(int report, ReportDecision decision, string? reason = null) =>
        _service.Resolve(report, decision, reason, Now);

    private Brand BrandOf(int brand) => new BrandRepository(Cs).FindById(brand)!;

    private Product ProductOf(int brand, int product) =>
        new ProductRepository(Cs).ListByBrand(brand).Single(p => p.ProductId == product);

    private (ReportStatus, AdminAction?, DateTime?) Outcome(int brand, int report)
    {
        var r = ReportsOf(Cs, brand).Single(x => x.ReportId == report);
        return (r.Status, r.AdminAction, r.ResolvedAt);
    }

    private static readonly (ReportStatus, AdminAction?, DateTime?) Open = (ReportStatus.Open, null, null);

    // Everything one decision could touch for this brand, to compare before and after.
    private string Snapshot(int brand)
    {
        var b = BrandOf(brand);
        var products = new ProductRepository(Cs).ListByBrand(brand).Select(p => $"{p.ProductId}:{p.IsHidden}:{p.IsSuspended}");
        var reports = ReportsOf(Cs, brand).Select(r => $"{r.ReportId}:{r.Status}:{r.AdminAction}:{r.ResolvedAt}");
        return $"{b.Status}|{b.StatusReason}|{b.ReviewedAt}|{string.Join(",", products)}|{string.Join(",", reports)}";
    }

    // --- Dismiss ---

    [Fact]
    public void Dismiss_closes_one_report_and_leaves_everything_else_alone()
    {
        var brand = NewBrand(Cs);
        var product = NewProduct(Cs, brand);
        var first = NewReport(Cs, NewBuyer(Cs), brand, product);
        var second = NewReport(Cs, NewBuyer(Cs), brand, product);

        Assert.Equal(new ResolveResult.Resolved(1), Resolve(first, ReportDecision.Dismiss, "ignored"));

        Assert.Equal((ReportStatus.Dismissed, null, Now), Outcome(brand, first));
        Assert.Equal(Open, Outcome(brand, second));
        Assert.False(ProductOf(brand, product).IsSuspended);
        Assert.Equal((BrandStatus.Approved, null), (BrandOf(brand).Status, BrandOf(brand).StatusReason));
    }

    // --- Suspend the product ---

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SuspendProduct_suspends_it_and_closes_only_its_own_Open_reports(bool hidden)
    {
        var brand = NewBrand(Cs);
        var product = NewProduct(Cs, brand, hidden: hidden);
        var other = NewProduct(Cs, brand);
        var buyer = NewBuyer(Cs);
        var first = NewReport(Cs, buyer, brand, product);
        var second = NewReport(Cs, NewBuyer(Cs), brand, product);
        var onOther = NewReport(Cs, buyer, brand, other);
        var onBrand = NewReport(Cs, buyer, brand);

        Assert.Equal(new ResolveResult.Resolved(2), Resolve(first, ReportDecision.SuspendProduct));

        var suspended = ProductOf(brand, product);
        Assert.Equal((true, hidden), (suspended.IsSuspended, suspended.IsHidden));
        Assert.False(ProductOf(brand, other).IsSuspended);
        Assert.Equal(BrandStatus.Approved, BrandOf(brand).Status);
        Assert.All([first, second], r =>
            Assert.Equal((ReportStatus.Actioned, AdminAction.SuspendProduct, Now), Outcome(brand, r)));
        Assert.All([onOther, onBrand], r => Assert.Equal(Open, Outcome(brand, r)));
    }

    // --- Suspend the brand ---

    [Fact]
    public void SuspendBrand_stores_the_decision_and_closes_the_brands_and_its_products_Open_reports()
    {
        var brand = NewBrand(Cs);
        var otherBrand = NewBrand(Cs);
        var product = NewProduct(Cs, brand);
        var buyer = NewBuyer(Cs);
        var onProduct = NewReport(Cs, buyer, brand, product);
        var onBrand = NewReport(Cs, buyer, brand);
        var dismissed = NewReport(Cs, buyer, brand, product, status: ReportStatus.Dismissed, resolvedAt: Earlier);
        var elsewhere = NewReport(Cs, buyer, otherBrand);

        Assert.Equal(new ResolveResult.Resolved(2),
            Resolve(onProduct, ReportDecision.SuspendBrand, "  Espadrilles are imported "));

        var suspended = BrandOf(brand);
        Assert.Equal((BrandStatus.Suspended, "Espadrilles are imported", Now),
            (suspended.Status, suspended.StatusReason, suspended.ReviewedAt));
        Assert.False(ProductOf(brand, product).IsSuspended);
        Assert.All([onProduct, onBrand], r =>
            Assert.Equal((ReportStatus.Actioned, AdminAction.SuspendBrand, Now), Outcome(brand, r)));
        Assert.Equal((ReportStatus.Dismissed, null, Earlier), Outcome(brand, dismissed));
        Assert.Equal(Open, Outcome(otherBrand, elsewhere));
        Assert.Equal(BrandStatus.Approved, BrandOf(otherBrand).Status);
    }

    // --- No longer what the Admin saw ---

    [Theory]
    [InlineData(ReportDecision.Dismiss)]
    [InlineData(ReportDecision.SuspendProduct)]
    [InlineData(ReportDecision.SuspendBrand)]
    public void A_resolved_report_returns_Changed_and_changes_nothing(ReportDecision decision)
    {
        var brand = NewBrand(Cs);
        var report = NewReport(Cs, NewBuyer(Cs), brand, NewProduct(Cs, brand), status: ReportStatus.Dismissed,
            resolvedAt: Earlier);
        var before = Snapshot(brand);

        Assert.Equal(new ResolveResult.Changed(), Resolve(report, decision, "Reason"));
        Assert.Equal(before, Snapshot(brand));
    }

    [Fact]
    public void An_already_suspended_product_returns_Changed_and_changes_nothing()
    {
        var brand = NewBrand(Cs);
        var report = NewReport(Cs, NewBuyer(Cs), brand, NewProduct(Cs, brand, suspended: true));
        var before = Snapshot(brand);

        Assert.Equal(new ResolveResult.Changed(), Resolve(report, ReportDecision.SuspendProduct));
        Assert.Equal(before, Snapshot(brand));
    }

    [Theory]
    [InlineData(BrandStatus.Pending)]
    [InlineData(BrandStatus.Suspended)]
    public void A_brand_no_longer_Approved_returns_Changed_and_changes_nothing(BrandStatus status)
    {
        var brand = NewBrand(Cs, status);
        var report = NewReport(Cs, NewBuyer(Cs), brand);
        var before = Snapshot(brand);

        Assert.Equal(new ResolveResult.Changed(), Resolve(report, ReportDecision.SuspendBrand, "Reason"));
        Assert.Equal(before, Snapshot(brand));
    }

    // --- A fault saves nothing ---

    [Theory]
    [InlineData(ReportDecision.SuspendProduct)]
    [InlineData(ReportDecision.SuspendBrand)]
    public void A_fault_after_the_suspension_undoes_it_and_leaves_every_report_Open(ReportDecision decision)
    {
        var brand = NewBrand(Cs);
        var report = NewReport(Cs, NewBuyer(Cs), brand, NewProduct(Cs, brand));
        NewReport(Cs, NewBuyer(Cs), brand);
        var before = Snapshot(brand);
        var trigger = $"TR_Test_FailReportUpdate_{Guid.NewGuid():N}";
        // The brand's id is an int from the database, so formatting it into the DDL is safe.
        Execute(Cs, $"""
            CREATE TRIGGER {trigger} ON Reports AFTER UPDATE AS
            IF EXISTS (SELECT 1 FROM inserted WHERE BrandId = {brand})
                THROW 50001, N'Forced fault for the rollback test.', 1;
            """);
        try
        {
            Assert.Throws<SqlException>(() => Resolve(report, decision, "Reason"));
        }
        finally
        {
            Execute(Cs, $"DROP TRIGGER {trigger}");
        }

        Assert.Equal(before, Snapshot(brand));
    }

    // --- Backstops: a form bug, never an Admin mistake ---

    [Fact]
    public void SuspendProduct_on_a_brand_report_throws_and_changes_nothing()
    {
        var brand = NewBrand(Cs);
        var report = NewReport(Cs, NewBuyer(Cs), brand);
        var before = Snapshot(brand);

        Assert.Throws<InvalidOperationException>(() => Resolve(report, ReportDecision.SuspendProduct));
        Assert.Equal(before, Snapshot(brand));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("   ")]
    public void SuspendBrand_with_a_blank_reason_throws_and_changes_nothing(string? reason)
    {
        var brand = NewBrand(Cs);
        var report = NewReport(Cs, NewBuyer(Cs), brand);
        var before = Snapshot(brand);

        Assert.Throws<ArgumentException>(() => Resolve(report, ReportDecision.SuspendBrand, reason));
        Assert.Equal(before, Snapshot(brand));
    }
}
