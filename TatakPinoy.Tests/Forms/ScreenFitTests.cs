using System.Drawing;
using TatakPinoy.Forms;

namespace TatakPinoy.Tests.Forms;

/// <summary>
/// Where a secondary window goes: centered on its owner, never past the screen's working area.
/// The expected rectangles are worked out by hand from a 1920 × 1032 working area and the
/// 1080 × 1920 portrait monitor of the development machine.
/// </summary>
public class ScreenFitTests
{
    private static readonly Rectangle Landscape = new(0, 0, 1920, 1032);
    private static readonly Rectangle Portrait = new(-1080, -661, 1080, 1920);

    [Fact]
    public void A_window_that_fits_is_centered_on_its_owner() =>
        Assert.Equal(new Rectangle(360, 16, 1200, 1000),
            ScreenFit.Fit(new Size(1200, 1000), Landscape, Landscape));

    [Fact]
    public void A_window_taller_than_the_screen_is_cut_to_the_screen_height() =>
        Assert.Equal(new Rectangle(360, 0, 1200, 1032),
            ScreenFit.Fit(new Size(1200, 1050), Landscape, Landscape));

    [Fact]
    public void A_window_wider_than_a_portrait_screen_is_cut_to_its_width() =>
        Assert.Equal(new Rectangle(-1080, -136, 1080, 870),
            ScreenFit.Fit(new Size(1200, 870), Portrait, Portrait));

    [Fact]
    public void An_owner_near_the_edge_keeps_the_window_on_screen() =>
        Assert.Equal(new Rectangle(1120, 400, 800, 600),
            ScreenFit.Fit(new Size(800, 600), new Rectangle(1700, 600, 200, 200), Landscape));
}
