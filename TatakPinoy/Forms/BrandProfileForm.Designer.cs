namespace TatakPinoy.Forms;

partial class BrandProfileForm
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
        lblRejected = new Label();
        grpBrand = new GroupBox();
        layoutBrand = new TableLayoutPanel();
        lblBrandName = new Label();
        txtBrandName = new TextBox();
        lblBrandNameError = new Label();
        lblOwnerName = new Label();
        flowOwnerName = new FlowLayoutPanel();
        txtOwnerName = new TextBox();
        lblOwnerNameHelp = new Label();
        lblOwnerNameError = new Label();
        lblProvince = new Label();
        flowProvince = new FlowLayoutPanel();
        cboProvince = new ComboBox();
        txtProvinceLocked = new TextBox();
        lblRegion = new Label();
        lblProvinceError = new Label();
        lblStory = new Label();
        txtStory = new TextBox();
        lblStoryError = new Label();
        lblLogo = new Label();
        flowLogo = new FlowLayoutPanel();
        pnlLogo = new Panel();
        lblLogoMissing = new Label();
        picLogo = new PictureBox();
        btnBrowseLogo = new Button();
        lblLogoError = new Label();
        grpProof = new GroupBox();
        layoutProof = new TableLayoutPanel();
        lblDtiBnNo = new Label();
        txtDtiBnNo = new TextBox();
        lblDtiBnNoError = new Label();
        lblBirCorNo = new Label();
        txtBirCorNo = new TextBox();
        lblBirCorNoError = new Label();
        lblProofImage = new Label();
        flowProofImage = new FlowLayoutPanel();
        pnlProofImage = new Panel();
        lblProofImageMissing = new Label();
        picProofImage = new PictureBox();
        btnBrowseProof = new Button();
        lblProofImageError = new Label();
        lblOwnerIdImage = new Label();
        flowOwnerIdImage = new FlowLayoutPanel();
        pnlOwnerIdImage = new Panel();
        lblOwnerIdImageNote = new Label();
        picOwnerIdImage = new PictureBox();
        btnBrowseId = new Button();
        lblOwnerIdDemo = new Label();
        lblOwnerIdImageError = new Label();
        lblLegend = new Label();
        flowFooter = new FlowLayoutPanel();
        btnSubmit = new Button();
        btnCancel = new Button();
        pnlContent.SuspendLayout();
        layoutContent.SuspendLayout();
        grpBrand.SuspendLayout();
        layoutBrand.SuspendLayout();
        flowOwnerName.SuspendLayout();
        flowProvince.SuspendLayout();
        flowLogo.SuspendLayout();
        pnlLogo.SuspendLayout();
        grpProof.SuspendLayout();
        layoutProof.SuspendLayout();
        flowProofImage.SuspendLayout();
        pnlProofImage.SuspendLayout();
        flowOwnerIdImage.SuspendLayout();
        pnlOwnerIdImage.SuspendLayout();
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
        layoutContent.Controls.Add(lblRejected, 0, 1);
        layoutContent.Controls.Add(grpBrand, 0, 2);
        layoutContent.Controls.Add(grpProof, 0, 3);
        layoutContent.Controls.Add(lblLegend, 0, 4);
        layoutContent.Location = new Point(16, 16);
        layoutContent.Name = "layoutContent";
        layoutContent.RowCount = 5;
        layoutContent.RowStyles.Add(new RowStyle());
        layoutContent.RowStyles.Add(new RowStyle());
        layoutContent.RowStyles.Add(new RowStyle());
        layoutContent.RowStyles.Add(new RowStyle());
        layoutContent.RowStyles.Add(new RowStyle());
        layoutContent.TabIndex = 0;
        //
        // lblTitle
        //
        lblTitle.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblTitle.AutoSize = true;
        lblTitle.Margin = new Padding(0, 0, 0, 8);
        lblTitle.Name = "lblTitle";
        lblTitle.Text = "Set up your brand";
        //
        // lblRejected
        //
        lblRejected.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblRejected.AutoSize = true;
        lblRejected.Margin = new Padding(0, 0, 0, 16);
        lblRejected.MaximumSize = new Size(816, 0);
        lblRejected.Name = "lblRejected";
        lblRejected.Padding = new Padding(8);
        lblRejected.Visible = false;
        //
        // grpBrand
        //
        grpBrand.AutoSize = true;
        grpBrand.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        grpBrand.Controls.Add(layoutBrand);
        grpBrand.Margin = new Padding(0, 0, 0, 24);
        grpBrand.Name = "grpBrand";
        grpBrand.Padding = new Padding(16, 8, 16, 16);
        grpBrand.TabIndex = 1;
        grpBrand.Text = "Brand";
        //
        // layoutBrand
        //
        layoutBrand.AutoSize = true;
        layoutBrand.ColumnCount = 3;
        layoutBrand.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 168F));
        layoutBrand.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 368F));
        layoutBrand.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 280F));
        layoutBrand.Controls.Add(lblBrandName, 0, 0);
        layoutBrand.Controls.Add(txtBrandName, 1, 0);
        layoutBrand.Controls.Add(lblBrandNameError, 2, 0);
        layoutBrand.Controls.Add(lblOwnerName, 0, 1);
        layoutBrand.Controls.Add(flowOwnerName, 1, 1);
        layoutBrand.Controls.Add(lblOwnerNameError, 2, 1);
        layoutBrand.Controls.Add(lblProvince, 0, 2);
        layoutBrand.Controls.Add(flowProvince, 1, 2);
        layoutBrand.Controls.Add(lblProvinceError, 2, 2);
        layoutBrand.Controls.Add(lblStory, 0, 3);
        layoutBrand.Controls.Add(txtStory, 1, 3);
        layoutBrand.Controls.Add(lblStoryError, 2, 3);
        layoutBrand.Controls.Add(lblLogo, 0, 4);
        layoutBrand.Controls.Add(flowLogo, 1, 4);
        layoutBrand.Controls.Add(lblLogoError, 2, 4);
        layoutBrand.Dock = DockStyle.Fill;
        layoutBrand.Name = "layoutBrand";
        layoutBrand.RowCount = 5;
        layoutBrand.RowStyles.Add(new RowStyle());
        layoutBrand.RowStyles.Add(new RowStyle());
        layoutBrand.RowStyles.Add(new RowStyle());
        layoutBrand.RowStyles.Add(new RowStyle());
        layoutBrand.RowStyles.Add(new RowStyle());
        layoutBrand.TabIndex = 0;
        //
        // lblBrandName
        //
        lblBrandName.Anchor = AnchorStyles.Left;
        lblBrandName.AutoSize = true;
        lblBrandName.Margin = new Padding(0, 4, 8, 4);
        lblBrandName.Name = "lblBrandName";
        lblBrandName.Text = "Brand name*";
        //
        // txtBrandName
        //
        txtBrandName.AccessibleName = "Brand name";
        txtBrandName.Anchor = AnchorStyles.Left;
        txtBrandName.Margin = new Padding(0, 4, 8, 4);
        txtBrandName.MaxLength = 100;
        txtBrandName.Name = "txtBrandName";
        txtBrandName.Size = new Size(360, 25);
        txtBrandName.TabIndex = 2;
        txtBrandName.TextChanged += Field_TextChanged;
        //
        // lblBrandNameError
        //
        lblBrandNameError.Anchor = AnchorStyles.Left;
        lblBrandNameError.AutoSize = true;
        lblBrandNameError.Margin = new Padding(0, 4, 0, 4);
        lblBrandNameError.Name = "lblBrandNameError";
        //
        // lblOwnerName
        //
        lblOwnerName.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblOwnerName.AutoSize = true;
        lblOwnerName.Margin = new Padding(0, 8, 8, 4);
        lblOwnerName.Name = "lblOwnerName";
        lblOwnerName.Text = "Owner name*";
        //
        // flowOwnerName
        //
        flowOwnerName.AutoSize = true;
        flowOwnerName.Controls.Add(txtOwnerName);
        flowOwnerName.Controls.Add(lblOwnerNameHelp);
        flowOwnerName.FlowDirection = FlowDirection.TopDown;
        flowOwnerName.Margin = new Padding(0);
        flowOwnerName.Name = "flowOwnerName";
        flowOwnerName.TabIndex = 3;
        flowOwnerName.WrapContents = false;
        //
        // txtOwnerName
        //
        txtOwnerName.AccessibleName = "Owner name";
        txtOwnerName.Anchor = AnchorStyles.Left;
        txtOwnerName.Margin = new Padding(0, 4, 8, 4);
        txtOwnerName.MaxLength = 100;
        txtOwnerName.Name = "txtOwnerName";
        txtOwnerName.Size = new Size(360, 25);
        txtOwnerName.TabIndex = 0;
        txtOwnerName.TextChanged += Field_TextChanged;
        //
        // lblOwnerNameHelp
        //
        lblOwnerNameHelp.AutoSize = true;
        lblOwnerNameHelp.Margin = new Padding(0, 0, 0, 4);
        lblOwnerNameHelp.Name = "lblOwnerNameHelp";
        lblOwnerNameHelp.Text = "The person who legally owns the brand";
        //
        // lblOwnerNameError
        //
        lblOwnerNameError.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblOwnerNameError.AutoSize = true;
        lblOwnerNameError.Margin = new Padding(0, 8, 0, 4);
        lblOwnerNameError.Name = "lblOwnerNameError";
        //
        // lblProvince
        //
        lblProvince.Anchor = AnchorStyles.Left;
        lblProvince.AutoSize = true;
        lblProvince.Margin = new Padding(0, 4, 8, 4);
        lblProvince.Name = "lblProvince";
        lblProvince.Text = "Province*";
        //
        // flowProvince
        //
        flowProvince.Anchor = AnchorStyles.Left;
        flowProvince.AutoSize = true;
        flowProvince.Controls.Add(cboProvince);
        flowProvince.Controls.Add(txtProvinceLocked);
        flowProvince.Controls.Add(lblRegion);
        flowProvince.Margin = new Padding(0);
        flowProvince.Name = "flowProvince";
        flowProvince.TabIndex = 4;
        flowProvince.WrapContents = false;
        //
        // cboProvince
        //
        cboProvince.AccessibleName = "Province";
        cboProvince.DropDownHeight = 320;
        cboProvince.DropDownStyle = ComboBoxStyle.DropDownList;
        cboProvince.IntegralHeight = false;
        cboProvince.Margin = new Padding(0, 4, 8, 4);
        cboProvince.Name = "cboProvince";
        cboProvince.Size = new Size(240, 25);
        cboProvince.TabIndex = 0;
        cboProvince.SelectedIndexChanged += cboProvince_SelectedIndexChanged;
        //
        // txtProvinceLocked
        //
        txtProvinceLocked.AccessibleName = "Province";
        txtProvinceLocked.Anchor = AnchorStyles.Left;
        txtProvinceLocked.Margin = new Padding(0, 4, 8, 4);
        txtProvinceLocked.MaxLength = 50;
        txtProvinceLocked.Name = "txtProvinceLocked";
        txtProvinceLocked.ReadOnly = true;
        txtProvinceLocked.Size = new Size(240, 25);
        txtProvinceLocked.TabIndex = 1;
        txtProvinceLocked.Visible = false;
        //
        // lblRegion
        //
        lblRegion.Anchor = AnchorStyles.Left;
        lblRegion.AutoSize = true;
        lblRegion.Margin = new Padding(0, 4, 0, 4);
        lblRegion.Name = "lblRegion";
        //
        // lblProvinceError
        //
        lblProvinceError.Anchor = AnchorStyles.Left;
        lblProvinceError.AutoSize = true;
        lblProvinceError.Margin = new Padding(0, 4, 0, 4);
        lblProvinceError.Name = "lblProvinceError";
        //
        // lblStory
        //
        lblStory.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblStory.AutoSize = true;
        lblStory.Margin = new Padding(0, 8, 8, 4);
        lblStory.Name = "lblStory";
        lblStory.Text = "Story";
        //
        // txtStory
        //
        txtStory.AcceptsReturn = true;
        txtStory.AccessibleName = "Story";
        txtStory.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        txtStory.Margin = new Padding(0, 4, 8, 4);
        txtStory.MaxLength = 2000;
        txtStory.Multiline = true;
        txtStory.Name = "txtStory";
        txtStory.ScrollBars = ScrollBars.Vertical;
        txtStory.Size = new Size(360, 144);
        txtStory.TabIndex = 5;
        txtStory.TextChanged += Field_TextChanged;
        //
        // lblStoryError
        //
        lblStoryError.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblStoryError.AutoSize = true;
        lblStoryError.Margin = new Padding(0, 8, 0, 4);
        lblStoryError.Name = "lblStoryError";
        //
        // lblLogo
        //
        lblLogo.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblLogo.AutoSize = true;
        lblLogo.Margin = new Padding(0, 8, 8, 4);
        lblLogo.Name = "lblLogo";
        lblLogo.Text = "Logo (optional)";
        //
        // flowLogo
        //
        flowLogo.AutoSize = true;
        flowLogo.Controls.Add(pnlLogo);
        flowLogo.Controls.Add(btnBrowseLogo);
        flowLogo.FlowDirection = FlowDirection.TopDown;
        flowLogo.Margin = new Padding(0, 4, 8, 4);
        flowLogo.Name = "flowLogo";
        flowLogo.TabIndex = 6;
        flowLogo.WrapContents = false;
        //
        // pnlLogo
        //
        pnlLogo.Controls.Add(lblLogoMissing);
        pnlLogo.Controls.Add(picLogo);
        pnlLogo.Margin = new Padding(0, 0, 0, 8);
        pnlLogo.Name = "pnlLogo";
        pnlLogo.Size = new Size(96, 96);
        //
        // lblLogoMissing
        //
        lblLogoMissing.Dock = DockStyle.Fill;
        lblLogoMissing.Name = "lblLogoMissing";
        lblLogoMissing.TextAlign = ContentAlignment.MiddleCenter;
        lblLogoMissing.Visible = false;
        //
        // picLogo
        //
        picLogo.AccessibleName = "Logo";
        picLogo.Dock = DockStyle.Fill;
        picLogo.Name = "picLogo";
        picLogo.TabStop = false;
        //
        // btnBrowseLogo
        //
        btnBrowseLogo.AccessibleName = "Browse for the logo";
        btnBrowseLogo.Margin = new Padding(0);
        btnBrowseLogo.Name = "btnBrowseLogo";
        btnBrowseLogo.Size = new Size(96, 32);
        btnBrowseLogo.TabIndex = 0;
        btnBrowseLogo.Text = "Browse…";
        btnBrowseLogo.Click += btnBrowseLogo_Click;
        //
        // lblLogoError
        //
        lblLogoError.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblLogoError.AutoSize = true;
        lblLogoError.Margin = new Padding(0, 8, 0, 4);
        lblLogoError.Name = "lblLogoError";
        //
        // grpProof
        //
        grpProof.AutoSize = true;
        grpProof.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        grpProof.Controls.Add(layoutProof);
        grpProof.Margin = new Padding(0, 0, 0, 16);
        grpProof.Name = "grpProof";
        grpProof.Padding = new Padding(16, 8, 16, 16);
        grpProof.TabIndex = 7;
        grpProof.Text = "Ownership proof";
        //
        // layoutProof
        //
        layoutProof.AutoSize = true;
        layoutProof.ColumnCount = 3;
        layoutProof.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 168F));
        layoutProof.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 368F));
        layoutProof.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 280F));
        layoutProof.Controls.Add(lblDtiBnNo, 0, 0);
        layoutProof.Controls.Add(txtDtiBnNo, 1, 0);
        layoutProof.Controls.Add(lblDtiBnNoError, 2, 0);
        layoutProof.Controls.Add(lblBirCorNo, 0, 1);
        layoutProof.Controls.Add(txtBirCorNo, 1, 1);
        layoutProof.Controls.Add(lblBirCorNoError, 2, 1);
        layoutProof.Controls.Add(lblProofImage, 0, 2);
        layoutProof.Controls.Add(flowProofImage, 1, 2);
        layoutProof.Controls.Add(lblProofImageError, 2, 2);
        layoutProof.Controls.Add(lblOwnerIdImage, 0, 3);
        layoutProof.Controls.Add(flowOwnerIdImage, 1, 3);
        layoutProof.Controls.Add(lblOwnerIdImageError, 2, 3);
        layoutProof.Dock = DockStyle.Fill;
        layoutProof.Name = "layoutProof";
        layoutProof.RowCount = 4;
        layoutProof.RowStyles.Add(new RowStyle());
        layoutProof.RowStyles.Add(new RowStyle());
        layoutProof.RowStyles.Add(new RowStyle());
        layoutProof.RowStyles.Add(new RowStyle());
        layoutProof.TabIndex = 0;
        //
        // lblDtiBnNo
        //
        lblDtiBnNo.Anchor = AnchorStyles.Left;
        lblDtiBnNo.AutoSize = true;
        lblDtiBnNo.Margin = new Padding(0, 4, 8, 4);
        lblDtiBnNo.Name = "lblDtiBnNo";
        lblDtiBnNo.Text = "DTI business name no.*";
        //
        // txtDtiBnNo
        //
        txtDtiBnNo.AccessibleName = "DTI business name no.";
        txtDtiBnNo.Anchor = AnchorStyles.Left;
        txtDtiBnNo.Margin = new Padding(0, 4, 8, 4);
        txtDtiBnNo.MaxLength = 30;
        txtDtiBnNo.Name = "txtDtiBnNo";
        txtDtiBnNo.Size = new Size(360, 25);
        txtDtiBnNo.TabIndex = 8;
        txtDtiBnNo.TextChanged += Field_TextChanged;
        //
        // lblDtiBnNoError
        //
        lblDtiBnNoError.Anchor = AnchorStyles.Left;
        lblDtiBnNoError.AutoSize = true;
        lblDtiBnNoError.Margin = new Padding(0, 4, 0, 4);
        lblDtiBnNoError.Name = "lblDtiBnNoError";
        //
        // lblBirCorNo
        //
        lblBirCorNo.Anchor = AnchorStyles.Left;
        lblBirCorNo.AutoSize = true;
        lblBirCorNo.Margin = new Padding(0, 4, 8, 4);
        lblBirCorNo.Name = "lblBirCorNo";
        lblBirCorNo.Text = "BIR COR no.*";
        //
        // txtBirCorNo
        //
        txtBirCorNo.AccessibleName = "BIR COR no.";
        txtBirCorNo.Anchor = AnchorStyles.Left;
        txtBirCorNo.Margin = new Padding(0, 4, 8, 4);
        txtBirCorNo.MaxLength = 30;
        txtBirCorNo.Name = "txtBirCorNo";
        txtBirCorNo.Size = new Size(360, 25);
        txtBirCorNo.TabIndex = 9;
        txtBirCorNo.TextChanged += Field_TextChanged;
        //
        // lblBirCorNoError
        //
        lblBirCorNoError.Anchor = AnchorStyles.Left;
        lblBirCorNoError.AutoSize = true;
        lblBirCorNoError.Margin = new Padding(0, 4, 0, 4);
        lblBirCorNoError.Name = "lblBirCorNoError";
        //
        // lblProofImage
        //
        lblProofImage.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblProofImage.AutoSize = true;
        lblProofImage.Margin = new Padding(0, 8, 8, 4);
        lblProofImage.Name = "lblProofImage";
        lblProofImage.Text = "Proof image*";
        //
        // flowProofImage
        //
        flowProofImage.AutoSize = true;
        flowProofImage.Controls.Add(pnlProofImage);
        flowProofImage.Controls.Add(btnBrowseProof);
        flowProofImage.FlowDirection = FlowDirection.TopDown;
        flowProofImage.Margin = new Padding(0, 4, 8, 4);
        flowProofImage.Name = "flowProofImage";
        flowProofImage.TabIndex = 10;
        flowProofImage.WrapContents = false;
        //
        // pnlProofImage
        //
        pnlProofImage.Controls.Add(lblProofImageMissing);
        pnlProofImage.Controls.Add(picProofImage);
        pnlProofImage.Margin = new Padding(0, 0, 0, 8);
        pnlProofImage.Name = "pnlProofImage";
        pnlProofImage.Size = new Size(240, 180);
        //
        // lblProofImageMissing
        //
        lblProofImageMissing.Dock = DockStyle.Fill;
        lblProofImageMissing.Name = "lblProofImageMissing";
        lblProofImageMissing.TextAlign = ContentAlignment.MiddleCenter;
        lblProofImageMissing.Visible = false;
        //
        // picProofImage
        //
        picProofImage.AccessibleName = "Proof image";
        picProofImage.Dock = DockStyle.Fill;
        picProofImage.Name = "picProofImage";
        picProofImage.TabStop = false;
        //
        // btnBrowseProof
        //
        btnBrowseProof.AccessibleName = "Browse for the proof image";
        btnBrowseProof.Margin = new Padding(0);
        btnBrowseProof.Name = "btnBrowseProof";
        btnBrowseProof.Size = new Size(96, 32);
        btnBrowseProof.TabIndex = 0;
        btnBrowseProof.Text = "Browse…";
        btnBrowseProof.Click += btnBrowseProof_Click;
        //
        // lblProofImageError
        //
        lblProofImageError.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblProofImageError.AutoSize = true;
        lblProofImageError.Margin = new Padding(0, 8, 0, 4);
        lblProofImageError.Name = "lblProofImageError";
        //
        // lblOwnerIdImage
        //
        lblOwnerIdImage.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblOwnerIdImage.AutoSize = true;
        lblOwnerIdImage.Margin = new Padding(0, 8, 8, 4);
        lblOwnerIdImage.Name = "lblOwnerIdImage";
        lblOwnerIdImage.Text = "Owner-ID image*";
        //
        // flowOwnerIdImage
        //
        flowOwnerIdImage.AutoSize = true;
        flowOwnerIdImage.Controls.Add(pnlOwnerIdImage);
        flowOwnerIdImage.Controls.Add(btnBrowseId);
        flowOwnerIdImage.Controls.Add(lblOwnerIdDemo);
        flowOwnerIdImage.FlowDirection = FlowDirection.TopDown;
        flowOwnerIdImage.Margin = new Padding(0, 4, 8, 4);
        flowOwnerIdImage.Name = "flowOwnerIdImage";
        flowOwnerIdImage.TabIndex = 11;
        flowOwnerIdImage.WrapContents = false;
        //
        // pnlOwnerIdImage
        //
        pnlOwnerIdImage.Controls.Add(lblOwnerIdImageNote);
        pnlOwnerIdImage.Controls.Add(picOwnerIdImage);
        pnlOwnerIdImage.Margin = new Padding(0, 0, 0, 8);
        pnlOwnerIdImage.Name = "pnlOwnerIdImage";
        pnlOwnerIdImage.Size = new Size(240, 180);
        //
        // lblOwnerIdImageNote
        //
        lblOwnerIdImageNote.Dock = DockStyle.Fill;
        lblOwnerIdImageNote.Name = "lblOwnerIdImageNote";
        lblOwnerIdImageNote.TextAlign = ContentAlignment.MiddleCenter;
        lblOwnerIdImageNote.Visible = false;
        //
        // picOwnerIdImage
        //
        picOwnerIdImage.AccessibleName = "Owner-ID image";
        picOwnerIdImage.Dock = DockStyle.Fill;
        picOwnerIdImage.Name = "picOwnerIdImage";
        picOwnerIdImage.TabStop = false;
        //
        // btnBrowseId
        //
        btnBrowseId.AccessibleName = "Browse for the owner-id image";
        btnBrowseId.Margin = new Padding(0);
        btnBrowseId.Name = "btnBrowseId";
        btnBrowseId.Size = new Size(96, 32);
        btnBrowseId.TabIndex = 0;
        btnBrowseId.Text = "Browse…";
        btnBrowseId.Click += btnBrowseId_Click;
        //
        // lblOwnerIdDemo
        //
        lblOwnerIdDemo.AutoSize = true;
        lblOwnerIdDemo.Margin = new Padding(0, 8, 0, 0);
        lblOwnerIdDemo.MaximumSize = new Size(360, 0);
        lblOwnerIdDemo.Name = "lblOwnerIdDemo";
        lblOwnerIdDemo.Text = "Demo only — upload a sample image, never a real ID";
        //
        // lblOwnerIdImageError
        //
        lblOwnerIdImageError.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblOwnerIdImageError.AutoSize = true;
        lblOwnerIdImageError.Margin = new Padding(0, 8, 0, 4);
        lblOwnerIdImageError.Name = "lblOwnerIdImageError";
        //
        // lblLegend
        //
        lblLegend.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblLegend.AutoSize = true;
        lblLegend.Margin = new Padding(0, 0, 0, 16);
        lblLegend.MaximumSize = new Size(816, 0);
        lblLegend.Name = "lblLegend";
        lblLegend.Text = "* Checked by the admin. Changing one after approval sends your brand back for verification.";
        //
        // flowFooter
        //
        flowFooter.AutoSize = true;
        flowFooter.Controls.Add(btnSubmit);
        flowFooter.Controls.Add(btnCancel);
        flowFooter.Dock = DockStyle.Bottom;
        flowFooter.FlowDirection = FlowDirection.RightToLeft;
        flowFooter.Name = "flowFooter";
        flowFooter.Padding = new Padding(16);
        flowFooter.TabIndex = 1;
        //
        // btnSubmit
        //
        btnSubmit.Margin = new Padding(8, 0, 0, 0);
        btnSubmit.Name = "btnSubmit";
        btnSubmit.Size = new Size(96, 32);
        btnSubmit.TabIndex = 1;
        btnSubmit.Text = "Submit for verification";
        btnSubmit.Click += btnSubmit_Click;
        //
        // btnCancel
        //
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.Margin = new Padding(0);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(96, 32);
        btnCancel.TabIndex = 0;
        btnCancel.Text = "Cancel";
        //
        // BrandProfileForm
        //
        AcceptButton = btnSubmit;
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnCancel;
        ClientSize = new Size(960, 680);
        Controls.Add(pnlContent);
        Controls.Add(flowFooter);
        MinimizeBox = false;
        MinimumSize = new Size(900, 480);
        Name = "BrandProfileForm";
        ShowIcon = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Set up your brand";
        pnlContent.ResumeLayout(false);
        pnlContent.PerformLayout();
        layoutContent.ResumeLayout(false);
        layoutContent.PerformLayout();
        grpBrand.ResumeLayout(false);
        grpBrand.PerformLayout();
        layoutBrand.ResumeLayout(false);
        layoutBrand.PerformLayout();
        flowOwnerName.ResumeLayout(false);
        flowOwnerName.PerformLayout();
        flowProvince.ResumeLayout(false);
        flowProvince.PerformLayout();
        flowLogo.ResumeLayout(false);
        flowLogo.PerformLayout();
        pnlLogo.ResumeLayout(false);
        pnlLogo.PerformLayout();
        grpProof.ResumeLayout(false);
        grpProof.PerformLayout();
        layoutProof.ResumeLayout(false);
        layoutProof.PerformLayout();
        flowProofImage.ResumeLayout(false);
        flowProofImage.PerformLayout();
        pnlProofImage.ResumeLayout(false);
        pnlProofImage.PerformLayout();
        flowOwnerIdImage.ResumeLayout(false);
        flowOwnerIdImage.PerformLayout();
        pnlOwnerIdImage.ResumeLayout(false);
        pnlOwnerIdImage.PerformLayout();
        flowFooter.ResumeLayout(false);
        flowFooter.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Panel pnlContent;
    private TableLayoutPanel layoutContent;
    private Label lblTitle;
    private Label lblRejected;
    private GroupBox grpBrand;
    private TableLayoutPanel layoutBrand;
    private Label lblBrandName;
    private TextBox txtBrandName;
    private Label lblBrandNameError;
    private Label lblOwnerName;
    private FlowLayoutPanel flowOwnerName;
    private TextBox txtOwnerName;
    private Label lblOwnerNameHelp;
    private Label lblOwnerNameError;
    private Label lblProvince;
    private FlowLayoutPanel flowProvince;
    private ComboBox cboProvince;
    private TextBox txtProvinceLocked;
    private Label lblRegion;
    private Label lblProvinceError;
    private Label lblStory;
    private TextBox txtStory;
    private Label lblStoryError;
    private Label lblLogo;
    private FlowLayoutPanel flowLogo;
    private Panel pnlLogo;
    private Label lblLogoMissing;
    private PictureBox picLogo;
    private Button btnBrowseLogo;
    private Label lblLogoError;
    private GroupBox grpProof;
    private TableLayoutPanel layoutProof;
    private Label lblDtiBnNo;
    private TextBox txtDtiBnNo;
    private Label lblDtiBnNoError;
    private Label lblBirCorNo;
    private TextBox txtBirCorNo;
    private Label lblBirCorNoError;
    private Label lblProofImage;
    private FlowLayoutPanel flowProofImage;
    private Panel pnlProofImage;
    private Label lblProofImageMissing;
    private PictureBox picProofImage;
    private Button btnBrowseProof;
    private Label lblProofImageError;
    private Label lblOwnerIdImage;
    private FlowLayoutPanel flowOwnerIdImage;
    private Panel pnlOwnerIdImage;
    private Label lblOwnerIdImageNote;
    private PictureBox picOwnerIdImage;
    private Button btnBrowseId;
    private Label lblOwnerIdDemo;
    private Label lblOwnerIdImageError;
    private Label lblLegend;
    private FlowLayoutPanel flowFooter;
    private Button btnSubmit;
    private Button btnCancel;
}
