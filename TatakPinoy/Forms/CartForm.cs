using System.Globalization;
using Microsoft.Data.SqlClient;
using TatakPinoy.Data;
using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.Forms;

/// <summary>
/// The Buyer's cart (US04-S1 to S4, P1; FR-17): lines grouped by brand with live totals, quantity edits
/// checked at once and saved, [Remove], and Unavailable or over-stock lines named in a red note (SRS
/// Section 5 "Product visibility"). Every rule comes from CartRules; the database re-checks the stock when a
/// quantity is saved. Raises <see cref="CartChanged"/> so the header's [Cart (n)] follows live. [Checkout]
/// (US04-S2, S4) is disabled while a line is blocked, re-reads the cart and opens CheckoutForm; when the orders
/// are placed the cart closes with OK and <see cref="PlacedOrders"/> set.
/// </summary>
public partial class CartForm : Form
{
    private readonly User _buyer;
    private readonly AppConfig _config;
    private readonly CartItemRepository _cart;
    private CartSummary _summary = new([], 0m, 0, null);
    private bool _loaded;
    private bool _binding;
    private int? _errorItemId;
    private string? _quantityError;

    public CartForm(User buyer, AppConfig config)
    {
        InitializeComponent();
        _buyer = buyer;
        _config = config;
        _cart = new CartItemRepository(config.ConnectionString);

        Theme.StyleSurface(this);
        Theme.StyleTitle(lblTitle);
        Theme.StyleGrid(dgvCart);
        // The cart is the one grid with an editable column and a row header, for the error icon (Section 8).
        dgvCart.ReadOnly = false;
        dgvCart.RowHeadersVisible = true;
        dgvCart.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
        // Wide enough for the current-row arrow and the error icon side by side.
        dgvCart.RowHeadersWidth = dgvCart.LogicalToDeviceUnits(48);
        dgvCart.EditMode = DataGridViewEditMode.EditOnKeystrokeOrF2;
        Theme.StyleHeading(lblEmpty);
        lblEmpty.Text = InputChecks.CartEmpty;
        Theme.StylePrimary(btnBrowse);
        lblItems.Font = Theme.BodyBold;
        lblShipping.Text = InputChecks.ShippingAtCheckout;
        Theme.StyleMuted(lblShipping);
        Theme.StyleSecondary(btnRemove);
        Theme.StyleSecondary(btnContinue);
        Theme.StylePrimary(btnCheckout);
        lblQtyError.Text = lblBlockedNote.Text = lblStatus.Text = "";
    }

    /// <summary>Raised after a quantity change or removal was saved, and after Checkout emptied the cart.</summary>
    public event EventHandler? CartChanged;

