namespace TatakPinoy.Forms;

partial class CartForm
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
        DataGridViewCellStyle moneyStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle lineTotalStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle quantityStyle = new DataGridViewCellStyle();
        layoutMain = new TableLayoutPanel();
        lblTitle = new Label();
        pnlGrid = new Panel();
        layoutEmpty = new TableLayoutPanel();
        lblEmpty = new Label();
        btnBrowse = new Button();
        dgvCart = new DataGridView();
        colProduct = new DataGridViewTextBoxColumn();
        colBrand = new DataGridViewTextBoxColumn();
        colUnitPrice = new DataGridViewTextBoxColumn();
        colQuantity = new DataGridViewTextBoxColumn();
        colNote = new DataGridViewTextBoxColumn();
        colLineTotal = new DataGridViewTextBoxColumn();
        flowUnder = new FlowLayoutPanel();
        lblQtyError = new Label();
        lblItems = new Label();
        lblShipping = new Label();
        lblBlockedNote = new Label();
        lblStatus = new Label();
        flowFooter = new FlowLayoutPanel();
        btnContinue = new Button();
        btnRemove = new Button();
        btnCheckout = new Button();
        layoutMain.SuspendLayout();
        pnlGrid.SuspendLayout();
        layoutEmpty.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
        flowUnder.SuspendLayout();
        flowFooter.SuspendLayout();
        SuspendLayout();
        //
        // layoutMain
        //
        layoutMain.ColumnCount = 1;
        layoutMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layoutMain.Controls.Add(lblTitle, 0, 0);
        layoutMain.Controls.Add(pnlGrid, 0, 1);
        layoutMain.Controls.Add(flowUnder, 0, 2);
        layoutMain.Dock = DockStyle.Fill;
        layoutMain.Name = "layoutMain";
        layoutMain.Padding = new Padding(24, 24, 24, 0);
        layoutMain.RowCount = 3;
        layoutMain.RowStyles.Add(new RowStyle());
        layoutMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layoutMain.RowStyles.Add(new RowStyle());
        layoutMain.TabIndex = 0;
        //
        // lblTitle
        //
        lblTitle.AutoSize = true;
        lblTitle.Margin = new Padding(0, 0, 0, 16);
        lblTitle.Name = "lblTitle";
        lblTitle.Text = "Your cart";
        //
        // pnlGrid
        //
        pnlGrid.Controls.Add(layoutEmpty);
        pnlGrid.Controls.Add(dgvCart);
        pnlGrid.Dock = DockStyle.Fill;
        pnlGrid.Margin = new Padding(0);
        pnlGrid.Name = "pnlGrid";
        pnlGrid.TabIndex = 0;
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
        // dgvCart
        //
        dgvCart.AccessibleName = "Your cart";
        dgvCart.Columns.AddRange(new DataGridViewColumn[] { colProduct, colBrand, colUnitPrice, colQuantity, colNote, colLineTotal });
        dgvCart.Dock = DockStyle.Fill;
        dgvCart.Name = "dgvCart";
        dgvCart.TabIndex = 0;
        dgvCart.CellDoubleClick += dgvCart_CellDoubleClick;
        dgvCart.CellValueChanged += dgvCart_CellValueChanged;
        dgvCart.DataError += dgvCart_DataError;
        dgvCart.SelectionChanged += dgvCart_SelectionChanged;
        //
        // colProduct
        //
        colProduct.FillWeight = 30F;
        colProduct.HeaderText = "Product";
        colProduct.Name = "colProduct";
        colProduct.ReadOnly = true;
        colProduct.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // colBrand
        //
        colBrand.FillWeight = 20F;
        colBrand.HeaderText = "Brand";
        colBrand.Name = "colBrand";
        colBrand.ReadOnly = true;
        colBrand.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // colUnitPrice
        //
        moneyStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        colUnitPrice.DefaultCellStyle = moneyStyle;
        colUnitPrice.FillWeight = 14F;
        colUnitPrice.HeaderText = "Unit price";
        colUnitPrice.Name = "colUnitPrice";
        colUnitPrice.ReadOnly = true;
        colUnitPrice.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // colQuantity
        //
        quantityStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        colQuantity.DefaultCellStyle = quantityStyle;
        colQuantity.FillWeight = 11F;
        colQuantity.HeaderText = "Quantity";
        colQuantity.MaxInputLength = 6;
        colQuantity.Name = "colQuantity";
        colQuantity.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // colNote
        //
        colNote.FillWeight = 11F;
        colNote.HeaderText = "Note";
        colNote.Name = "colNote";
        colNote.ReadOnly = true;
        colNote.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // colLineTotal
        //
        lineTotalStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        colLineTotal.DefaultCellStyle = lineTotalStyle;
        colLineTotal.FillWeight = 14F;
        colLineTotal.HeaderText = "Line total";
        colLineTotal.Name = "colLineTotal";
        colLineTotal.ReadOnly = true;
        colLineTotal.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // flowUnder
        //
        flowUnder.AutoSize = true;
        flowUnder.Controls.Add(lblQtyError);
        flowUnder.Controls.Add(lblItems);
        flowUnder.Controls.Add(lblShipping);
        flowUnder.Controls.Add(lblStatus);
        flowUnder.Dock = DockStyle.Fill;
        flowUnder.FlowDirection = FlowDirection.TopDown;
        flowUnder.Margin = new Padding(0, 8, 0, 0);
        flowUnder.Name = "flowUnder";
        flowUnder.TabIndex = 1;
        flowUnder.WrapContents = false;
        //
        // lblQtyError
        //
        lblQtyError.AutoSize = true;
        lblQtyError.Margin = new Padding(0, 0, 0, 4);
        lblQtyError.MaximumSize = new Size(900, 0);
        lblQtyError.MinimumSize = new Size(0, 24);
        lblQtyError.Name = "lblQtyError";
        lblQtyError.TextAlign = ContentAlignment.MiddleLeft;
        lblQtyError.UseMnemonic = false;
        //
        // lblItems
        //
        lblItems.AutoSize = true;
        lblItems.Margin = new Padding(0, 0, 0, 4);
        lblItems.Name = "lblItems";
        //
        // lblShipping
        //
        lblShipping.AutoSize = true;
        lblShipping.Margin = new Padding(0, 0, 0, 8);
        lblShipping.Name = "lblShipping";
        //
        // lblBlockedNote
        //
        lblBlockedNote.Anchor = AnchorStyles.Right;
        lblBlockedNote.AutoSize = true;
        lblBlockedNote.Margin = new Padding(8, 0, 0, 0);
        lblBlockedNote.MaximumSize = new Size(400, 0);
        lblBlockedNote.Name = "lblBlockedNote";
        lblBlockedNote.UseMnemonic = false;
        //
        // lblStatus
        //
        lblStatus.AutoSize = true;
        lblStatus.Margin = new Padding(0);
        lblStatus.MaximumSize = new Size(900, 0);
        lblStatus.Name = "lblStatus";
        //
        // flowFooter
        //
        flowFooter.AutoSize = true;
        flowFooter.Controls.Add(btnCheckout);
        flowFooter.Controls.Add(lblBlockedNote);
        flowFooter.Controls.Add(btnContinue);
        flowFooter.Controls.Add(btnRemove);
        flowFooter.Dock = DockStyle.Bottom;
        flowFooter.FlowDirection = FlowDirection.RightToLeft;
        flowFooter.Name = "flowFooter";
        flowFooter.Padding = new Padding(16);
        flowFooter.TabIndex = 1;
        flowFooter.WrapContents = false;
        //
        // btnContinue
        //
        btnContinue.Anchor = AnchorStyles.Right;
        btnContinue.DialogResult = DialogResult.Cancel;
        btnContinue.Margin = new Padding(8, 0, 0, 0);
        btnContinue.Name = "btnContinue";
        btnContinue.TabIndex = 1;
        btnContinue.Text = "Continue shopping";
        //
        // btnRemove
        //
        btnRemove.Anchor = AnchorStyles.Right;
        btnRemove.Margin = new Padding(0);
        btnRemove.Name = "btnRemove";
        btnRemove.TabIndex = 0;
        btnRemove.Text = "Remove";
        btnRemove.Click += btnRemove_Click;
        //
        // btnCheckout
        //
        btnCheckout.Anchor = AnchorStyles.Right;
        btnCheckout.Margin = new Padding(8, 0, 0, 0);
        btnCheckout.Name = "btnCheckout";
        btnCheckout.TabIndex = 2;
        btnCheckout.Text = "Checkout";
        btnCheckout.Click += btnCheckout_Click;
        //
        // CartForm
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        AcceptButton = btnCheckout;
        CancelButton = btnContinue;
        ClientSize = new Size(960, 600);
        Controls.Add(layoutMain);
        Controls.Add(flowFooter);
        MinimizeBox = false;
        MinimumSize = new Size(720, 480);
        Name = "CartForm";
        ShowIcon = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Your cart";
        layoutMain.ResumeLayout(false);
        layoutMain.PerformLayout();
        pnlGrid.ResumeLayout(false);
        layoutEmpty.ResumeLayout(false);
        layoutEmpty.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
        flowUnder.ResumeLayout(false);
        flowUnder.PerformLayout();
        flowFooter.ResumeLayout(false);
        flowFooter.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TableLayoutPanel layoutMain;
    private Label lblTitle;
    private Panel pnlGrid;
    private TableLayoutPanel layoutEmpty;
    private Label lblEmpty;
    private Button btnBrowse;
    private DataGridView dgvCart;
    private DataGridViewTextBoxColumn colProduct;
    private DataGridViewTextBoxColumn colBrand;
    private DataGridViewTextBoxColumn colUnitPrice;
    private DataGridViewTextBoxColumn colQuantity;
    private DataGridViewTextBoxColumn colNote;
    private DataGridViewTextBoxColumn colLineTotal;
    private FlowLayoutPanel flowUnder;
    private Label lblQtyError;
    private Label lblItems;
    private Label lblShipping;
    private Label lblBlockedNote;
    private Label lblStatus;
    private FlowLayoutPanel flowFooter;
    private Button btnContinue;
    private Button btnRemove;
    private Button btnCheckout;
}
