using Microsoft.Data.SqlClient;
using TatakPinoy.Data;
using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.Forms;

/// <summary>
/// SellerMainForm's Brand tab (US01-S1, S3, S5, S6, S7): the Seller's Brand status with a read-only
/// summary, and the button that opens BrandProfileForm. The owner-ID image is never shown here (NFR-05).
/// </summary>
public partial class BrandTab : UserControl
{
    private const string PendingText =
        "The admin is checking your proof. Your products can't be listed until your brand is approved.";
    private const string SuspendedText =
        "Your products are out of the catalog. You can still fulfil existing orders on the Orders tab. " +
        "Only the admin can reinstate your brand.";
    private const string OwnerIdHidden = "Uploaded — only the admin can view it";

    private int _sellerUserId;
    private BrandRepository? _brands;
    private BrandService? _service;
    private ImageStore? _images;
    private Brand? _brand;
    private bool _loaded;

    public BrandTab()
    {
        InitializeComponent();
        Theme.StyleSurface(this);
        Theme.StyleHeading(lblEmptyHeading);
        Theme.StyleMuted(lblEmptyText);
        Theme.StylePrimary(btnSetUp);
        Theme.StylePrimary(btnEditAndResubmit);
        Theme.StyleSecondary(btnEditBrand);
        Theme.StyleMuted(lblStatusTime);
        Theme.StyleTinted(lblReason, Theme.Text, Theme.ErrorTint);
        Theme.StyleImageSlot(picLogo);
        Theme.StyleMuted(lblLogoMissing);
        lblLogoMissing.Text = ImageFiles.NotFoundText;
        foreach (var caption in new[]
                 {
                     lblLogoCaption, lblBrandNameCaption, lblOwnerNameCaption, lblProvinceCaption, lblRegionCaption,
                     lblStoryCaption, lblDtiBnNoCaption, lblBirCorNoCaption, lblProofImageCaption, lblOwnerIdImageCaption,
                 })
            Theme.StyleMuted(caption);
        // These show what the Seller and the admin typed: a "&" there is text, not a mnemonic.
        foreach (var label in new[] { lblReason, lblBrandName, lblOwnerName, lblProvince, lblStory, lblDtiBnNo, lblBirCorNo })
            label.UseMnemonic = false;
    }

    /// <summary>Connects the tab to the logged-in Seller. SellerMainForm calls it once.</summary>
    public void Initialize(int sellerUserId, AppConfig config)
    {
        _sellerUserId = sellerUserId;
        _brands = new BrandRepository(config.ConnectionString);
        _images = new ImageStore(AppContext.BaseDirectory);
        _service = new BrandService(config.ConnectionString, _images);
    }

    /// <summary>Reloads the Seller's Brand (US01-D1): on open, on selecting the tab, after the form closes.</summary>
    public void LoadBrand()
    {
        if (_brands is null)
            return;
        try
        {
            _brand = _brands.FindBySeller(_sellerUserId);
        }
        catch (SqlException)
        {
            // Keep whatever the tab showed; a first load that fails shows only the red line.
            lblStatus.Visible = true;
            Theme.ShowStatus(lblStatus, InputChecks.BrandLoadFailed, failed: true);
            if (!_loaded)
                layoutEmpty.Visible = layoutBrand.Visible = false;
            return;
        }
        _loaded = true;
        lblStatus.Visible = false;
        ShowBrand(_brand);
    }

    private void ShowBrand(Brand? brand)
    {
        layoutEmpty.Visible = brand is null;
        layoutBrand.Visible = brand is not null;
        if (brand is null)
            return;

        Theme.StyleBrandStatus(pillStatus, brand.Status);
        var (time, reason, text, editText) = brand.Status switch
        {
            BrandStatus.Pending => ($"Submitted {Theme.DateTimeText(brand.SubmittedAt)}", null, PendingText, "Edit brand"),
            BrandStatus.Rejected => (Reviewed("Reviewed", brand), brand.StatusReason, null, null),
            BrandStatus.Approved => (Reviewed("Approved", brand), null, null, "Edit brand"),
            BrandStatus.Suspended => ("", brand.StatusReason, SuspendedText, "Edit story or logo"),
            _ => throw new InvalidOperationException($"Unknown Brand status {brand.Status}."),
        };

        lblStatusTime.Text = time;
        lblReason.Text = $"Reason from the admin: {reason}";
        lblReason.Visible = reason is not null;
        lblStatusText.Text = text ?? "";
        lblStatusText.Visible = text is not null;
        btnEditAndResubmit.Visible = brand.Status == BrandStatus.Rejected;
        btnEditBrand.Visible = editText is not null;
        btnEditBrand.Text = editText ?? "";

        lblBrandName.Text = brand.BrandName;
        lblOwnerName.Text = brand.OwnerName;
        lblProvince.Text = brand.Province;
        var region = Regions.All.Single(r => r.Code == brand.Region);
        lblRegion.Text = $"{region.Name} ({region.Code})";
        lblStory.Text = brand.Story;
        lblDtiBnNo.Text = brand.DtiBnNo;
        lblBirCorNo.Text = brand.BirCorNo;
        lblProofImage.Text = "Uploaded";
        lblOwnerIdImage.Text = OwnerIdHidden;

        var hasLogo = brand.LogoPath is not null;
        lblLogoCaption.Visible = hasLogo;
        pnlLogo.Visible = hasLogo;
        if (hasLogo)
            ImageFiles.ShowIn(picLogo, lblLogoMissing, _images!.Resolve(brand.LogoPath!));
        else
            ImageFiles.Replace(picLogo, null);
    }

    private static string Reviewed(string word, Brand brand) =>
        brand.ReviewedAt is { } at ? $"{word} {Theme.DateTimeText(at)}" : "";

    private void btnSetUp_Click(object? sender, EventArgs e) => OpenProfileForm();

    private void btnEdit_Click(object? sender, EventArgs e) => OpenProfileForm();

    private void OpenProfileForm()
    {
        using (var form = new BrandProfileForm(_sellerUserId, _brand, _service!, _images!))
            form.ShowDialog(FindForm());
        LoadBrand();
    }
}
