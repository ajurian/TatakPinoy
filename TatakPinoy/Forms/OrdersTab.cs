using Microsoft.Data.SqlClient;
using TatakPinoy.Data;
using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.Forms;

/// <summary>
/// SellerMainForm's Orders tab (FR-22, NFR-05): the Seller's own Brand's Orders newest first, the selected Order's
/// buyer name, ship-to, items, money and history, and one primary button named for the next step ("Mark as Packed").
/// At Delivered, Completed and Cancelled it reads "Next status", disabled, with the reason beside it. Each step goes
/// through OrderStatusService with the status this tab showed, so a double click or a stale row is refused. The list
/// carries only the buyer's full name, never their email or phone.
/// </summary>
public partial class OrdersTab : UserControl
{
    // The items grid fits its rows up to this many, so the status history below keeps the rest of the height.
    private const int MaxItemRows = 3;

    private int _sellerUserId;
    private BrandRepository? _brands;
    private OrderRepository? _orders;
    private OrderItemRepository? _items;
    private OrderStatusHistoryRepository? _history;
    private OrderStatusService? _service;

    public OrdersTab()
    {
        InitializeComponent();
        Theme.StyleSurface(this);
        Theme.StyleGrid(dgvOrders);
        Theme.StyleGrid(dgvItems);
        Theme.StyleGrid(dgvHistory);
        Theme.StyleHeading(lblEmpty);
        Theme.StyleMuted(lblEmptyHelp);
        Theme.StyleHeading(lblDetailHeading);
        lblEmpty.Text = InputChecks.SellerNoOrders;
        lblEmptyHelp.Text = InputChecks.SellerNoOrdersHelp;
        foreach (var caption in new[]
                 {
                     lblBuyerCaption, lblShipToCaption, lblPaymentCaption, lblSubtotalCaption, lblShippingCaption,
                     lblTotalCaption,
                 })
            Theme.StyleMuted(caption);
        lblItemsCaption.Font = lblHistoryCaption.Font = lblTotal.Font = Theme.BodyBold;
        Theme.StylePrimary(btnNextStatus);
        lblStatus.Text = "";
    }

    /// <summary>Connects the tab to the database. SellerMainForm calls it once.</summary>
    public void Initialize(int sellerUserId, AppConfig config)
    {
        _sellerUserId = sellerUserId;
        _brands = new BrandRepository(config.ConnectionString);
        _orders = new OrderRepository(config.ConnectionString);
        _items = new OrderItemRepository(config.ConnectionString);
        _history = new OrderStatusHistoryRepository(config.ConnectionString);
        _service = new OrderStatusService(config.ConnectionString);
    }

    private OrderListItem? Selected =>
        dgvOrders.SelectedRows.Count == 1 ? dgvOrders.SelectedRows[0].Tag as OrderListItem : null;

    /// <summary>
    /// Reloads the Brand's Orders, keeping <paramref name="selectOrderId"/> (or the selected Order) selected, else the
    /// top row. With no Brand or no orders it shows "No orders yet.". A failure keeps the last rows, says so in red
    /// and returns false. An outcome on the status line stays until the next action.
    /// </summary>
    public bool LoadOrders(int? selectOrderId = null)
    {
        if (_brands is null || _orders is null)
            return false;

        IReadOnlyList<OrderListItem> orders;
        try
        {
            var brand = _brands.FindBySeller(_sellerUserId);
            orders = brand is null ? [] : _orders.ListForBrand(brand.BrandId);
        }
        catch (SqlException)
        {
            Theme.ShowStatus(lblStatus, InputChecks.OrdersLoadFailed, failed: true);
            return false;
        }
        if (lblStatus.Text == InputChecks.OrdersLoadFailed)
            lblStatus.Text = "";

        var keep = selectOrderId ?? Selected?.OrderId;
        dgvOrders.SelectionChanged -= dgvOrders_SelectionChanged;
        dgvOrders.Rows.Clear();
        foreach (var order in orders)
        {
            var row = dgvOrders.Rows[dgvOrders.Rows.Add($"#{order.OrderId}", Theme.DateTimeText(order.PlacedAt),
                order.BuyerName, order.Status.ToString(), order.Payment.ToString(), Theme.Money(order.Total))];
            row.Tag = order;
            Theme.TintCell(row.Cells[colStatus.Index], Theme.OrderStatusColor(order.Status));
        }
        var select = dgvOrders.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => ((OrderListItem)r.Tag!).OrderId == keep)
                     ?? (dgvOrders.Rows.Count > 0 ? dgvOrders.Rows[0] : null);
        dgvOrders.ClearSelection();
        if (select is not null)
        {
            dgvOrders.CurrentCell = select.Cells[0];
            select.Selected = true;
        }
        dgvOrders.SelectionChanged += dgvOrders_SelectionChanged;

