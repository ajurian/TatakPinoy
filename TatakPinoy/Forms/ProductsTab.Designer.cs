namespace TatakPinoy.Forms;

partial class ProductsTab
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
        flowToolbar = new FlowLayoutPanel();
        btnAddProduct = new Button();
        lblAddProductNote = new Label();
        btnEditProduct = new Button();
        btnHide = new Button();
        lblHideNote = new Label();
        pnlGrid = new Panel();
        lblEmpty = new Label();
        dgvProducts = new DataGridView();
        colCode = new DataGridViewTextBoxColumn();
        colName = new DataGridViewTextBoxColumn();
        colCategory = new DataGridViewTextBoxColumn();
        colPrice = new DataGridViewTextBoxColumn();
        colStock = new DataGridViewTextBoxColumn();
        colOriginTag = new DataGridViewTextBoxColumn();
        colCatalog = new DataGridViewTextBoxColumn();
        flowToolbar.SuspendLayout();
        pnlGrid.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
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
        // flowToolbar
        //
        flowToolbar.AutoSize = true;
        flowToolbar.Controls.Add(btnAddProduct);
        flowToolbar.Controls.Add(lblAddProductNote);
        flowToolbar.Controls.Add(btnEditProduct);
        flowToolbar.Controls.Add(btnHide);
        flowToolbar.Controls.Add(lblHideNote);
        flowToolbar.Dock = DockStyle.Top;
        flowToolbar.Margin = new Padding(0);
        flowToolbar.Name = "flowToolbar";
        flowToolbar.Padding = new Padding(0, 0, 0, 16);
        flowToolbar.TabIndex = 0;
        flowToolbar.WrapContents = false;
        //
        // btnAddProduct
        //
        btnAddProduct.Margin = new Padding(0, 0, 8, 0);
        btnAddProduct.Name = "btnAddProduct";
        btnAddProduct.TabIndex = 0;
        btnAddProduct.Text = "Add Product";
        btnAddProduct.Click += btnAddProduct_Click;
        //
        // lblAddProductNote
        //
        lblAddProductNote.Anchor = AnchorStyles.Left;
        lblAddProductNote.AutoSize = true;
        lblAddProductNote.Margin = new Padding(0, 0, 24, 0);
        lblAddProductNote.Name = "lblAddProductNote";
        lblAddProductNote.Visible = false;
        //
        // btnEditProduct
        //
        btnEditProduct.Margin = new Padding(0, 0, 8, 0);
        btnEditProduct.Name = "btnEditProduct";
        btnEditProduct.TabIndex = 1;
        btnEditProduct.Text = "Edit product";
        btnEditProduct.Click += btnEditProduct_Click;
        //
        // btnHide
        //
        btnHide.Margin = new Padding(0, 0, 8, 0);
        btnHide.Name = "btnHide";
        btnHide.TabIndex = 2;
        btnHide.Text = "Hide";
        btnHide.Click += btnHide_Click;
        //
        // lblHideNote
        //
        lblHideNote.Anchor = AnchorStyles.Left;
        lblHideNote.AutoSize = true;
        lblHideNote.Margin = new Padding(0);
        lblHideNote.Name = "lblHideNote";
        lblHideNote.Visible = false;
        //
        // pnlGrid
        //
        pnlGrid.Controls.Add(lblEmpty);
        pnlGrid.Controls.Add(dgvProducts);
        pnlGrid.Dock = DockStyle.Fill;
        pnlGrid.Name = "pnlGrid";
        pnlGrid.TabIndex = 1;
        //
        // lblEmpty
        //
        lblEmpty.Dock = DockStyle.Fill;
        lblEmpty.Name = "lblEmpty";
        lblEmpty.TextAlign = ContentAlignment.MiddleCenter;
        lblEmpty.Visible = false;
        //
        // dgvProducts
        //
        dgvProducts.AccessibleName = "Your products";
        dgvProducts.Columns.AddRange(new DataGridViewColumn[] { colCode, colName, colCategory, colPrice, colStock, colOriginTag, colCatalog });
        dgvProducts.Dock = DockStyle.Fill;
        dgvProducts.Name = "dgvProducts";
        dgvProducts.TabIndex = 0;
        dgvProducts.CellDoubleClick += dgvProducts_CellDoubleClick;
        dgvProducts.SelectionChanged += dgvProducts_SelectionChanged;
        //
        // colCode
        //
        colCode.FillWeight = 60F;
        colCode.HeaderText = "Code";
        colCode.Name = "colCode";
        colCode.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // colName
        //
        colName.FillWeight = 160F;
        colName.HeaderText = "Name";
        colName.Name = "colName";
        colName.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // colCategory
        //
        colCategory.FillWeight = 90F;
        colCategory.HeaderText = "Category";
        colCategory.Name = "colCategory";
        colCategory.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // colPrice
        //
        colPrice.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        colPrice.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
        colPrice.FillWeight = 70F;
        colPrice.HeaderText = "Price";
        colPrice.Name = "colPrice";
        colPrice.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // colStock
        //
        colStock.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        colStock.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
        colStock.FillWeight = 70F;
        colStock.HeaderText = "Stock";
        colStock.Name = "colStock";
        colStock.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // colOriginTag
        //
        colOriginTag.FillWeight = 80F;
        colOriginTag.HeaderText = "Origin tag";
        colOriginTag.Name = "colOriginTag";
        colOriginTag.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // colCatalog
        //
        colCatalog.FillWeight = 90F;
        colCatalog.HeaderText = "Catalog";
        colCatalog.Name = "colCatalog";
        colCatalog.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // ProductsTab
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        Controls.Add(pnlGrid);
        Controls.Add(flowToolbar);
        Controls.Add(lblStatus);
        Name = "ProductsTab";
        Size = new Size(1000, 560);
        flowToolbar.ResumeLayout(false);
        flowToolbar.PerformLayout();
        pnlGrid.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblStatus;
    private FlowLayoutPanel flowToolbar;
    private Button btnAddProduct;
    private Label lblAddProductNote;
    private Button btnEditProduct;
    private Button btnHide;
    private Label lblHideNote;
    private Panel pnlGrid;
    private Label lblEmpty;
    private DataGridView dgvProducts;
    private DataGridViewTextBoxColumn colCode;
    private DataGridViewTextBoxColumn colName;
    private DataGridViewTextBoxColumn colCategory;
    private DataGridViewTextBoxColumn colPrice;
    private DataGridViewTextBoxColumn colStock;
    private DataGridViewTextBoxColumn colOriginTag;
    private DataGridViewTextBoxColumn colCatalog;
}
