using TatakPinoy.Data;
using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.Forms;

/// <summary>
/// One catalog card (docs/ui-guidelines.md Section 9.1, FR-12): image, name, price, brand, badge, Origin
/// tag, rating and "Out of stock". The whole 264 × 400 card is one click target; Enter and Space open it
/// too. BuyerMainForm and BrandStoryForm create each card once and re-bind it, so a refresh decodes no
/// images (NFR-03).
/// </summary>
internal sealed class ProductCard : UserControl
{
    private const int ImageWidth = 232, ImageHeight = 174;

    private readonly ImageStore _images;
    private readonly PictureBox picImage = new();
    private readonly Label lblImageMissing = new();
    private readonly Label lblName = new();
    private readonly Label lblPrice = new();
    private readonly Label lblBrand = new();
    private readonly BadgeLabel badge = Theme.CreateBadge();
    private readonly Label lblOrigin = new();
    private readonly Label lblRating = new();
    private readonly Label lblStock = new();
    private bool _hover;
    private string? _imagePath;

    public ProductCard(ImageStore images)
    {
        _images = images;
        SuspendLayout();
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        Size = new Size(Theme.CardWidth, Theme.CardHeight);
        Padding = new Padding(Theme.Space3);
        Margin = new Padding(Theme.Space2);
        Cursor = Cursors.Hand;
        TabStop = true;
        AccessibleRole = AccessibleRole.PushButton;
        SetStyle(ControlStyles.Selectable | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Theme.StyleSurface(this);

        var flow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Margin = Padding.Empty,
            Padding = Padding.Empty,
        };

        var slot = new Panel { Size = new Size(ImageWidth, ImageHeight), Margin = new Padding(0, 0, 0, Theme.Space2) };
        picImage.Dock = DockStyle.Fill;
        Theme.StyleImageSlot(picImage);
        lblImageMissing.Dock = DockStyle.Fill;
        lblImageMissing.TextAlign = ContentAlignment.MiddleCenter;
        lblImageMissing.Text = ImageFiles.NotFoundText;
        lblImageMissing.Visible = false;
        Theme.StyleMuted(lblImageMissing);
        Theme.StylePage(lblImageMissing);
        slot.Controls.Add(lblImageMissing);
        slot.Controls.Add(picImage);

        // Two lines of BodyBold, then "…" (Section 9.1).
        lblName.AutoSize = false;
        lblName.AutoEllipsis = true;
        lblName.Font = Theme.BodyBold;
        lblName.Size = new Size(ImageWidth, 38);
        lblName.Margin = new Padding(0, 0, 0, 2);

        lblPrice.Font = Theme.Heading;
        foreach (var label in new[] { lblPrice, lblBrand, lblOrigin, lblRating, lblStock })
        {
            label.AutoSize = true;
            label.Margin = new Padding(0, 0, 0, 2);
        }
        lblBrand.AutoSize = false;
        lblBrand.AutoEllipsis = true;
        lblBrand.Size = new Size(ImageWidth, 20);
        badge.Margin = new Padding(0, 0, 0, 4);
        lblStock.Font = Theme.SmallBold;
        Theme.StyleMuted(lblStock);
        lblStock.Text = DisplayFormat.Stock(0);
        foreach (var label in new[] { lblName, lblBrand })
            label.UseMnemonic = false; // "Santos & Sons" keeps its "&"

        flow.Controls.AddRange([slot, lblName, lblPrice, lblBrand, badge, lblOrigin, lblRating, lblStock]);
        Controls.Add(flow);
        ResumeLayout(false);

        ForwardClicks(this);
    }

    /// <summary>The row the card shows, or null before the first Bind.</summary>
    public CatalogItem? Item { get; private set; }

    public RatingSummary Rating { get; private set; } = RatingSummary.None;

