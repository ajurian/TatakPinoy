using System.Diagnostics;
using Microsoft.Data.SqlClient;
using TatakPinoy.Data;
using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.Forms;

/// <summary>
/// The Buyer's main form: the catalog (US03-S1, S2; FR-12 to FR-14). Every filter event calls one
/// ApplyFilters(), which runs one query and shows cached cards in the returned order (ui-guidelines
/// Section 9.2, NFR-03). Change 4 adds [Cart (n)] and [My Orders] to the header.
/// </summary>
public partial class BuyerMainForm : MainForm
{
    private const string AllCategories = "All categories";
    private const string AnyRegion = "Any region";

    private readonly AppConfig _config;
    private readonly ProductRepository _products;
    private readonly ReviewRepository _reviews;
    private readonly ImageStore _images;
    private readonly Dictionary<int, ProductCard> _cards = [];
    private IReadOnlyDictionary<int, RatingSummary> _ratings = new Dictionary<int, RatingSummary>();
    private bool _ratingsLoaded;
    private List<int> _shownIds = [];
    private bool _resetting;
    private bool _adjusting;

    public BuyerMainForm(User user, AppConfig config)
    {
        InitializeComponent();
        ShowHeader("Tatak Pinoy", user);
        _config = config;
        _products = new ProductRepository(config.ConnectionString);
        _reviews = new ReviewRepository(config.ConnectionString);
        _images = new ImageStore(AppContext.BaseDirectory);

        Theme.StylePage(pnlContent);
        Theme.StyleSurface(pnlFilters);
        Theme.StyleSurface(flowFilters);
        Theme.StylePage(pnlMain);
        Theme.StylePage(flowCards);
        Theme.StylePage(layoutEmpty);
        foreach (var caption in new[] { lblCategory, lblRegion, lblOrigin, lblPrice })
            caption.Font = Theme.BodyBold;
        Theme.StyleMuted(lblCount);
        Theme.StyleHeading(lblEmptyHeading);
        Theme.StyleSecondary(btnClearFilters);
        Theme.StylePrimary(btnEmptyClear);
        lblEmptyHeading.Text = InputChecks.NoProductsMatch;
        txtSearch.PlaceholderText = txtSearch.AccessibleName = InputChecks.SearchPlaceholder;
        lblStatus.Text = "";

        _resetting = true;
        cboCategory.Items.Add(AllCategories);
        cboCategory.Items.AddRange(Categories.All.ToArray<object>());
        cboRegion.Items.Add(AnyRegion);
        cboRegion.Items.AddRange(Regions.All.Select(r => (object)Theme.RegionLabel(r)).ToArray());
        cboCategory.SelectedIndex = 0;
        cboRegion.SelectedIndex = 0;
        _resetting = false;
        ActiveControl = txtSearch;
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        LoadRatings();
        ApplyFilters();
        txtSearch.Focus();
    }

    /// <summary>
    /// Card ratings, read once per session (design §2): reviews don't change while a Buyer browses.
    /// Change 6 calls this again after the Buyer posts a review.
    /// </summary>
    private void LoadRatings()
    {
        try
        {
            _ratings = ProductRatings.ByProduct(_reviews.ListFacts());
            _ratingsLoaded = true;
        }
        catch (SqlException)
        {
            // ApplyFilters shows the red line and retries on the next refresh, so cards never keep
            // "No reviews yet" while the product page shows the real average.
        }
    }

    private CatalogFilter BuildFilter()
    {
        var tags = new HashSet<OriginTag>();
        if (chkPhMade.Checked) tags.Add(OriginTag.PhMade);
        if (chkPhDesigned.Checked) tags.Add(OriginTag.PhDesigned);
        if (chkImport.Checked) tags.Add(OriginTag.DisclosedImport);
        return new CatalogFilter(
            txtSearch.Text,
            cboCategory.SelectedIndex > 0 ? (string)cboCategory.SelectedItem! : null,
            cboRegion.SelectedIndex > 0 ? Regions.All[cboRegion.SelectedIndex - 1].Code : null,
            tags, numMinPrice.Value, numMaxPrice.Value);
    }

