using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.Forms;

/// <summary>
/// Every shared color, font, size and display format (docs/ui-guidelines.md Section 3). No form
/// holds a color literal or creates a font. Under Windows High Contrast the helpers set sizes and
/// fonts but leave every color alone, so Windows' own colors apply (Section 2).
/// </summary>
internal static class Theme
{
    // Colors (Section 4)
    public static readonly Color Text           = ColorTranslator.FromHtml("#1F2328");
    public static readonly Color TextMuted      = ColorTranslator.FromHtml("#59636E");
    public static readonly Color Surface        = Color.White;
    public static readonly Color Page           = ColorTranslator.FromHtml("#F6F7F9");
    public static readonly Color Border         = ColorTranslator.FromHtml("#D0D7DE");
    public static readonly Color ControlEdge    = ColorTranslator.FromHtml("#8C959F");
    public static readonly Color Primary        = ColorTranslator.FromHtml("#0038A8");
    public static readonly Color PrimaryHover   = ColorTranslator.FromHtml("#002D86");
    public static readonly Color PrimaryPressed = ColorTranslator.FromHtml("#00226A");
    public static readonly Color OnPrimary      = Color.White;
    public static readonly Color OnPrimaryMuted = ColorTranslator.FromHtml("#D6E0F5");
    public static readonly Color Selection      = ColorTranslator.FromHtml("#DCE6F7");
    public static readonly Color DisabledFill   = ColorTranslator.FromHtml("#E1E4E8");
    public static readonly Color Error          = ColorTranslator.FromHtml("#B3261E");
    public static readonly Color ErrorTint      = ColorTranslator.FromHtml("#FDECEA");
    public static readonly Color Pending        = ColorTranslator.FromHtml("#8A5300");
    public static readonly Color PendingTint    = ColorTranslator.FromHtml("#FFF4DC");
    public static readonly Color Success        = ColorTranslator.FromHtml("#1A6B36");
    public static readonly Color SuccessTint    = ColorTranslator.FromHtml("#E6F4EA");
    public static readonly Color Star           = ColorTranslator.FromHtml("#C77700");
    public static readonly Color UnavailableRow = ColorTranslator.FromHtml("#EEF0F3");

    // Fonts (Section 5): created once, never disposed. Body is the app default font.
    public static readonly Font Title     = new("Segoe UI Semibold", 16f);
    public static readonly Font Heading   = new("Segoe UI Semibold", 12f);
    public static readonly Font BodyBold  = new("Segoe UI Semibold", 10f);
    public static readonly Font Small     = new("Segoe UI", 9f);
    public static readonly Font SmallBold = new("Segoe UI Semibold", 9f);
    public static readonly Font AppName   = new("Segoe UI Semibold", 14f);
    public static readonly Font Mono      = new("Consolas", 10f);
    public static readonly Font CodeLarge = new("Consolas", 14f, FontStyle.Bold);

    // Spacing and sizes, logical px (Section 6)
    public const int Space1 = 4, Space2 = 8, Space3 = 16, Space4 = 24;
    public const int ButtonHeight = 32, ButtonMinWidth = 96, HeaderHeight = 56;
    public const int FieldWidth = 360, ShortFieldWidth = 120, LabelColumn = 160, ErrorColumn = 280;
    public const int GridRowHeight = 32, GridHeaderHeight = 36;
    public const int CardWidth = 264, CardHeight = 400;

    /// <summary>False under Windows High Contrast: then no helper changes a color.</summary>
    private static bool Recolor => !SystemInformation.HighContrast;

    // --- Buttons and links (Section 8) ---

