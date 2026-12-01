namespace TatakPinoy.Forms;

partial class OrdersTab
{
    /// <summary>Required designer variable.</summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>Clean up any resources being used.</summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Component Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        DataGridViewCellStyle totalStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle qtyStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle priceStyle = new DataGridViewCellStyle();
        lblStatus = new Label();
        layoutEmpty = new TableLayoutPanel();
        lblEmpty = new Label();
        lblEmptyHelp = new Label();
        layoutMaster = new TableLayoutPanel();
        dgvOrders = new DataGridView();
        colOrder = new DataGridViewTextBoxColumn();
        colPlaced = new DataGridViewTextBoxColumn();
        colBuyer = new DataGridViewTextBoxColumn();
        colStatus = new DataGridViewTextBoxColumn();
        colPayment = new DataGridViewTextBoxColumn();
        colTotal = new DataGridViewTextBoxColumn();
        layoutDetail = new TableLayoutPanel();
        lblDetailHeading = new Label();
        lblBuyerCaption = new Label();
        lblBuyer = new Label();
        lblShipToCaption = new Label();
        lblShipTo = new Label();
        lblPaymentCaption = new Label();
        lblPayment = new Label();
        lblSubtotalCaption = new Label();
        lblSubtotal = new Label();
        lblShippingCaption = new Label();
        lblShipping = new Label();
        lblTotalCaption = new Label();
        lblTotal = new Label();
        lblItemsCaption = new Label();
        dgvItems = new DataGridView();
        colItemProduct = new DataGridViewTextBoxColumn();
        colItemQty = new DataGridViewTextBoxColumn();
        colItemPrice = new DataGridViewTextBoxColumn();
        lblHistoryCaption = new Label();
        dgvHistory = new DataGridView();
        colHistoryStatus = new DataGridViewTextBoxColumn();
        colHistoryTime = new DataGridViewTextBoxColumn();
        flowNext = new FlowLayoutPanel();
        btnNextStatus = new Button();
        lblNextNote = new Label();
        layoutEmpty.SuspendLayout();
        layoutMaster.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
        layoutDetail.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvHistory).BeginInit();
        flowNext.SuspendLayout();
        SuspendLayout();
        //
        // lblStatus
        //
        lblStatus.AutoSize = false;
        lblStatus.Dock = DockStyle.Top;
        lblStatus.Margin = new Padding(0);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(1000, 28);
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        lblStatus.UseMnemonic = false;
        //
        // layoutEmpty
        //
        layoutEmpty.ColumnCount = 1;
        layoutEmpty.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layoutEmpty.Controls.Add(lblEmpty, 0, 1);
        layoutEmpty.Controls.Add(lblEmptyHelp, 0, 2);
        layoutEmpty.Dock = DockStyle.Fill;
        layoutEmpty.Name = "layoutEmpty";
        layoutEmpty.RowCount = 4;
        layoutEmpty.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        layoutEmpty.RowStyles.Add(new RowStyle());
        layoutEmpty.RowStyles.Add(new RowStyle());
        layoutEmpty.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        layoutEmpty.TabIndex = 1;
        layoutEmpty.Visible = false;
        //
        // lblEmpty
        //
        lblEmpty.Anchor = AnchorStyles.None;
        lblEmpty.AutoSize = true;
        lblEmpty.Margin = new Padding(0, 0, 0, 8);
        lblEmpty.Name = "lblEmpty";
        //
        // lblEmptyHelp
        //
        lblEmptyHelp.Anchor = AnchorStyles.None;
        lblEmptyHelp.AutoSize = true;
        lblEmptyHelp.Margin = new Padding(0);
        lblEmptyHelp.Name = "lblEmptyHelp";
        //
        // layoutMaster: the Brand's orders on the left (55%), the selected order on the right (ui-guidelines 7.1).
        //
        layoutMaster.ColumnCount = 2;
        layoutMaster.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
        layoutMaster.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
        layoutMaster.Controls.Add(dgvOrders, 0, 0);
        layoutMaster.Controls.Add(layoutDetail, 1, 0);
        layoutMaster.Dock = DockStyle.Fill;
        layoutMaster.Margin = new Padding(0);
        layoutMaster.Name = "layoutMaster";
        layoutMaster.RowCount = 1;
        layoutMaster.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layoutMaster.TabIndex = 0;
        //
        // dgvOrders
        //
        dgvOrders.AccessibleName = "Orders";
        dgvOrders.Columns.AddRange(new DataGridViewColumn[] { colOrder, colPlaced, colBuyer, colStatus, colPayment, colTotal });
        dgvOrders.Dock = DockStyle.Fill;
        dgvOrders.Margin = new Padding(0, 0, 24, 0);
        dgvOrders.Name = "dgvOrders";
        dgvOrders.TabIndex = 0;
        dgvOrders.SelectionChanged += dgvOrders_SelectionChanged;
        //
        // colOrder
        //
        colOrder.FillWeight = 12F;
        colOrder.HeaderText = "Order #";
        colOrder.Name = "colOrder";
        colOrder.ReadOnly = true;
        colOrder.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // colPlaced
        //
        colPlaced.FillWeight = 22F;
        colPlaced.HeaderText = "Placed";
        colPlaced.Name = "colPlaced";
        colPlaced.ReadOnly = true;
        colPlaced.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // colBuyer
        //
        colBuyer.FillWeight = 24F;
        colBuyer.HeaderText = "Buyer";
        colBuyer.Name = "colBuyer";
        colBuyer.ReadOnly = true;
        colBuyer.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // colStatus
        //
        colStatus.FillWeight = 14F;
        colStatus.HeaderText = "Status";
        colStatus.Name = "colStatus";
        colStatus.ReadOnly = true;
        colStatus.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // colPayment
        //
        colPayment.FillWeight = 12F;
        colPayment.HeaderText = "Payment";
        colPayment.Name = "colPayment";
        colPayment.ReadOnly = true;
        colPayment.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // colTotal
        //
        totalStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        colTotal.DefaultCellStyle = totalStyle;
        colTotal.FillWeight = 16F;
        colTotal.HeaderText = "Order total";
        colTotal.Name = "colTotal";
        colTotal.ReadOnly = true;
        colTotal.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // layoutDetail: the order's heading, buyer, ship-to, payment and money, its items and history (the grids
        // share the spare height), then the next-status button with its note beside it.
        //
        layoutDetail.ColumnCount = 2;
        layoutDetail.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 128F));
        layoutDetail.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layoutDetail.Controls.Add(lblDetailHeading, 0, 0);
        layoutDetail.Controls.Add(lblBuyerCaption, 0, 1);
        layoutDetail.Controls.Add(lblBuyer, 1, 1);
        layoutDetail.Controls.Add(lblShipToCaption, 0, 2);
        layoutDetail.Controls.Add(lblShipTo, 1, 2);
        layoutDetail.Controls.Add(lblPaymentCaption, 0, 3);
        layoutDetail.Controls.Add(lblPayment, 1, 3);
        layoutDetail.Controls.Add(lblSubtotalCaption, 0, 4);
        layoutDetail.Controls.Add(lblSubtotal, 1, 4);
        layoutDetail.Controls.Add(lblShippingCaption, 0, 5);
        layoutDetail.Controls.Add(lblShipping, 1, 5);
        layoutDetail.Controls.Add(lblTotalCaption, 0, 6);
        layoutDetail.Controls.Add(lblTotal, 1, 6);
        layoutDetail.Controls.Add(lblItemsCaption, 0, 7);
        layoutDetail.Controls.Add(dgvItems, 0, 8);
        layoutDetail.Controls.Add(lblHistoryCaption, 0, 9);
        layoutDetail.Controls.Add(dgvHistory, 0, 10);
        layoutDetail.Controls.Add(flowNext, 0, 11);
        layoutDetail.Dock = DockStyle.Fill;
        layoutDetail.Margin = new Padding(0);
        layoutDetail.Name = "layoutDetail";
        layoutDetail.RowCount = 12;
        layoutDetail.RowStyles.Add(new RowStyle());
        layoutDetail.RowStyles.Add(new RowStyle());
        layoutDetail.RowStyles.Add(new RowStyle());
        layoutDetail.RowStyles.Add(new RowStyle());
        layoutDetail.RowStyles.Add(new RowStyle());
        layoutDetail.RowStyles.Add(new RowStyle());
        layoutDetail.RowStyles.Add(new RowStyle());
        layoutDetail.RowStyles.Add(new RowStyle());
        layoutDetail.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        layoutDetail.RowStyles.Add(new RowStyle());
        layoutDetail.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        layoutDetail.RowStyles.Add(new RowStyle());
        layoutDetail.SetColumnSpan(lblDetailHeading, 2);
        layoutDetail.SetColumnSpan(lblItemsCaption, 2);
        layoutDetail.SetColumnSpan(dgvItems, 2);
        layoutDetail.SetColumnSpan(lblHistoryCaption, 2);
        layoutDetail.SetColumnSpan(dgvHistory, 2);
        layoutDetail.SetColumnSpan(flowNext, 2);
        layoutDetail.TabIndex = 1;
        //
        // lblDetailHeading
        //
        lblDetailHeading.AutoSize = true;
        lblDetailHeading.Margin = new Padding(0, 0, 0, 8);
        lblDetailHeading.Name = "lblDetailHeading";
        lblDetailHeading.UseMnemonic = false;
        //
        // lblBuyerCaption
        //
        lblBuyerCaption.AutoSize = true;
        lblBuyerCaption.Margin = new Padding(0, 0, 8, 4);
        lblBuyerCaption.Name = "lblBuyerCaption";
        lblBuyerCaption.Text = "Buyer";
        //
        // lblBuyer
        //
        lblBuyer.AutoSize = true;
        lblBuyer.Margin = new Padding(0, 0, 0, 4);
        lblBuyer.Name = "lblBuyer";
        lblBuyer.UseMnemonic = false;
        //
        // lblShipToCaption
        //
        lblShipToCaption.AutoSize = true;
        lblShipToCaption.Margin = new Padding(0, 0, 8, 4);
        lblShipToCaption.Name = "lblShipToCaption";
        lblShipToCaption.Text = "Ship to";
        //
        // lblShipTo
        //
        lblShipTo.AutoSize = true;
        lblShipTo.Margin = new Padding(0, 0, 0, 4);
        lblShipTo.MaximumSize = new Size(360, 0);
        lblShipTo.Name = "lblShipTo";
        lblShipTo.UseMnemonic = false;
        //
        // lblPaymentCaption
        //
        lblPaymentCaption.AutoSize = true;
        lblPaymentCaption.Margin = new Padding(0, 0, 8, 4);
        lblPaymentCaption.Name = "lblPaymentCaption";
        lblPaymentCaption.Text = "Payment";
        //
        // lblPayment
        //
        lblPayment.AutoSize = true;
        lblPayment.Margin = new Padding(0, 0, 0, 4);
        lblPayment.Name = "lblPayment";
        //
        // lblSubtotalCaption
        //
        lblSubtotalCaption.AutoSize = true;
        lblSubtotalCaption.Margin = new Padding(0, 0, 8, 4);
        lblSubtotalCaption.Name = "lblSubtotalCaption";
        lblSubtotalCaption.Text = "Item subtotal";
        //
        // lblSubtotal
        //
        lblSubtotal.AutoSize = true;
        lblSubtotal.Margin = new Padding(0, 0, 0, 4);
        lblSubtotal.Name = "lblSubtotal";
        //
        // lblShippingCaption
        //
        lblShippingCaption.AutoSize = true;
        lblShippingCaption.Margin = new Padding(0, 0, 8, 4);
        lblShippingCaption.Name = "lblShippingCaption";
        lblShippingCaption.Text = "Shipping fee";
        //
        // lblShipping
        //
        lblShipping.AutoSize = true;
        lblShipping.Margin = new Padding(0, 0, 0, 4);
        lblShipping.Name = "lblShipping";
        //
        // lblTotalCaption
        //
        lblTotalCaption.AutoSize = true;
        lblTotalCaption.Margin = new Padding(0, 0, 8, 8);
        lblTotalCaption.Name = "lblTotalCaption";
        lblTotalCaption.Text = "Order total";
        //
        // lblTotal
        //
        lblTotal.AutoSize = true;
        lblTotal.Margin = new Padding(0, 0, 0, 8);
        lblTotal.Name = "lblTotal";
        //
        // lblItemsCaption
        //
        lblItemsCaption.AutoSize = true;
        lblItemsCaption.Margin = new Padding(0, 0, 0, 4);
        lblItemsCaption.Name = "lblItemsCaption";
        lblItemsCaption.Text = "Items";
        //
        // dgvItems
        //
        dgvItems.AccessibleName = "Items";
        dgvItems.Columns.AddRange(new DataGridViewColumn[] { colItemProduct, colItemQty, colItemPrice });
        dgvItems.Dock = DockStyle.Fill;
        dgvItems.Margin = new Padding(0, 0, 0, 8);
        dgvItems.MinimumSize = new Size(0, 80);
        dgvItems.Name = "dgvItems";
        dgvItems.TabIndex = 0;
        //
        // colItemProduct
        //
        colItemProduct.FillWeight = 60F;
        colItemProduct.HeaderText = "Product";
        colItemProduct.Name = "colItemProduct";
        colItemProduct.ReadOnly = true;
        colItemProduct.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // colItemQty
        //
        qtyStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        colItemQty.DefaultCellStyle = qtyStyle;
        colItemQty.FillWeight = 15F;
        colItemQty.HeaderText = "Qty";
        colItemQty.Name = "colItemQty";
        colItemQty.ReadOnly = true;
        colItemQty.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // colItemPrice
        //
        priceStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        colItemPrice.DefaultCellStyle = priceStyle;
        colItemPrice.FillWeight = 25F;
        colItemPrice.HeaderText = "Unit price";
        colItemPrice.Name = "colItemPrice";
        colItemPrice.ReadOnly = true;
        colItemPrice.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // lblHistoryCaption
        //
        lblHistoryCaption.AutoSize = true;
        lblHistoryCaption.Margin = new Padding(0, 0, 0, 4);
        lblHistoryCaption.Name = "lblHistoryCaption";
        lblHistoryCaption.Text = "Status history";
        //
        // dgvHistory
        //
        dgvHistory.AccessibleName = "Status history";
        dgvHistory.Columns.AddRange(new DataGridViewColumn[] { colHistoryStatus, colHistoryTime });
        dgvHistory.Dock = DockStyle.Fill;
        dgvHistory.Margin = new Padding(0, 0, 0, 8);
        dgvHistory.MinimumSize = new Size(0, 80);
        dgvHistory.Name = "dgvHistory";
        dgvHistory.TabIndex = 1;
        //
        // colHistoryStatus
        //
        colHistoryStatus.FillWeight = 50F;
        colHistoryStatus.HeaderText = "Status";
        colHistoryStatus.Name = "colHistoryStatus";
        colHistoryStatus.ReadOnly = true;
        colHistoryStatus.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // colHistoryTime
        //
        colHistoryTime.FillWeight = 50F;
        colHistoryTime.HeaderText = "Date and time";
        colHistoryTime.Name = "colHistoryTime";
        colHistoryTime.ReadOnly = true;
        colHistoryTime.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // flowNext: the one primary, with the reason it can't advance beside it.
        //
        flowNext.AutoSize = true;
        flowNext.Controls.Add(btnNextStatus);
        flowNext.Controls.Add(lblNextNote);
        flowNext.Dock = DockStyle.Fill;
        flowNext.Margin = new Padding(0, 0, 0, 8);
        flowNext.Name = "flowNext";
        flowNext.TabIndex = 2;
        flowNext.WrapContents = false;
        //
        // btnNextStatus
        //
        btnNextStatus.Anchor = AnchorStyles.Left;
        btnNextStatus.Margin = new Padding(0);
        btnNextStatus.Name = "btnNextStatus";
        btnNextStatus.TabIndex = 0;
        btnNextStatus.Text = "Next status";
        btnNextStatus.Click += btnNextStatus_Click;
        //
        // lblNextNote
        //
        lblNextNote.Anchor = AnchorStyles.Left;
        lblNextNote.AutoSize = true;
        lblNextNote.Margin = new Padding(8, 0, 0, 0);
        lblNextNote.MaximumSize = new Size(320, 0);
        lblNextNote.Name = "lblNextNote";
        lblNextNote.UseMnemonic = false;
        //
        // OrdersTab
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        Controls.Add(layoutMaster);
        Controls.Add(layoutEmpty);
        Controls.Add(lblStatus);
        Name = "OrdersTab";
        Size = new Size(1000, 560);
        layoutEmpty.ResumeLayout(false);
        layoutEmpty.PerformLayout();
        layoutMaster.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
        layoutDetail.ResumeLayout(false);
        layoutDetail.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvHistory).EndInit();
        flowNext.ResumeLayout(false);
        flowNext.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private Label lblStatus;
    private TableLayoutPanel layoutEmpty;
    private Label lblEmpty;
    private Label lblEmptyHelp;
    private TableLayoutPanel layoutMaster;
    private DataGridView dgvOrders;
    private DataGridViewTextBoxColumn colOrder;
    private DataGridViewTextBoxColumn colPlaced;
    private DataGridViewTextBoxColumn colBuyer;
    private DataGridViewTextBoxColumn colStatus;
    private DataGridViewTextBoxColumn colPayment;
    private DataGridViewTextBoxColumn colTotal;
    private TableLayoutPanel layoutDetail;
    private Label lblDetailHeading;
    private Label lblBuyerCaption;
    private Label lblBuyer;
    private Label lblShipToCaption;
    private Label lblShipTo;
    private Label lblPaymentCaption;
    private Label lblPayment;
    private Label lblSubtotalCaption;
    private Label lblSubtotal;
    private Label lblShippingCaption;
    private Label lblShipping;
    private Label lblTotalCaption;
    private Label lblTotal;
    private Label lblItemsCaption;
    private DataGridView dgvItems;
    private DataGridViewTextBoxColumn colItemProduct;
    private DataGridViewTextBoxColumn colItemQty;
    private DataGridViewTextBoxColumn colItemPrice;
    private Label lblHistoryCaption;
    private DataGridView dgvHistory;
    private DataGridViewTextBoxColumn colHistoryStatus;
    private DataGridViewTextBoxColumn colHistoryTime;
    private FlowLayoutPanel flowNext;
    private Button btnNextStatus;
    private Label lblNextNote;
}
