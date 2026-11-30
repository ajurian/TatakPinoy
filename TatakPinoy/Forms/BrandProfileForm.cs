using Microsoft.Data.SqlClient;
using TatakPinoy.Data;
using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.Forms;

/// <summary>
/// Sets up or edits the Seller's brand profile (US01-S2, FR-05, FR-09). Field checks and messages come
/// from InputChecks, the save rules from BrandStatusRules and the save itself from BrandService.
/// Newly chosen images are only remembered here; BrandService copies them when the save goes ahead.
/// </summary>
public partial class BrandProfileForm : Form
{
    private const string LockedNote = "Locked while your brand is suspended";
    private const string OwnerIdHidden = "Uploaded — only the admin can view it";
    private const string ImageFilter = "PNG or JPG images (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg";

    private readonly int _sellerUserId;
    private readonly Brand? _current;
    private readonly BrandService _service;
    private readonly ImageStore _images;

    // Each holds the stored relative path, a newly chosen source file, or null when none is set.
    private string? _logoPath;
    private string? _proofPath;
    private string? _ownerIdPath;

    public BrandProfileForm(int sellerUserId, Brand? current, BrandService service, ImageStore images)
    {
        InitializeComponent();
        _sellerUserId = sellerUserId;
        _current = current;
        _service = service;
        _images = images;

        Theme.StyleSurface(this);
        Theme.StyleTitle(lblTitle);
        Theme.StyleTinted(lblRejected, Theme.Error, Theme.ErrorTint);
        lblRejected.UseMnemonic = false; // the admin's reason may contain "&"
        Theme.StyleHelp(lblOwnerNameHelp);
        Theme.StyleMuted(lblLegend);
        lblOwnerIdDemo.Font = Theme.BodyBold;
        foreach (var slot in new[] { picLogo, picProofImage, picOwnerIdImage })
            Theme.StyleImageSlot(slot);
        foreach (var overlay in new[] { lblLogoMissing, lblProofImageMissing, lblOwnerIdImageNote })
            Theme.StyleMuted(overlay);
        Theme.StylePrimary(btnSubmit);
        Theme.StyleSecondary(btnCancel);
        Theme.StyleSecondary(btnBrowseLogo);
        Theme.StyleSecondary(btnBrowseProof);
        Theme.StyleSecondary(btnBrowseId);
        foreach (var (field, error) in Fields())
            Theme.ShowFieldError(error, field, null);

        cboProvince.Items.AddRange(Regions.Provinces.Order(StringComparer.InvariantCulture).ToArray<object>());
        ShowBrand();
        var first = Locked ? txtStory : txtBrandName;
        // A caret at the end, not the whole text selected, so a stray key can't replace the field.
        first.Select(first.TextLength, 0);
        ActiveControl = first;
    }

    private bool Locked => _current is not null && !BrandStatusRules.CanEditVerifiedFields(_current.Status);

    // Every field with its error label, in screen order.
    private IEnumerable<(Control Field, Label Error)> Fields() =>
    [
        (txtBrandName, lblBrandNameError), (txtOwnerName, lblOwnerNameError), (cboProvince, lblProvinceError),
        (txtStory, lblStoryError), (btnBrowseLogo, lblLogoError), (txtDtiBnNo, lblDtiBnNoError),
        (txtBirCorNo, lblBirCorNoError), (btnBrowseProof, lblProofImageError), (btnBrowseId, lblOwnerIdImageError),
    ];

    private void ShowBrand()
    {
        var brand = _current;
        var submits = brand is null or { Status: BrandStatus.Pending or BrandStatus.Rejected };
        Text = lblTitle.Text = brand is null ? "Set up your brand" : "Edit your brand";
        btnSubmit.Text = submits ? "Submit for verification" : "Save changes";
        if (brand is null)
            return;

        lblRejected.Visible = brand.Status == BrandStatus.Rejected;
        lblRejected.Text = $"Rejected: {brand.StatusReason}";

        txtBrandName.Text = brand.BrandName;
        txtOwnerName.Text = brand.OwnerName;
        cboProvince.SelectedItem = brand.Province;
        txtStory.Text = brand.Story;
        txtDtiBnNo.Text = brand.DtiBnNo;
        txtBirCorNo.Text = brand.BirCorNo;

        _logoPath = brand.LogoPath;
        _proofPath = brand.ProofImagePath;
        _ownerIdPath = brand.OwnerIdImagePath;
        if (_logoPath is not null)
            ImageFiles.ShowIn(picLogo, lblLogoMissing, _images.Resolve(_logoPath));
        ImageFiles.ShowIn(picProofImage, lblProofImageMissing, _images.Resolve(_proofPath));
        // NFR-05: the saved owner-ID image is never loaded for the Seller.
        lblOwnerIdImageNote.Text = OwnerIdHidden;
        lblOwnerIdImageNote.Visible = true;

        if (Locked)
            LockVerifiedFields(brand.Province);
    }

