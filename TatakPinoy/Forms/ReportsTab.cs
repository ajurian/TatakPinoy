using Microsoft.Data.SqlClient;
using TatakPinoy.Data;
using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.Forms;

/// <summary>
/// AdminMainForm's Reports tab (FR-29, report-resolution spec): every Rebrand report, Open ones first, the selected
/// report's details, and one decision strip with three states from <see cref="ReportRules"/>. An Open report shows
/// Dismiss and the two suspensions, a resolved report of a Suspended brand shows its outcome and [Reinstate …], and any
/// other resolved report its outcome only. It never shows the reporter's email or phone, or the owner-ID image (NFR-05).
/// </summary>
public partial class ReportsTab : UserControl
{
    private readonly BadgeLabel pillBrandStatus = new() { Margin = Padding.Empty };
    private ReportRepository? _reports;
    private ReportService? _service;
    private BrandService? _brandService;

    public ReportsTab()
    {
        InitializeComponent();
        Theme.StyleSurface(this);
        Theme.StyleGrid(dgvReports);
        Theme.StyleHeading(lblEmpty);
        Theme.StyleHeading(lblBrandName);
        flowDetailHeader.Controls.Add(pillBrandStatus);
        foreach (var caption in new[]
                 {
                     lblClaimCaption, lblNoteCaption, lblReporterCaption, lblReportedCaption, lblProductCaption,
                     lblCodeCaption, lblOriginCaption, lblCatalogCaption, lblBrandReasonCaption,
                 })
            Theme.StyleMuted(caption);
        lblOutcome.Font = Theme.BodyBold;
        Theme.StylePrimary(btnResolveReport);
        Theme.StylePrimary(btnReinstate);

        lblEmpty.Text = InputChecks.NoReports;
        rdoDismiss.Text = InputChecks.DismissReport;
        rdoSuspendProduct.Text = InputChecks.SuspendTheProduct;
        rdoSuspendBrand.Text = InputChecks.SuspendTheBrand;
        btnResolveReport.Text = InputChecks.ResolveReport;
        txtReason.MaxLength = FieldLimits.StatusReason;
        lblStatus.Text = "";
        ShowDetail(null);
    }

    /// <summary>Connects the tab to the database. AdminMainForm calls it once.</summary>
    public void Initialize(AppConfig config)
    {
        _reports = new ReportRepository(config.ConnectionString);
        _service = new ReportService(config.ConnectionString);
        _brandService = new BrandService(config.ConnectionString, new ImageStore(AppContext.BaseDirectory));
    }

    private ReportListItem? Selected =>
        dgvReports.SelectedRows.Count == 1 ? dgvReports.SelectedRows[0].Tag as ReportListItem : null;

    private ReportDecision Decision => rdoSuspendProduct.Checked ? ReportDecision.SuspendProduct
        : rdoSuspendBrand.Checked ? ReportDecision.SuspendBrand
        : ReportDecision.Dismiss;

    private static ReportFacts FactsOf(ReportListItem report) =>
        new(report.Status, report.BrandStatus, report.Product?.IsSuspended);

    /// <summary>
    /// Reloads every report, keeping <paramref name="selectReportId"/> (or the selected report) selected, else the first
    /// row. A failure keeps the last rows and the Admin's entries, says so in red and returns false.
    /// </summary>
    public bool LoadReports(int? selectReportId = null)
    {
        if (_reports is null)
            return false;

        IReadOnlyList<ReportListItem> reports;
        try
        {
            reports = _reports.ListAll();
        }
        catch (SqlException)
        {
            Theme.ShowStatus(lblStatus, InputChecks.ReportsLoadFailed, failed: true);
            return false;
        }
        lblStatus.Text = "";

        var keep = selectReportId ?? Selected?.ReportId;
        dgvReports.SelectionChanged -= dgvReports_SelectionChanged;
        dgvReports.Rows.Clear();
        foreach (var report in reports)
        {
            var row = dgvReports.Rows[dgvReports.Rows.Add(Theme.DateTimeText(report.CreatedAt),
                report.Product?.Name ?? report.BrandName, report.BrandName, report.Status.ToString())];
            row.Tag = report;
        }
        var select = dgvReports.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => ((ReportListItem)r.Tag!).ReportId == keep)
                     ?? (dgvReports.Rows.Count > 0 ? dgvReports.Rows[0] : null);
        dgvReports.ClearSelection();
        if (select is not null)
        {
            dgvReports.CurrentCell = select.Cells[0];
            select.Selected = true;
        }
        dgvReports.SelectionChanged += dgvReports_SelectionChanged;

