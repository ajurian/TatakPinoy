namespace TatakPinoy.Forms;

partial class DashboardTab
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
        lblStatus = new Label();
        layoutMain = new TableLayoutPanel();
        grpSales = new GroupBox();
        layoutSales = new TableLayoutPanel();
        lblPlacedCaption = new Label();
        lblPlaced = new Label();
        lblPackedCaption = new Label();
        lblPacked = new Label();
        lblShippedCaption = new Label();
        lblShipped = new Label();
        lblDeliveredCaption = new Label();
        lblDelivered = new Label();
        lblCompletedCaption = new Label();
        lblCompleted = new Label();
        lblCancelledCaption = new Label();
        lblCancelled = new Label();
        lblTotalSalesCaption = new Label();
        lblTotalSales = new Label();
        lblPlatformFeesCaption = new Label();
        lblPlatformFees = new Label();
        lblNetEarningsCaption = new Label();
        lblNetEarnings = new Label();
        lblShippingFeesCaption = new Label();
        lblShippingFees = new Label();
        lblShippingHelp = new Label();
        lblSalesHelp = new Label();
        grpMargin = new GroupBox();
        marginCalculator = new MarginCalculator();
        layoutMain.SuspendLayout();
        grpSales.SuspendLayout();
        layoutSales.SuspendLayout();
        grpMargin.SuspendLayout();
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
        // layoutMain: the sales on the left (40%), the margin calculator on the right, which needs the wider column for its errors.
        //
        layoutMain.AutoSize = true;
        layoutMain.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        layoutMain.ColumnCount = 2;
        layoutMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
        layoutMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
        layoutMain.Controls.Add(grpSales, 0, 0);
        layoutMain.Controls.Add(grpMargin, 1, 0);
        layoutMain.Dock = DockStyle.Top;
        layoutMain.Margin = new Padding(0);
        layoutMain.Name = "layoutMain";
        layoutMain.RowCount = 1;
        layoutMain.RowStyles.Add(new RowStyle());
        layoutMain.TabIndex = 0;
        //
        // grpSales
        //
        grpSales.AutoSize = true;
        grpSales.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        grpSales.Controls.Add(layoutSales);
        grpSales.Dock = DockStyle.Fill;
        grpSales.Margin = new Padding(0, 0, 24, 0);
        grpSales.Name = "grpSales";
        grpSales.Padding = new Padding(16, 8, 16, 16);
        grpSales.TabIndex = 0;
        grpSales.TabStop = false;
        grpSales.Text = "Sales";
        //
        // layoutSales: the six Order statuses with their counts, the four amounts, then the help lines.
        //
        layoutSales.AutoSize = true;
        layoutSales.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        layoutSales.ColumnCount = 3;
        layoutSales.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
        layoutSales.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
        layoutSales.ColumnStyles.Add(new ColumnStyle());
        layoutSales.Controls.Add(lblPlacedCaption, 0, 0);
        layoutSales.Controls.Add(lblPlaced, 1, 0);
        layoutSales.Controls.Add(lblPackedCaption, 0, 1);
        layoutSales.Controls.Add(lblPacked, 1, 1);
        layoutSales.Controls.Add(lblShippedCaption, 0, 2);
        layoutSales.Controls.Add(lblShipped, 1, 2);
        layoutSales.Controls.Add(lblDeliveredCaption, 0, 3);
        layoutSales.Controls.Add(lblDelivered, 1, 3);
        layoutSales.Controls.Add(lblCompletedCaption, 0, 4);
        layoutSales.Controls.Add(lblCompleted, 1, 4);
        layoutSales.Controls.Add(lblCancelledCaption, 0, 5);
        layoutSales.Controls.Add(lblCancelled, 1, 5);
        layoutSales.Controls.Add(lblTotalSalesCaption, 0, 6);
        layoutSales.Controls.Add(lblTotalSales, 1, 6);
        layoutSales.Controls.Add(lblPlatformFeesCaption, 0, 7);
        layoutSales.Controls.Add(lblPlatformFees, 1, 7);
        layoutSales.Controls.Add(lblNetEarningsCaption, 0, 8);
        layoutSales.Controls.Add(lblNetEarnings, 1, 8);
        layoutSales.Controls.Add(lblShippingFeesCaption, 0, 9);
        layoutSales.Controls.Add(lblShippingFees, 1, 9);
        layoutSales.Controls.Add(lblShippingHelp, 0, 10);
        layoutSales.Controls.Add(lblSalesHelp, 0, 11);
        layoutSales.Dock = DockStyle.Fill;
        layoutSales.Margin = new Padding(0);
        layoutSales.Name = "layoutSales";
        layoutSales.RowCount = 12;
        layoutSales.RowStyles.Add(new RowStyle());
        layoutSales.RowStyles.Add(new RowStyle());
        layoutSales.RowStyles.Add(new RowStyle());
        layoutSales.RowStyles.Add(new RowStyle());
        layoutSales.RowStyles.Add(new RowStyle());
        layoutSales.RowStyles.Add(new RowStyle());
        layoutSales.RowStyles.Add(new RowStyle());
        layoutSales.RowStyles.Add(new RowStyle());
        layoutSales.RowStyles.Add(new RowStyle());
        layoutSales.RowStyles.Add(new RowStyle());
        layoutSales.RowStyles.Add(new RowStyle());
        layoutSales.RowStyles.Add(new RowStyle());
        layoutSales.SetColumnSpan(lblShippingHelp, 3);
        layoutSales.SetColumnSpan(lblSalesHelp, 3);
        layoutSales.TabIndex = 0;
        //
        // lblPlacedCaption
        //
        lblPlacedCaption.AutoSize = true;
        lblPlacedCaption.Margin = new Padding(0, 4, 8, 4);
        lblPlacedCaption.Name = "lblPlacedCaption";
        lblPlacedCaption.TabIndex = 0;
        lblPlacedCaption.Text = "Placed";
        //
        // lblPlaced
        //
        lblPlaced.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblPlaced.AutoSize = true;
        lblPlaced.Margin = new Padding(0, 4, 0, 4);
        lblPlaced.Name = "lblPlaced";
        lblPlaced.TabIndex = 1;
        lblPlaced.Text = "—";
        //
        // lblPackedCaption
        //
        lblPackedCaption.AutoSize = true;
        lblPackedCaption.Margin = new Padding(0, 4, 8, 4);
        lblPackedCaption.Name = "lblPackedCaption";
        lblPackedCaption.TabIndex = 2;
        lblPackedCaption.Text = "Packed";
        //
        // lblPacked
        //
        lblPacked.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblPacked.AutoSize = true;
        lblPacked.Margin = new Padding(0, 4, 0, 4);
        lblPacked.Name = "lblPacked";
        lblPacked.TabIndex = 3;
        lblPacked.Text = "—";
        //
        // lblShippedCaption
        //
        lblShippedCaption.AutoSize = true;
        lblShippedCaption.Margin = new Padding(0, 4, 8, 4);
        lblShippedCaption.Name = "lblShippedCaption";
        lblShippedCaption.TabIndex = 4;
        lblShippedCaption.Text = "Shipped";
        //
        // lblShipped
        //
        lblShipped.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblShipped.AutoSize = true;
        lblShipped.Margin = new Padding(0, 4, 0, 4);
        lblShipped.Name = "lblShipped";
        lblShipped.TabIndex = 5;
        lblShipped.Text = "—";
        //
        // lblDeliveredCaption
        //
        lblDeliveredCaption.AutoSize = true;
        lblDeliveredCaption.Margin = new Padding(0, 4, 8, 4);
        lblDeliveredCaption.Name = "lblDeliveredCaption";
        lblDeliveredCaption.TabIndex = 6;
        lblDeliveredCaption.Text = "Delivered";
        //
        // lblDelivered
        //
        lblDelivered.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblDelivered.AutoSize = true;
        lblDelivered.Margin = new Padding(0, 4, 0, 4);
        lblDelivered.Name = "lblDelivered";
        lblDelivered.TabIndex = 7;
        lblDelivered.Text = "—";
        //
        // lblCompletedCaption
        //
        lblCompletedCaption.AutoSize = true;
        lblCompletedCaption.Margin = new Padding(0, 4, 8, 4);
        lblCompletedCaption.Name = "lblCompletedCaption";
        lblCompletedCaption.TabIndex = 8;
        lblCompletedCaption.Text = "Completed";
        //
        // lblCompleted
        //
        lblCompleted.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblCompleted.AutoSize = true;
        lblCompleted.Margin = new Padding(0, 4, 0, 4);
        lblCompleted.Name = "lblCompleted";
        lblCompleted.TabIndex = 9;
        lblCompleted.Text = "—";
        //
        // lblCancelledCaption
        //
        lblCancelledCaption.AutoSize = true;
        lblCancelledCaption.Margin = new Padding(0, 4, 8, 16);
        lblCancelledCaption.Name = "lblCancelledCaption";
        lblCancelledCaption.TabIndex = 10;
        lblCancelledCaption.Text = "Cancelled";
        //
        // lblCancelled
        //
        lblCancelled.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblCancelled.AutoSize = true;
        lblCancelled.Margin = new Padding(0, 4, 0, 16);
        lblCancelled.Name = "lblCancelled";
        lblCancelled.TabIndex = 11;
        lblCancelled.Text = "—";
        //
        // lblTotalSalesCaption
        //
        lblTotalSalesCaption.AutoSize = true;
        lblTotalSalesCaption.Margin = new Padding(0, 4, 8, 4);
        lblTotalSalesCaption.Name = "lblTotalSalesCaption";
        lblTotalSalesCaption.TabIndex = 12;
        lblTotalSalesCaption.Text = "Total sales";
        //
        // lblTotalSales
        //
        lblTotalSales.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblTotalSales.AutoSize = true;
        lblTotalSales.Margin = new Padding(0, 4, 0, 4);
        lblTotalSales.Name = "lblTotalSales";
        lblTotalSales.TabIndex = 13;
        lblTotalSales.Text = "—";
        //
        // lblPlatformFeesCaption
        //
        lblPlatformFeesCaption.AutoSize = true;
        lblPlatformFeesCaption.Margin = new Padding(0, 4, 8, 4);
        lblPlatformFeesCaption.Name = "lblPlatformFeesCaption";
        lblPlatformFeesCaption.TabIndex = 14;
        lblPlatformFeesCaption.Text = "Platform fee (5%)";
        //
        // lblPlatformFees
        //
        lblPlatformFees.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblPlatformFees.AutoSize = true;
        lblPlatformFees.Margin = new Padding(0, 4, 0, 4);
        lblPlatformFees.Name = "lblPlatformFees";
        lblPlatformFees.TabIndex = 15;
        lblPlatformFees.Text = "—";
        //
        // lblNetEarningsCaption
        //
        lblNetEarningsCaption.AutoSize = true;
        lblNetEarningsCaption.Margin = new Padding(0, 4, 8, 4);
        lblNetEarningsCaption.Name = "lblNetEarningsCaption";
        lblNetEarningsCaption.TabIndex = 16;
        lblNetEarningsCaption.Text = "Net earnings";
        //
        // lblNetEarnings
        //
        lblNetEarnings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblNetEarnings.AutoSize = true;
        lblNetEarnings.Margin = new Padding(0, 4, 0, 4);
        lblNetEarnings.Name = "lblNetEarnings";
        lblNetEarnings.TabIndex = 17;
        lblNetEarnings.Text = "—";
        //
        // lblShippingFeesCaption
        //
        lblShippingFeesCaption.AutoSize = true;
        lblShippingFeesCaption.Margin = new Padding(0, 4, 8, 4);
        lblShippingFeesCaption.Name = "lblShippingFeesCaption";
        lblShippingFeesCaption.TabIndex = 18;
        lblShippingFeesCaption.Text = "Shipping fees";
        //
        // lblShippingFees
        //
        lblShippingFees.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblShippingFees.AutoSize = true;
        lblShippingFees.Margin = new Padding(0, 4, 0, 4);
        lblShippingFees.Name = "lblShippingFees";
        lblShippingFees.TabIndex = 19;
        lblShippingFees.Text = "—";
        //
        // lblShippingHelp
        //
        lblShippingHelp.AutoSize = true;
        lblShippingHelp.Margin = new Padding(0, 0, 0, 16);
        lblShippingHelp.Name = "lblShippingHelp";
        lblShippingHelp.TabIndex = 20;
        //
        // lblSalesHelp
        //
        lblSalesHelp.AutoSize = true;
        lblSalesHelp.Margin = new Padding(0);
        lblSalesHelp.Name = "lblSalesHelp";
        lblSalesHelp.TabIndex = 21;
        //
        // grpMargin
        //
        grpMargin.AutoSize = true;
        grpMargin.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        grpMargin.Controls.Add(marginCalculator);
        grpMargin.Dock = DockStyle.Fill;
        grpMargin.Margin = new Padding(0);
        grpMargin.Name = "grpMargin";
        grpMargin.Padding = new Padding(16, 8, 16, 16);
        grpMargin.TabIndex = 1;
        grpMargin.TabStop = false;
        grpMargin.Text = "Margin calculator";
        //
        // marginCalculator
        //
        marginCalculator.Dock = DockStyle.Fill;
        marginCalculator.Name = "marginCalculator";
        marginCalculator.TabIndex = 0;
        //
        // DashboardTab
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        AutoScroll = true;
        Controls.Add(layoutMain);
        Controls.Add(lblStatus);
        Name = "DashboardTab";
        Size = new Size(1000, 560);
        layoutMain.ResumeLayout(false);
        layoutMain.PerformLayout();
        grpSales.ResumeLayout(false);
        grpSales.PerformLayout();
        layoutSales.ResumeLayout(false);
        layoutSales.PerformLayout();
        grpMargin.ResumeLayout(false);
        grpMargin.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblStatus;
    private TableLayoutPanel layoutMain;
    private GroupBox grpSales;
    private TableLayoutPanel layoutSales;
    private Label lblPlacedCaption;
    private Label lblPlaced;
    private Label lblPackedCaption;
    private Label lblPacked;
    private Label lblShippedCaption;
    private Label lblShipped;
    private Label lblDeliveredCaption;
    private Label lblDelivered;
    private Label lblCompletedCaption;
    private Label lblCompleted;
    private Label lblCancelledCaption;
    private Label lblCancelled;
    private Label lblTotalSalesCaption;
    private Label lblTotalSales;
    private Label lblPlatformFeesCaption;
    private Label lblPlatformFees;
    private Label lblNetEarningsCaption;
    private Label lblNetEarnings;
    private Label lblShippingFeesCaption;
    private Label lblShippingFees;
    private Label lblShippingHelp;
    private Label lblSalesHelp;
    private GroupBox grpMargin;
    private MarginCalculator marginCalculator;
}
