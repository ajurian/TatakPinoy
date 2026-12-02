using Microsoft.Data.SqlClient;
using TatakPinoy.Data;
using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.Forms;

/// <summary>
/// SellerMainForm's Dashboard tab: the Seller's own Brand's sales on the left (FR-30) and the margin calculator on
/// the right (FR-31). It shows counts and sums only, never a buyer (NFR-05). It works for every Brand status and with
/// no Brand, and the calculator needs no database, so it keeps working when the sales can't be read.
/// </summary>
public partial class DashboardTab : UserControl
{
    private readonly Dictionary<OrderStatus, Label> _counts;

    private int _sellerUserId;
    private BrandRepository? _brands;
    private OrderRepository? _orders;

    public DashboardTab()
    {
        InitializeComponent();
        Theme.StyleSurface(this);
        _counts = new Dictionary<OrderStatus, Label>
        {
            [OrderStatus.Placed] = lblPlaced,
            [OrderStatus.Packed] = lblPacked,
            [OrderStatus.Shipped] = lblShipped,
            [OrderStatus.Delivered] = lblDelivered,
            [OrderStatus.Completed] = lblCompleted,
            [OrderStatus.Cancelled] = lblCancelled,
        };
        foreach (var caption in new[]
                 {
                     lblPlacedCaption, lblPackedCaption, lblShippedCaption, lblDeliveredCaption, lblCompletedCaption,
                     lblCancelledCaption, lblTotalSalesCaption, lblPlatformFeesCaption, lblNetEarningsCaption,
                     lblShippingFeesCaption,
                 })
            Theme.StyleMuted(caption);
        lblOrdersHeading.Font = lblNetEarnings.Font = Theme.BodyBold;
        Theme.StyleHelp(lblShippingHelp);
        Theme.StyleHelp(lblSalesHelp);
        lblShippingHelp.Text = InputChecks.ShippingHelp;
        lblSalesHelp.Text = InputChecks.SalesHelp;
        lblStatus.Text = "";
    }

    /// <summary>Connects the tab to the database. SellerMainForm calls it once.</summary>
    public void Initialize(int sellerUserId, AppConfig config)
    {
        _sellerUserId = sellerUserId;
        _brands = new BrandRepository(config.ConnectionString);
        _orders = new OrderRepository(config.ConnectionString);
    }

    /// <summary>
    /// Reads the Brand's sales again. With no Brand or no orders every figure is 0. A failure says so in red and keeps
    /// the last figures, or "—" when none were read yet; the next successful load clears it.
    /// </summary>
    public void LoadSales()
    {
        if (_brands is null || _orders is null)
            return;

        SalesSummary sales;
        try
        {
            var brand = _brands.FindBySeller(_sellerUserId);
            sales = SalesSummary.From(brand is null ? [] : _orders.TotalsByStatus(brand.BrandId));
        }
        catch (SqlException)
        {
            Theme.ShowStatus(lblStatus, InputChecks.SalesLoadFailed, failed: true);
            return;
        }

        lblStatus.Text = "";
        foreach (var count in sales.OrdersByStatus)
            _counts[count.Status].Text = count.Orders.ToString();
        lblTotalSales.Text = Theme.Money(sales.TotalSales);
        lblPlatformFees.Text = Theme.Money(sales.PlatformFees);
        lblNetEarnings.Text = Theme.Money(sales.NetEarnings);
        lblShippingFees.Text = Theme.Money(sales.ShippingFees);
    }
}