    /// <summary>
    /// Shows <paramref name="item"/> with its rating. Does nothing when both are unchanged, and reloads the
    /// image only when its path changed.
    /// </summary>
    public void Bind(CatalogItem item, RatingSummary rating)
    {
        if (item == Item && rating == Rating)
            return;
        Item = item;
        Rating = rating;

        lblName.Text = item.Name;
        lblPrice.Text = Theme.Money(item.Price);
        lblBrand.Text = item.BrandName;
        lblOrigin.Text = OriginTagText.ToText(item.OriginTag);
        lblRating.Text = Theme.Rating(rating.Average, rating.Buyers);
        if (rating.Average is null)
            Theme.StyleMuted(lblRating);
        else
            lblRating.ForeColor = ForeColor;
        lblStock.Visible = item.Stock == 0;

        var stars = rating.Average is { } average
            ? $"{average.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)} stars from " +
              $"{rating.Buyers} {(rating.Buyers == 1 ? "buyer" : "buyers")}"
            : "No reviews yet";
        AccessibleName = $"{item.Name}, {Theme.Money(item.Price)}, {item.BrandName}, Verified Filipino-Owned, " +
                         $"{lblOrigin.Text}, {stars}{(item.Stock == 0 ? ", Out of stock" : "")}";

        if (item.ImagePath != _imagePath)
        {
            _imagePath = item.ImagePath;
            var thumbnail = LoadThumbnail(_images.Resolve(item.ImagePath));
            ImageFiles.Replace(picImage, thumbnail);
            lblImageMissing.Visible = thumbnail is null;
            if (thumbnail is null)
                lblImageMissing.BringToFront();
        }
    }

    // A small copy at the slot's device size, so a card keeps no full-size bitmap.
    private Bitmap? LoadThumbnail(string fullPath)
    {
        using var full = ImageFiles.TryLoad(fullPath);
        if (full is null)
            return null;
        var box = new Size(LogicalToDeviceUnits(ImageWidth), LogicalToDeviceUnits(ImageHeight));
        var scale = Math.Min(1.0, Math.Min((double)box.Width / full.Width, (double)box.Height / full.Height));
        var size = new Size(Math.Max(1, (int)(full.Width * scale)), Math.Max(1, (int)(full.Height * scale)));
        return new Bitmap(full, size);
    }

    private void ForwardClicks(Control parent)
    {
        foreach (Control child in parent.Controls)
        {
            child.Click += (_, e) => OnClick(e);
            child.MouseEnter += (_, _) => SetHover(true);
            child.MouseLeave += (_, _) => SetHover(ClientRectangle.Contains(PointToClient(Cursor.Position)));
            child.Cursor = Cursors.Hand;
            ForwardClicks(child);
        }
    }

    private void SetHover(bool hover)
    {
        if (_hover == hover)
            return;
        _hover = hover;
        Invalidate();
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        SetHover(true);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        SetHover(ClientRectangle.Contains(PointToClient(Cursor.Position)));
    }

    protected override void OnGotFocus(EventArgs e)
    {
        base.OnGotFocus(e);
        Invalidate();
    }

    protected override void OnLostFocus(EventArgs e)
    {
        base.OnLostFocus(e);
        Invalidate();
    }

    // A mouse user doesn't see the focus edge; a keyboard user does (standard Windows focus cues).
    protected override void OnChangeUICues(UICuesEventArgs e)
    {
        base.OnChangeUICues(e);
        Invalidate();
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        Focus();
    }

    protected override bool IsInputKey(Keys keyData) =>
        keyData is Keys.Enter or Keys.Space || base.IsInputKey(keyData);

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.KeyCode is Keys.Enter or Keys.Space)
        {
            e.Handled = true;
            e.SuppressKeyPress = true;
            OnClick(EventArgs.Empty);
        }
    }

    // A 1 px Border edge, or a 2 px Primary edge on hover and keyboard focus (Section 9.1).
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var strong = _hover || (Focused && ShowFocusCues);
        var width = LogicalToDeviceUnits(strong ? 2 : 1);
        var color = SystemInformation.HighContrast
            ? (strong ? SystemColors.Highlight : SystemColors.WindowFrame)
            : (strong ? Theme.Primary : Theme.Border);
        using var pen = new Pen(color, width) { Alignment = System.Drawing.Drawing2D.PenAlignment.Inset };
        e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            ImageFiles.Replace(picImage, null);
        base.Dispose(disposing);
    }
}
