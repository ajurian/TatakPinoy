namespace TatakPinoy.Forms;

partial class ProductEditForm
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
        pnlContent = new Panel();
        layoutContent = new TableLayoutPanel();
        lblTitle = new Label();
        grpProduct = new GroupBox();
        layoutProduct = new TableLayoutPanel();
        lblName = new Label();
        txtName = new TextBox();
        lblNameError = new Label();
        lblCategory = new Label();
        cboCategory = new ComboBox();
        lblCategoryError = new Label();
        lblPrice = new Label();
        numPrice = new NumericUpDown();
        lblPriceError = new Label();
        lblStock = new Label();
        numStock = new NumericUpDown();
        lblStockError = new Label();
        lblDescription = new Label();
        txtDescription = new TextBox();
        lblDescriptionError = new Label();
        lblMaterials = new Label();
        txtMaterials = new TextBox();
        lblMaterialsError = new Label();
        lblImage = new Label();
        flowImage = new FlowLayoutPanel();
        pnlImage = new Panel();
        lblImageMissing = new Label();
        picImage = new PictureBox();
        btnBrowse = new Button();
        lblImageError = new Label();
        grpOrigin = new GroupBox();
        layoutOrigin = new TableLayoutPanel();
        lblOriginTag = new Label();
        flowOriginTag = new FlowLayoutPanel();
        cboOriginTag = new ComboBox();
        lblOriginHelp = new Label();
        lblOriginTagError = new Label();
        lblProvince = new Label();
        cboProvince = new ComboBox();
        lblProvinceError = new Label();
        lblCountry = new Label();
        txtCountry = new TextBox();
        lblCountryError = new Label();
        flowFooter = new FlowLayoutPanel();
        btnSave = new Button();
        btnCancel = new Button();
        pnlContent.SuspendLayout();
        layoutContent.SuspendLayout();
        grpProduct.SuspendLayout();
        layoutProduct.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numPrice).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numStock).BeginInit();
        flowImage.SuspendLayout();
        pnlImage.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picImage).BeginInit();
        grpOrigin.SuspendLayout();
        layoutOrigin.SuspendLayout();
        flowOriginTag.SuspendLayout();
        flowFooter.SuspendLayout();
        SuspendLayout();
        //
        // pnlContent
        //
        pnlContent.AutoScroll = true;
        pnlContent.Controls.Add(layoutContent);
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Name = "pnlContent";
        pnlContent.Padding = new Padding(16, 16, 16, 0);
        pnlContent.TabIndex = 0;
        //
        // layoutContent
        //
        layoutContent.AutoSize = true;
        layoutContent.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        layoutContent.ColumnCount = 1;
        layoutContent.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        layoutContent.Controls.Add(lblTitle, 0, 0);
        layoutContent.Controls.Add(grpProduct, 0, 1);
        layoutContent.Controls.Add(grpOrigin, 0, 2);
        layoutContent.Location = new Point(16, 16);
        layoutContent.Name = "layoutContent";
        layoutContent.RowCount = 3;
        layoutContent.RowStyles.Add(new RowStyle());
        layoutContent.RowStyles.Add(new RowStyle());
        layoutContent.RowStyles.Add(new RowStyle());
        layoutContent.TabIndex = 0;
        //
        // lblTitle
        //
        lblTitle.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblTitle.AutoSize = true;
        lblTitle.Margin = new Padding(0, 0, 0, 16);
        lblTitle.Name = "lblTitle";
        lblTitle.Text = "Add a product";
        //
        // grpProduct
        //
        grpProduct.AutoSize = true;
        grpProduct.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        grpProduct.Controls.Add(layoutProduct);
        grpProduct.Margin = new Padding(0, 0, 0, 24);
        grpProduct.Name = "grpProduct";
        grpProduct.Padding = new Padding(16, 8, 16, 16);
        grpProduct.TabIndex = 0;
        grpProduct.Text = "Product";
        //
        // layoutProduct
        //
        layoutProduct.AutoSize = true;
        layoutProduct.ColumnCount = 3;
        layoutProduct.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 168F));
        layoutProduct.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 368F));
        layoutProduct.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 280F));
        layoutProduct.Controls.Add(lblName, 0, 0);
        layoutProduct.Controls.Add(txtName, 1, 0);
        layoutProduct.Controls.Add(lblNameError, 2, 0);
        layoutProduct.Controls.Add(lblCategory, 0, 1);
        layoutProduct.Controls.Add(cboCategory, 1, 1);
        layoutProduct.Controls.Add(lblCategoryError, 2, 1);
        layoutProduct.Controls.Add(lblPrice, 0, 2);
        layoutProduct.Controls.Add(numPrice, 1, 2);
        layoutProduct.Controls.Add(lblPriceError, 2, 2);
        layoutProduct.Controls.Add(lblStock, 0, 3);
        layoutProduct.Controls.Add(numStock, 1, 3);
        layoutProduct.Controls.Add(lblStockError, 2, 3);
        layoutProduct.Controls.Add(lblDescription, 0, 4);
        layoutProduct.Controls.Add(txtDescription, 1, 4);
        layoutProduct.Controls.Add(lblDescriptionError, 2, 4);
        layoutProduct.Controls.Add(lblMaterials, 0, 5);
        layoutProduct.Controls.Add(txtMaterials, 1, 5);
        layoutProduct.Controls.Add(lblMaterialsError, 2, 5);
        layoutProduct.Controls.Add(lblImage, 0, 6);
        layoutProduct.Controls.Add(flowImage, 1, 6);
        layoutProduct.Controls.Add(lblImageError, 2, 6);
        layoutProduct.Dock = DockStyle.Fill;
        layoutProduct.Name = "layoutProduct";
        layoutProduct.RowCount = 7;
        for (var i = 0; i < 7; i++)
            layoutProduct.RowStyles.Add(new RowStyle());
        layoutProduct.TabIndex = 0;
        //
        // lblName
        //
        lblName.Anchor = AnchorStyles.Left;
        lblName.AutoSize = true;
        lblName.Margin = new Padding(0, 4, 8, 4);
        lblName.Name = "lblName";
        lblName.TabIndex = 0;
        lblName.Text = "Name";
        //
        // txtName
        //
        txtName.AccessibleName = "Name";
        txtName.Anchor = AnchorStyles.Left;
        txtName.Margin = new Padding(0, 4, 8, 4);
        txtName.MaxLength = 100;
        txtName.Name = "txtName";
        txtName.Size = new Size(360, 25);
        txtName.TabIndex = 1;
        txtName.TextChanged += Field_Changed;
        //
        // lblNameError
        //
        lblNameError.Anchor = AnchorStyles.Left;
        lblNameError.Margin = new Padding(0, 4, 0, 4);
        lblNameError.Name = "lblNameError";
        //
        // lblCategory
        //
        lblCategory.Anchor = AnchorStyles.Left;
        lblCategory.AutoSize = true;
        lblCategory.Margin = new Padding(0, 4, 8, 4);
        lblCategory.Name = "lblCategory";
        lblCategory.TabIndex = 2;
        lblCategory.Text = "Category";
        //
        // cboCategory
        //
        cboCategory.AccessibleName = "Category";
        cboCategory.Anchor = AnchorStyles.Left;
        cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        cboCategory.Margin = new Padding(0, 4, 8, 4);
        cboCategory.Name = "cboCategory";
        cboCategory.Size = new Size(360, 25);
        cboCategory.TabIndex = 3;
        cboCategory.SelectedIndexChanged += Field_Changed;
        //
        // lblCategoryError
        //
        lblCategoryError.Anchor = AnchorStyles.Left;
        lblCategoryError.Margin = new Padding(0, 4, 0, 4);
        lblCategoryError.Name = "lblCategoryError";
        //
        // lblPrice
        //
        lblPrice.Anchor = AnchorStyles.Left;
        lblPrice.AutoSize = true;
        lblPrice.Margin = new Padding(0, 4, 8, 4);
        lblPrice.Name = "lblPrice";
        lblPrice.TabIndex = 4;
        lblPrice.Text = "Price (₱)";
        //
        // numPrice
        //
        numPrice.AccessibleName = "Price";
        numPrice.Anchor = AnchorStyles.Left;
        numPrice.DecimalPlaces = 2;
        numPrice.Margin = new Padding(0, 4, 8, 4);
        numPrice.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        numPrice.Name = "numPrice";
        numPrice.Size = new Size(120, 25);
        numPrice.TabIndex = 5;
        numPrice.ThousandsSeparator = true;
        numPrice.TextAlign = HorizontalAlignment.Right;
        numPrice.ValueChanged += Field_Changed;
        //
        // lblPriceError
        //
        lblPriceError.Anchor = AnchorStyles.Left;
        lblPriceError.Margin = new Padding(0, 4, 0, 4);
        lblPriceError.Name = "lblPriceError";
        //
        // lblStock
        //
        lblStock.Anchor = AnchorStyles.Left;
        lblStock.AutoSize = true;
        lblStock.Margin = new Padding(0, 4, 8, 4);
        lblStock.Name = "lblStock";
        lblStock.TabIndex = 6;
        lblStock.Text = "Stock";
        //
        // numStock
        //
        numStock.AccessibleName = "Stock";
        numStock.Anchor = AnchorStyles.Left;
        numStock.Margin = new Padding(0, 4, 8, 4);
        numStock.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
        numStock.Name = "numStock";
        numStock.Size = new Size(120, 25);
        numStock.TabIndex = 7;
        numStock.ThousandsSeparator = true;
        numStock.TextAlign = HorizontalAlignment.Right;
        numStock.ValueChanged += Field_Changed;
        //
        // lblStockError
        //
        lblStockError.Anchor = AnchorStyles.Left;
        lblStockError.Margin = new Padding(0, 4, 0, 4);
        lblStockError.Name = "lblStockError";
        //
        // lblDescription
        //
        lblDescription.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblDescription.AutoSize = true;
        lblDescription.Margin = new Padding(0, 8, 8, 4);
        lblDescription.Name = "lblDescription";
        lblDescription.TabIndex = 8;
        lblDescription.Text = "Description";
        //
        // txtDescription
        //
        txtDescription.AcceptsReturn = true;
        txtDescription.AccessibleName = "Description";
        txtDescription.Anchor = AnchorStyles.Left;
        txtDescription.Margin = new Padding(0, 4, 8, 4);
        txtDescription.MaxLength = 2000;
        txtDescription.Multiline = true;
        txtDescription.Name = "txtDescription";
        txtDescription.ScrollBars = ScrollBars.Vertical;
        txtDescription.Size = new Size(360, 96);
        txtDescription.TabIndex = 9;
        txtDescription.TextChanged += Field_Changed;
        //
        // lblDescriptionError
        //
        lblDescriptionError.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblDescriptionError.Margin = new Padding(0, 8, 0, 4);
        lblDescriptionError.Name = "lblDescriptionError";
        //
        // lblMaterials
        //
        lblMaterials.Anchor = AnchorStyles.Left;
        lblMaterials.AutoSize = true;
        lblMaterials.Margin = new Padding(0, 4, 8, 4);
        lblMaterials.Name = "lblMaterials";
        lblMaterials.TabIndex = 10;
        lblMaterials.Text = "Materials";
        //
        // txtMaterials
        //
        txtMaterials.AccessibleName = "Materials";
        txtMaterials.Anchor = AnchorStyles.Left;
        txtMaterials.Margin = new Padding(0, 4, 8, 4);
        txtMaterials.MaxLength = 200;
        txtMaterials.Name = "txtMaterials";
        txtMaterials.Size = new Size(360, 25);
        txtMaterials.TabIndex = 11;
        txtMaterials.TextChanged += Field_Changed;
        //
        // lblMaterialsError
        //
        lblMaterialsError.Anchor = AnchorStyles.Left;
        lblMaterialsError.Margin = new Padding(0, 4, 0, 4);
        lblMaterialsError.Name = "lblMaterialsError";
        //
        // lblImage
        //
        lblImage.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblImage.AutoSize = true;
        lblImage.Margin = new Padding(0, 8, 8, 4);
        lblImage.Name = "lblImage";
        lblImage.TabIndex = 12;
        lblImage.Text = "Image";
        //
        // flowImage
        //
        flowImage.AutoSize = true;
        flowImage.Controls.Add(pnlImage);
        flowImage.Controls.Add(btnBrowse);
        flowImage.FlowDirection = FlowDirection.TopDown;
        flowImage.Margin = new Padding(0, 4, 8, 4);
        flowImage.Name = "flowImage";
        flowImage.TabIndex = 13;
        flowImage.WrapContents = false;
        //
        // pnlImage
        //
        pnlImage.Controls.Add(lblImageMissing);
        pnlImage.Controls.Add(picImage);
        pnlImage.Margin = new Padding(0, 0, 0, 8);
        pnlImage.Name = "pnlImage";
        pnlImage.Size = new Size(240, 180);
        //
        // lblImageMissing
        //
        lblImageMissing.Dock = DockStyle.Fill;
        lblImageMissing.Name = "lblImageMissing";
        lblImageMissing.TextAlign = ContentAlignment.MiddleCenter;
        lblImageMissing.Visible = false;
        //
        // picImage
        //
        picImage.AccessibleName = "Product image";
        picImage.Dock = DockStyle.Fill;
        picImage.Name = "picImage";
        picImage.TabStop = false;
        //
        // btnBrowse
        //
        btnBrowse.AccessibleName = "Image: Browse";
        btnBrowse.Margin = new Padding(0);
        btnBrowse.Name = "btnBrowse";
        btnBrowse.TabIndex = 0;
        btnBrowse.Text = "Browse…";
        btnBrowse.Click += btnBrowse_Click;
        //
        // lblImageError
        //
        lblImageError.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblImageError.Margin = new Padding(0, 8, 0, 4);
        lblImageError.Name = "lblImageError";
        //
        // grpOrigin
        //
        grpOrigin.AutoSize = true;
        grpOrigin.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        grpOrigin.Controls.Add(layoutOrigin);
        grpOrigin.Margin = new Padding(0, 0, 0, 16);
        grpOrigin.Name = "grpOrigin";
        grpOrigin.Padding = new Padding(16, 8, 16, 16);
        grpOrigin.TabIndex = 1;
        grpOrigin.Text = "Origin";
        //
        // layoutOrigin
        //
        layoutOrigin.AutoSize = true;
        layoutOrigin.ColumnCount = 3;
        layoutOrigin.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 168F));
        layoutOrigin.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 368F));
        layoutOrigin.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 280F));
        layoutOrigin.Controls.Add(lblOriginTag, 0, 0);
        layoutOrigin.Controls.Add(flowOriginTag, 1, 0);
        layoutOrigin.Controls.Add(lblOriginTagError, 2, 0);
        layoutOrigin.Controls.Add(lblProvince, 0, 1);
        layoutOrigin.Controls.Add(cboProvince, 1, 1);
        layoutOrigin.Controls.Add(lblProvinceError, 2, 1);
        layoutOrigin.Controls.Add(lblCountry, 0, 2);
        layoutOrigin.Controls.Add(txtCountry, 1, 2);
        layoutOrigin.Controls.Add(lblCountryError, 2, 2);
        layoutOrigin.Dock = DockStyle.Fill;
        layoutOrigin.Name = "layoutOrigin";
        layoutOrigin.RowCount = 3;
        layoutOrigin.RowStyles.Add(new RowStyle());
        layoutOrigin.RowStyles.Add(new RowStyle());
        layoutOrigin.RowStyles.Add(new RowStyle());
        layoutOrigin.TabIndex = 0;
        //
        // lblOriginTag
        //
        lblOriginTag.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblOriginTag.AutoSize = true;
        lblOriginTag.Margin = new Padding(0, 8, 8, 4);
        lblOriginTag.Name = "lblOriginTag";
        lblOriginTag.TabIndex = 0;
        lblOriginTag.Text = "Origin tag";
        //
        // flowOriginTag
        //
        flowOriginTag.AutoSize = true;
        flowOriginTag.Controls.Add(cboOriginTag);
        flowOriginTag.Controls.Add(lblOriginHelp);
        flowOriginTag.FlowDirection = FlowDirection.TopDown;
        flowOriginTag.Margin = new Padding(0, 4, 8, 4);
        flowOriginTag.Name = "flowOriginTag";
        flowOriginTag.TabIndex = 1;
        flowOriginTag.WrapContents = false;
        //
        // cboOriginTag
        //
        cboOriginTag.AccessibleName = "Origin tag";
        cboOriginTag.DropDownStyle = ComboBoxStyle.DropDownList;
        cboOriginTag.Margin = new Padding(0);
        cboOriginTag.Name = "cboOriginTag";
        cboOriginTag.Size = new Size(360, 25);
        cboOriginTag.TabIndex = 0;
        cboOriginTag.SelectedIndexChanged += cboOriginTag_SelectedIndexChanged;
        //
        // lblOriginHelp
        //
        lblOriginHelp.AutoSize = true;
        lblOriginHelp.Margin = new Padding(0, 4, 0, 0);
        lblOriginHelp.MaximumSize = new Size(360, 0);
        lblOriginHelp.Name = "lblOriginHelp";
        //
        // lblOriginTagError
        //
        lblOriginTagError.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblOriginTagError.Margin = new Padding(0, 8, 0, 4);
        lblOriginTagError.Name = "lblOriginTagError";
        //
        // lblProvince
        //
        lblProvince.Anchor = AnchorStyles.Left;
        lblProvince.AutoSize = true;
        lblProvince.Margin = new Padding(0, 4, 8, 4);
        lblProvince.Name = "lblProvince";
        lblProvince.TabIndex = 2;
        lblProvince.Text = "Province where made";
        lblProvince.Visible = false;
        //
        // cboProvince
        //
        cboProvince.AccessibleName = "Province where made";
        cboProvince.Anchor = AnchorStyles.Left;
        cboProvince.DropDownHeight = 320;
        cboProvince.DropDownStyle = ComboBoxStyle.DropDownList;
        cboProvince.IntegralHeight = false;
        cboProvince.Margin = new Padding(0, 4, 8, 4);
        cboProvince.Name = "cboProvince";
        cboProvince.Size = new Size(360, 25);
        cboProvince.TabIndex = 3;
        cboProvince.Visible = false;
        cboProvince.SelectedIndexChanged += Field_Changed;
        //
        // lblProvinceError
        //
        lblProvinceError.Anchor = AnchorStyles.Left;
        lblProvinceError.Margin = new Padding(0, 4, 0, 4);
        lblProvinceError.Name = "lblProvinceError";
        lblProvinceError.Visible = false;
        //
        // lblCountry
        //
        lblCountry.Anchor = AnchorStyles.Left;
        lblCountry.AutoSize = true;
        lblCountry.Margin = new Padding(0, 4, 8, 4);
        lblCountry.Name = "lblCountry";
        lblCountry.TabIndex = 4;
        lblCountry.Text = "Made in";
        lblCountry.Visible = false;
        //
        // txtCountry
        //
        txtCountry.AccessibleName = "Made in";
        txtCountry.Anchor = AnchorStyles.Left;
        txtCountry.Margin = new Padding(0, 4, 8, 4);
        txtCountry.MaxLength = 60;
        txtCountry.Name = "txtCountry";
        txtCountry.Size = new Size(360, 25);
        txtCountry.TabIndex = 5;
        txtCountry.Visible = false;
        txtCountry.TextChanged += Field_Changed;
        //
        // lblCountryError
        //
        lblCountryError.Anchor = AnchorStyles.Left;
        lblCountryError.Margin = new Padding(0, 4, 0, 4);
        lblCountryError.Name = "lblCountryError";
        lblCountryError.Visible = false;
        //
        // flowFooter
        //
        flowFooter.AutoSize = true;
        flowFooter.Controls.Add(btnSave);
        flowFooter.Controls.Add(btnCancel);
        flowFooter.Dock = DockStyle.Bottom;
        flowFooter.FlowDirection = FlowDirection.RightToLeft;
        flowFooter.Name = "flowFooter";
        flowFooter.Padding = new Padding(16);
        flowFooter.TabIndex = 1;
        //
        // btnSave
        //
        btnSave.Margin = new Padding(8, 0, 0, 0);
        btnSave.Name = "btnSave";
        btnSave.TabIndex = 1;
        btnSave.Text = "Save product";
        btnSave.Click += btnSave_Click;
        //
        // btnCancel
        //
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.Margin = new Padding(0);
        btnCancel.Name = "btnCancel";
        btnCancel.TabIndex = 0;
        btnCancel.Text = "Cancel";
        //
        // ProductEditForm
        //
        AcceptButton = btnSave;
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnCancel;
        ClientSize = new Size(960, 680);
        Controls.Add(pnlContent);
        Controls.Add(flowFooter);
        MinimizeBox = false;
        Name = "ProductEditForm";
        ShowIcon = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Add a product";
        pnlContent.ResumeLayout(false);
        pnlContent.PerformLayout();
        layoutContent.ResumeLayout(false);
        layoutContent.PerformLayout();
        grpProduct.ResumeLayout(false);
        grpProduct.PerformLayout();
        layoutProduct.ResumeLayout(false);
        layoutProduct.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numPrice).EndInit();
        ((System.ComponentModel.ISupportInitialize)numStock).EndInit();
        flowImage.ResumeLayout(false);
        pnlImage.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)picImage).EndInit();
        grpOrigin.ResumeLayout(false);
        grpOrigin.PerformLayout();
        layoutOrigin.ResumeLayout(false);
        layoutOrigin.PerformLayout();
        flowOriginTag.ResumeLayout(false);
        flowOriginTag.PerformLayout();
        flowFooter.ResumeLayout(false);
        flowFooter.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Panel pnlContent;
    private TableLayoutPanel layoutContent;
    private Label lblTitle;
    private GroupBox grpProduct;
    private TableLayoutPanel layoutProduct;
    private Label lblName;
    private TextBox txtName;
    private Label lblNameError;
    private Label lblCategory;
    private ComboBox cboCategory;
    private Label lblCategoryError;
    private Label lblPrice;
    private NumericUpDown numPrice;
    private Label lblPriceError;
    private Label lblStock;
    private NumericUpDown numStock;
    private Label lblStockError;
    private Label lblDescription;
    private TextBox txtDescription;
    private Label lblDescriptionError;
    private Label lblMaterials;
    private TextBox txtMaterials;
    private Label lblMaterialsError;
    private Label lblImage;
    private FlowLayoutPanel flowImage;
    private Panel pnlImage;
    private Label lblImageMissing;
    private PictureBox picImage;
    private Button btnBrowse;
    private Label lblImageError;
    private GroupBox grpOrigin;
    private TableLayoutPanel layoutOrigin;
    private Label lblOriginTag;
    private FlowLayoutPanel flowOriginTag;
    private ComboBox cboOriginTag;
    private Label lblOriginHelp;
    private Label lblOriginTagError;
    private Label lblProvince;
    private ComboBox cboProvince;
    private Label lblProvinceError;
    private Label lblCountry;
    private TextBox txtCountry;
    private Label lblCountryError;
    private FlowLayoutPanel flowFooter;
    private Button btnSave;
    private Button btnCancel;
}