    /// <summary>
    /// US03-P1: one query, then the cached cards in the returned order. Focus stays where it was, and
    /// the grid scrolls back to the top only when the results changed. A failure keeps the last cards.
    /// </summary>
    private void ApplyFilters()
    {
        var watch = Stopwatch.StartNew();
        IReadOnlyList<CatalogItem> items;
        try
        {
            items = _products.Search(BuildFilter());
        }
        catch (SqlException)
        {
            Theme.ShowStatus(lblStatus, InputChecks.CatalogRefreshFailed, failed: true);
            return;
        }
        lblStatus.Text = "";
        if (!_ratingsLoaded)
            LoadRatings();

        var ids = items.Select(i => i.ProductId).ToList();
        var changed = !ids.SequenceEqual(_shownIds);
        flowCards.SuspendLayout();
        var cards = items.Select(item =>
        {
            if (!_cards.TryGetValue(item.ProductId, out var card))
            {
                card = new ProductCard(_images);
                card.Click += Card_Click;
                _cards[item.ProductId] = card;
            }
            card.Bind(item, _ratings.GetValueOrDefault(item.ProductId, RatingSummary.None));
            return (Control)card;
        }).ToArray();
        if (changed)
        {
            flowCards.Controls.Clear(); // the cards stay cached, so nothing is disposed
            flowCards.Controls.AddRange(cards);
            flowCards.AutoScrollPosition = Point.Empty;
            _shownIds = ids;
        }
        flowCards.ResumeLayout();

        lblCount.Text = Theme.Count(items.Count, "product", "products");
        layoutEmpty.Visible = items.Count == 0;
        flowCards.Visible = items.Count > 0;
        Debug.WriteLine($"ApplyFilters: {items.Count} products in {watch.ElapsedMilliseconds} ms");
    }

    // --- Filter events (SRS Section 8) ---

    private void Filter_Changed(object? sender, EventArgs e)
    {
        if (!_resetting)
            ApplyFilters();
    }

    private void numMinPrice_ValueChanged(object? sender, EventArgs e) => AdjustRange(minChanged: true);

    private void numMaxPrice_ValueChanged(object? sender, EventArgs e) => AdjustRange(minChanged: false);

    // The range can never be invalid: the other bound follows (product-catalog spec).
    private void AdjustRange(bool minChanged)
    {
        if (_adjusting || _resetting)
            return;
        var (min, max) = CatalogFilter.AdjustRange(numMinPrice.Value, numMaxPrice.Value, minChanged);
        _adjusting = true;
        numMinPrice.Value = min;
        numMaxPrice.Value = max;
        _adjusting = false;
        ApplyFilters();
    }

    private void btnClearFilters_Click(object? sender, EventArgs e)
    {
        _resetting = true;
        txtSearch.Text = "";
        cboCategory.SelectedIndex = 0;
        cboRegion.SelectedIndex = 0;
        chkPhMade.Checked = chkPhDesigned.Checked = chkImport.Checked = false;
        numMinPrice.Value = 0;
        numMaxPrice.Value = CatalogFilter.PriceCeiling;
        _resetting = false;
        ApplyFilters();
        txtSearch.Focus();
    }

    // US03-S1 → S3. Closing keeps the filters and scroll; Abort means the product left the catalog.
    private void Card_Click(object? sender, EventArgs e)
    {
        if (sender is not ProductCard { Item: { } item } card)
            return;
        var index = flowCards.Controls.IndexOf(card);
        bool catalogChanged;
        using (var form = new ProductDetailForm(item.ProductId, _config))
            catalogChanged = form.ShowDialog(this) == DialogResult.Abort || form.ProductLeftCatalog;
        if (!catalogChanged)
            return;

        var hadFocus = card.ContainsFocus;
        ApplyFilters();
        // The refresh may have removed the focused card: focus its neighbour, or the search box.
        if (hadFocus || !flowCards.ContainsFocus)
        {
            if (index >= 0 && index < flowCards.Controls.Count)
                flowCards.Controls[index].Focus();
            else
                txtSearch.Focus();
        }
    }

    private void DisposeCards()
    {
        foreach (var card in _cards.Values)
            card.Dispose();
        _cards.Clear();
    }
}