        var empty = orders.Count == 0;
        layoutEmpty.Visible = empty;
        layoutMaster.Visible = !empty;
        ShowDetail(Selected);
        return true;
    }

    private void dgvOrders_SelectionChanged(object? sender, EventArgs e) => ShowDetail(Selected);

    private void ShowDetail(OrderListItem? order)
    {
        layoutDetail.Visible = order is not null;
        if (order is null)
            return;

        lblDetailHeading.Text = $"Order #{order.OrderId}";
        lblBuyer.Text = order.BuyerName;
        lblShipTo.Text = $"{order.ShipAddress}\n{order.ShipProvince}";
        lblPayment.Text = $"{order.Method} · {order.Payment}";
        lblSubtotal.Text = Theme.Money(order.Subtotal);
        lblShipping.Text = Theme.Money(order.ShippingFee);
        lblTotal.Text = Theme.Money(order.Total);

        dgvItems.Rows.Clear();
        dgvHistory.Rows.Clear();
        try
        {
            foreach (var line in _items!.ListForOrder(order.OrderId))
                dgvItems.Rows.Add(line.ProductName, line.Quantity, Theme.Money(line.UnitPrice));
            foreach (var entry in _history!.ListForOrder(order.OrderId))
            {
                var row = dgvHistory.Rows[dgvHistory.Rows.Add(entry.Status.ToString(), Theme.DateTimeText(entry.ChangedAt))];
                Theme.TintCell(row.Cells[colHistoryStatus.Index], Theme.OrderStatusColor(entry.Status));
            }
        }
        catch (SqlException)
        {
            Theme.ShowStatus(lblStatus, InputChecks.OrdersLoadFailed, failed: true);
        }
        Theme.FitGridToRows(dgvItems, MaxItemRows);
        dgvItems.ClearSelection();
        dgvHistory.ClearSelection();

        // "Mark as Packed" while the Seller can advance; otherwise "Next status", disabled, with the reason beside it.
        if (OrderStatusRules.Allows(order.Status, OrderAction.Advance))
        {
            var next = OrderStatusRules.Apply(order.Status, OrderAction.Advance, order.Method, order.Payment).Status;
            btnNextStatus.Text = InputChecks.MarkAs(next);
            Theme.ShowDisabledReason(btnNextStatus, lblNextNote, null);
        }
        else
        {
            btnNextStatus.Text = InputChecks.NextStatusIdle;
            Theme.ShowDisabledReason(btnNextStatus, lblNextNote, InputChecks.SellerWaitNote(order.Status));
        }
    }

    // One guarded step with the status this row showed, then a reload that keeps the selection.
    private void btnNextStatus_Click(object? sender, EventArgs e)
    {
        if (Selected is not { } order || _service is null)
            return;

        lblStatus.Text = "";
        btnNextStatus.Enabled = false;
        UseWaitCursor = true;
        string message;
        var failed = true;
        try
        {
            switch (_service.Change(order.OrderId, order.Status, OrderAction.Advance, DateTime.Now))
            {
                case OrderChangeResult.Changed changed:
                    failed = false;
                    message = InputChecks.OrderMarked(order.OrderId, changed.Status);
                    break;
                case OrderChangeResult.NotAllowed notAllowed:
                    message = InputChecks.OrderNowIs(notAllowed.Current);
                    break;
                default:
                    throw new InvalidOperationException("Unknown order change result.");
            }
        }
        catch (SqlException)
        {
            // The change rolled back, so the row still shows the truth. Reloading now would most likely fail too and
            // replace this message with "Couldn't load your orders.", which the spec doesn't ask for.
            ShowDetail(Selected);
            Theme.ShowStatus(lblStatus, InputChecks.OrderUpdateFailed, failed: true);
            return;
        }
        finally
        {
            UseWaitCursor = false;
        }

        // The reload shows the order as it is now; a reload failure is the more urgent message.
        if (LoadOrders(order.OrderId))
            Theme.ShowStatus(lblStatus, message, failed);
        else
            ShowDetail(Selected);
    }
}
