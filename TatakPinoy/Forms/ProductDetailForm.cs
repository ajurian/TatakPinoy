using Microsoft.Data.SqlClient;
using TatakPinoy.Data;
using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.Forms;

/// <summary>
/// The product page (US03-S3, FR-16, FR-11): the product's facts, the brand link with the badge, the
/// Origin and stock lines, and every review newest first with its Seller reply. Under the image, the QR
/// panel carries the origin card (US06-S1, FR-32). [Add to cart] adds within the stock left (US03-P2,
/// FR-17) and raises <see cref="CartChanged"/>. Closes with Abort when the product left the catalog, so
/// BuyerMainForm refreshes.
/// </summary>
public partial class ProductDetailForm : Form
{
    private const int ReviewWidth = 640;

    private readonly ProductRepository _products;
    private readonly ReviewRepository _reviews;
    private readonly BrandRepository _brands;
    private readonly CartItemRepository _cart;
    private readonly User _buyer;
    private readonly ImageStore _images;
    private readonly AppConfig _config;
    private readonly BadgeLabel badge = Theme.CreateBadge();
    private readonly List<Control> _reviewBlocks = [];
    private int _productId;
    private ProductPage? _page;

    public ProductDetailForm(int productId, User buyer, AppConfig config)
    {
        InitializeComponent();
        _productId = productId;
        _buyer = buyer;
        _config = config;
        _products = new ProductRepository(config.ConnectionString);
        _reviews = new ReviewRepository(config.ConnectionString);
        _brands = new BrandRepository(config.ConnectionString);
        _cart = new CartItemRepository(config.ConnectionString);
        _images = new ImageStore(AppContext.BaseDirectory);

        Theme.StyleSurface(this);
        Theme.StyleTitle(lblName);
        Theme.StyleHeading(lblPrice);
        Theme.StyleMuted(lblCategory);
        Theme.StyleLink(lnkBrand);
        lnkBrand.Font = Theme.BodyBold;
        badge.Anchor = AnchorStyles.Left;
        badge.Margin = Padding.Empty;
        flowBrand.Controls.Add(badge);
        lblStock.Font = Theme.BodyBold;
        Theme.StyleHeading(lblReviewsHeading);
        Theme.StyleImageSlot(picImage);
        Theme.StyleMuted(lblImageMissing);
        Theme.StylePage(lblImageMissing);
        lblCode.Font = Theme.CodeLarge;
        lblQrCaption.Text = InputChecks.QrCaption;
        Theme.StyleHelp(lblQrCaption);
        Theme.StyleLink(lnkShowCard);
        lblCardText.Font = Theme.Mono;
        lblQrUnavailable.Text = InputChecks.QrUnavailable;
        Theme.StyleMuted(lblQrUnavailable);
        Theme.StylePage(lblQrUnavailable);
        Theme.StylePrimary(btnAddToCart);
        Theme.StyleSecondary(btnClose);
    }

    /// <summary>Raised after an add changed the cart, so BuyerMainForm updates [Cart (n)] while this page stays open.</summary>
    public event EventHandler? CartChanged;

    /// <summary>The product the page shows now; a card on the brand page can switch it.</summary>
    public int ProductId => _productId;