    /// <summary>The one filled-blue button per screen, with hover, pressed, disabled and focus states.</summary>
    public static void StylePrimary(Button b)
    {
        SizeButton(b);
        b.Font = BodyBold;
        if (!Recolor)
            return;

        b.FlatStyle = FlatStyle.Flat;
        b.FlatAppearance.BorderSize = 0;
        b.FlatAppearance.MouseOverBackColor = PrimaryHover;
        b.FlatAppearance.MouseDownBackColor = PrimaryPressed;
        b.UseVisualStyleBackColor = false;
        ApplyPrimaryFill(b);
        b.EnabledChanged += (_, _) => ApplyPrimaryFill(b);
        b.GotFocus += (_, _) => b.Invalidate();
        b.LostFocus += (_, _) => b.Invalidate();
        b.Paint += (_, e) =>
        {
            if (!b.Focused || !b.Enabled)
                return;
            // The flat style's dotted focus rectangle is hard to see on blue: draw a 2 px inner border.
            var width = b.LogicalToDeviceUnits(2);
            using var pen = new Pen(OnPrimary, width);
            var inset = width + width / 2;
            e.Graphics.DrawRectangle(pen, inset, inset, b.Width - 2 * inset - 1, b.Height - 2 * inset - 1);
        };
    }

    private static void ApplyPrimaryFill(Button b)
    {
        b.BackColor = b.Enabled ? Primary : DisabledFill;
        b.ForeColor = b.Enabled ? OnPrimary : TextMuted;
    }

    /// <summary>The stock visual-styles button at the shared size.</summary>
    public static void StyleSecondary(Button b)
    {
        SizeButton(b);
        b.FlatStyle = FlatStyle.Standard;
        b.UseVisualStyleBackColor = true;
    }

    private static void SizeButton(Button b)
    {
        b.AutoSize = true;
        b.AutoSizeMode = AutoSizeMode.GrowOnly;
        b.MinimumSize = new Size(ButtonMinWidth, ButtonHeight);
        b.Height = ButtonHeight;
        b.Padding = new Padding(12, 0, 12, 0);
    }

    /// <summary>The blue bar at the top of a main form, 56 high, with the app name on the left.</summary>
    public static void StyleHeader(Panel header, Label appName)
    {
        header.Dock = DockStyle.Top;
        header.Height = HeaderHeight;
        appName.Font = AppName;
        if (!Recolor)
            return;
        header.BackColor = Primary;
        appName.ForeColor = OnPrimary;
    }

    /// <summary>A header button: white text with a 1 px OnPrimaryMuted border.</summary>
    public static void StyleHeaderButton(Button b)
    {
        SizeButton(b);
        if (!Recolor)
            return;
        b.FlatStyle = FlatStyle.Flat;
        b.FlatAppearance.BorderSize = 1;
        b.FlatAppearance.BorderColor = OnPrimaryMuted;
        b.FlatAppearance.MouseOverBackColor = PrimaryHover;
        b.FlatAppearance.MouseDownBackColor = PrimaryPressed;
        b.UseVisualStyleBackColor = false;
        b.BackColor = Primary;
        b.ForeColor = OnPrimary;
    }

    /// <summary>The user's name in the header.</summary>
    public static void StyleHeaderName(Label name)
    {
        if (Recolor)
            name.ForeColor = OnPrimaryMuted;
    }

    /// <summary>Primary-colored and always underlined, so a link looks like a link.</summary>
    public static void StyleLink(LinkLabel l)
    {
        l.LinkBehavior = LinkBehavior.AlwaysUnderline;
        if (!Recolor)
            return;
        l.LinkColor = Primary;
        l.VisitedLinkColor = Primary;
        l.ActiveLinkColor = PrimaryPressed;
    }