    /// <summary>The orders Checkout placed, once the cart has closed with OK (US04-X1); otherwise null.</summary>
    public PlaceOrderResult.Placed? PlacedOrders { get; private set; }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Reload();
    }

    private CartLine? SelectedLine =>
        dgvCart.SelectedRows.Count == 1 ? dgvCart.SelectedRows[0].Tag as CartLine : null;

    /// <summary>
    /// US04-D1: reads the cart and shows it, keeping <paramref name="selectItemId"/> (or the selected line)
    /// selected, else the row at <paramref name="fallbackIndex"/>. A failure keeps the last rows and returns false.
    /// </summary>
    private bool Reload(int? selectItemId = null, int? fallbackIndex = null)
    {
        var keep = selectItemId ?? SelectedLine?.CartItemId;
        var index = fallbackIndex ?? dgvCart.CurrentCell?.RowIndex ?? 0;
        var read = false;
        try
        {
            _summary = CartRules.Summarize(_cart.ListForBuyer(_buyer.UserId));
            _loaded = read = true;
        }
        catch (SqlException)
        {
            // A save failure already said so; otherwise say the cart couldn't be read.
            if (lblStatus.Text.Length == 0)
                Theme.ShowStatus(lblStatus, InputChecks.CartLoadFailed, failed: true);
        }
        Bind(keep, index);
        return read;
    }

    // Shows _summary: rows, totals, the note and the quantity error, or the empty state.
    private void Bind(int? keepItemId, int fallbackIndex)
    {
        _binding = true;
        dgvCart.SuspendLayout();
        dgvCart.Rows.Clear();
        foreach (var line in _summary.Lines)
            AddRow(line);

        var row = dgvCart.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => ((CartLine)r.Tag!).CartItemId == keepItemId)
                  ?? (dgvCart.Rows.Count > 0 ? dgvCart.Rows[Math.Clamp(fallbackIndex, 0, dgvCart.Rows.Count - 1)] : null);
        dgvCart.ClearSelection();
        if (row is not null)
        {
            dgvCart.CurrentCell = row.Cells[colProduct.Index];
            row.Selected = true;
        }
        dgvCart.ResumeLayout();
        _binding = false;

        var empty = _loaded && _summary.Lines.Count == 0;
        layoutEmpty.Visible = empty;
        dgvCart.Visible = !empty;
        flowUnder.Visible = !empty;
        btnRemove.Visible = !empty;
        // The empty state has one way out: [Browse products], which Esc also triggers.
        btnContinue.Visible = !empty;
        btnCheckout.Visible = !empty;
        CancelButton = empty ? btnBrowse : btnContinue;
        AcceptButton = empty ? btnBrowse : btnCheckout;
        if (empty)
        {
            layoutEmpty.BringToFront();
            btnBrowse.Focus();
        }

        lblItems.Visible = lblShipping.Visible = _loaded;
        lblItems.Text = $"Items: {Theme.Money(_summary.ItemsTotal)}";
        // US04-S4: [Checkout] is disabled while a line is blocked, with the red note naming those lines beside it
        // (ui-guidelines 11.2: the one disabled reason shown in Error red).
        Theme.ShowDisabledReason(btnCheckout, lblBlockedNote, _summary.BlockedNote);
        if (_summary.BlockedNote is { } note)
            Theme.ShowStatus(lblBlockedNote, note, failed: true);
        if (!_loaded || _summary.Lines.Count == 0)
            btnCheckout.Enabled = false;
        Theme.ShowStatus(lblQtyError, _quantityError ?? "", failed: true);
        btnRemove.Enabled = SelectedLine is not null;
    }

    private void AddRow(CartLine line)
    {
        var unavailable = CartRules.StateOf(line) == CartLineState.Unavailable;
        var index = dgvCart.Rows.Add(line.ProductName, line.BrandName, Theme.Money(line.UnitPrice),
            unavailable ? "Unavailable" : line.Quantity.ToString(CultureInfo.InvariantCulture),
            CartRules.StockMark(line) ?? "", Theme.MoneyOrDash(CartRules.LineTotal(line)));
        var row = dgvCart.Rows[index];
        row.Tag = line;
        if (unavailable)
        {
            Theme.StyleUnavailableRow(row);
            row.Cells[colQuantity.Index].ReadOnly = true;
        }
        else
        {
            Theme.TintCell(row.Cells[colNote.Index], Theme.Error);
        }
        if (line.CartItemId == _errorItemId)
            row.ErrorText = _quantityError ?? "";
    }

    // US04-D2: a committed quantity below 1 is refused here; the stock limit is the database's at the moment
    // of saving (SetQuantity's guarded UPDATE), so a restock since the cart opened is honoured. A refusal saves
    // nothing; the reload puts the stored value back. Checked here rather than in CellValidating: CancelEdit
    // inside CellValidating doesn't stop the grid committing the value it already captured.
    // The rebind is deferred: rebinding rows inside a cell event throws the reentrant SetCurrentCellAddressCore.
    private void dgvCart_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
    {
        if (_binding || e.RowIndex < 0 || e.ColumnIndex != colQuantity.Index)
            return;
        var row = dgvCart.Rows[e.RowIndex];
        if (row.Tag is not CartLine { IsListed: true } line)
            return;

        var text = Convert.ToString(row.Cells[e.ColumnIndex].Value, CultureInfo.InvariantCulture)?.Trim() ?? "";
        int? quantity = int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var q) ? q : null;
        if (quantity == line.Quantity)
            return;

        ClearMessages();
        var refusal = quantity is >= 1 ? null : CartRules.CheckQuantity(quantity, line.Stock, line.ProductName);
        if (refusal is null)
        {
            try
            {
                switch (_cart.SetQuantity(_buyer.UserId, line.CartItemId, quantity!.Value))
                {
                    case CartChangeResult.Saved:
                        CartChanged?.Invoke(this, EventArgs.Empty);
                        break;
                    case CartChangeResult.Short shortBy:
                        refusal = CartRules.CheckQuantity(quantity, shortBy.Left, line.ProductName);
                        break;
                    // Unavailable or Gone: the reload shows the line as it is now.
                }
            }
            catch (SqlException)
            {
                Theme.ShowStatus(lblStatus, InputChecks.CartUpdateFailed, failed: true);
                Defer(() => Bind(line.CartItemId, e.RowIndex));
                return;
            }
        }
        if (refusal is null)
        {
            // Keep whichever row the Buyer clicked to commit the edit.
            Defer(() => Reload());
            return;
        }
        (_errorItemId, _quantityError) = (line.CartItemId, refusal);
        Defer(() => Reload(line.CartItemId));
    }

    // US04-P1: no confirmation; the totals, the note and the header follow.
    private void btnRemove_Click(object? sender, EventArgs e)
    {
        if (SelectedLine is not { } line)
            return;
        var index = dgvCart.SelectedRows[0].Index;
        ClearMessages();
        try
        {
            _cart.Remove(_buyer.UserId, line.CartItemId);
        }
        catch (SqlException)
        {
            Theme.ShowStatus(lblStatus, InputChecks.CartUpdateFailed, failed: true);
            Bind(line.CartItemId, index);
            return;
        }
        CartChanged?.Invoke(this, EventArgs.Empty);
        Reload(fallbackIndex: index);
    }

    // US04-S2 → S5: commit a typed quantity, read the cart again, and open Checkout only if the fresh cart is
    // still clean. Otherwise the reloaded rows and the note show why, and the cart stays open.
    private void btnCheckout_Click(object? sender, EventArgs e)
    {
        // A new action: an earlier refusal or failure no longer applies. Then the typed quantity, if any, is
        // committed through dgvCart_CellValueChanged, which sets a fresh error or failure if it is refused.
        ClearMessages();
        dgvCart.EndEdit();
        // lblStatus only ever shows a failure here (a quantity that couldn't be saved, or an unreadable cart).
        if (!Reload() || _summary.Lines.Count == 0 || _summary.BlockedNote is not null || _quantityError is not null
            || lblStatus.Text.Length > 0)
            return;

        DialogResult result;
        PlaceOrderResult.Placed? placed;
        using (var checkout = new CheckoutForm(_buyer, _config, _summary.Lines))
        {
            result = checkout.ShowDialog(this);
            placed = checkout.PlacedOrders;
        }
        if (result == DialogResult.OK && placed is not null)
        {
            PlacedOrders = placed;
            CartChanged?.Invoke(this, EventArgs.Empty);
            DialogResult = DialogResult.OK;
            return;
        }
        // Retry ("Your order wasn't placed") or Cancel (Back to cart, Esc, the close box): show the cart as stored.
        ClearMessages();
        Reload();
    }

    // Any new action clears the last outcome and the last quantity error.
    private void ClearMessages()
    {
        lblStatus.Text = "";
        (_errorItemId, _quantityError) = (null, null);
        foreach (DataGridViewRow r in dgvCart.Rows)
            r.ErrorText = "";
        lblQtyError.Text = "";
    }

    private void Defer(Action action)
    {
        if (!IsHandleCreated || IsDisposed)
            return;
        BeginInvoke(() =>
        {
            if (!IsDisposed)
                action();
        });
    }

    // Esc while typing a quantity cancels that edit only. Without this, Esc reaches the form's CancelButton
    // first: the cart closes and the close commits the half-typed value.
    protected override bool ProcessDialogKey(Keys keyData)
    {
        if (keyData == Keys.Escape && dgvCart.IsCurrentCellInEditMode)
        {
            dgvCart.CancelEdit();
            dgvCart.EndEdit();
            return true;
        }
        return base.ProcessDialogKey(keyData);
    }

    private void dgvCart_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 && e.ColumnIndex == colQuantity.Index && !dgvCart.Rows[e.RowIndex].Cells[e.ColumnIndex].ReadOnly)
            dgvCart.BeginEdit(selectAll: true);
    }

    private void dgvCart_SelectionChanged(object? sender, EventArgs e)
    {
        if (!_binding)
            btnRemove.Enabled = SelectedLine is not null;
    }

    // The Quantity column holds text, so nothing should fail to parse; never show the stock error dialog.
    private void dgvCart_DataError(object? sender, DataGridViewDataErrorEventArgs e) => e.ThrowException = false;
}
