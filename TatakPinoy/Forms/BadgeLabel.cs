using System.Drawing.Drawing2D;
using TatakPinoy.Models;

namespace TatakPinoy.Forms;

/// <summary>
/// A rounded pill: the "✔ Verified Filipino-Owned" badge and the other Brand status pills
/// (docs/ui-guidelines.md Section 4.3). Theme.StyleBrandStatus sets its text and colors.
/// </summary>
internal sealed class BadgeLabel : Label
{
    public const string VerifiedText = "✔ Verified Filipino-Owned";

    private const int Radius = 10;
    private Color _fillColor = Color.Empty;

    public BadgeLabel()
    {
        AutoSize = true;
        Padding = new Padding(8, 2, 8, 2);
        TextAlign = ContentAlignment.MiddleCenter;
        Font = Theme.SmallBold;
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
    }

    /// <summary>The pill's fill. Empty draws no fill (Windows High Contrast).</summary>
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public Color FillColor
    {
        get => _fillColor;
        set
        {
            _fillColor = value;
            Invalidate();
        }
    }

    /// <summary>The words each Brand status shows: the badge for Approved, its own name otherwise.</summary>
    public static string TextFor(BrandStatus status) => status switch
    {
        BrandStatus.Approved => VerifiedText,
        BrandStatus.Pending => "Pending verification",
        BrandStatus.Rejected => "Rejected",
        BrandStatus.Suspended => "Suspended",
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, "Unknown Brand status."),
    };

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        base.OnPaintBackground(e);
        if (_fillColor.IsEmpty)
            return;

        var radius = LogicalToDeviceUnits(Radius);
        var bounds = new Rectangle(0, 0, Width - 1, Height - 1);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var brush = new SolidBrush(_fillColor);
        e.Graphics.FillRoundedRectangle(brush, bounds, new Size(radius, radius));
    }

    protected override void OnDpiChangedAfterParent(EventArgs e)
    {
        base.OnDpiChangedAfterParent(e);
        Invalidate();
    }
}
