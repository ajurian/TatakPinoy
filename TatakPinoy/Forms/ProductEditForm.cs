using Microsoft.Data.SqlClient;
using TatakPinoy.Data;
using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.Forms;

/// <summary>
/// Adds or edits a product (FR-10, NFR-06). Field checks and messages come from ProductChecks, the save
/// from ProductService. A newly chosen image is only remembered here; the service copies it on save.
/// </summary>
public partial class ProductEditForm : Form
{
    private const string ImageFilter = "PNG or JPG images (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg";

    private readonly int _brandId;
    private readonly Product? _current;
    private readonly ProductService _service;

    // The stored relative path, a newly chosen source file, or null when none is set.
    private string? _imagePath;

    public ProductEditForm(int brandId, Product? current, ProductService service, ImageStore images)
    {
        InitializeComponent();
        _brandId = brandId;
        _current = current;
        _service = service;

        Theme.StyleSurface(this);
        Theme.StyleTitle(lblTitle);
        Theme.StyleHelp(lblOriginHelp);
        Theme.StyleImageSlot(picImage);
        Theme.StyleMuted(lblImageMissing);
        Theme.StylePrimary(btnSave);
        Theme.StyleSecondary(btnCancel);
        Theme.StyleSecondary(btnBrowse);
        foreach (var (field, error) in Fields())
            Theme.ShowFieldError(error, field, null);
        Theme.ShowFieldError(lblStockError, numStock, null);

        cboCategory.Items.AddRange(Categories.All.ToArray<object>());
        cboOriginTag.Items.AddRange(OriginTagText.All.ToArray<object>());
        cboProvince.Items.AddRange(Regions.Provinces.Order(StringComparer.InvariantCulture).ToArray<object>());

        Text = lblTitle.Text = current is null ? "Add a product" : "Edit product";
        if (current is not null)
            ShowProduct(current, images);
        ShowPlaceRow();
        txtName.Select(txtName.TextLength, 0);
        ActiveControl = txtName;
    }

    /// <summary>The status line text for the Products tab after a save, or null when nothing was saved.</summary>
    public string? Outcome { get; private set; }

    /// <summary>The added or saved product, so the tab can select it.</summary>
    public int? SavedProductId { get; private set; }

    // Every field with its error label, in screen order (ProductField order).
    private IEnumerable<(Control Field, Label Error)> Fields() =>
    [
        (txtName, lblNameError), (cboCategory, lblCategoryError), (numPrice, lblPriceError),
        (txtDescription, lblDescriptionError), (txtMaterials, lblMaterialsError), (btnBrowse, lblImageError),
        (cboOriginTag, lblOriginTagError), (cboProvince, lblProvinceError), (txtCountry, lblCountryError),
    ];

    private (Control Field, Label Error) FieldFor(ProductField field) => field switch
    {
        ProductField.Name => (txtName, lblNameError),
        ProductField.Category => (cboCategory, lblCategoryError),
        ProductField.Price => (numPrice, lblPriceError),
        ProductField.Description => (txtDescription, lblDescriptionError),
        ProductField.Materials => (txtMaterials, lblMaterialsError),
        ProductField.Image => (btnBrowse, lblImageError),
        ProductField.OriginTag => (cboOriginTag, lblOriginTagError),
        ProductField.Province => (cboProvince, lblProvinceError),
        ProductField.Country => (txtCountry, lblCountryError),
        _ => throw new ArgumentOutOfRangeException(nameof(field), field, "Unknown product field."),
    };

    private void ShowProduct(Product p, ImageStore images)
    {
        txtName.Text = p.Name;
        cboCategory.SelectedItem = p.Category;
        numPrice.Value = p.Price;
        numStock.Value = p.Stock;
        txtDescription.Text = p.Description;
        txtMaterials.Text = p.Materials;
        cboOriginTag.SelectedItem = OriginTagText.ToText(p.OriginTag);
        if (p.OriginTag == OriginTag.PhMade)
            cboProvince.SelectedItem = p.MadeIn;
        else
            txtCountry.Text = p.MadeIn;
        _imagePath = p.ImagePath;
        ImageFiles.ShowIn(picImage, lblImageMissing, images.Resolve(p.ImagePath));
    }

    private OriginTag? SelectedTag =>
        cboOriginTag.SelectedItem is string text ? OriginTagText.Parse(text) : null;

    // PH-Made shows the province row, the other two the "Made in" row; the other row leaves the layout.
    private void ShowPlaceRow()
    {
        var tag = SelectedTag;
        var province = tag == OriginTag.PhMade;
        var country = tag is OriginTag.PhDesigned or OriginTag.DisclosedImport;
        lblProvince.Visible = cboProvince.Visible = lblProvinceError.Visible = province;
        lblCountry.Visible = txtCountry.Visible = lblCountryError.Visible = country;
        lblOriginHelp.Text = tag is { } t ? ProductRules.Meaning(t) : "";
        lblOriginHelp.Visible = tag is not null;
    }

