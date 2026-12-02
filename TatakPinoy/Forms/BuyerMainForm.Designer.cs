namespace TatakPinoy.Forms;

partial class BuyerMainForm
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
        if (disposing)
            DisposeCards();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        pnlContent = new Panel();
        pnlMain = new Panel();
        pnlGrid = new Panel();
        flowCards = new FlowLayoutPanel();
        layoutEmpty = new TableLayoutPanel();
        lblEmptyHeading = new Label();
        btnEmptyClear = new Button();
        lblStatus = new Label();
        flowSearch = new FlowLayoutPanel();
        txtSearch = new TextBox();
        lblCount = new Label();
        lblSort = new Label();
        cboSort = new ComboBox();
        pnlFilters = new Panel();
        flowFilters = new FlowLayoutPanel();
        lblCategory = new Label();
        cboCategory = new ComboBox();
        lblRegion = new Label();
        cboRegion = new ComboBox();
        lblOrigin = new Label();
        chkPhMade = new CheckBox();
        chkPhDesigned = new CheckBox();
        chkImport = new CheckBox();
        lblPrice = new Label();
        flowPrice = new FlowLayoutPanel();
        numMinPrice = new NumericUpDown();
        lblPriceDash = new Label();
        numMaxPrice = new NumericUpDown();
        btnClearFilters = new Button();
        pnlContent.SuspendLayout();
        pnlMain.SuspendLayout();
        pnlGrid.SuspendLayout();
        layoutEmpty.SuspendLayout();
        flowSearch.SuspendLayout();
        pnlFilters.SuspendLayout();
        flowFilters.SuspendLayout();
        flowPrice.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numMinPrice).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numMaxPrice).BeginInit();
        SuspendLayout();
        //
        // pnlContent
        //
        pnlContent.Controls.Add(pnlMain);
        pnlContent.Controls.Add(pnlFilters);
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Name = "pnlContent";
        pnlContent.Padding = new Padding(24);
        pnlContent.TabIndex = 1;
        //
        // pnlMain
        //
        pnlMain.Controls.Add(pnlGrid);
        pnlMain.Controls.Add(lblStatus);
        pnlMain.Controls.Add(flowSearch);
        pnlMain.Dock = DockStyle.Fill;
        pnlMain.Name = "pnlMain";
        pnlMain.Padding = new Padding(16, 0, 0, 0);
        pnlMain.TabIndex = 1;
        //
        // pnlGrid
        //
        pnlGrid.Controls.Add(flowCards);
        pnlGrid.Controls.Add(layoutEmpty);
        pnlGrid.Dock = DockStyle.Fill;
        pnlGrid.Name = "pnlGrid";
        pnlGrid.TabIndex = 2;
        //
        // flowCards
        //
        flowCards.AccessibleName = "Products";
        flowCards.AutoScroll = true;
        flowCards.Dock = DockStyle.Fill;
        flowCards.Name = "flowCards";
        flowCards.TabIndex = 0;
        //
        // layoutEmpty
        //
        layoutEmpty.ColumnCount = 1;
        layoutEmpty.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layoutEmpty.Controls.Add(lblEmptyHeading, 0, 1);
        layoutEmpty.Controls.Add(btnEmptyClear, 0, 2);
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
        // lblEmptyHeading
        //
        lblEmptyHeading.Anchor = AnchorStyles.None;
        lblEmptyHeading.AutoSize = true;
        lblEmptyHeading.Margin = new Padding(0, 0, 0, 16);
        lblEmptyHeading.Name = "lblEmptyHeading";
        lblEmptyHeading.Text = "No products match these filters";
        //
        // btnEmptyClear
        //
        btnEmptyClear.Anchor = AnchorStyles.None;
        btnEmptyClear.Name = "btnEmptyClear";
        btnEmptyClear.TabIndex = 0;
        btnEmptyClear.Text = "Clear filters";
        btnEmptyClear.Click += btnClearFilters_Click;
        //
        // lblStatus
        //
        lblStatus.AutoSize = false;
        lblStatus.Dock = DockStyle.Top;
        lblStatus.Margin = new Padding(0);
        lblStatus.Name = "lblStatus";
        lblStatus.Padding = new Padding(8, 0, 0, 0);
        lblStatus.Size = new Size(900, 28);
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        //
        // flowSearch
        //
        flowSearch.AutoSize = true;
        flowSearch.Controls.Add(txtSearch);
        flowSearch.Controls.Add(lblCount);
        flowSearch.Controls.Add(lblSort);
        flowSearch.Controls.Add(cboSort);
        flowSearch.Dock = DockStyle.Top;
        flowSearch.Name = "flowSearch";
        flowSearch.Padding = new Padding(8, 0, 0, 0);
        flowSearch.TabIndex = 0;
        flowSearch.WrapContents = false;
        //
        // txtSearch
        //
        txtSearch.AccessibleName = "Search products or brands";
        txtSearch.Margin = new Padding(0, 0, 16, 0);
        txtSearch.Name = "txtSearch";
        txtSearch.PlaceholderText = "Search products or brands";
        txtSearch.Size = new Size(480, 25);
        txtSearch.TabIndex = 0;
        txtSearch.TextChanged += Filter_Changed;
        //
        // lblCount: its minimum width keeps "Sort by" still while the count changes.
        //
        lblCount.Anchor = AnchorStyles.Left;
        lblCount.AutoSize = true;
        lblCount.Margin = new Padding(0, 0, 16, 0);
        lblCount.MinimumSize = new Size(96, 0);
        lblCount.Name = "lblCount";
        //
        // lblSort
        //
        lblSort.Anchor = AnchorStyles.Left;
        lblSort.AutoSize = true;
        lblSort.Margin = new Padding(0, 0, 8, 0);
        lblSort.Name = "lblSort";
        lblSort.TabIndex = 1;
        lblSort.Text = "Sort by";
        //
        // cboSort
        //
        cboSort.AccessibleName = "Sort by";
        cboSort.DropDownStyle = ComboBoxStyle.DropDownList;
        cboSort.Margin = new Padding(0);
        cboSort.Name = "cboSort";
        cboSort.Size = new Size(200, 25);
        cboSort.TabIndex = 2;
        cboSort.SelectedIndexChanged += Filter_Changed;
        //
        // pnlFilters
        //
        pnlFilters.Controls.Add(flowFilters);
        pnlFilters.Dock = DockStyle.Left;
        pnlFilters.Name = "pnlFilters";
        pnlFilters.Padding = new Padding(16);
        pnlFilters.Size = new Size(260, 600);
        pnlFilters.TabIndex = 0;
        //
        // flowFilters
        //
        flowFilters.AutoScroll = true;
        flowFilters.Controls.Add(lblCategory);
        flowFilters.Controls.Add(cboCategory);
        flowFilters.Controls.Add(lblRegion);
        flowFilters.Controls.Add(cboRegion);
        flowFilters.Controls.Add(lblOrigin);
        flowFilters.Controls.Add(chkPhMade);
        flowFilters.Controls.Add(chkPhDesigned);
        flowFilters.Controls.Add(chkImport);
        flowFilters.Controls.Add(lblPrice);
        flowFilters.Controls.Add(flowPrice);
        flowFilters.Controls.Add(btnClearFilters);
        flowFilters.Dock = DockStyle.Fill;
        flowFilters.FlowDirection = FlowDirection.TopDown;
        flowFilters.Name = "flowFilters";
        flowFilters.TabIndex = 0;
        flowFilters.WrapContents = false;
        //
        // lblCategory
        //
        lblCategory.AutoSize = true;
        lblCategory.Margin = new Padding(0, 0, 0, 4);
        lblCategory.Name = "lblCategory";
        lblCategory.TabIndex = 0;
        lblCategory.Text = "Category";
        //
        // cboCategory
        //
        cboCategory.AccessibleName = "Category";
        cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        cboCategory.Margin = new Padding(0, 0, 0, 16);
        cboCategory.Name = "cboCategory";
        cboCategory.Size = new Size(224, 25);
        cboCategory.TabIndex = 1;
        cboCategory.SelectedIndexChanged += Filter_Changed;
        //
        // lblRegion
        //
        lblRegion.AutoSize = true;
        lblRegion.Margin = new Padding(0, 0, 0, 4);
        lblRegion.Name = "lblRegion";
        lblRegion.TabIndex = 2;
        lblRegion.Text = "Brand from";
        //
        // cboRegion
        //
        cboRegion.AccessibleName = "Brand from";
        cboRegion.DropDownHeight = 320;
        cboRegion.DropDownStyle = ComboBoxStyle.DropDownList;
        cboRegion.DropDownWidth = 420;
        cboRegion.IntegralHeight = false;
        cboRegion.Margin = new Padding(0, 0, 0, 16);
        cboRegion.Name = "cboRegion";
        cboRegion.Size = new Size(224, 25);
        cboRegion.TabIndex = 3;
        cboRegion.SelectedIndexChanged += Filter_Changed;
        //
        // lblOrigin
        //
        lblOrigin.AutoSize = true;
        lblOrigin.Margin = new Padding(0, 0, 0, 4);
        lblOrigin.Name = "lblOrigin";
        lblOrigin.Text = "Origin";
        //
        // chkPhMade
        //
        chkPhMade.AutoSize = true;
        chkPhMade.Margin = new Padding(0, 0, 0, 8);
        chkPhMade.MinimumSize = new Size(0, 24);
        chkPhMade.Name = "chkPhMade";
        chkPhMade.TabIndex = 4;
        chkPhMade.Text = "PH-Made";
        chkPhMade.CheckedChanged += Filter_Changed;
        //
        // chkPhDesigned
        //
        chkPhDesigned.AutoSize = true;
        chkPhDesigned.Margin = new Padding(0, 0, 0, 8);
        chkPhDesigned.MinimumSize = new Size(0, 24);
        chkPhDesigned.Name = "chkPhDesigned";
        chkPhDesigned.TabIndex = 5;
        chkPhDesigned.Text = "PH-Designed";
        chkPhDesigned.CheckedChanged += Filter_Changed;
        //
        // chkImport
        //
        chkImport.AutoSize = true;
        chkImport.Margin = new Padding(0, 0, 0, 16);
        chkImport.MinimumSize = new Size(0, 24);
        chkImport.Name = "chkImport";
        chkImport.TabIndex = 6;
        chkImport.Text = "Disclosed Import";
        chkImport.CheckedChanged += Filter_Changed;
        //
        // lblPrice
        //
        lblPrice.AutoSize = true;
        lblPrice.Margin = new Padding(0, 0, 0, 4);
        lblPrice.Name = "lblPrice";
        lblPrice.Text = "Price (₱)";
        //
        // flowPrice
        //
        flowPrice.AutoSize = true;
        flowPrice.Controls.Add(numMinPrice);
        flowPrice.Controls.Add(lblPriceDash);
        flowPrice.Controls.Add(numMaxPrice);
        flowPrice.Margin = new Padding(0, 0, 0, 24);
        flowPrice.Name = "flowPrice";
        flowPrice.TabIndex = 7;
        flowPrice.WrapContents = false;
        //
        // numMinPrice
        //
        numMinPrice.AccessibleName = "Minimum price";
        numMinPrice.Increment = new decimal(new int[] { 100, 0, 0, 0 });
        numMinPrice.Margin = new Padding(0);
        numMinPrice.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        numMinPrice.Name = "numMinPrice";
        numMinPrice.Size = new Size(100, 25);
        numMinPrice.TabIndex = 0;
        numMinPrice.ThousandsSeparator = true;
        numMinPrice.ValueChanged += numMinPrice_ValueChanged;
        //
        // lblPriceDash
        //
        lblPriceDash.Anchor = AnchorStyles.Left;
        lblPriceDash.AutoSize = true;
        lblPriceDash.Margin = new Padding(4, 0, 4, 0);
        lblPriceDash.Name = "lblPriceDash";
        lblPriceDash.Text = "–";
        //
        // numMaxPrice
        //
        numMaxPrice.AccessibleName = "Maximum price";
        numMaxPrice.Increment = new decimal(new int[] { 100, 0, 0, 0 });
        numMaxPrice.Margin = new Padding(0);
        numMaxPrice.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        numMaxPrice.Name = "numMaxPrice";
        numMaxPrice.Size = new Size(100, 25);
        numMaxPrice.TabIndex = 1;
        numMaxPrice.ThousandsSeparator = true;
        numMaxPrice.Value = new decimal(new int[] { 100000, 0, 0, 0 });
        numMaxPrice.ValueChanged += numMaxPrice_ValueChanged;
        //
        // btnClearFilters
        //
        btnClearFilters.Margin = new Padding(0);
        btnClearFilters.Name = "btnClearFilters";
        btnClearFilters.TabIndex = 8;
        btnClearFilters.Text = "Clear filters";
        btnClearFilters.Click += btnClearFilters_Click;
        //
        // BuyerMainForm
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1280, 720);
        Controls.Add(pnlContent);
        Name = "BuyerMainForm";
        Text = "Tatak Pinoy";
        pnlContent.ResumeLayout(false);
        pnlMain.ResumeLayout(false);
        pnlMain.PerformLayout();
        pnlGrid.ResumeLayout(false);
        layoutEmpty.ResumeLayout(false);
        layoutEmpty.PerformLayout();
        flowSearch.ResumeLayout(false);
        flowSearch.PerformLayout();
        pnlFilters.ResumeLayout(false);
        flowFilters.ResumeLayout(false);
        flowFilters.PerformLayout();
        flowPrice.ResumeLayout(false);
        flowPrice.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numMinPrice).EndInit();
        ((System.ComponentModel.ISupportInitialize)numMaxPrice).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private Panel pnlContent;
    private Panel pnlMain;
    private Panel pnlGrid;
    private FlowLayoutPanel flowCards;
    private TableLayoutPanel layoutEmpty;
    private Label lblEmptyHeading;
    private Button btnEmptyClear;
    private Label lblStatus;
    private FlowLayoutPanel flowSearch;
    private TextBox txtSearch;
    private Label lblCount;
    private Label lblSort;
    private ComboBox cboSort;
    private Panel pnlFilters;
    private FlowLayoutPanel flowFilters;
    private Label lblCategory;
    private ComboBox cboCategory;
    private Label lblRegion;
    private ComboBox cboRegion;
    private Label lblOrigin;
    private CheckBox chkPhMade;
    private CheckBox chkPhDesigned;
    private CheckBox chkImport;
    private Label lblPrice;
    private FlowLayoutPanel flowPrice;
    private NumericUpDown numMinPrice;
    private Label lblPriceDash;
    private NumericUpDown numMaxPrice;
    private Button btnClearFilters;
}
