using Microsoft.Data.SqlClient;
using TatakPinoy.Data;
using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.Forms;

/// <summary>
/// Checkout (US04-S5 to O3; FR-18, FR-19): the delivery address and province, the payment method, one block per
/// Order with its money, and the Checkout total. Every number comes from CheckoutQuote, re-quoted on each province
/// change; CheckoutService re-reads the cart and stores the same numbers in one transaction. GCash and Card show
/// the simulated payment first. Closes with OK and <see cref="PlacedOrders"/> set when the orders were placed, or
/// Retry when the order was refused (Blocked or Short), so CartForm reloads.
/// </summary>
public partial class CheckoutForm : Form
{
    private readonly User _buyer;
    private readonly CheckoutService _checkout;
    private readonly IReadOnlyList<CartLine> _lines;
    private readonly List<(Label ShippingCaption, Label Shipping, Label OrderTotal)> _moneyLabels = [];
    private CheckoutQuote _quote;

    /// <param name="lines">The cart lines from CartForm's fresh reload (US04-S5 Data: the same load as US04-D1).</param>
    public CheckoutForm(User buyer, AppConfig config, IReadOnlyList<CartLine> lines)
    {
        InitializeComponent();
        _buyer = buyer;
        _checkout = new CheckoutService(config.ConnectionString);
        _lines = lines;
        _quote = CheckoutQuote.For(lines, null);

        Theme.StyleSurface(this);
        Theme.StyleSurface(pnlScroll);
        Theme.StyleTitle(lblTitle);
        Theme.StyleHelp(lblProvinceHelp);
        Theme.StyleMuted(lblPaymentNote);
        Theme.StyleHeading(lblCheckoutTotal);
        Theme.StyleMuted(lblTotalHelp);
        Theme.StylePrimary(btnPlaceOrder);
        Theme.StyleSecondary(btnBack);
        lblAddressError.Text = "";

        lblProvinceHelp.Text = InputChecks.ProvinceHelp;
        lblTotalHelp.Text = InputChecks.PickProvinceForTotals;
        cboProvince.Items.Add(InputChecks.ProvincePlaceholder);
        cboProvince.Items.AddRange(Regions.Provinces.Order(StringComparer.InvariantCulture).ToArray<object>());
        cboProvince.SelectedIndex = 0;
        ShowPaymentNote();
        BuildOrderBlocks();
        Requote();
        ActiveControl = txtAddress;
    }

    /// <summary>The stored orders, once the form has closed with OK.</summary>
    public PlaceOrderResult.Placed? PlacedOrders { get; private set; }

    private string? Province => cboProvince.SelectedIndex > 0 ? (string)cboProvince.SelectedItem! : null;

    private PaymentMethod Method =>
        rdoGCash.Checked ? PaymentMethod.GCash : rdoCard.Checked ? PaymentMethod.Card : PaymentMethod.COD;