        layoutMaster.Visible = reports.Count > 0;
        lblEmpty.Visible = reports.Count == 0;
        ShowDetail(Selected);
        return true;
    }

    private void dgvReports_SelectionChanged(object? sender, EventArgs e) => ShowDetail(Selected);

    private void ShowDetail(ReportListItem? report)
    {
        layoutRight.Visible = report is not null;
        rdoDismiss.Checked = true;
        txtReason.Clear();
        Theme.ShowFieldError(lblReasonError, txtReason, null);
        if (report is null)
            return;

        lblBrandName.Text = report.BrandName;
        Theme.StyleBrandStatus(pillBrandStatus, report.BrandStatus);
        lblClaim.Text = InputChecks.ReportClaim(report.Product is not null);
        lblNote.Text = report.Note;
        lblReporter.Text = report.ReporterName;
        lblReported.Text = Theme.DateTimeText(report.CreatedAt);
        lblBrandReason.Text = report.BrandReason;
        lblBrandReasonCaption.Visible = lblBrandReason.Visible = report.BrandReason is not null;
        ShowProduct(report.Product, report.BrandStatus);
        pnlDetail.AutoScrollPosition = Point.Empty;
        ShowDecision(report);
    }

    private void ShowProduct(ReportedProduct? product, BrandStatus brand)
    {
        foreach (var label in new[]
                 {
                     lblProductCaption, lblProduct, lblCodeCaption, lblCode, lblOriginCaption, lblOrigin,
                     lblCatalogCaption, lblCatalog,
                 })
            label.Visible = product is not null;
        if (product is null)
            return;

        lblProduct.Text = product.Name;
        lblCode.Text = product.Code;
        lblOrigin.Text = ProductRules.OriginLine(product.Tag, product.MadeIn);
        // The same words and colors as the Seller's Products tab.
        var state = ProductRules.StateFor(brand, product.IsHidden, product.IsSuspended);
        lblCatalog.Text = ProductRules.Label(state);
        Theme.StyleTinted(lblCatalog, state switch
        {
            CatalogState.SuspendedByAdmin => Theme.Error,
            CatalogState.Hidden or CatalogState.NotInCatalog => Theme.TextMuted,
            _ => Theme.Text,
        }, Theme.Surface);
    }

    // The strip's three states, so at most one primary button shows.
    private void ShowDecision(ReportListItem report)
    {
        var facts = FactsOf(report);
        var open = report.Status == ReportStatus.Open;
        var reinstate = ReportRules.CanReinstate(facts);

        layoutChoices.Visible = btnResolveReport.Visible = open;
        lblOutcome.Visible = !open;
        btnReinstate.Visible = reinstate;
        lblReason.Visible = txtReason.Visible = lblReasonError.Visible = flowDecision.Visible = open || reinstate;

        if (open)
        {
            rdoSuspendProduct.Visible = report.Product is not null;
            Theme.ShowDisabledReason(rdoSuspendProduct, lblProductNote,
                ReportRules.BlockedNote(facts, ReportDecision.SuspendProduct));
            Theme.ShowDisabledReason(rdoSuspendBrand, lblBrandNote,
                ReportRules.BlockedNote(facts, ReportDecision.SuspendBrand));
        }
        else
        {
            lblOutcome.Text = InputChecks.ReportOutcome(report.Action, report.ResolvedAt!.Value);
            btnReinstate.Text = InputChecks.ReinstateButton(report.BrandName);
        }
        lblReason.Text = txtReason.AccessibleName =
            open ? InputChecks.SuspendReasonLabel : InputChecks.ReinstateReasonLabel;
        txtReason.Enabled = !open || ReportRules.RequiresReason(Decision);
    }

    private void Decision_CheckedChanged(object? sender, EventArgs e)
    {
        Theme.ShowFieldError(lblReasonError, txtReason, null);
        txtReason.Enabled = ReportRules.RequiresReason(Decision);
    }

    private void txtReason_TextChanged(object? sender, EventArgs e) =>
        Theme.ShowFieldError(lblReasonError, txtReason, null);

    // A blank reason shows beside the box, before any question opens (NFR-06).
    private bool HasReason(string whenBlank)
    {
        if (!string.IsNullOrWhiteSpace(txtReason.Text))
            return true;
        Theme.ShowFieldError(lblReasonError, txtReason, whenBlank);
        txtReason.Focus();
        return false;
    }

    private void btnResolveReport_Click(object? sender, EventArgs e)
    {
        if (Selected is not { } report || _service is null)
            return;

        var decision = Decision;
        if (ReportRules.RequiresReason(decision) && !HasReason(InputChecks.EnterSuspendReason))
            return;
        if (!Confirmed(report, decision))
            return;

        var result = Save(btnResolveReport, InputChecks.ResolveFailed,
            () => _service.Resolve(report.ReportId, decision, txtReason.Text, DateTime.Now));
        if (result is null)
            return;
        if (result is ResolveResult.Resolved resolved)
            ShowOutcome(report, decision switch
            {
                ReportDecision.Dismiss => InputChecks.ReportDismissed,
                ReportDecision.SuspendProduct => InputChecks.SuspendedAndResolved(report.Product!.Name, resolved.Reports),
                _ => InputChecks.SuspendedAndResolved(report.BrandName, resolved.Reports),
            });
        else
            ShowRefreshed(InputChecks.ReportChanged);
    }

    // A suspension takes something away, so it asks first with [Cancel] as the default (ui-guidelines 11.4).
    private bool Confirmed(ReportListItem report, ReportDecision decision)
    {
        if (decision == ReportDecision.Dismiss)
            return true;

        var onProduct = decision == ReportDecision.SuspendProduct;
        var cancel = new TaskDialogButton(InputChecks.CancelSuspend);
        var suspend = new TaskDialogButton(onProduct ? InputChecks.SuspendProductButton : InputChecks.SuspendBrandButton);
        return TaskDialog.ShowDialog(FindForm()!, new TaskDialogPage
        {
            Caption = FindForm()!.Text,
            Heading = InputChecks.SuspendQuestion(onProduct ? report.Product!.Name : report.BrandName),
            Text = onProduct ? InputChecks.SuspendProductEffect : InputChecks.SuspendBrandEffect,
            Buttons = { cancel, suspend },
            DefaultButton = cancel,
            AllowCancel = true,
        }) == suspend;
    }

    private void btnReinstate_Click(object? sender, EventArgs e)
    {
        if (Selected is not { } report || _brandService is null)
            return;
        if (!HasReason(InputChecks.EnterReinstateReason))
            return;

        var result = Save(btnReinstate, InputChecks.DecisionFailed(BrandDecision.Reinstate, report.BrandName),
            () => _brandService.Decide(report.BrandId, BrandStatus.Suspended, BrandDecision.Reinstate, txtReason.Text,
                DateTime.Now));
        if (result is null)
            return;
        if (result is BrandDecisionResult.Applied)
            ShowOutcome(report, InputChecks.Decided(BrandDecision.Reinstate, report.BrandName));
        else
            ShowRefreshed(InputChecks.NoLongerSuspended);
    }

    /// <summary>
    /// Runs one save with the button disabled and the wait cursor (ui-guidelines 11.4). Returns null after a database
    /// fault: nothing was saved, <paramref name="whenFailed"/> shows in red, and the report, decision and reason stay.
    /// </summary>
    private T? Save<T>(Button button, string whenFailed, Func<T> save) where T : class
    {
        lblStatus.Text = "";
        button.Enabled = false;
        UseWaitCursor = true;
        Cursor.Current = Cursors.WaitCursor;
        T? result = null;
        try
        {
            result = save();
        }
        catch (SqlException)
        {
            Theme.ShowStatus(lblStatus, whenFailed, failed: true);
        }
        finally
        {
            UseWaitCursor = false;
            button.Enabled = true;
        }
        // Disabling the button moved focus away, so it goes back for another try.
        if (result is null)
            button.Focus();
        return result;
    }

    // The reload keeps the report selected, so its outcome shows at once. The button that had focus may be gone.
    private void ShowOutcome(ReportListItem report, string outcome)
    {
        if (LoadReports(report.ReportId))
            Theme.ShowStatus(lblStatus, outcome, failed: false);
        else
            Theme.ShowStatus(lblStatus, $"{outcome} {InputChecks.ReportsLoadFailed}", failed: true);
        dgvReports.Focus();
    }

    private void ShowRefreshed(string message)
    {
        TaskDialog.ShowDialog(FindForm()!, new TaskDialogPage
        {
            Caption = FindForm()!.Text,
            Text = message,
            Buttons = { TaskDialogButton.Close },
            AllowCancel = true,
        });
        LoadReports();
        dgvReports.Focus();
    }

    // The details have no tab stops, so PageUp and PageDown scroll them from the list and the decisions, as on the
    // product page (ui-guidelines Section 12). In the reason box the keys stay the box's own.
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData is not (Keys.PageDown or Keys.PageUp) || txtReason.Focused || !layoutRight.Visible
            || !pnlDetail.VerticalScroll.Visible)
            return base.ProcessCmdKey(ref msg, keyData);

        var page = pnlDetail.ClientSize.Height * 9 / 10;
        var y = -pnlDetail.AutoScrollPosition.Y + (keyData == Keys.PageDown ? page : -page);
        pnlDetail.AutoScrollPosition = new Point(0, Math.Max(0, y));
        return true;
    }
}
