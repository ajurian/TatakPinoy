using System.Diagnostics;
using Microsoft.Data.SqlClient;
using TatakPinoy.Data;
using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.Forms;

/// <summary>
/// The Buyer's main form: the catalog (US03-S1, S2; FR-12 to FR-15). Every filter event calls one
/// ApplyFilters(), which runs one query and shows cached cards in the picked sort (ui-guidelines
/// Section 9.2, NFR-03). The header's [Cart (n)] shows the cart's total quantity and opens the cart
/// (ui-guidelines Section 7.1). [My Orders] opens the Buyer's orders (US05-E1); a Checkout lands there (US04-X1).
/// </summary>
public partial class BuyerMainForm : MainForm
{
    private const string AllCategories = "All categories";
    private const string AnyRegion = "Any region";

    private readonly User _user;
    private readonly AppConfig _config;
    private readonly ProductRepository _products;
    private readonly CartItemRepository _cart;
    private readonly Button btnCart = new() { Name = "btnCart", Text = "Cart", AccessibleName = "Cart" };
    private readonly Button btnMyOrders = new() { Name = "btnMyOrders", Text = "My Orders" };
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
        // Before InitializeComponent, so the form's autoscale sizes both exactly like [Log out]. Each lands just left
        // of [Log out]: Name · [Cart (n)] · [My Orders] · [Log out].
        AddHeaderButton(btnCart);
        AddHeaderButton(btnMyOrders);
        btnCart.Click += btnCart_Click;
        btnMyOrders.Click += btnMyOrders_Click;
        InitializeComponent();
        ShowHeader("Tatak Pinoy", user);
        _user = user;
        _config = config;
        _products = new ProductRepository(config.ConnectionString);
        _cart = new CartItemRepository(config.ConnectionString);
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
        cboSort.Items.AddRange(CatalogSorting.Choices.Select(c => (object)c.Label).ToArray());
        cboCategory.SelectedIndex = 0;
        cboRegion.SelectedIndex = 0;
        cboSort.SelectedIndex = 0;
        _resetting = false;
        ActiveControl = txtSearch;
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        RefreshCartCount();
        LoadRatings();
        ApplyFilters();
        txtSearch.Focus();
    }

    /// <summary>
    /// [Cart (n)]: the total quantity of every line, read again whenever the cart may have changed. A failed
    /// read keeps the last count; the catalog's own status line stays the place for failures.
    /// </summary>
    private void RefreshCartCount()
    {
        int count;
        try
        {
            count = _cart.CountFor(_user.UserId);
        }
        catch (SqlException)
        {
            return;
        }
        btnCart.Text = $"Cart ({count})";
        btnCart.AccessibleName = $"Cart, {Theme.Count(count, "item", "items")}";
    }

    /// <summary>
    /// Card ratings, read once per session (design §2): reviews don't change while a Buyer browses.
    /// After the Buyer posts a review in My Orders, ShowMyOrders marks them stale so ApplyFilters reads them again.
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
            // ApplyFilters tries again on every refresh, so cards don't keep "No reviews yet" while the product
            // page shows the real average. Under "Highest rated" it also shows the red line.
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
    /// US03-P1: one query, then the cached cards in the picked sort (FR-15). Focus stays where it was, and the grid
    /// scrolls back to the top only when the results or their order changed. A failure keeps the last cards, and so does
    /// "Highest rated" without its ratings: newest first under that label would be wrong.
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
        var sort = CatalogSorting.Choices[cboSort.SelectedIndex].Sort;
        if (!_ratingsLoaded)
            LoadRatings();
        if (sort == CatalogSort.HighestRated && !_ratingsLoaded)
        {
            Theme.ShowStatus(lblStatus, InputChecks.CatalogRefreshFailed, failed: true);
            return;
        }
        lblStatus.Text = "";
        items = CatalogSorting.Apply(items, sort, _ratings);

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
            if (cards.Length == _shownIds.Count && ids.ToHashSet().SetEquals(_shownIds))
            {
                // A new sort of the same cards: moving them is much faster than re-adding them all (NFR-03).
                for (var i = 0; i < cards.Length; i++)
                    flowCards.Controls.SetChildIndex(cards[i], i);
            }
            else
            {
                flowCards.Controls.Clear(); // the cards stay cached, so nothing is disposed
                flowCards.Controls.AddRange(cards);
            }
            // A card keeps the TabIndex of its first add, so Tab would follow the old order.
            for (var i = 0; i < cards.Length; i++)
                cards[i].TabIndex = i;
            flowCards.AutoScrollPosition = Point.Empty;
            _shownIds = ids;
        }
        flowCards.ResumeLayout();

        lblCount.Text = Theme.Count(items.Count, "product", "products");
        layoutEmpty.Visible = items.Count == 0;
        flowCards.Visible = items.Count > 0;
        Debug.WriteLine($"ApplyFilters: {items.Count} products in {watch.ElapsedMilliseconds} ms");
    }

    // US04-E1: one click from the catalog. The catalog behind keeps its filters, results and scroll. After a
    // Checkout (US04-X1) the stock has dropped, so the catalog refreshes, and My Orders opens on the first new Order
    // once the cart and Checkout have closed.
    private void btnCart_Click(object? sender, EventArgs e)
    {
        PlaceOrderResult.Placed? placed;
        using (var form = new CartForm(_user, _config))
        {
            form.CartChanged += (_, _) => RefreshCartCount();
            form.ShowDialog(this);
            placed = form.PlacedOrders;
        }
        RefreshCartCount();
        if (placed is null)
            return;
        ApplyFilters();
        ShowMyOrders(placed.Orders[0].OrderId);
    }

    // US05-E1: one click from the catalog.
    private void btnMyOrders_Click(object? sender, EventArgs e) => ShowMyOrders(null);

    // A cancel there returned stock, or a posted review changed an average, so the catalog refreshes,
    // keeping its filters. Only a posted review re-reads the cached ratings.
    private void ShowMyOrders(int? selectOrderId)
    {
        bool stockReturned, reviewPosted;
        using (var form = new MyOrdersForm(_user, _config, selectOrderId))
        {
            form.ShowDialog(this);
            stockReturned = form.StockReturned;
            reviewPosted = form.ReviewPosted;
        }
        // ApplyFilters re-reads the ratings, and keeps retrying on each refresh if that read fails.
        if (reviewPosted)
            _ratingsLoaded = false;
        if (stockReturned || reviewPosted)
            ApplyFilters();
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

    // The sort isn't a filter, so it stays (product-catalog spec).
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
        using (var form = new ProductDetailForm(item.ProductId, _user, _config))
        {
            form.CartChanged += (_, _) => RefreshCartCount();
            catalogChanged = form.ShowDialog(this) == DialogResult.Abort || form.ProductLeftCatalog;
        }
        RefreshCartCount();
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
        // Empty the grid in one call first. Disposing a card still in the grid removes it alone, and the grid
        // lays out every remaining card again each time: about 1.2 s at logout with 53 cards instead of 0.1 s.
        flowCards.Controls.Clear();
        foreach (var card in _cards.Values)
            card.Dispose();
        _cards.Clear();
    }
}