    /// <summary>The Section 8 grid defaults: full-row, read-only, 32 px rows, 36 px headers.</summary>
    public static void StyleGrid(DataGridView g)
    {
        g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        g.MultiSelect = false;
        g.ReadOnly = true;
        g.AllowUserToAddRows = false;
        g.AllowUserToDeleteRows = false;
        g.AllowUserToResizeRows = false;
        g.RowHeadersVisible = false;
        g.BorderStyle = BorderStyle.None;
        g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        g.ColumnHeadersHeight = g.LogicalToDeviceUnits(GridHeaderHeight);
        g.RowTemplate.Height = g.LogicalToDeviceUnits(GridRowHeight);
        g.ColumnHeadersDefaultCellStyle.Font = BodyBold;
        if (!Recolor)
            return;
        g.EnableHeadersVisualStyles = false;
        g.BackgroundColor = Surface;
        g.GridColor = Border;
        g.ColumnHeadersDefaultCellStyle.BackColor = Surface;
        g.ColumnHeadersDefaultCellStyle.ForeColor = Text;
        g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Surface;
        g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Text;
        g.DefaultCellStyle.ForeColor = Text;
        g.DefaultCellStyle.SelectionBackColor = Selection;
        g.DefaultCellStyle.SelectionForeColor = Text;
        g.RowHeadersDefaultCellStyle.BackColor = Surface;
        g.RowHeadersDefaultCellStyle.SelectionBackColor = Selection;
        g.RowHeadersDefaultCellStyle.SelectionForeColor = Text;
    }

    /// <summary>
    /// Sizes a grid to its header and rows, showing at least one row and at most <paramref name="maxRows"/>, after
    /// which it scrolls. Used for a short list above a grid that should take the remaining height.
    /// </summary>
    public static void FitGridToRows(DataGridView g, int maxRows)
    {
        var rows = Math.Clamp(g.Rows.Count, 1, maxRows);
        g.Height = g.ColumnHeadersHeight + rows * g.RowTemplate.Height + 1;
    }

    /// <summary>A grid cell's text in a status color, kept while the row is selected.</summary>
    public static void TintCell(DataGridViewCell cell, Color fore)
    {
        if (!Recolor)
            return;
        cell.Style.ForeColor = fore;
        cell.Style.SelectionForeColor = fore;
    }

    /// <summary>A grid row for something no longer available: UnavailableRow fill and TextMuted text (US04-S4).</summary>
    public static void StyleUnavailableRow(DataGridViewRow row)
    {
        if (!Recolor)
            return;
        row.DefaultCellStyle.BackColor = UnavailableRow;
        row.DefaultCellStyle.ForeColor = TextMuted;
        row.DefaultCellStyle.SelectionForeColor = TextMuted;
    }

    // --- Labels (Section 5) ---

    /// <summary>The one title at the top of a form or dialog.</summary>
    public static void StyleTitle(Label l) => l.Font = Title;

    /// <summary>A section or empty-state heading.</summary>
    public static void StyleHeading(Label l) => l.Font = Heading;

    /// <summary>Secondary information in Body size: captions, empty-state help, placeholders.</summary>
    public static void StyleMuted(Label l)
    {
        if (Recolor)
            l.ForeColor = TextMuted;
    }

    /// <summary>Switches a label between TextMuted and Text as its value changes (the stock line's "Out of stock").</summary>
    public static void ShowMuted(Label l, bool muted)
    {
        if (Recolor)
            l.ForeColor = muted ? TextMuted : Text;
    }

    /// <summary>Switches a label between Text and Error as its amount goes below zero.</summary>
    public static void ShowLoss(Label l, bool loss)
    {
        if (Recolor)
            l.ForeColor = loss ? Error : Text;
    }

    /// <summary>Help text under a field: Small, TextMuted.</summary>
    public static void StyleHelp(Label l)
    {
        l.Font = Small;
        StyleMuted(l);
    }

    /// <summary>A label in a given status color, such as the Rejected banner's text.</summary>
    public static void StyleTinted(Control c, Color fore, Color back)
    {
        if (!Recolor)
            return;
        c.ForeColor = fore;
        c.BackColor = back;
    }

    /// <summary>A PictureBox slot: Zoom, with a Page background so an empty slot is visible.</summary>
    public static void StyleImageSlot(PictureBox p)
    {
        p.SizeMode = PictureBoxSizeMode.Zoom;
        StylePage(p);
    }