    // One bordered block per Order, in cart order: heading, item lines, Item subtotal, Shipping and Order total.
    // Built after the form has scaled, so spacing is converted to device pixels here.
    private void BuildOrderBlocks()
    {
        layoutOrders.SuspendLayout();
        var count = _quote.Orders.Count;
        for (var i = 0; i < count; i++)
        {
            var order = _quote.Orders[i];
            var block = new TableLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                BorderStyle = BorderStyle.FixedSingle,
                ColumnCount = 3,
                Padding = new Padding(Px(Theme.Space3)),
                Margin = new Padding(0, 0, 0, Px(Theme.Space3)),
                AccessibleName = InputChecks.OrderHeading(i + 1, count, order.BrandName),
            };
            block.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            block.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            block.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

            var heading = Cell(InputChecks.OrderHeading(i + 1, count, order.BrandName));
            Theme.StyleHeading(heading);
            heading.Margin = new Padding(0, 0, 0, Px(Theme.Space2));
            block.Controls.Add(heading, 0, 0);
            block.SetColumnSpan(heading, 3);

            var row = 1;
            foreach (var line in order.Lines)
            {
                block.Controls.Add(Cell(line.ProductName), 0, row);
                block.Controls.Add(Cell($"{line.Quantity} × {Theme.Money(line.UnitPrice)}", right: true), 1, row);
                block.Controls.Add(Cell(Theme.Money(line.UnitPrice * line.Quantity), right: true), 2, row);
                row++;
            }

            AddMoneyRow(block, row++, "Item subtotal", Theme.Money(order.ItemSubtotal), top: Px(Theme.Space2));
            var shipping = AddMoneyRow(block, row++, InputChecks.ShippingCaption(null), "—");
            var total = AddMoneyRow(block, row, "Order total", "—", bold: true);
            _moneyLabels.Add((shipping.Caption, shipping.Amount, total.Amount));

            layoutOrders.Controls.Add(block, 0, i);
        }
        layoutOrders.ResumeLayout();
    }

    private (Label Caption, Label Amount) AddMoneyRow(TableLayoutPanel block, int row, string caption, string amount,
                                                      int top = 0, bool bold = false)
    {
        var name = Cell(caption);
        var value = Cell(amount, right: true);
        name.Margin = value.Margin = new Padding(0, top, 0, Px(Theme.Space1));
        if (bold)
            name.Font = value.Font = Theme.BodyBold;
        block.Controls.Add(name, 0, row);
        block.SetColumnSpan(name, 2);
        block.Controls.Add(value, 2, row);
        return (name, value);
    }

    private Label Cell(string text, bool right = false) => new()
    {
        AutoSize = true,
        Text = text,
        UseMnemonic = false,
        Anchor = right ? AnchorStyles.Right : AnchorStyles.Left,
        Margin = new Padding(right ? Px(Theme.Space3) : 0, 0, 0, Px(Theme.Space1)),
    };

    private int Px(int logical) => LogicalToDeviceUnits(logical);

    // US04-P2: pure and instant. Each Order's Shipping caption names its zone (FR-36).
    // "Pick a province" again blanks the totals, puts back the plain "Shipping" caption and disables [Place Order].
    private void Requote()
    {
        _quote = CheckoutQuote.For(_lines, Province);
        for (var i = 0; i < _quote.Orders.Count && i < _moneyLabels.Count; i++)
        {
            var order = _quote.Orders[i];
            var money = order.Money;
            _moneyLabels[i].ShippingCaption.Text = InputChecks.ShippingCaption(order.Zone);
            _moneyLabels[i].Shipping.Text = Theme.MoneyOrDash(money?.ShippingFee);
            _moneyLabels[i].OrderTotal.Text = Theme.MoneyOrDash(money?.OrderTotal);
        }
        lblCheckoutTotal.Text = InputChecks.CheckoutTotalLine(_quote.CheckoutTotal);
        lblTotalHelp.Visible = _quote.CheckoutTotal is null;
        Theme.ShowDisabledReason(btnPlaceOrder, lblPlaceOrderNote, _quote.CanPlace ? null : InputChecks.PickProvinceFirst);
    }

    private void cboProvince_SelectedIndexChanged(object? sender, EventArgs e) => Requote();

    private void Payment_CheckedChanged(object? sender, EventArgs e) => ShowPaymentNote();

    private void ShowPaymentNote() =>
        lblPaymentNote.Text = Method == PaymentMethod.COD ? InputChecks.CodNote : InputChecks.SimulatedPaymentNote;

    private void txtAddress_TextChanged(object? sender, EventArgs e) =>
        Theme.ShowFieldError(lblAddressError, txtAddress, null);

    // US04-D4 → D5 → O1 → P3 → D6.
    private void btnPlaceOrder_Click(object? sender, EventArgs e)
    {
        var addressError = InputChecks.Text(txtAddress.Text, FieldLimits.ShipAddress, InputChecks.EnterStreetAddress);
        if (addressError is not null)
        {
            Theme.ShowFieldError(lblAddressError, txtAddress, addressError);
            txtAddress.Focus();
            return;
        }
        if (!_quote.CanPlace || Province is not { } province)
            return;

        var method = Method;
        if (method != PaymentMethod.COD && !ConfirmPayment(method))
            return;

        // US04-P3: one click places one Checkout.
        btnPlaceOrder.Enabled = false;
        UseWaitCursor = true;
        PlaceOrderResult result;
        try
        {
            result = _checkout.PlaceOrder(_buyer.UserId, txtAddress.Text, province, method, DateTime.Now);
        }
        // A SQL fault, a pool timeout or a cart emptied in another window: nothing was saved (US04-P3 "On failure").
        catch (Exception ex) when (ex is SqlException or InvalidOperationException)
        {
            ShowPlaceFailed(method);
            Requote();
            return;
        }
        finally
        {
            UseWaitCursor = false;
        }

        switch (result)
        {
            case PlaceOrderResult.Placed placed:
                ShowOrdersPlaced(placed);
                PlacedOrders = placed;
                DialogResult = DialogResult.OK;
                break;
            case PlaceOrderResult.Blocked blocked:
                ShowNotPlaced(InputChecks.NoLongerAvailable(blocked.ProductNames), method);
                DialogResult = DialogResult.Retry;
                break;
            case PlaceOrderResult.Short shortBy:
                ShowNotPlaced(InputChecks.OnlyLeftAtCheckout(shortBy.Left, shortBy.ProductName), method);
                DialogResult = DialogResult.Retry;
                break;
        }
    }

    // --- Dialogs (design §8, ui-guidelines 11.4) ---

    // US04-O1: [Confirm payment] is the default; anything else (Cancel, Esc, the close box) saves nothing.
    private bool ConfirmPayment(PaymentMethod method)
    {
        var cancel = new TaskDialogButton("Cancel");
        var confirm = new TaskDialogButton("Confirm payment");
        var page = new TaskDialogPage
        {
            Caption = InputChecks.PaymentTitle(method),
            Heading = InputChecks.PayFor(_quote.CheckoutTotal!.Value, _quote.Orders.Count),
            Text = InputChecks.DemoNoMoney,
            Buttons = { cancel, confirm },
            DefaultButton = confirm,
            AllowCancel = true,
        };
        return TaskDialog.ShowDialog(this, page) == confirm;
    }

    // US04-O2: every way of closing it continues to My Orders, because the orders are saved.
    private void ShowOrdersPlaced(PlaceOrderResult.Placed placed)
    {
        var lines = placed.Orders.Select(o => InputChecks.PlacedLine(o.OrderId, o.BrandName, o.OrderTotal, o.Payment));
        TaskDialog.ShowDialog(this, new TaskDialogPage
        {
            Caption = InputChecks.OrdersPlaced,
            Heading = InputChecks.CheckoutMade(placed.Orders.Count),
            Text = string.Join("\n", lines) + "\n\n" + InputChecks.CheckoutTotalLine(placed.CheckoutTotal) + "\n\n" +
                   InputChecks.EachBrandShips,
            Buttons = { new TaskDialogButton("View my orders") },
            AllowCancel = true,
        });
    }

    // US04-O3: nothing was saved; [Back to cart] (or any close) returns to the reloaded cart.
    private void ShowNotPlaced(string reason, PaymentMethod method) =>
        TaskDialog.ShowDialog(this, new TaskDialogPage
        {
            Caption = InputChecks.NotPlaced,
            Heading = reason,
            Text = method == PaymentMethod.COD ? null : InputChecks.NoPaymentTaken,
            Buttons = { new TaskDialogButton("Back to cart") },
            AllowCancel = true,
        });

    // US04-P3 on failure: the Buyer stays on Checkout with every entry kept.
    private void ShowPlaceFailed(PaymentMethod method) =>
        TaskDialog.ShowDialog(this, new TaskDialogPage
        {
            Caption = Text,
            Heading = InputChecks.PlaceOrderFailed,
            Text = method == PaymentMethod.COD ? null : InputChecks.NoPaymentTaken,
            Icon = TaskDialogIcon.Error,
            Buttons = { TaskDialogButton.Close },
            AllowCancel = true,
        });
}
