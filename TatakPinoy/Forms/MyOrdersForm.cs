using Microsoft.Data.SqlClient;
using TatakPinoy.Data;
using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.Forms;

/// <summary>
/// My Orders (US05-E1, S1, S2, P1; FR-21, FR-22): the Buyer's own Orders newest Checkout first, the selected
/// Order's ship-to, money, items and status history, and [Cancel order] and [Confirm received] as the Order rules
/// allow. Each change goes through OrderStatusService with the status this screen showed, so a stale row is refused
/// ("This order is now Packed."). A Completed Order's items offer [Review] (US05-S3, FR-23), which opens the
/// ReviewForm. <see cref="StockReturned"/> and <see cref="ReviewPosted"/> tell the catalog to refresh.
/// </summary>
public partial class MyOrdersForm : Form
{
    private readonly User _buyer;
    private readonly AppConfig _config;
    private readonly OrderRepository _orders;
    private readonly OrderItemRepository _items;
    private readonly OrderStatusHistoryRepository _history;
    private readonly OrderStatusService _service;
    private readonly int? _selectOrderId;

    // The items grid fits its rows up to this many, so the status history below keeps the rest of the height.
    private const int MaxItemRows = 3;

    /// <param name="selectOrderId">The Order to select on open (US04-X1: the first new Order); otherwise the top row.</param>
    public MyOrdersForm(User buyer, AppConfig config, int? selectOrderId = null)
    {
        InitializeComponent();
        _buyer = buyer;
        _config = config;
        _orders = new OrderRepository(config.ConnectionString);
        _items = new OrderItemRepository(config.ConnectionString);
        _history = new OrderStatusHistoryRepository(config.ConnectionString);
        _service = new OrderStatusService(config.ConnectionString);
        _selectOrderId = selectOrderId;

        Theme.StyleSurface(this);
        Theme.StyleTitle(lblTitle);
        Theme.StyleGrid(dgvOrders);
        Theme.StyleGrid(dgvItems);
        Theme.StyleGrid(dgvHistory);
        Theme.StyleHeading(lblEmpty);
        Theme.StyleHeading(lblDetailHeading);
        lblEmpty.Text = InputChecks.NoOrdersYet;
        foreach (var caption in new[] { lblShipToCaption, lblPaymentCaption, lblSubtotalCaption, lblShippingCaption, lblTotalCaption })
            Theme.StyleMuted(caption);
        lblItemsCaption.Font = lblHistoryCaption.Font = lblTotal.Font = Theme.BodyBold;
        Theme.StyleMuted(lblOrderNote);
        // The form has no primary action (ui-guidelines 15): every button is secondary.
        foreach (var button in new[] { btnCancelOrder, btnConfirmReceived, btnBrowse, btnClose })
            Theme.StyleSecondary(button);
        lblStatus.Text = "";
    }

    /// <summary>True once a cancel here returned stock, so the catalog should refresh (order-tracking spec).</summary>
    public bool StockReturned { get; private set; }

