using Microsoft.Data.SqlClient;
using TatakPinoy.Data;
using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.Forms;

/// <summary>
/// The brand story page (US03-S4, FR-16): logo, name with the badge, "Based in …", the story and the
/// brand's listed products as cards. A card click hands its id back to the product page and closes with
/// OK, so the Buyer is never more than two windows deep (design §7).
/// </summary>
public partial class BrandStoryForm : Form
{
    private readonly Brand _brand;
    private readonly ProductRepository _products;
    private readonly ReviewRepository _reviews;
    private readonly ImageStore _images;
    private readonly BadgeLabel badge = Theme.CreateBadge();
    private readonly List<ProductCard> _cards = [];

    public BrandStoryForm(Brand brand, AppConfig config)
    {
        InitializeComponent();
        _brand = brand;
        _products = new ProductRepository(config.ConnectionString);
        _reviews = new ReviewRepository(config.ConnectionString);
        _images = new ImageStore(AppContext.BaseDirectory);

        Theme.StyleSurface(this);
        Theme.StylePage(flowCards);
        Theme.StyleTitle(lblBrandName);
        Theme.StyleMuted(lblBasedIn);
        Theme.StyleHeading(lblProductsHeading);
        Theme.StyleHeading(lblEmpty);
        Theme.StyleImageSlot(picLogo);
        Theme.StyleMuted(lblLogoMissing);
        Theme.StyleSecondary(btnClose);
        badge.Margin = Padding.Empty;
        flowTitle.Controls.Add(badge);
        flowTitle.Controls.SetChildIndex(badge, 1); // name, badge, "Based in …"

        Text = lblBrandName.Text = brand.BrandName;
        lblBasedIn.Text = Theme.BasedIn(brand.Province, brand.Region);
        lblStory.Text = brand.Story;
        lblEmpty.Text = InputChecks.BrandHasNoProducts;
        pnlLogo.Visible = brand.LogoPath is not null;
        picLogo.AccessibleName = $"{brand.BrandName} logo";
        if (brand.LogoPath is not null)
            ImageFiles.ShowIn(picLogo, lblLogoMissing, _images.Resolve(brand.LogoPath));
    }

    /// <summary>The product whose card was clicked, set when the form closes with OK.</summary>
    public int? SelectedProductId { get; private set; }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        IReadOnlyList<CatalogItem> items;
        IReadOnlyDictionary<int, RatingSummary> ratings;
        try
        {
            items = _products.ListListedByBrand(_brand.BrandId);
            ratings = ProductRatings.ByProduct(_reviews.ListFacts());
        }
        catch (SqlException)
        {
            Theme.ShowStatus(lblEmpty, InputChecks.CatalogRefreshFailed, failed: true);
            lblEmpty.Visible = true;
            flowCards.Visible = false;
            return;
        }

        flowCards.SuspendLayout();
        foreach (var item in items)
        {
            var card = new ProductCard(_images);
            card.Bind(item, ratings.GetValueOrDefault(item.ProductId, RatingSummary.None));
            card.Click += Card_Click;
            _cards.Add(card);
            flowCards.Controls.Add(card);
        }
        flowCards.ResumeLayout();
        lblEmpty.Visible = items.Count == 0;
        flowCards.Visible = items.Count > 0;
        FitCards();
    }

    private void Card_Click(object? sender, EventArgs e)
    {
        if (sender is ProductCard { Item: { } item })
        {
            SelectedProductId = item.ProductId;
            DialogResult = DialogResult.OK;
        }
    }

    private void pnlContent_Resize(object? sender, EventArgs e) => FitCards();

    // The cards wrap at the content width, and the whole page scrolls.
    private void FitCards()
    {
        var width = pnlContent.ClientSize.Width - pnlContent.Padding.Horizontal - SystemInformation.VerticalScrollBarWidth;
        flowCards.MaximumSize = new Size(Math.Max(width, 1), 0);
        flowCards.MinimumSize = new Size(Math.Max(width, 1), 0); // the grey band spans the page
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        ImageFiles.Replace(picLogo, null);
        foreach (var card in _cards)
            card.Dispose();
        base.OnFormClosed(e);
    }
}
