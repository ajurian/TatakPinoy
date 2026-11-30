using TatakPinoy.Data;
using TatakPinoy.Models;

namespace TatakPinoy.Forms;

/// <summary>
/// The Seller's main form (SRS Section 8). It opens on the Brand tab. Each tab's content is its own
/// UserControl, so this form only hosts them; later changes fill the placeholder tabs.
/// </summary>
public partial class SellerMainForm : MainForm
{
    private readonly User _user;
    private readonly AppConfig _config;

    public SellerMainForm(User user, AppConfig config)
    {
        InitializeComponent();
        _user = user;
        _config = config;
        ShowHeader("Tatak Pinoy — Seller", user);
        foreach (var soon in new[] { lblProductsSoon, lblOrdersSoon, lblReviewsSoon, lblDashboardSoon })
            Theme.StyleMuted(soon);
    }

    private void tabControl_SelectedIndexChanged(object? sender, EventArgs e)
    {
    }
}