    /// <summary>True once a review was posted here, so the catalog re-reads its ratings (review-posting spec).</summary>
    public bool ReviewPosted { get; private set; }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        LoadOrders(_selectOrderId);
    }

    private OrderListItem? Selected =>
        dgvOrders.SelectedRows.Count == 1 ? dgvOrders.SelectedRows[0].Tag as OrderListItem : null;

    /// <summary>
    /// US05-S1: reads the Buyer's Orders and selects <paramref name="selectOrderId"/>'s row, or the top row. A failure
    /// keeps the last rows, says so in red and returns false.
    /// </summary>
    private bool LoadOrders(int? selectOrderId)
    {
        IReadOnlyList<OrderListItem> orders;
        try
        {
            orders = _orders.ListForBuyer(_buyer.UserId);
        }
        catch (SqlException)
        {
            Theme.ShowStatus(lblStatus, InputChecks.OrdersLoadFailed, failed: true);
            return false;
        }

        dgvOrders.SelectionChanged -= dgvOrders_SelectionChanged;
        dgvOrders.Rows.Clear();
        foreach (var order in orders)
        {
            var row = dgvOrders.Rows[dgvOrders.Rows.Add($"#{order.OrderId}", order.BrandName,
                Theme.DateTimeText(order.PlacedAt), order.Status.ToString(), order.Payment.ToString(), Theme.Money(order.Total))];
            row.Tag = order;
            Theme.TintCell(row.Cells[colStatus.Index], Theme.OrderStatusColor(order.Status));
        }
        var select = dgvOrders.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => ((OrderListItem)r.Tag!).OrderId == selectOrderId)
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
        if (empty)
        {
            layoutEmpty.BringToFront();
            btnBrowse.Focus();
        }
        else
        {
            dgvOrders.Focus();
        }
        ShowDetail(Selected);
        return true;
    }

    private void dgvOrders_SelectionChanged(object? sender, EventArgs e) => ShowDetail(Selected);

    // The selected Order's detail: ship-to, payment and money from the list row, then its items and history.
    // Returns false when the items or history couldn't be read (the status line then says so).
    private bool ShowDetail(OrderListItem? order)
    {
        layoutDetail.Visible = order is not null;
        if (order is null)
            return true;

        lblDetailHeading.Text = $"Order #{order.OrderId} — {order.BrandName}";
        lblShipTo.Text = $"{order.ShipAddress}\n{order.ShipProvince}";
        lblPayment.Text = $"{order.Method} · {order.Payment}";
        lblSubtotal.Text = Theme.Money(order.Subtotal);
        lblShipping.Text = Theme.Money(order.ShippingFee);
        lblTotal.Text = Theme.Money(order.Total);

        dgvItems.Rows.Clear();
        dgvHistory.Rows.Clear();
        var loaded = true;
        try
        {
            foreach (var line in _items.ListForOrder(order.OrderId))
                AddItemRow(order, line);
            foreach (var entry in _history.ListForOrder(order.OrderId))
            {
                var row = dgvHistory.Rows[dgvHistory.Rows.Add(entry.Status.ToString(), Theme.DateTimeText(entry.ChangedAt))];
                Theme.TintCell(row.Cells[colHistoryStatus.Index], Theme.OrderStatusColor(entry.Status));
            }
        }
        catch (SqlException)
        {
            Theme.ShowStatus(lblStatus, InputChecks.OrdersLoadFailed, failed: true);
            loaded = false;
        }
        Theme.FitGridToRows(dgvItems, MaxItemRows);
        dgvItems.ClearSelection();
        dgvHistory.ClearSelection();

        // Both buttons show while the Order can still move; Completed and Cancelled are final.
        var open = !OrderStatusRules.IsFinal(order.Status);
        flowActions.Visible = open;
        btnCancelOrder.Enabled = OrderStatusRules.Allows(order.Status, OrderAction.Cancel);
        btnConfirmReceived.Enabled = OrderStatusRules.Allows(order.Status, OrderAction.ConfirmReceived);
        var note = InputChecks.BuyerOrderNote(order.Status);
        lblOrderNote.Text = note ?? "";
        lblOrderNote.Visible = note is not null;
        return loaded;
    }

    // US05-D1: the Review cell is [Review], the grey "Reviewed", or empty before Completed (US-05 criterion 1).
    private void AddItemRow(OrderListItem order, OrderLine line)
    {
        var row = dgvItems.Rows[dgvItems.Rows.Add(line.ProductName, line.Quantity, Theme.Money(line.UnitPrice))];
        row.Tag = line;
        var index = colItemReview.Index;
        switch (ReviewRules.CellFor(order.Status, line.Reviewed))
        {
            case ReviewCell.Review:
                row.Cells[index].Value = InputChecks.ReviewButton;
                break;
            case ReviewCell.Reviewed:
                row.Cells[index] = new DataGridViewTextBoxCell { Value = InputChecks.Reviewed };
                Theme.TintCell(row.Cells[index], Theme.TextMuted);
                break;
            default:
                row.Cells[index] = new DataGridViewTextBoxCell { Value = "" };
                break;
        }
    }

    // US05-S3 → S4: only a [Review] button cell opens the form; the click and Space on it both land here.
    private void dgvItems_CellContentClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex != colItemReview.Index
            || dgvItems.Rows[e.RowIndex].Cells[e.ColumnIndex] is not DataGridViewButtonCell
            || dgvItems.Rows[e.RowIndex].Tag is not OrderLine line || Selected is not { } order)
            return;

        // Rebuilding the items grid inside its own click or key event is unsafe, so the form opens once it returns.
        BeginInvoke(() => Review(order, line));
    }

    // US05-S4 → P3: the ReviewForm, then the item's new Review cell and the outcome on the status line.
    private void Review(OrderListItem order, OrderLine line)
    {
        lblStatus.Text = "";
        ReviewOutcome outcome;
        using (var form = new ReviewForm(_buyer, _config, order, line))
        {
            form.ShowDialog(this);
            outcome = form.Outcome;
        }
        if (outcome == ReviewOutcome.Cancelled)
            return;

        // The item now shows "Reviewed" either way; a reload failure is the more urgent message.
        if (outcome == ReviewOutcome.Posted)
            ReviewPosted = true;
        if (ShowDetail(order))
            Theme.ShowStatus(lblStatus, outcome == ReviewOutcome.Posted ? InputChecks.ReviewPosted : InputChecks.AlreadyReviewed,
                failed: outcome != ReviewOutcome.Posted);
        dgvItems.Focus();
    }

    // Cancel asks first, with [Keep order] as the default (ui-guidelines 11.4): cancelling takes the order away.
    private void btnCancelOrder_Click(object? sender, EventArgs e)
    {
        if (Selected is not { } order)
            return;
        var keep = new TaskDialogButton(InputChecks.KeepOrder);
        var cancel = new TaskDialogButton(InputChecks.CancelOrder);
        var page = new TaskDialogPage
        {
            Caption = InputChecks.CancelOrder,
            Heading = InputChecks.CancelOrderQuestion(order.OrderId, order.BrandName),
            Text = InputChecks.CancelOrderDetail(order.Payment),
            Buttons = { keep, cancel },
            DefaultButton = keep,
            AllowCancel = true,
        };
        if (TaskDialog.ShowDialog(this, page) != cancel)
            return;
        Change(order, OrderAction.Cancel, btnCancelOrder);
    }

    // US05-S2 → P1: no question, since completing takes nothing away.
    private void btnConfirmReceived_Click(object? sender, EventArgs e)
    {
        if (Selected is { } order)
            Change(order, OrderAction.ConfirmReceived, btnConfirmReceived);
    }

    // One guarded change with the status this row showed, then a reload that keeps the selection.
    private void Change(OrderListItem order, OrderAction action, Button button)
    {
        lblStatus.Text = "";
        button.Enabled = false;
        UseWaitCursor = true;
        string message;
        var failed = true;
        try
        {
            switch (_service.Change(order.OrderId, order.Status, action, DateTime.Now))
            {
                case OrderChangeResult.Changed:
                    failed = false;
                    if (action == OrderAction.Cancel)
                    {
                        StockReturned = true;
                        message = InputChecks.OrderCancelled(order.OrderId);
                    }
                    else
                    {
                        message = InputChecks.OrderCompleted(order.OrderId);
                    }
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
