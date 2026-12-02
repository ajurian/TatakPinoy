using TatakPinoy.Data;
using TatakPinoy.Models;

namespace TatakPinoy.Forms;

/// <summary>
/// The Seller's main form (SRS Section 8). It opens on the Brand tab. Each tab's content is its own
/// UserControl, so this form only hosts them.
/// </summary>
public partial class SellerMainForm : MainForm
{
    public SellerMainForm(User user, AppConfig config)
    {
        InitializeComponent();
        ShowHeader("Tatak Pinoy — Seller", user);
        brandTab.Initialize(user.UserId, config);
        productsTab.Initialize(user.UserId, config);
        ordersTab.Initialize(user.UserId, config);
        reviewsTab.Initialize(user.UserId, config);
        dashboardTab.Initialize(user.UserId, config);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        brandTab.LoadBrand();
        productsTab.LoadProducts();
    }

    private void tabControl_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (tabControl.SelectedTab == tabBrand)
            brandTab.LoadBrand();
        else if (tabControl.SelectedTab == tabProducts)
            productsTab.LoadProducts();
        else if (tabControl.SelectedTab == tabOrders)
            ordersTab.LoadOrders();
        else if (tabControl.SelectedTab == tabReviews)
            reviewsTab.LoadReviews();
        else if (tabControl.SelectedTab == tabDashboard)
            dashboardTab.LoadSales();
    }
}
