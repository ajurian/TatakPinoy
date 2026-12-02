namespace TatakPinoy.Forms;

partial class MarginCalculator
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
        layoutMain = new TableLayoutPanel();
        lblPriceCaption = new Label();
        txtPrice = new TextBox();
        lblPriceError = new Label();
        lblCostCaption = new Label();
        txtCost = new TextBox();
        lblCostError = new Label();
        lblPackagingCaption = new Label();
        txtPackaging = new TextBox();
        lblPackagingError = new Label();
        lblHelp = new Label();
        lblFeeCaption = new Label();
        lblFee = new Label();
        lblProfitCaption = new Label();
        lblProfit = new Label();
        lblMarginCaption = new Label();
        lblMargin = new Label();
        lblLoss = new Label();
        layoutMain.SuspendLayout();
        SuspendLayout();
        //
        // layoutMain: the three-column input grid, its help line, then the results under the boxes.
        //
        layoutMain.AutoSize = true;
        layoutMain.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        layoutMain.ColumnCount = 3;
        layoutMain.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
        layoutMain.ColumnStyles.Add(new ColumnStyle());
        layoutMain.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 280F));
        layoutMain.Controls.Add(lblPriceCaption, 0, 0);
        layoutMain.Controls.Add(txtPrice, 1, 0);
        layoutMain.Controls.Add(lblPriceError, 2, 0);
        layoutMain.Controls.Add(lblCostCaption, 0, 1);
        layoutMain.Controls.Add(txtCost, 1, 1);
        layoutMain.Controls.Add(lblCostError, 2, 1);
        layoutMain.Controls.Add(lblPackagingCaption, 0, 2);
        layoutMain.Controls.Add(txtPackaging, 1, 2);
        layoutMain.Controls.Add(lblPackagingError, 2, 2);
        layoutMain.Controls.Add(lblHelp, 0, 3);
        layoutMain.Controls.Add(lblFeeCaption, 0, 4);
        layoutMain.Controls.Add(lblFee, 1, 4);
        layoutMain.Controls.Add(lblProfitCaption, 0, 5);
        layoutMain.Controls.Add(lblProfit, 1, 5);
        layoutMain.Controls.Add(lblMarginCaption, 0, 6);
        layoutMain.Controls.Add(lblMargin, 1, 6);
        layoutMain.Controls.Add(lblLoss, 0, 7);
        layoutMain.Location = new Point(0, 0);
        layoutMain.Margin = new Padding(0);
        layoutMain.Name = "layoutMain";
        layoutMain.RowCount = 8;
        layoutMain.RowStyles.Add(new RowStyle());
        layoutMain.RowStyles.Add(new RowStyle());
        layoutMain.RowStyles.Add(new RowStyle());
        layoutMain.RowStyles.Add(new RowStyle());
        layoutMain.RowStyles.Add(new RowStyle());
        layoutMain.RowStyles.Add(new RowStyle());
        layoutMain.RowStyles.Add(new RowStyle());
        layoutMain.RowStyles.Add(new RowStyle());
        layoutMain.SetColumnSpan(lblHelp, 3);
        layoutMain.SetColumnSpan(lblLoss, 3);
        layoutMain.TabIndex = 0;
        //
        // lblPriceCaption
        //
        lblPriceCaption.Anchor = AnchorStyles.Left;
        lblPriceCaption.AutoSize = true;
        lblPriceCaption.Margin = new Padding(0, 4, 8, 4);
        lblPriceCaption.Name = "lblPriceCaption";
        lblPriceCaption.TabIndex = 0;
        lblPriceCaption.Text = "Price (₱)";
        //
        // txtPrice
        //
        txtPrice.AccessibleName = "Price (₱)";
        txtPrice.Anchor = AnchorStyles.Left;
        txtPrice.Margin = new Padding(0, 4, 8, 4);
        txtPrice.MaxLength = 20;
        txtPrice.Name = "txtPrice";
        txtPrice.Size = new Size(120, 25);
        txtPrice.TabIndex = 1;
        txtPrice.TextAlign = HorizontalAlignment.Right;
        txtPrice.TextChanged += txtPrice_TextChanged;
        //
        // lblPriceError
        //
        lblPriceError.Anchor = AnchorStyles.Left;
        lblPriceError.AutoSize = true;
        lblPriceError.Margin = new Padding(0, 4, 0, 4);
        lblPriceError.Name = "lblPriceError";
        lblPriceError.TabIndex = 2;
        //
        // lblCostCaption
        //
        lblCostCaption.Anchor = AnchorStyles.Left;
        lblCostCaption.AutoSize = true;
        lblCostCaption.Margin = new Padding(0, 4, 8, 4);
        lblCostCaption.Name = "lblCostCaption";
        lblCostCaption.TabIndex = 3;
        lblCostCaption.Text = "Product cost (₱)";
        //
        // txtCost
        //
        txtCost.AccessibleName = "Product cost (₱)";
        txtCost.Anchor = AnchorStyles.Left;
        txtCost.Margin = new Padding(0, 4, 8, 4);
        txtCost.MaxLength = 20;
        txtCost.Name = "txtCost";
        txtCost.Size = new Size(120, 25);
        txtCost.TabIndex = 4;
        txtCost.TextAlign = HorizontalAlignment.Right;
        txtCost.TextChanged += txtCost_TextChanged;
        //
        // lblCostError
        //
        lblCostError.Anchor = AnchorStyles.Left;
        lblCostError.AutoSize = true;
        lblCostError.Margin = new Padding(0, 4, 0, 4);
        lblCostError.Name = "lblCostError";
        lblCostError.TabIndex = 5;
        //
        // lblPackagingCaption
        //
        lblPackagingCaption.Anchor = AnchorStyles.Left;
        lblPackagingCaption.AutoSize = true;
        lblPackagingCaption.Margin = new Padding(0, 4, 8, 4);
        lblPackagingCaption.Name = "lblPackagingCaption";
        lblPackagingCaption.TabIndex = 6;
        lblPackagingCaption.Text = "Packaging cost (₱)";
        //
        // txtPackaging
        //
        txtPackaging.AccessibleName = "Packaging cost (₱)";
        txtPackaging.Anchor = AnchorStyles.Left;
        txtPackaging.Margin = new Padding(0, 4, 8, 4);
        txtPackaging.MaxLength = 20;
        txtPackaging.Name = "txtPackaging";
        txtPackaging.Size = new Size(120, 25);
        txtPackaging.TabIndex = 7;
        txtPackaging.TextAlign = HorizontalAlignment.Right;
        txtPackaging.TextChanged += txtPackaging_TextChanged;
        //
        // lblPackagingError
        //
        lblPackagingError.Anchor = AnchorStyles.Left;
        lblPackagingError.AutoSize = true;
        lblPackagingError.Margin = new Padding(0, 4, 0, 4);
        lblPackagingError.Name = "lblPackagingError";
        lblPackagingError.TabIndex = 8;
        //
        // lblHelp
        //
        lblHelp.AutoSize = true;
        lblHelp.Margin = new Padding(0, 4, 0, 12);
        lblHelp.Name = "lblHelp";
        lblHelp.TabIndex = 9;
        //
        // lblFeeCaption
        //
        lblFeeCaption.Anchor = AnchorStyles.Left;
        lblFeeCaption.AutoSize = true;
        lblFeeCaption.Margin = new Padding(0, 4, 8, 4);
        lblFeeCaption.Name = "lblFeeCaption";
        lblFeeCaption.TabIndex = 10;
        lblFeeCaption.Text = "Platform fee (5%)";
        //
        // lblFee
        //
        lblFee.Anchor = AnchorStyles.Right;
        lblFee.AutoSize = true;
        lblFee.Margin = new Padding(0, 4, 8, 4);
        lblFee.Name = "lblFee";
        lblFee.TabIndex = 11;
        //
        // lblProfitCaption
        //
        lblProfitCaption.Anchor = AnchorStyles.Left;
        lblProfitCaption.AutoSize = true;
        lblProfitCaption.Margin = new Padding(0, 4, 8, 4);
        lblProfitCaption.Name = "lblProfitCaption";
        lblProfitCaption.TabIndex = 12;
        lblProfitCaption.Text = "Net profit";
        //
        // lblProfit
        //
        lblProfit.Anchor = AnchorStyles.Right;
        lblProfit.AutoSize = true;
        lblProfit.Margin = new Padding(0, 4, 8, 4);
        lblProfit.Name = "lblProfit";
        lblProfit.TabIndex = 13;
        //
        // lblMarginCaption
        //
        lblMarginCaption.Anchor = AnchorStyles.Left;
        lblMarginCaption.AutoSize = true;
        lblMarginCaption.Margin = new Padding(0, 4, 8, 4);
        lblMarginCaption.Name = "lblMarginCaption";
        lblMarginCaption.TabIndex = 14;
        lblMarginCaption.Text = "Margin";
        //
        // lblMargin
        //
        lblMargin.Anchor = AnchorStyles.Right;
        lblMargin.AutoSize = true;
        lblMargin.Margin = new Padding(0, 4, 8, 4);
        lblMargin.Name = "lblMargin";
        lblMargin.TabIndex = 15;
        //
        // lblLoss
        //
        lblLoss.AutoSize = true;
        lblLoss.Margin = new Padding(0, 4, 0, 0);
        lblLoss.Name = "lblLoss";
        lblLoss.TabIndex = 16;
        //
        // MarginCalculator
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        Controls.Add(layoutMain);
        Name = "MarginCalculator";
        Size = new Size(576, 288);
        layoutMain.ResumeLayout(false);
        layoutMain.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TableLayoutPanel layoutMain;
    private Label lblPriceCaption;
    private TextBox txtPrice;
    private Label lblPriceError;
    private Label lblCostCaption;
    private TextBox txtCost;
    private Label lblCostError;
    private Label lblPackagingCaption;
    private TextBox txtPackaging;
    private Label lblPackagingError;
    private Label lblHelp;
    private Label lblFeeCaption;
    private Label lblFee;
    private Label lblProfitCaption;
    private Label lblProfit;
    private Label lblMarginCaption;
    private Label lblMargin;
    private Label lblLoss;
}