    /// <summary>A catalog state's text color, on the Products tab and the Reports tab (Section 4.2).</summary>
    public static Color CatalogStateColor(CatalogState state) => state switch
    {
        CatalogState.SuspendedByAdmin => Error,
        CatalogState.Hidden or CatalogState.NotInCatalog => TextMuted,
        _ => Text,
    };

    /// <summary>An Order status's text color in the order and history grids: only Cancelled is muted (Section 4.2).</summary>
    public static Color OrderStatusColor(OrderStatus status) => status == OrderStatus.Cancelled ? TextMuted : Text;

    /// <summary>The Surface (white) background every form, dialog and panel uses.</summary>
    public static void StyleSurface(Control c)
    {
        if (Recolor)
            c.BackColor = Surface;
    }

    /// <summary>The light grey Page background, for empty image slots and card grids.</summary>
    public static void StylePage(Control c)
    {
        if (Recolor)
            c.BackColor = Page;
    }

    // --- Feedback (Section 11) ---

    /// <summary>Shows <paramref name="message"/> beside the field in red, or clears it when null.</summary>
    public static void ShowFieldError(Label error, Control field, string? message)
    {
        error.Text = message ?? "";
        // Set after the form has scaled, so it needs device pixels: 280 stays 280 at 125% otherwise,
        // and every message wraps inside its 350-pixel column.
        error.MaximumSize = new Size(error.LogicalToDeviceUnits(ErrorColumn), 0);
        error.AutoSize = true;
        error.TabStop = false;
        field.AccessibleDescription = message;
        if (Recolor)
            error.ForeColor = Error;
    }

    /// <summary>The outcome of the last action: Success green, or Error red when it failed.</summary>
    public static void ShowStatus(Label statusLine, string text, bool failed)
    {
        statusLine.Text = text;
        if (Recolor)
            statusLine.ForeColor = failed ? Error : Success;
    }

    /// <summary>Disables <paramref name="action"/> with its reason beside it, or enables it when null.</summary>
    public static void ShowDisabledReason(Control action, Label note, string? reason)
    {
        action.Enabled = reason is null;
        action.AccessibleDescription = reason;
        note.Text = reason ?? "";
        note.Visible = reason is not null;
        if (Recolor)
            note.ForeColor = TextMuted;
    }

    /// <summary>A new "✔ Verified Filipino-Owned" badge.</summary>
    public static BadgeLabel CreateBadge()
    {
        var badge = new BadgeLabel();
        StyleBrandStatus(badge, BrandStatus.Approved);
        return badge;
    }

    /// <summary>Sets a pill's words and colors for a Brand status (Section 4.3).</summary>
    public static void StyleBrandStatus(BadgeLabel pill, BrandStatus status)
    {
        pill.Text = BadgeLabel.TextFor(status);
        pill.AccessibleName = pill.Text.TrimStart('✔', ' ');
        if (!Recolor)
            return;
        (pill.ForeColor, pill.FillColor) = status switch
        {
            BrandStatus.Approved => (Success, SuccessTint),
            BrandStatus.Pending => (Pending, PendingTint),
            _ => (Error, ErrorTint),
        };
    }

    // --- Display formats (Section 10), from Rules/DisplayFormat ---

    public static string Money(decimal amount) => DisplayFormat.Money(amount);
    public static string MoneyOrDash(decimal? amount) => DisplayFormat.MoneyOrDash(amount);
    public static string Percent(decimal? percent) => DisplayFormat.Percent(percent);
    public static string DateTimeText(DateTime t) => DisplayFormat.DateTimeText(t);
    public static string DateText(DateOnly d) => DisplayFormat.DateText(d);
    public static string Rating(decimal? average, int buyers) => DisplayFormat.Rating(average, buyers);
    public static string Stock(int stock) => DisplayFormat.Stock(stock);
    public static string Count(int count, string singular, string plural) => DisplayFormat.Count(count, singular, plural);
    public static string RegionLabel(Rules.Region region) => DisplayFormat.RegionLabel(region);
    public static string BasedIn(string province, string regionCode) => DisplayFormat.BasedIn(province, regionCode);
}
