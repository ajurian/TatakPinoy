namespace TatakPinoy.Forms;

partial class MyOrdersForm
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

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        DataGridViewCellStyle totalStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle qtyStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle priceStyle = new DataGridViewCellStyle();
        layoutMain = new TableLayoutPanel();
        lblTitle = new Label();
        lblStatus = new Label();
        pnlBody = new Panel();
        layoutEmpty = new TableLayoutPanel();
        lblEmpty = new Label();
        btnBrowse = new Button();
        layoutMaster = new TableLayoutPanel();
        dgvOrders = new DataGridView();
        colOrder = new DataGridViewTextBoxColumn();
        colBrand = new DataGridViewTextBoxColumn();
        colPlaced = new DataGridViewTextBoxColumn();
        colStatus = new DataGridViewTextBoxColumn();
        colPayment = new DataGridViewTextBoxColumn();
        colTotal = new DataGridViewTextBoxColumn();
        layoutDetail = new TableLayoutPanel();
        lblDetailHeading = new Label();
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
        colItemReview = new DataGridViewButtonColumn();
        lblHistoryCaption = new Label();
        dgvHistory = new DataGridView();
        colHistoryStatus = new DataGridViewTextBoxColumn();
        colHistoryTime = new DataGridViewTextBoxColumn();
        flowActions = new FlowLayoutPanel();
        btnCancelOrder = new Button();
        btnConfirmReceived = new Button();
        lblOrderNote = new Label();
        flowFooter = new FlowLayoutPanel();
        btnClose = new Button();
        layoutMain.SuspendLayout();
        pnlBody.SuspendLayout();
        layoutEmpty.SuspendLayout();
        layoutMaster.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
        layoutDetail.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvHistory).BeginInit();
        flowActions.SuspendLayout();
        flowFooter.SuspendLayout();
        SuspendLayout();
        //
        // layoutMain: the title, the status line under it, then the list and detail (or the empty state).
        //
        layoutMain.ColumnCount = 1;
        layoutMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layoutMain.Controls.Add(lblTitle, 0, 0);
        layoutMain.Controls.Add(lblStatus, 0, 1);
        layoutMain.Controls.Add(pnlBody, 0, 2);
        layoutMain.Dock = DockStyle.Fill;
        layoutMain.Name = "layoutMain";
        layoutMain.Padding = new Padding(24, 24, 24, 0);
        layoutMain.RowCount = 3;
        layoutMain.RowStyles.Add(new RowStyle());
        layoutMain.RowStyles.Add(new RowStyle());
        layoutMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layoutMain.TabIndex = 0;
        //
        // lblTitle
        //
        lblTitle.AutoSize = true;
        lblTitle.Margin = new Padding(0, 0, 0, 8);
        lblTitle.Name = "lblTitle";
        lblTitle.Text = "My Orders";
        //
        // lblStatus
        //
        lblStatus.AutoSize = true;
        lblStatus.Margin = new Padding(0, 0, 0, 8);
        lblStatus.MaximumSize = new Size(1100, 0);
        lblStatus.MinimumSize = new Size(0, 24);
        lblStatus.Name = "lblStatus";
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        lblStatus.UseMnemonic = false;
        //
        // pnlBody
        //
        pnlBody.Controls.Add(layoutMaster);
        pnlBody.Controls.Add(layoutEmpty);
        pnlBody.Dock = DockStyle.Fill;
        pnlBody.Margin = new Padding(0);
        pnlBody.Name = "pnlBody";
        pnlBody.TabIndex = 0;
        //
        // layoutEmpty
        //
        layoutEmpty.ColumnCount = 1;
        layoutEmpty.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layoutEmpty.Controls.Add(lblEmpty, 0, 1);
        layoutEmpty.Controls.Add(btnBrowse, 0, 2);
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
        lblEmpty.Margin = new Padding(0, 0, 0, 16);
        lblEmpty.Name = "lblEmpty";
        //
        // btnBrowse
        //
        btnBrowse.Anchor = AnchorStyles.None;
        btnBrowse.DialogResult = DialogResult.Cancel;
        btnBrowse.Margin = new Padding(0);
        btnBrowse.Name = "btnBrowse";
        btnBrowse.TabIndex = 0;
        btnBrowse.Text = "Browse products";
        //
        // layoutMaster: the orders on the left (55%), the selected order on the right (ui-guidelines 7.1).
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
        dgvOrders.AccessibleName = "Your orders";
        dgvOrders.Columns.AddRange(new DataGridViewColumn[] { colOrder, colBrand, colPlaced, colStatus, colPayment, colTotal });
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
        // colBrand
        //
        colBrand.FillWeight = 24F;
        colBrand.HeaderText = "Brand";
        colBrand.Name = "colBrand";
        colBrand.ReadOnly = true;
        colBrand.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // colPlaced
        //
        colPlaced.FillWeight = 22F;
        colPlaced.HeaderText = "Placed";
        colPlaced.Name = "colPlaced";
        colPlaced.ReadOnly = true;
        colPlaced.SortMode = DataGridViewColumnSortMode.NotSortable;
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
        // layoutDetail: the order's heading, ship-to, payment and money, its items and history (the grids share
        // the spare height), then the actions and their note.
        //
        layoutDetail.ColumnCount = 2;
        layoutDetail.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 128F));
        layoutDetail.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layoutDetail.Controls.Add(lblDetailHeading, 0, 0);
        layoutDetail.Controls.Add(lblShipToCaption, 0, 1);
        layoutDetail.Controls.Add(lblShipTo, 1, 1);
        layoutDetail.Controls.Add(lblPaymentCaption, 0, 2);
        layoutDetail.Controls.Add(lblPayment, 1, 2);
        layoutDetail.Controls.Add(lblSubtotalCaption, 0, 3);
        layoutDetail.Controls.Add(lblSubtotal, 1, 3);
        layoutDetail.Controls.Add(lblShippingCaption, 0, 4);
        layoutDetail.Controls.Add(lblShipping, 1, 4);
        layoutDetail.Controls.Add(lblTotalCaption, 0, 5);
        layoutDetail.Controls.Add(lblTotal, 1, 5);
        layoutDetail.Controls.Add(lblItemsCaption, 0, 6);
        layoutDetail.Controls.Add(dgvItems, 0, 7);
        layoutDetail.Controls.Add(lblHistoryCaption, 0, 8);
        layoutDetail.Controls.Add(dgvHistory, 0, 9);
        layoutDetail.Controls.Add(flowActions, 0, 10);
        layoutDetail.Controls.Add(lblOrderNote, 0, 11);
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
        layoutDetail.RowStyles.Add(new RowStyle());
        layoutDetail.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layoutDetail.RowStyles.Add(new RowStyle());
        layoutDetail.RowStyles.Add(new RowStyle());
        layoutDetail.SetColumnSpan(lblDetailHeading, 2);
        layoutDetail.SetColumnSpan(lblItemsCaption, 2);
        layoutDetail.SetColumnSpan(dgvItems, 2);
        layoutDetail.SetColumnSpan(lblHistoryCaption, 2);
        layoutDetail.SetColumnSpan(dgvHistory, 2);
        layoutDetail.SetColumnSpan(flowActions, 2);
        layoutDetail.SetColumnSpan(lblOrderNote, 2);
        layoutDetail.TabIndex = 1;
        //
        // lblDetailHeading
        //
        lblDetailHeading.AutoSize = true;
        lblDetailHeading.Margin = new Padding(0, 0, 0, 8);
        lblDetailHeading.Name = "lblDetailHeading";
        lblDetailHeading.UseMnemonic = false;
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
        dgvItems.Columns.AddRange(new DataGridViewColumn[] { colItemProduct, colItemQty, colItemPrice, colItemReview });
        dgvItems.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        dgvItems.Margin = new Padding(0, 0, 0, 8);
        dgvItems.Name = "dgvItems";
        dgvItems.TabIndex = 0;
        dgvItems.CellContentClick += dgvItems_CellContentClick;
        //
        // colItemProduct
        //
        colItemProduct.FillWeight = 45F;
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
        colItemPrice.FillWeight = 20F;
        colItemPrice.HeaderText = "Unit price";
        colItemPrice.Name = "colItemPrice";
        colItemPrice.ReadOnly = true;
        colItemPrice.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // colItemReview: [Review] on a Completed order's unreviewed item, "Reviewed" once reviewed, otherwise empty
        // (ReviewRules.CellFor swaps the cell per row).
        //
        colItemReview.FillWeight = 20F;
        colItemReview.HeaderText = "Review";
        colItemReview.Name = "colItemReview";
        colItemReview.ReadOnly = true;
        colItemReview.SortMode = DataGridViewColumnSortMode.NotSortable;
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
        // flowActions
        //
        flowActions.AutoSize = true;
        flowActions.Controls.Add(btnCancelOrder);
        flowActions.Controls.Add(btnConfirmReceived);
        flowActions.Dock = DockStyle.Fill;
        flowActions.Margin = new Padding(0, 0, 0, 4);
        flowActions.Name = "flowActions";
        flowActions.TabIndex = 2;
        flowActions.WrapContents = false;
        //
        // btnCancelOrder
        //
        btnCancelOrder.Margin = new Padding(0, 0, 8, 0);
        btnCancelOrder.Name = "btnCancelOrder";
        btnCancelOrder.TabIndex = 0;
        btnCancelOrder.Text = "Cancel order";
        btnCancelOrder.Click += btnCancelOrder_Click;
        //
        // btnConfirmReceived
        //
        btnConfirmReceived.Margin = new Padding(0);
        btnConfirmReceived.Name = "btnConfirmReceived";
        btnConfirmReceived.TabIndex = 1;
        btnConfirmReceived.Text = "Confirm received";
        btnConfirmReceived.Click += btnConfirmReceived_Click;
        //
        // lblOrderNote
        //
        lblOrderNote.AutoSize = true;
        lblOrderNote.Margin = new Padding(0, 0, 0, 8);
        lblOrderNote.MaximumSize = new Size(480, 0);
        lblOrderNote.Name = "lblOrderNote";
        lblOrderNote.UseMnemonic = false;
        //
        // flowFooter
        //
        flowFooter.AutoSize = true;
        flowFooter.Controls.Add(btnClose);
        flowFooter.Dock = DockStyle.Bottom;
        flowFooter.FlowDirection = FlowDirection.RightToLeft;
        flowFooter.Name = "flowFooter";
        flowFooter.Padding = new Padding(16);
        flowFooter.TabIndex = 1;
        flowFooter.WrapContents = false;
        //
        // btnClose
        //
        btnClose.DialogResult = DialogResult.Cancel;
        btnClose.Margin = new Padding(0);
        btnClose.Name = "btnClose";
        btnClose.TabIndex = 0;
        btnClose.Text = "Close";
        //
        // MyOrdersForm
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnClose;
        ClientSize = new Size(1200, 680);
        Controls.Add(layoutMain);
        Controls.Add(flowFooter);
        MinimizeBox = false;
        MinimumSize = new Size(960, 560);
        Name = "MyOrdersForm";
        ShowIcon = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "My Orders";
        layoutMain.ResumeLayout(false);
        layoutMain.PerformLayout();
        pnlBody.ResumeLayout(false);
        layoutEmpty.ResumeLayout(false);
        layoutEmpty.PerformLayout();
        layoutMaster.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
        layoutDetail.ResumeLayout(false);
        layoutDetail.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvHistory).EndInit();
        flowActions.ResumeLayout(false);
        flowFooter.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TableLayoutPanel layoutMain;
    private Label lblTitle;
    private Label lblStatus;
    private Panel pnlBody;
    private TableLayoutPanel layoutEmpty;
    private Label lblEmpty;
    private Button btnBrowse;
    private TableLayoutPanel layoutMaster;
    private DataGridView dgvOrders;
    private DataGridViewTextBoxColumn colOrder;
    private DataGridViewTextBoxColumn colBrand;
    private DataGridViewTextBoxColumn colPlaced;
    private DataGridViewTextBoxColumn colStatus;
    private DataGridViewTextBoxColumn colPayment;
    private DataGridViewTextBoxColumn colTotal;
    private TableLayoutPanel layoutDetail;
    private Label lblDetailHeading;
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
    private DataGridViewButtonColumn colItemReview;
    private Label lblHistoryCaption;
    private DataGridView dgvHistory;
    private DataGridViewTextBoxColumn colHistoryStatus;
    private DataGridViewTextBoxColumn colHistoryTime;
    private FlowLayoutPanel flowActions;
    private Button btnCancelOrder;
    private Button btnConfirmReceived;
    private Label lblOrderNote;
    private FlowLayoutPanel flowFooter;
    private Button btnClose;
}