    // US01-S2: while Suspended, every Verified field is read-only with the locked note beside it.
    private void LockVerifiedFields(string province)
    {
        foreach (var box in new[] { txtBrandName, txtOwnerName, txtDtiBnNo, txtBirCorNo })
            box.ReadOnly = true;
        cboProvince.Visible = false;
        txtProvinceLocked.Text = province;
        txtProvinceLocked.Visible = true;
        btnBrowseProof.Visible = false;
        btnBrowseId.Visible = false;

        foreach (var (field, note) in new (Control, Label)[]
                 {
                     (txtBrandName, lblBrandNameError), (txtOwnerName, lblOwnerNameError),
                     (txtProvinceLocked, lblProvinceError), (txtDtiBnNo, lblDtiBnNoError),
                     (txtBirCorNo, lblBirCorNoError), (picProofImage, lblProofImageError),
                     (picOwnerIdImage, lblOwnerIdImageError),
                 })
        {
            note.Text = LockedNote;
            Theme.StyleMuted(note);
            field.AccessibleDescription = LockedNote;
        }
    }

    // --- Events ---

    private void Field_TextChanged(object? sender, EventArgs e)
    {
        if (sender is TextBox { ReadOnly: false } box)
            ClearError(box);
    }

    private void cboProvince_SelectedIndexChanged(object? sender, EventArgs e)
    {
        lblRegion.Text = cboProvince.SelectedItem is string province ? $"Region: {Regions.RegionOf(province)}" : "";
        ClearError(cboProvince);
    }

    private void btnBrowseLogo_Click(object? sender, EventArgs e)
    {
        if (PickImage(btnBrowseLogo, picLogo, lblLogoMissing, "Choose a logo") is { } path)
            _logoPath = path;
    }

    private void btnBrowseProof_Click(object? sender, EventArgs e)
    {
        if (PickImage(btnBrowseProof, picProofImage, lblProofImageMissing, "Choose a proof image") is { } path)
            _proofPath = path;
    }

    private void btnBrowseId_Click(object? sender, EventArgs e)
    {
        if (PickImage(btnBrowseId, picOwnerIdImage, lblOwnerIdImageNote, "Choose a sample owner-ID image") is { } path)
            _ownerIdPath = path;
    }

    private string? PickImage(Button browse, PictureBox slot, Label overlay, string title)
    {
        using var dialog = new OpenFileDialog { Filter = ImageFilter, Title = title };
        return dialog.ShowDialog(this) == DialogResult.OK ? UseImage(dialog.FileName, browse, slot, overlay) : null;
    }

    /// <summary>
    /// Shows <paramref name="path"/> as the field's preview and returns it, or shows "Choose a PNG or JPG
    /// image." beside the field and returns null when it can't be read, leaving the field unchanged.
    /// </summary>
    private string? UseImage(string path, Button browse, PictureBox slot, Label overlay)
    {
        var error = Fields().Single(f => f.Field == browse).Error;
        var image = ImageFiles.TryLoad(path);
        if (image is null)
        {
            Theme.ShowFieldError(error, browse, InputChecks.ChooseImage);
            return null;
        }

        ImageFiles.Replace(slot, image);
        overlay.Visible = false;
        Theme.ShowFieldError(error, browse, null);
        return path;
    }

    private void ClearError(Control field)
    {
        if (Locked && field != txtStory)
            return;
        var error = Fields().Single(f => f.Field == field).Error;
        Theme.ShowFieldError(error, field, null);
    }

    // --- Submit (US01-D2, D3, O1, P1) ---

