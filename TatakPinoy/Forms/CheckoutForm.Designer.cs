namespace TatakPinoy.Forms;

partial class CheckoutForm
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
        pnlScroll = new Panel();
        layoutMain = new TableLayoutPanel();
        lblTitle = new Label();
        grpDeliver = new GroupBox();
        layoutDeliver = new TableLayoutPanel();
        lblAddress = new Label();
        txtAddress = new TextBox();
        lblAddressError = new Label();
        lblProvince = new Label();
        cboProvince = new ComboBox();
        lblProvinceHelp = new Label();
        grpPayment = new GroupBox();
        layoutPayment = new TableLayoutPanel();
        lblMethod = new Label();
        flowPayment = new FlowLayoutPanel();
        rdoCod = new RadioButton();
        rdoGCash = new RadioButton();
        rdoCard = new RadioButton();
        lblPaymentNote = new Label();
        layoutOrders = new TableLayoutPanel();
        lblCheckoutTotal = new Label();
        lblTotalHelp = new Label();
        layoutTotal = new TableLayoutPanel();
        flowFooter = new FlowLayoutPanel();
        btnPlaceOrder = new Button();
        lblPlaceOrderNote = new Label();
        btnBack = new Button();
        pnlScroll.SuspendLayout();
        layoutMain.SuspendLayout();
        grpDeliver.SuspendLayout();
        layoutDeliver.SuspendLayout();
        grpPayment.SuspendLayout();
        layoutPayment.SuspendLayout();
        flowPayment.SuspendLayout();
        layoutTotal.SuspendLayout();
        flowFooter.SuspendLayout();
        SuspendLayout();
        //
        // pnlScroll
        //
        pnlScroll.AutoScroll = true;
        pnlScroll.Controls.Add(layoutMain);
        pnlScroll.Dock = DockStyle.Fill;
        pnlScroll.Name = "pnlScroll";
        pnlScroll.TabIndex = 0;
        //
        // layoutMain
        //
        layoutMain.AutoSize = true;
        layoutMain.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        layoutMain.ColumnCount = 1;
        layoutMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layoutMain.Controls.Add(lblTitle, 0, 0);
        layoutMain.Controls.Add(grpDeliver, 0, 1);
        layoutMain.Controls.Add(grpPayment, 0, 2);
        layoutMain.Controls.Add(layoutOrders, 0, 3);
        layoutMain.Dock = DockStyle.Top;
        layoutMain.Name = "layoutMain";
        layoutMain.Padding = new Padding(24, 24, 24, 8);
        layoutMain.RowCount = 4;
        layoutMain.RowStyles.Add(new RowStyle());
        layoutMain.RowStyles.Add(new RowStyle());
        layoutMain.RowStyles.Add(new RowStyle());
        layoutMain.RowStyles.Add(new RowStyle());
        layoutMain.TabIndex = 0;
        //
        // lblTitle
        //
        lblTitle.AutoSize = true;
        lblTitle.Margin = new Padding(0, 0, 0, 16);
        lblTitle.Name = "lblTitle";
        lblTitle.Text = "Checkout";
        //
        // grpDeliver
        //
        grpDeliver.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        grpDeliver.AutoSize = true;
        grpDeliver.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        grpDeliver.Controls.Add(layoutDeliver);
        grpDeliver.Margin = new Padding(0, 0, 0, 24);
        grpDeliver.Name = "grpDeliver";
        grpDeliver.Padding = new Padding(16, 8, 16, 8);
        grpDeliver.TabIndex = 0;
        grpDeliver.TabStop = false;
        grpDeliver.Text = "Deliver to";
        //
        // layoutDeliver
        //
        layoutDeliver.AutoSize = true;
        layoutDeliver.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        layoutDeliver.ColumnCount = 3;
        layoutDeliver.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 168F));
        layoutDeliver.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 368F));
        layoutDeliver.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 280F));
        layoutDeliver.Controls.Add(lblAddress, 0, 0);
        layoutDeliver.Controls.Add(txtAddress, 1, 0);
        layoutDeliver.Controls.Add(lblAddressError, 2, 0);
        layoutDeliver.Controls.Add(lblProvince, 0, 1);
        layoutDeliver.Controls.Add(cboProvince, 1, 1);
        layoutDeliver.Controls.Add(lblProvinceHelp, 1, 2);
        layoutDeliver.Dock = DockStyle.Fill;
        layoutDeliver.Name = "layoutDeliver";
        layoutDeliver.RowCount = 3;
        layoutDeliver.RowStyles.Add(new RowStyle());
        layoutDeliver.RowStyles.Add(new RowStyle());
        layoutDeliver.RowStyles.Add(new RowStyle());
        layoutDeliver.SetColumnSpan(lblProvinceHelp, 2);
        layoutDeliver.TabIndex = 0;
        //
        // lblAddress
        //
        lblAddress.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblAddress.AutoSize = true;
        lblAddress.Margin = new Padding(0, 8, 8, 4);
        lblAddress.Name = "lblAddress";
        lblAddress.TabIndex = 0;
        lblAddress.Text = "Street address";
        //
        // txtAddress
        //
        txtAddress.AcceptsReturn = true;
        txtAddress.AccessibleName = "Street address";
        txtAddress.Anchor = AnchorStyles.Left;
        txtAddress.Margin = new Padding(0, 4, 8, 4);
        txtAddress.MaxLength = 200;
        txtAddress.Multiline = true;
        txtAddress.Name = "txtAddress";
        txtAddress.ScrollBars = ScrollBars.Vertical;
        txtAddress.Size = new Size(360, 96);
        txtAddress.TabIndex = 1;
        txtAddress.TextChanged += txtAddress_TextChanged;
        //
        // lblAddressError
        //
        lblAddressError.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblAddressError.AutoSize = true;
        lblAddressError.Margin = new Padding(0, 8, 0, 4);
        lblAddressError.Name = "lblAddressError";
        lblAddressError.TabIndex = 2;
        //
        // lblProvince
        //
        lblProvince.Anchor = AnchorStyles.Left;
        lblProvince.AutoSize = true;
        lblProvince.Margin = new Padding(0, 4, 8, 4);
        lblProvince.Name = "lblProvince";
        lblProvince.TabIndex = 3;
        lblProvince.Text = "Delivery province";
        //
        // cboProvince
        //
        cboProvince.AccessibleName = "Delivery province";
        cboProvince.Anchor = AnchorStyles.Left;
        cboProvince.DropDownHeight = 320;
        cboProvince.DropDownStyle = ComboBoxStyle.DropDownList;
        cboProvince.IntegralHeight = false;
        cboProvince.Margin = new Padding(0, 4, 8, 4);
        cboProvince.Name = "cboProvince";
        cboProvince.Size = new Size(360, 25);
        cboProvince.TabIndex = 4;
        cboProvince.SelectedIndexChanged += cboProvince_SelectedIndexChanged;
        //
        // lblProvinceHelp
        //
        lblProvinceHelp.AutoSize = true;
        lblProvinceHelp.Margin = new Padding(0, 0, 0, 4);
        lblProvinceHelp.MaximumSize = new Size(640, 0);
        lblProvinceHelp.Name = "lblProvinceHelp";
        lblProvinceHelp.TabIndex = 5;
        //
        // grpPayment
        //
        grpPayment.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        grpPayment.AutoSize = true;
        grpPayment.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        grpPayment.Controls.Add(layoutPayment);
        grpPayment.Margin = new Padding(0, 0, 0, 24);
        grpPayment.Name = "grpPayment";
        grpPayment.Padding = new Padding(16, 8, 16, 8);
        grpPayment.TabIndex = 1;
        grpPayment.TabStop = false;
        grpPayment.Text = "Payment";
        //
        // layoutPayment
        //
        layoutPayment.AutoSize = true;
        layoutPayment.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        layoutPayment.ColumnCount = 3;
        layoutPayment.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 168F));
        layoutPayment.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 368F));
        layoutPayment.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 280F));
        layoutPayment.Controls.Add(lblMethod, 0, 0);
        layoutPayment.Controls.Add(flowPayment, 1, 0);
        layoutPayment.Controls.Add(lblPaymentNote, 1, 1);
        layoutPayment.Dock = DockStyle.Fill;
        layoutPayment.Name = "layoutPayment";
        layoutPayment.RowCount = 2;
        layoutPayment.RowStyles.Add(new RowStyle());
        layoutPayment.RowStyles.Add(new RowStyle());
        layoutPayment.SetColumnSpan(lblPaymentNote, 2);
        layoutPayment.TabIndex = 0;
        //
        // lblMethod
        //
        lblMethod.Anchor = AnchorStyles.Left;
        lblMethod.AutoSize = true;
        lblMethod.Margin = new Padding(0, 4, 8, 4);
        lblMethod.Name = "lblMethod";
        lblMethod.TabIndex = 0;
        lblMethod.Text = "Payment method";
        //
        // flowPayment
        //
        flowPayment.AccessibleName = "Payment method";
        flowPayment.AccessibleRole = AccessibleRole.Grouping;
        flowPayment.Anchor = AnchorStyles.Left;
        flowPayment.AutoSize = true;
        flowPayment.Controls.Add(rdoCod);
        flowPayment.Controls.Add(rdoGCash);
        flowPayment.Controls.Add(rdoCard);
        flowPayment.Margin = new Padding(0, 4, 8, 4);
        flowPayment.Name = "flowPayment";
        flowPayment.TabIndex = 1;
        flowPayment.WrapContents = false;
        //
        // rdoCod
        //
        rdoCod.AutoSize = true;
        rdoCod.Checked = true;
        rdoCod.Margin = new Padding(0, 0, 8, 0);
        rdoCod.MinimumSize = new Size(0, 24);
        rdoCod.Name = "rdoCod";
        rdoCod.TabIndex = 0;
        rdoCod.TabStop = true;
        rdoCod.Text = "COD";
        rdoCod.CheckedChanged += Payment_CheckedChanged;
        //
        // rdoGCash
        //
        rdoGCash.AutoSize = true;
        rdoGCash.Margin = new Padding(0, 0, 8, 0);
        rdoGCash.MinimumSize = new Size(0, 24);
        rdoGCash.Name = "rdoGCash";
        rdoGCash.TabIndex = 1;
        rdoGCash.Text = "GCash";
        rdoGCash.CheckedChanged += Payment_CheckedChanged;
        //
        // rdoCard
        //
        rdoCard.AutoSize = true;
        rdoCard.Margin = new Padding(0);
        rdoCard.MinimumSize = new Size(0, 24);
        rdoCard.Name = "rdoCard";
        rdoCard.TabIndex = 2;
        rdoCard.Text = "Card";
        rdoCard.CheckedChanged += Payment_CheckedChanged;
        //
        // lblPaymentNote
        //
        lblPaymentNote.AutoSize = true;
        lblPaymentNote.Margin = new Padding(0, 0, 0, 4);
        lblPaymentNote.MaximumSize = new Size(640, 0);
        lblPaymentNote.Name = "lblPaymentNote";
        lblPaymentNote.TabIndex = 2;
        //
        // layoutOrders
        //
        layoutOrders.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        layoutOrders.AutoSize = true;
        layoutOrders.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        layoutOrders.ColumnCount = 1;
        layoutOrders.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layoutOrders.Margin = new Padding(0);
        layoutOrders.Name = "layoutOrders";
        layoutOrders.TabIndex = 2;
        //
        // layoutTotal: the Checkout total stays in view above the footer while the orders scroll.
        //
        layoutTotal.AutoSize = true;
        layoutTotal.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        layoutTotal.ColumnCount = 1;
        layoutTotal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layoutTotal.Controls.Add(lblCheckoutTotal, 0, 0);
        layoutTotal.Controls.Add(lblTotalHelp, 0, 1);
        layoutTotal.Dock = DockStyle.Bottom;
        layoutTotal.Name = "layoutTotal";
        layoutTotal.Padding = new Padding(24, 0, 32, 0);
        layoutTotal.RowCount = 2;
        layoutTotal.RowStyles.Add(new RowStyle());
        layoutTotal.RowStyles.Add(new RowStyle());
        layoutTotal.TabIndex = 2;
        //
        // lblCheckoutTotal
        //
        lblCheckoutTotal.Anchor = AnchorStyles.Right;
        lblCheckoutTotal.AutoSize = true;
        lblCheckoutTotal.Margin = new Padding(0, 8, 0, 4);
        lblCheckoutTotal.Name = "lblCheckoutTotal";
        //
        // lblTotalHelp
        //
        lblTotalHelp.Anchor = AnchorStyles.Right;
        lblTotalHelp.AutoSize = true;
        lblTotalHelp.Margin = new Padding(0);
        lblTotalHelp.Name = "lblTotalHelp";
        //
        // flowFooter
        //
        flowFooter.AutoSize = true;
        flowFooter.Controls.Add(btnPlaceOrder);
        flowFooter.Controls.Add(lblPlaceOrderNote);
        flowFooter.Controls.Add(btnBack);
        flowFooter.Dock = DockStyle.Bottom;
        flowFooter.FlowDirection = FlowDirection.RightToLeft;
        flowFooter.Name = "flowFooter";
        flowFooter.Padding = new Padding(16);
        flowFooter.TabIndex = 1;
        flowFooter.WrapContents = false;
        //
        // btnPlaceOrder
        //
        btnPlaceOrder.Anchor = AnchorStyles.Right;
        btnPlaceOrder.Margin = new Padding(8, 0, 0, 0);
        btnPlaceOrder.Name = "btnPlaceOrder";
        btnPlaceOrder.TabIndex = 1;
        btnPlaceOrder.Text = "Place Order";
        btnPlaceOrder.Click += btnPlaceOrder_Click;
        //
        // lblPlaceOrderNote
        //
        lblPlaceOrderNote.Anchor = AnchorStyles.Right;
        lblPlaceOrderNote.AutoSize = true;
        lblPlaceOrderNote.Margin = new Padding(8, 0, 0, 0);
        lblPlaceOrderNote.Name = "lblPlaceOrderNote";
        //
        // btnBack
        //
        btnBack.Anchor = AnchorStyles.Right;
        btnBack.DialogResult = DialogResult.Cancel;
        btnBack.Margin = new Padding(0);
        btnBack.Name = "btnBack";
        btnBack.TabIndex = 0;
        btnBack.Text = "Back to cart";
        //
        // CheckoutForm
        //
        AcceptButton = btnPlaceOrder;
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnBack;
        ClientSize = new Size(1000, 680);
        Controls.Add(pnlScroll);
        Controls.Add(layoutTotal);
        Controls.Add(flowFooter);
        MinimizeBox = false;
        MinimumSize = new Size(880, 560);
        Name = "CheckoutForm";
        ShowIcon = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Checkout";
        pnlScroll.ResumeLayout(false);
        pnlScroll.PerformLayout();
        layoutMain.ResumeLayout(false);
        layoutMain.PerformLayout();
        grpDeliver.ResumeLayout(false);
        grpDeliver.PerformLayout();
        layoutDeliver.ResumeLayout(false);
        layoutDeliver.PerformLayout();
        grpPayment.ResumeLayout(false);
        grpPayment.PerformLayout();
        layoutPayment.ResumeLayout(false);
        layoutPayment.PerformLayout();
        flowPayment.ResumeLayout(false);
        flowPayment.PerformLayout();
        layoutTotal.ResumeLayout(false);
        layoutTotal.PerformLayout();
        flowFooter.ResumeLayout(false);
        flowFooter.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Panel pnlScroll;
    private TableLayoutPanel layoutMain;
    private Label lblTitle;
    private GroupBox grpDeliver;
    private TableLayoutPanel layoutDeliver;
    private Label lblAddress;
    private TextBox txtAddress;
    private Label lblAddressError;
    private Label lblProvince;
    private ComboBox cboProvince;
    private Label lblProvinceHelp;
    private GroupBox grpPayment;
    private TableLayoutPanel layoutPayment;
    private Label lblMethod;
    private FlowLayoutPanel flowPayment;
    private RadioButton rdoCod;
    private RadioButton rdoGCash;
    private RadioButton rdoCard;
    private Label lblPaymentNote;
    private TableLayoutPanel layoutOrders;
    private Label lblCheckoutTotal;
    private Label lblTotalHelp;
    private TableLayoutPanel layoutTotal;
    private FlowLayoutPanel flowFooter;
    private Button btnPlaceOrder;
    private Label lblPlaceOrderNote;
    private Button btnBack;
}
