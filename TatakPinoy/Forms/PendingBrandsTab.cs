using Microsoft.Data.SqlClient;
using TatakPinoy.Data;
using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.Forms;

/// <summary>
/// AdminMainForm's Pending brands tab (US02-S1, S2, S3): Pending brands oldest first on the left, the
/// selected brand's profile and proof on the right, and the Approve and Reject decisions (FR-07).
/// Only this tab ever shows the owner-ID image (NFR-05).
/// </summary>
public partial class PendingBrandsTab : UserControl
{
    private BrandRepository? _brands;
    private BrandService? _service;
    private ImageStore? _images;
    private Brand? _selected;

    public PendingBrandsTab()
    {
        InitializeComponent();
        Theme.StyleSurface(this);
        Theme.StyleGrid(dgvPending);
        Theme.StyleHeading(lblEmpty);
        Theme.StyleHeading(lblBrandName);
        Theme.StylePrimary(btnApprove);
        Theme.StyleSecondary(btnReject);
        Theme.StyleSecondary(btnViewProof);
        Theme.StyleSecondary(btnViewOwnerId);
        Theme.ShowFieldError(lblReasonError, txtReason, null);
        foreach (var slot in new[] { picLogo, picProof, picOwnerId })
            Theme.StyleImageSlot(slot);
        foreach (var muted in new[]
                 {
                     lblLogoMissing, lblProofMissing, lblOwnerIdMissing, lblOwnerNameCaption, lblProvinceCaption,
                     lblStoryCaption, lblDtiBnNoCaption, lblBirCorNoCaption,
                 })
            Theme.StyleMuted(muted);
        lblStatus.Text = "";
    }

    /// <summary>Connects the tab to the database. AdminMainForm calls it once.</summary>
    public void Initialize(AppConfig config)
    {
        _brands = new BrandRepository(config.ConnectionString);
        _images = new ImageStore(AppContext.BaseDirectory);
        _service = new BrandService(config.ConnectionString, _images);
    }

    /// <summary>
    /// Reloads the Pending list and selects the oldest brand (US02-D1). Returns false, with the red
    /// status line, when the database couldn't be read.
    /// </summary>
    public bool LoadPending()
    {
        if (_brands is null)
            return false;

        IReadOnlyList<Brand> pending;
        try
        {
            pending = _brands.ListPending();
        }
        catch (SqlException)
        {
            // The list keeps its last rows; the red line says so.
            Theme.ShowStatus(lblStatus, InputChecks.PendingLoadFailed, failed: true);
            return false;
        }
        lblStatus.Text = "";
        dgvPending.SelectionChanged -= dgvPending_SelectionChanged;
        dgvPending.Rows.Clear();
        foreach (var brand in pending)
        {
            var row = dgvPending.Rows[dgvPending.Rows.Add(
                brand.BrandName, brand.OwnerName, brand.Province, Theme.DateTimeText(brand.SubmittedAt))];
            row.Tag = brand;
        }
        dgvPending.SelectionChanged += dgvPending_SelectionChanged;

        layoutMaster.Visible = pending.Count > 0;
        lblEmpty.Visible = pending.Count == 0;
        if (pending.Count > 0)
        {
            dgvPending.CurrentCell = dgvPending.Rows[0].Cells[0];
            dgvPending.Rows[0].Selected = true;
        }
        ShowDetail(pending.Count > 0 ? pending[0] : null);
        return true;
    }

    private void dgvPending_SelectionChanged(object? sender, EventArgs e) =>
        ShowDetail(dgvPending.SelectedRows.Count > 0 ? dgvPending.SelectedRows[0].Tag as Brand : null);

    private void ShowDetail(Brand? brand)
    {
        _selected = brand;
        pnlDetail.Visible = layoutDecision.Visible = flowDecision.Visible = brand is not null;
        txtReason.Clear();
        Theme.ShowFieldError(lblReasonError, txtReason, null);
        if (brand is null)
            return;

        lblBrandName.Text = brand.BrandName;
        lblOwnerName.Text = brand.OwnerName;
        var region = Regions.All.Single(r => r.Code == brand.Region);
        lblProvince.Text = $"{brand.Province}, {region.Name} ({region.Code})";
        lblStory.Text = brand.Story;
        lblDtiBnNo.Text = brand.DtiBnNo;
        lblBirCorNo.Text = brand.BirCorNo;
        btnApprove.Text = $"Approve {brand.BrandName}";

        pnlLogo.Visible = brand.LogoPath is not null;
        if (brand.LogoPath is not null)
            ImageFiles.ShowIn(picLogo, lblLogoMissing, _images!.Resolve(brand.LogoPath));
        btnViewProof.Enabled = ImageFiles.ShowIn(picProof, lblProofMissing, _images!.Resolve(brand.ProofImagePath));
        btnViewOwnerId.Enabled = ImageFiles.ShowIn(picOwnerId, lblOwnerIdMissing, _images.Resolve(brand.OwnerIdImagePath));
    }

    private void txtReason_TextChanged(object? sender, EventArgs e) =>
        Theme.ShowFieldError(lblReasonError, txtReason, null);

    private void btnViewProof_Click(object? sender, EventArgs e) =>
        Dialogs.ShowImage(FindForm()!, _images!.Resolve(_selected!.ProofImagePath), "Proof image");

    private void btnViewOwnerId_Click(object? sender, EventArgs e) =>
        Dialogs.ShowImage(FindForm()!, _images!.Resolve(_selected!.OwnerIdImagePath), "Owner-ID image");

    // US02-P1: any text in the reason box is ignored.
    private void btnApprove_Click(object? sender, EventArgs e) => Decide(BrandDecision.Approve, null);

    // US02-D2: a blank reason shows its error beside the box and changes nothing.
    private void btnReject_Click(object? sender, EventArgs e)
    {
        if (BrandStatusRules.RequiresReason(BrandDecision.Reject) && string.IsNullOrWhiteSpace(txtReason.Text))
        {
            Theme.ShowFieldError(lblReasonError, txtReason, InputChecks.EnterRejectReason);
            txtReason.Focus();
            return;
        }
        Decide(BrandDecision.Reject, txtReason.Text);
    }

    private void Decide(BrandDecision decision, string? reason)
    {
        if (_selected is null)
            return;

        var brand = _selected;
        BrandDecisionResult result;
        try
        {
            result = _service!.Decide(brand.BrandId, BrandStatus.Pending, decision, reason, DateTime.Now);
        }
        catch (SqlException)
        {
            // Nothing was stored: the brand stays selected with the reason kept.
            Theme.ShowStatus(lblStatus, InputChecks.DecisionFailed(decision, brand.BrandName), failed: true);
            return;
        }

        if (result is BrandDecisionResult.StatusChanged)
        {
            lblStatus.Text = "";
            TaskDialog.ShowDialog(FindForm()!, new TaskDialogPage
            {
                Caption = FindForm()!.Text,
                Text = InputChecks.NoLongerPending,
                Buttons = { TaskDialogButton.Close },
                AllowCancel = true,
            });
            LoadPending();
            return;
        }

        var decided = InputChecks.Decided(decision, brand.BrandName);
        if (LoadPending())
            Theme.ShowStatus(lblStatus, decided, failed: false);
        else
            Theme.ShowStatus(lblStatus, $"{decided} {InputChecks.PendingLoadFailed}", failed: true);
    }
}