    // --- Events ---

    private void Field_Changed(object? sender, EventArgs e)
    {
        if (sender == numStock)
        {
            Theme.ShowFieldError(lblStockError, numStock, null);
            return;
        }
        if (sender is Control field && Fields().FirstOrDefault(f => f.Field == field) is { Error: not null } pair)
            Theme.ShowFieldError(pair.Error, field, null);
    }

    private void cboOriginTag_SelectedIndexChanged(object? sender, EventArgs e)
    {
        Theme.ShowFieldError(lblOriginTagError, cboOriginTag, null);
        ShowPlaceRow();
    }

    private void btnBrowse_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog { Filter = ImageFilter, Title = "Choose a product image" };
        if (dialog.ShowDialog(this) == DialogResult.OK)
            UseImage(dialog.FileName);
    }

    /// <summary>
    /// Shows <paramref name="path"/> as the preview and remembers it, or shows "Choose a PNG or JPG image."
    /// beside the field when it can't be read, leaving the field unchanged.
    /// </summary>
    private void UseImage(string path)
    {
        var image = ImageFiles.TryLoad(path);
        if (image is null)
        {
            Theme.ShowFieldError(lblImageError, btnBrowse, InputChecks.ChooseImage);
            return;
        }
        ImageFiles.Replace(picImage, image);
        lblImageMissing.Visible = false;
        Theme.ShowFieldError(lblImageError, btnBrowse, null);
        _imagePath = path;
    }

    // --- Save ---

    private void btnSave_Click(object? sender, EventArgs e)
    {
        var input = new ProductInput(txtName.Text, cboCategory.SelectedItem as string, decimal.Round(numPrice.Value, 2),
            (int)numStock.Value, txtDescription.Text, txtMaterials.Text, _imagePath, SelectedTag,
            cboProvince.SelectedItem as string, txtCountry.Text);
        var check = ProductChecks.Check(input);

        Theme.ShowFieldError(lblStockError, numStock, null);
        foreach (var (field, error) in Fields())
            Theme.ShowFieldError(error, field, null);
        foreach (var (field, message) in check.Errors)
        {
            var (control, error) = FieldFor(field);
            Theme.ShowFieldError(error, control, message);
        }
        if (check.Draft is not { } draft)
        {
            FieldFor(check.Errors.Keys.Min()).Field.Focus();
            return;
        }

        ProductSaveResult result;
        btnSave.Enabled = false;
        UseWaitCursor = true;
        Cursor.Current = Cursors.WaitCursor;
        try
        {
            result = _current is null
                ? _service.Add(_brandId, draft, DateTime.Now)
                : _service.Edit(_current, draft);
        }
        catch (Exception ex) when (ex is SqlException or IOException or UnauthorizedAccessException or ArgumentException)
        {
            ShowOutcome(InputChecks.ProductSaveFailed, TaskDialogIcon.Error);
            return;
        }
        finally
        {
            UseWaitCursor = false;
            btnSave.Enabled = true;
        }

        switch (result)
        {
            case ProductSaveResult.Added added:
                Outcome = InputChecks.ProductAdded(draft.Name);
                SavedProductId = added.ProductId;
                DialogResult = DialogResult.OK;
                break;
            case ProductSaveResult.Saved:
                Outcome = InputChecks.ProductSaved(draft.Name);
                SavedProductId = _current!.ProductId;
                DialogResult = DialogResult.OK;
                break;
            case ProductSaveResult.BrandNotApproved:
                ShowOutcome(InputChecks.BrandNotApproved, TaskDialogIcon.None);
                DialogResult = DialogResult.Abort;
                break;
            case ProductSaveResult.StockChanged changed:
                // Adopt the current stock, so saving again goes through unless it moves once more.
                _current!.Stock = changed.CurrentStock;
                numStock.Value = Math.Clamp(changed.CurrentStock, 0, (int)numStock.Maximum);
                Theme.ShowFieldError(lblStockError, numStock, InputChecks.StockChanged(changed.CurrentStock));
                numStock.Focus();
                break;
        }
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

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        // WinForms over-scales a NumericUpDown's margins at 125% (4 becomes 16), which doubles the Price
        // and Stock rows. Give them the margins their scaled neighbours got.
        numPrice.Margin = numStock.Margin = txtName.Margin;
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        ImageFiles.Replace(picImage, null);
        base.OnFormClosed(e);
    }
}