    /// <summary>
    /// True when a product this page tried to show had left the catalog, so BuyerMainForm refreshes
    /// even though the page itself stayed open and closed with Cancel.
    /// </summary>
    public bool ProductLeftCatalog { get; private set; }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (!ShowProduct(_productId, reportFault: false))
        {
            // Abort tells BuyerMainForm to refresh the catalog.
            DialogResult = DialogResult.Abort;
        }
    }

    /// <summary>
    /// Shows the product, or says it left the catalog and returns false. A database fault returns false
    /// with "Couldn't refresh the catalog. Try again." when <paramref name="reportFault"/> is set; on
    /// opening it stays silent, because the catalog's refresh then shows its own red line.
    /// </summary>
    private bool ShowProduct(int productId, bool reportFault)
    {
        ProductPage? page;
        IReadOnlyList<ProductReview> reviews;
        int inCart;
        try
        {
            page = _products.FindListed(productId);
            reviews = page is null ? [] : _reviews.ListForProduct(productId);
            inCart = page is null ? 0 : _cart.QuantityOf(_buyer.UserId, productId);
        }
        catch (SqlException)
        {
            if (reportFault)
                ShowMessage(InputChecks.CatalogRefreshFailed);
            return false;
        }
        if (page is null)
        {
            ProductLeftCatalog = true;
            ShowMessage(InputChecks.ProductNoLongerListed);
            return false;
        }

        _productId = productId;
        _page = page;
        var item = page.Item;
        Text = item.Name;
        lblName.Text = item.Name;
        lblPrice.Text = Theme.Money(item.Price);
        lblCategory.Text = item.Category;
        lnkBrand.Text = item.BrandName;
        lnkBrand.AccessibleName = $"{item.BrandName}, Verified Filipino-Owned, brand story";
        lblOrigin.Text = "Origin: " + ProductRules.OriginLine(item.OriginTag, item.MadeIn);
        lblMaterials.Text = "Materials: " + page.Materials;
        lblDescription.Text = page.Description;
        ShowStockAndLimit(item.Stock, inCart);
        lblCartStatus.Text = "";
        picImage.AccessibleName = item.Name;
        ImageFiles.ShowIn(picImage, lblImageMissing, _images.Resolve(item.ImagePath));
        ShowOriginCard(page);

        ShowReviews(item.BrandName, reviews);
        pnlContent.AutoScrollPosition = Point.Empty;
        return true;
    }

    // FR-17, FR-11: the stock line, and numQty capped at the stock minus what this Buyer already holds.
    // At stock 0 the stock line itself says "Out of stock", so no note sits beside the button.
    private void ShowStockAndLimit(int stock, int inCart)
    {
        lblStock.Text = Theme.Stock(stock);
        // ui-guidelines 4.2: "Out of stock" is muted; a count reads in Text.
        lblStock.ForeColor = stock <= 0 ? Theme.TextMuted : Theme.Text;
        var limit = CartRules.AddLimitFor(stock, inCart);
        numQty.Maximum = Math.Max(1, limit.Max);
        numQty.Value = 1;
        numQty.Enabled = limit.Max > 0;
        Theme.ShowDisabledReason(btnAddToCart, lblAddNote, limit.Note);
        btnAddToCart.Enabled = limit.Max > 0;
        if (limit.Max == 0 && limit.Note is null)
            btnAddToCart.AccessibleDescription = Theme.Stock(stock);
    }

    // US03-P2: the database caps the add again with the stock at this moment, and says what it added.
    private void btnAddToCart_Click(object? sender, EventArgs e)
    {
        if (_page is null)
            return;
        var name = _page.Item.Name;

        CartAddResult result;
        btnAddToCart.Enabled = false;
        UseWaitCursor = true;
        Cursor.Current = Cursors.WaitCursor;
        try
        {
            result = _cart.Add(_buyer.UserId, _page.Item.ProductId, (int)numQty.Value);
        }
        catch (SqlException)
        {
            Theme.ShowStatus(lblCartStatus, InputChecks.AddToCartFailed, failed: true);
            btnAddToCart.Enabled = true;
            return;
        }
        finally
        {
            UseWaitCursor = false;
        }

        switch (result)
        {
            case CartAddResult.Added added:
                Theme.ShowStatus(lblCartStatus, InputChecks.AddedToCart(added.Quantity, name), failed: false);
                ShowStockAndLimit(added.Stock, added.InCart);
                CartChanged?.Invoke(this, EventArgs.Empty);
                break;
            case CartAddResult.NoneLeft none:
                // The disabled note now explains it.
                lblCartStatus.Text = "";
                ShowStockAndLimit(none.Stock, none.InCart);
                break;
            case CartAddResult.Unlisted:
                ProductLeftCatalog = true;
                ShowMessage(InputChecks.ProductNoLongerListed);
                DialogResult = DialogResult.Abort;
                break;
        }
    }

    // US06-P1: a listed product's brand is Approved by definition, so the page's own read has every fact.
    // The card is dated today each time it is drawn, so a product switched in from the brand page is redrawn.
    private void ShowOriginCard(ProductPage page)
    {
        var item = page.Item;
        var facts = new OriginCardFacts(item.ProductCode, item.BrandName, BrandStatus.Approved, item.OriginTag,
            item.MadeIn, page.BrandRegion);
        var card = OriginCardFormatter.Format(facts, DateOnly.FromDateTime(DateTime.Today));

        lblCode.Text = item.ProductCode;
        lblCardText.Text = card;
        picQr.AccessibleName = $"QR origin card for {item.ProductCode}";

        var qr = DrawQr(card);
        ImageFiles.Replace(picQr, qr);
        lblQrUnavailable.Visible = qr is null;
        // The slot fits the whole QR (whole pixels per module, never stretched); "QR unavailable" keeps 240.
        var side = qr?.Width ?? LogicalToDeviceUnits(Theme.QrSize);
        pnlQr.Size = new Size(side, side);
    }

    // Any failure, in QRCoder or in loading the PNG, leaves the card text available (origin-card spec).
    private Bitmap? DrawQr(string card)
    {
        try
        {
            var qr = OriginCardQr.Draw(card, LogicalToDeviceUnits(Theme.QrSize));
            using var stream = new MemoryStream(qr.Png);
            using var png = Image.FromStream(stream);
            return new Bitmap(png);
        }
        catch (Exception)
        {
            return null;
        }
    }

    private void lnkShowCard_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        lblCardText.Visible = !lblCardText.Visible;
        lnkShowCard.Text = lblCardText.Visible ? "Hide card text" : "Show card text";
        // The card shows in its own full-width row under the image, so its seven lines never wrap.
        if (lblCardText.Visible)
            pnlContent.ScrollControlIntoView(lblCardText);
    }

    // The average from the same rule as the cards, then each review newest first (product-reviews spec).
    private void ShowReviews(string brandName, IReadOnlyList<ProductReview> reviews)
    {
        var facts = reviews.Select(r => r.ToFact()).ToList();
        var summary = ProductRatings.Summarize(facts);
        var earlier = ProductRatings.EarlierReviewIds(facts);
        lblAverage.Text = Theme.Rating(summary.Average, summary.Buyers);

        flowReviews.SuspendLayout();
        foreach (var block in _reviewBlocks)
        {
            flowReviews.Controls.Remove(block);
            block.Dispose();
        }
        _reviewBlocks.Clear();
        foreach (var review in reviews)
        {
            var block = ReviewBlock(review, earlier.Contains(review.ReviewId), brandName);
            _reviewBlocks.Add(block);
            flowReviews.Controls.Add(block);
        }
        flowReviews.ResumeLayout();
    }

    private Control ReviewBlock(ProductReview review, bool isEarlier, string brandName)
    {
        // Built after the form scaled, so every size here goes through LogicalToDeviceUnits.
        int D(int logical) => LogicalToDeviceUnits(logical);
        var block = new FlowLayoutPanel
        {
            AutoSize = true,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Margin = new Padding(0, 0, 0, D(Theme.Space3)),
        };

        var ratings = new Label
        {
            AutoSize = true,
            Margin = new Padding(0, 0, 0, D(Theme.Space1)),
            Font = Theme.BodyBold,
            Text = $"Product rating {review.ProductRating} ★ · Delivery rating {review.DeliveryRating} ★",
        };
        var date = new Label
        {
            AutoSize = true,
            Margin = new Padding(0, 0, 0, D(Theme.Space1)),
            Text = Theme.DateText(DateOnly.FromDateTime(review.CreatedAt)),
        };
        Theme.StyleMuted(date);
        block.Controls.Add(ratings);
        block.Controls.Add(date);
        if (isEarlier)
        {
            var label = new Label { AutoSize = true, Margin = new Padding(0, 0, 0, D(Theme.Space1)), Text = "Earlier review" };
            Theme.StyleHelp(label);
            block.Controls.Add(label);
        }
        block.Controls.Add(new Label
        {
            AutoSize = true,
            MaximumSize = new Size(D(ReviewWidth), 0),
            Margin = Padding.Empty,
            UseMnemonic = false,
            Text = review.Text,
        });

        if (review.SellerReply is { } reply)
        {
            var replyCaption = new Label
            {
                AutoSize = true,
                Font = Theme.BodyBold,
                Margin = new Padding(D(Theme.Space4), D(Theme.Space2), 0, D(Theme.Space1)),
                UseMnemonic = false,
                Text = $"Reply from {brandName}",
            };
            var replyText = new Label
            {
                AutoSize = true,
                MaximumSize = new Size(D(ReviewWidth - Theme.Space4), 0),
                Margin = new Padding(D(Theme.Space4), 0, 0, 0),
                UseMnemonic = false,
                Text = reply,
            };
            block.Controls.Add(replyCaption);
            block.Controls.Add(replyText);
        }
        return block;
    }

    // US03-S3 → S4: re-check the brand, then open its page; a card there switches this page's product.
    private void lnkBrand_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        if (_page is null)
            return;

        Brand? brand;
        try
        {
            brand = _brands.FindById(_page.Item.BrandId);
        }
        catch (SqlException)
        {
            brand = null;
        }
        if (brand is not { Status: BrandStatus.Approved })
        {
            ShowMessage(InputChecks.BrandNoLongerListed);
            return;
        }

        int? selected;
        using (var form = new BrandStoryForm(brand, _config))
        {
            selected = form.ShowDialog(this) == DialogResult.OK ? form.SelectedProductId : null;
        }
        if (selected is { } id)
            ShowProduct(id, reportFault: true);
    }

    // Before the page is visible (a product that left the catalog), the dialog sits over the catalog.
    private void ShowMessage(string text) =>
        TaskDialog.ShowDialog(Visible || Owner is null ? this : Owner, new TaskDialogPage
        {
            Caption = Text.Length > 0 ? Text : "Tatak Pinoy",
            Text = text,
            Buttons = { TaskDialogButton.Close },
            AllowCancel = true,
        });

    // The review list has no tab stops, so PageUp, PageDown, Home and End scroll the page (Section 12).
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        var y = -pnlContent.AutoScrollPosition.Y;
        var page = pnlContent.ClientSize.Height * 9 / 10;
        int? target = keyData switch
        {
            Keys.PageDown => y + page,
            Keys.PageUp => y - page,
            Keys.End or (Keys.Control | Keys.End) => pnlContent.DisplayRectangle.Height,
            Keys.Home or (Keys.Control | Keys.Home) => 0,
            _ => null,
        };
        if (target is not { } to)
            return base.ProcessCmdKey(ref msg, keyData);
        pnlContent.AutoScrollPosition = new Point(0, Math.Max(0, to));
        return true;
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        ImageFiles.Replace(picImage, null);
        ImageFiles.Replace(picQr, null);
        base.OnFormClosed(e);
    }
}