    private void btnSubmit_Click(object? sender, EventArgs e)
    {
        if (!CheckFields())
            return;

        var after = new BrandProfile(txtBrandName.Text, txtOwnerName.Text,
            Locked ? _current!.Province : (string)cboProvince.SelectedItem!, txtStory.Text,
            _logoPath, txtDtiBnNo.Text, txtBirCorNo.Text, _proofPath!, _ownerIdPath!);

        if (_current is { Status: BrandStatus.Approved })
        {
            var verified = BrandStatusRules.ChangedFields(BrandRepository.ProfileOf(_current), after)
                .Where(BrandStatusRules.IsVerified).ToList();
            if (verified.Count > 0 && !ConfirmReverification(verified))
                return;
        }

        BrandSaveResult result;
        btnSubmit.Enabled = false;
        UseWaitCursor = true;
        Cursor.Current = Cursors.WaitCursor;
        try
        {
            result = _service.Save(_sellerUserId, _current, after, DateTime.Now);
        }
        catch (Exception ex) when (ex is SqlException or IOException or UnauthorizedAccessException or ArgumentException)
        {
            ShowOutcome(InputChecks.BrandSaveFailed, TaskDialogIcon.Error);
            return;
        }
        finally
        {
            UseWaitCursor = false;
            btnSubmit.Enabled = true;
        }

        if (result is BrandSaveResult.StatusChanged)
            ShowOutcome(InputChecks.BrandStatusChanged, TaskDialogIcon.None);
        DialogResult = DialogResult.OK;
    }

    // Shows every field's error at once and moves focus to the first. Locked fields are skipped.
    private bool CheckFields()
    {
        var checks = new List<(Control Field, Label Error, string? Message)>();
        if (!Locked)
        {
            checks.Add((txtBrandName, lblBrandNameError, InputChecks.Text(txtBrandName.Text, FieldLimits.BrandName, InputChecks.EnterBrandName)));
            checks.Add((txtOwnerName, lblOwnerNameError, InputChecks.Text(txtOwnerName.Text, FieldLimits.OwnerName, InputChecks.EnterOwnerName)));
            checks.Add((cboProvince, lblProvinceError, cboProvince.SelectedItem is null ? InputChecks.PickProvince : null));
        }
        checks.Add((txtStory, lblStoryError, InputChecks.Text(txtStory.Text, FieldLimits.Story, InputChecks.WriteStory)));
        if (!Locked)
        {
            checks.Add((txtDtiBnNo, lblDtiBnNoError, InputChecks.Text(txtDtiBnNo.Text, FieldLimits.DtiBnNo, InputChecks.EnterDtiBnNo)));
            checks.Add((txtBirCorNo, lblBirCorNoError, InputChecks.Text(txtBirCorNo.Text, FieldLimits.BirCorNo, InputChecks.EnterBirCorNo)));
            checks.Add((btnBrowseProof, lblProofImageError, _proofPath is null ? InputChecks.ChooseProof : null));
            checks.Add((btnBrowseId, lblOwnerIdImageError, _ownerIdPath is null ? InputChecks.ChooseOwnerId : null));
        }

        foreach (var (field, error, message) in checks)
            Theme.ShowFieldError(error, field, message);
        var first = checks.FirstOrDefault(c => c.Message is not null);
        first.Field?.Focus();
        return first.Field is null;
    }

    // US01-O1: [Cancel] is the default, so Enter or Esc keeps the brand Approved.
    private bool ConfirmReverification(IReadOnlyList<BrandField> verified)
    {
        var cancel = new TaskDialogButton("Cancel");
        var submit = new TaskDialogButton("Submit for verification");
        var page = new TaskDialogPage
        {
            Caption = Text,
            Heading = "Send your brand back for verification?",
            Text = $"You changed {BrandStatusRules.DescribeChanges(verified)}. Your brand goes back to Pending, " +
                   "and your products leave the catalog until the admin approves it again. Existing orders carry on.",
            Buttons = { cancel, submit },
            DefaultButton = cancel,
            AllowCancel = true,
        };
        return TaskDialog.ShowDialog(this, page) == submit;
    }

    private void ShowOutcome(string text, TaskDialogIcon icon) =>
        TaskDialog.ShowDialog(this, new TaskDialogPage
        {
            Caption = Text,
            Text = text,
            Icon = icon,
            Buttons = { TaskDialogButton.Close },
            AllowCancel = true,
        });
}
