using Microsoft.Data.SqlClient;
using TatakPinoy.Data;
using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.Forms;

/// <summary>
/// SellerMainForm's Products tab (FR-06, FR-10, US01-S4, US01-X1): the Brand's products newest first with
/// their catalog state, [Add Product] only while the Brand is Approved, [Edit product], and [Hide] or
/// [Unhide]. Labels come from ProductRules and messages from InputChecks.
/// </summary>
public partial class ProductsTab : UserControl
{
    private int _sellerUserId;
    private BrandRepository? _brands;
    private ProductRepository? _products;
    private ProductService? _service;
    private ImageStore? _images;
    private Brand? _brand;

    public ProductsTab()
    {
        InitializeComponent();
        Theme.StyleSurface(this);
        Theme.StyleGrid(dgvProducts);
        Theme.StyleHeading(lblEmpty);
        Theme.StylePrimary(btnAddProduct);
        Theme.StyleSecondary(btnEditProduct);
        Theme.StyleSecondary(btnHide);
        lblEmpty.Text = InputChecks.NoProductsYet;
        lblStatus.Text = "";
    }

    /// <summary>Connects the tab to the logged-in Seller. SellerMainForm calls it once.</summary>
    public void Initialize(int sellerUserId, AppConfig config)
    {
        _sellerUserId = sellerUserId;
        _brands = new BrandRepository(config.ConnectionString);
        _products = new ProductRepository(config.ConnectionString);
        _images = new ImageStore(AppContext.BaseDirectory);
        _service = new ProductService(config.ConnectionString, _images);
    }

    /// <summary>
    /// Reloads the Brand and its products: when SellerMainForm opens, when the tab is selected and after
    /// ProductEditForm closes. Keeps the selected product selected. The status line is left alone, so an
    /// outcome shown just before stays until the next action.
    /// </summary>
    public void LoadProducts(int? selectProductId = null)
    {
        if (_brands is null || _products is null)
            return;

        IReadOnlyList<Product> products;
        try
        {
            _brand = _brands.FindBySeller(_sellerUserId);
            products = _brand is null ? [] : _products.ListByBrand(_brand.BrandId);
        }
        catch (SqlException)
        {
            Theme.ShowStatus(lblStatus, InputChecks.ProductsLoadFailed, failed: true);
            return;
        }

        if (lblStatus.Text == InputChecks.ProductsLoadFailed)
            lblStatus.Text = "";

        var keep = selectProductId ?? Selected?.ProductId;
        Theme.ShowDisabledReason(btnAddProduct, lblAddProductNote, ProductRules.AddProductNote(_brand?.Status));

        dgvProducts.SelectionChanged -= dgvProducts_SelectionChanged;
        dgvProducts.Rows.Clear();
        foreach (var product in products)
            AddRow(product, _brand!.Status);
        dgvProducts.SelectionChanged += dgvProducts_SelectionChanged;

        lblEmpty.Visible = products.Count == 0;
        dgvProducts.Visible = products.Count > 0;
        if (lblEmpty.Visible)
            lblEmpty.BringToFront();

        var row = dgvProducts.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => ((Product)r.Tag!).ProductId == keep)
                  ?? (dgvProducts.Rows.Count > 0 ? dgvProducts.Rows[0] : null);
        dgvProducts.ClearSelection();
        if (row is not null)
        {
            row.Selected = true;
            dgvProducts.CurrentCell = row.Cells[0];
        }
        ShowActions();
    }

    private void AddRow(Product product, BrandStatus brandStatus)
    {
        var state = ProductRules.StateFor(brandStatus, product.IsHidden, product.IsSuspended);
        var index = dgvProducts.Rows.Add(product.ProductCode, product.Name, product.Category, Theme.Money(product.Price),
            product.Stock == 0 ? Theme.Stock(0) : product.Stock.ToString("#,##0"),
            OriginTagText.ToText(product.OriginTag), ProductRules.Label(state));
        var row = dgvProducts.Rows[index];
        row.Tag = product;
        switch (state)
        {
            case CatalogState.SuspendedByAdmin:
                Theme.TintCell(row.Cells[colCatalog.Index], Theme.Error);
                break;
            case CatalogState.Hidden or CatalogState.NotInCatalog:
                Theme.TintCell(row.Cells[colCatalog.Index], Theme.TextMuted);
                break;
        }
    }

    private Product? Selected =>
        dgvProducts.SelectedRows.Count == 1 ? dgvProducts.SelectedRows[0].Tag as Product : null;

    // [Edit product] needs a row; [Hide] / [Unhide] follows the row and is locked while Admin-suspended.
    private void ShowActions()
    {
        var product = Selected;
        btnEditProduct.Enabled = product is not null;
        btnHide.Text = product is { IsHidden: true } ? "Unhide" : "Hide";
        if (product is null)
        {
            Theme.ShowDisabledReason(btnHide, lblHideNote, null);
            btnHide.Enabled = false;
            return;
        }
        Theme.ShowDisabledReason(btnHide, lblHideNote, product.IsSuspended ? InputChecks.SuspendedByAdminNote : null);
    }

    private void dgvProducts_SelectionChanged(object? sender, EventArgs e) => ShowActions();

    private void dgvProducts_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 && dgvProducts.Rows[e.RowIndex].Tag is Product product)
            OpenEditForm(product);
    }

    private void btnAddProduct_Click(object? sender, EventArgs e) => OpenEditForm(null);

    private void btnEditProduct_Click(object? sender, EventArgs e)
    {
        if (Selected is { } product)
            OpenEditForm(product);
    }

    private void OpenEditForm(Product? product)
    {
        if (_brand is null)
            return;

        string? outcome;
        int? savedId;
        using (var form = new ProductEditForm(_brand.BrandId, product, _service!, _images!))
        {
            form.ShowDialog(FindForm());
            outcome = form.Outcome;
            savedId = form.SavedProductId;
        }
        if (outcome is not null)
            Theme.ShowStatus(lblStatus, outcome, failed: false);
        LoadProducts(savedId);
    }

    private void btnHide_Click(object? sender, EventArgs e)
    {
        if (Selected is not { } product || _brand is null)
            return;

        var hide = !product.IsHidden;
        bool changed;
        try
        {
            changed = _products!.SetHidden(product.ProductId, _brand.BrandId, hide);
        }
        catch (SqlException)
        {
            Theme.ShowStatus(lblStatus, InputChecks.ProductChangeFailed(product.Name), failed: true);
            return;
        }

        // False means the Admin suspended it meanwhile: the reload shows "Suspended by admin" and the lock.
        if (changed)
            Theme.ShowStatus(lblStatus,
                hide ? InputChecks.ProductHidden(product.Name) : InputChecks.ProductUnhidden(product.Name), failed: false);
        LoadProducts(product.ProductId);
    }
}
