namespace TatakPinoy.Forms;

/// <summary>
/// Keeps a window inside the working area of the screen it opens on. The sizes in
/// docs/ui-guidelines.md Section 6.3 are logical pixels, so at 125% or 150% scaling a 960 × 760
/// BrandProfileForm can be taller than a 1080p screen or wider than a portrait one. A fitted
/// window is smaller, and its content panel scrolls.
/// </summary>
public static class ScreenFit
{
    /// <summary>Fits <paramref name="form"/> to its screen when it loads, after DPI scaling.</summary>
    public static void Attach(Form form) => form.Load += (_, _) => FitNow(form);

    /// <summary>
    /// A window of <paramref name="wanted"/> size centered on <paramref name="centerOn"/>, cut to
    /// <paramref name="workArea"/> and moved so that it lies entirely inside it.
    /// </summary>
    public static Rectangle Fit(Size wanted, Rectangle centerOn, Rectangle workArea)
    {
        var width = Math.Min(wanted.Width, workArea.Width);
        var height = Math.Min(wanted.Height, workArea.Height);
        var x = centerOn.Left + (centerOn.Width - width) / 2;
        var y = centerOn.Top + (centerOn.Height - height) / 2;
        x = Math.Clamp(x, workArea.Left, workArea.Right - width);
        y = Math.Clamp(y, workArea.Top, workArea.Bottom - height);
        return new Rectangle(x, y, width, height);
    }

    private static void FitNow(Form form)
    {
        // ShowDialog(owner) doesn't set Owner, but the owner is still the active form during Load.
        var owner = form.Owner ?? (Form.ActiveForm is { } active && active != form ? active : null);
        var workArea = (owner is not null ? Screen.FromControl(owner) : Screen.FromPoint(Cursor.Position)).WorkingArea;

        // A MinimumSize past the screen would stop the window from shrinking (or a maximized one from fitting).
        form.MinimumSize = new Size(
            Math.Min(form.MinimumSize.Width, workArea.Width), Math.Min(form.MinimumSize.Height, workArea.Height));
        if (form.WindowState != FormWindowState.Normal)
            return;

        form.StartPosition = FormStartPosition.Manual;
        form.Bounds = Fit(form.Size, owner?.Bounds ?? workArea, workArea);
    }
}
