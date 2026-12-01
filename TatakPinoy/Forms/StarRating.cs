using System.ComponentModel;
using System.Drawing.Drawing2D;
using TatakPinoy.Rules;

namespace TatakPinoy.Forms;

/// <summary>
/// A 1-to-5 star rating that starts unrated (docs/ui-guidelines.md Section 9.4, US05-S4): 32 px stars with
/// 4 px gaps, a hover preview, and keyboard use. Every value change goes through <see cref="ReviewRules.Click"/>
/// or <see cref="ReviewRules.Step"/>, so the arrows never clear a rating; only Delete, Backspace, 0 or clicking
/// the chosen star does. <see cref="ValueChanged"/> fires only on a real change.
/// </summary>
internal sealed class StarRating : UserControl
{
    private const int Stars = 5;
    private const int StarSize = 32;
    private const int StarGap = 4;
    private const int FocusInset = 4; // room around the stars for the 2 px focus edge
    private const float OutlineWidth = 1.5f;

    private int? _value;
    private int _hover; // the star under the pointer, 0 when none
    private int _hoverPaused; // after a change, the star under the pointer previews nothing until the pointer moves off it

    public StarRating()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                 | ControlStyles.ResizeRedraw | ControlStyles.Selectable | ControlStyles.SupportsTransparentBackColor, true);
        TabStop = true;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        Cursor = Cursors.Hand;
        AccessibleRole = AccessibleRole.Slider;
        AccessibleDescription = Describe(null);
    }

    /// <summary>Raised after <see cref="Value"/> changes, by the mouse, the keyboard or code.</summary>
    public event EventHandler? ValueChanged;

    /// <summary>The chosen number of stars, 1 to 5, or null while unrated.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int? Value
    {
        get => _value;
        set
        {
            if (value is < 1 or > Stars)
                throw new ArgumentOutOfRangeException(nameof(value), value, "A rating is 1 to 5 stars, or null.");
            if (value == _value)
                return;
            _value = value;
            AccessibleDescription = Describe(value);
            Invalidate();
            AccessibilityNotifyClients(AccessibleEvents.DescriptionChange, -1);
            AccessibilityNotifyClients(AccessibleEvents.ValueChange, -1);
            ValueChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <summary>"3 of 5 stars" or "Not rated": what a screen reader reads after the label.</summary>
    private static string Describe(int? value) => value is { } v ? $"{v} of {Stars} stars" : "Not rated";

    // --- Size: device pixels from the logical sizes, so the stars stay crisp at any scale ---

    private int Star => LogicalToDeviceUnits(StarSize);
    private int Gap => LogicalToDeviceUnits(StarGap);
    private int Inset => LogicalToDeviceUnits(FocusInset);

    public override Size GetPreferredSize(Size proposedSize) =>
        new(Stars * Star + (Stars - 1) * Gap + 2 * Inset, Star + 2 * Inset);

    // AutoSize makes the layout take GetPreferredSize instead of the size the form's scaling would give.
    protected override void OnDpiChangedAfterParent(EventArgs e)
    {
        base.OnDpiChangedAfterParent(e);
        PerformLayout();
        Invalidate();
    }

    private Rectangle StarBounds(int star) =>
        new(Inset + (star - 1) * (Star + Gap), Inset, Star, Star);

    /// <summary>The star at <paramref name="x"/>, 1 to 5; a gap belongs to the star on its left. 0 outside.</summary>
    private int StarAt(Point p)
    {
        if (p.Y < 0 || p.Y >= Height)
            return 0;
        var x = p.X - Inset;
        if (x < 0)
            return 0;
        var star = x / (Star + Gap) + 1;
        return star <= Stars ? star : 0;
    }

    // --- Mouse ---

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        var star = StarAt(e.Location);
        if (star == _hoverPaused)
            return;
        _hoverPaused = 0;
        SetHover(star);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _hoverPaused = 0;
        SetHover(0);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button != MouseButtons.Left)
            return;
        Focus();
        if (StarAt(e.Location) is var star and > 0)
        {
            Value = ReviewRules.Click(Value, star);
            PauseHover();
        }
    }

    private void SetHover(int star)
    {
        if (star == _hover)
            return;
        _hover = star;
        Invalidate();
    }

    // --- Keyboard (Section 9.4) ---

    protected override bool IsInputKey(Keys keyData) => (keyData & Keys.KeyCode) switch
    {
        Keys.Left or Keys.Right or Keys.Up or Keys.Down or Keys.Home or Keys.End => true,
        _ => base.IsInputKey(keyData),
    };

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Modifiers != Keys.None)
            return;
        switch (e.KeyCode)
        {
            case Keys.Right or Keys.Up:
                Value = ReviewRules.Step(Value, +1);
                break;
            case Keys.Left or Keys.Down:
                Value = ReviewRules.Step(Value, -1);
                break;
            case Keys.Home:
                Value = ReviewRules.Step(Value, -Stars);
                break;
            case Keys.End:
                Value = ReviewRules.Step(Value ?? Stars, +Stars);
                break;
            case >= Keys.D1 and <= Keys.D5:
                Choose(e.KeyCode - Keys.D0);
                break;
            case >= Keys.NumPad1 and <= Keys.NumPad5:
                Choose(e.KeyCode - Keys.NumPad0);
                break;
            case Keys.Delete or Keys.Back or Keys.D0 or Keys.NumPad0:
                Value = null;
                break;
            default:
                return;
        }
        e.Handled = true;
        e.SuppressKeyPress = true;
        PauseHover();
    }

    // Shows the value just chosen, not the preview under a pointer that hasn't moved (a cleared rating must look cleared).
    private void PauseHover()
    {
        if (_hover == 0)
            return;
        _hoverPaused = _hover;
        SetHover(0);
    }

    // A digit chooses that many stars; unlike a click, pressing it again keeps it.
    private void Choose(int star)
    {
        if (Value != star)
            Value = ReviewRules.Click(Value, star);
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

    // --- Drawing ---

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var highContrast = SystemInformation.HighContrast;
        var fill = highContrast ? SystemColors.WindowText : Theme.Star;
        var edge = highContrast ? SystemColors.WindowText : Theme.ControlEdge;

        var shown = _hover > 0 ? _hover : Value ?? 0;
        using var brush = new SolidBrush(fill);
        using var outline = new Pen(edge, LogicalToDeviceUnits(1) * OutlineWidth);
        using var filledOutline = new Pen(fill, LogicalToDeviceUnits(1) * OutlineWidth);
        for (var star = 1; star <= Stars; star++)
        {
            var points = StarPoints(StarBounds(star));
            if (star <= shown)
            {
                g.FillPolygon(brush, points);
                g.DrawPolygon(filledOutline, points);
            }
            else
            {
                g.DrawPolygon(outline, points);
            }
        }

        if (Focused)
        {
            var width = LogicalToDeviceUnits(2);
            using var focus = new Pen(highContrast ? SystemColors.Highlight : Theme.Primary, width);
            var half = width / 2f;
            var radius = LogicalToDeviceUnits(6);
            using var path = RoundedRectangle(new RectangleF(half, half, Width - width, Height - width), radius);
            g.DrawPath(focus, path);
        }
    }

    /// <summary>A five-pointed star's ten corners inside <paramref name="bounds"/>, point up.</summary>
    private static PointF[] StarPoints(Rectangle bounds)
    {
        var outer = bounds.Width / 2f - 1f;
        var inner = outer * 0.45f;
        // Centered a little low, since a star's points reach higher than its feet.
        var center = new PointF(bounds.X + bounds.Width / 2f, bounds.Y + bounds.Height / 2f + outer * 0.08f);
        var points = new PointF[10];
        for (var i = 0; i < points.Length; i++)
        {
            var radius = i % 2 == 0 ? outer : inner;
            var angle = -Math.PI / 2 + i * Math.PI / 5;
            points[i] = new PointF(center.X + (float)(radius * Math.Cos(angle)), center.Y + (float)(radius * Math.Sin(angle)));
        }
        return points;
    }

    private static GraphicsPath RoundedRectangle(RectangleF r, float radius)
    {
        var path = new GraphicsPath();
        var d = radius * 2;
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}
