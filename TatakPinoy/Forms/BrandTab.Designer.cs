namespace TatakPinoy.Forms;

partial class BrandTab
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
        layoutEmpty = new TableLayoutPanel();
        lblEmptyHeading = new Label();
        lblEmptyText = new Label();
        btnSetUp = new Button();
        layoutBrand = new TableLayoutPanel();
        flowStatus = new FlowLayoutPanel();
        pillStatus = new BadgeLabel();
        lblStatusTime = new Label();
        lblReason = new Label();
        lblStatusText = new Label();
        flowActions = new FlowLayoutPanel();
        btnEditAndResubmit = new Button();
        btnEditBrand = new Button();
        grpBrand = new GroupBox();
        layoutBrandFields = new TableLayoutPanel();
        lblLogoCaption = new Label();
        pnlLogo = new Panel();
        lblLogoMissing = new Label();
        picLogo = new PictureBox();
        lblBrandNameCaption = new Label();
        lblBrandName = new Label();
        lblOwnerNameCaption = new Label();
        lblOwnerName = new Label();
        lblProvinceCaption = new Label();
        lblProvince = new Label();
        lblRegionCaption = new Label();
        lblRegion = new Label();
        lblStoryCaption = new Label();
        lblStory = new Label();
        grpProof = new GroupBox();
        layoutProofFields = new TableLayoutPanel();
        lblDtiBnNoCaption = new Label();
        lblDtiBnNo = new Label();
        lblBirCorNoCaption = new Label();
        lblBirCorNo = new Label();
        lblProofImageCaption = new Label();
        lblProofImage = new Label();
        lblOwnerIdImageCaption = new Label();
        lblOwnerIdImage = new Label();
        lblStatus = new Label();
        layoutEmpty.SuspendLayout();
        layoutBrand.SuspendLayout();
        flowStatus.SuspendLayout();
        flowActions.SuspendLayout();
        grpBrand.SuspendLayout();
        layoutBrandFields.SuspendLayout();
        pnlLogo.SuspendLayout();
        grpProof.SuspendLayout();
        layoutProofFields.SuspendLayout();
        SuspendLayout();
        //
        // layoutEmpty
        //
        layoutEmpty.ColumnCount = 1;
        layoutEmpty.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layoutEmpty.Controls.Add(lblEmptyHeading, 0, 1);
        layoutEmpty.Controls.Add(lblEmptyText, 0, 2);
        layoutEmpty.Controls.Add(btnSetUp, 0, 3);
        layoutEmpty.Dock = DockStyle.Fill;
        layoutEmpty.Name = "layoutEmpty";
        layoutEmpty.RowCount = 5;
        layoutEmpty.RowStyles.Add(new RowStyle(SizeType.Percent, 35F));
        layoutEmpty.RowStyles.Add(new RowStyle());
        layoutEmpty.RowStyles.Add(new RowStyle());
        layoutEmpty.RowStyles.Add(new RowStyle());
        layoutEmpty.RowStyles.Add(new RowStyle(SizeType.Percent, 65F));
        layoutEmpty.TabIndex = 0;
        //
        // lblEmptyHeading
        //
        lblEmptyHeading.Anchor = AnchorStyles.None;
        lblEmptyHeading.AutoSize = true;
        lblEmptyHeading.Margin = new Padding(0, 0, 0, 8);
        lblEmptyHeading.Name = "lblEmptyHeading";
        lblEmptyHeading.Text = "You haven't submitted your brand yet";
        //
        // lblEmptyText
        //
        lblEmptyText.Anchor = AnchorStyles.None;
        lblEmptyText.AutoSize = true;
        lblEmptyText.Margin = new Padding(0, 0, 0, 16);
        lblEmptyText.MaximumSize = new Size(640, 0);
        lblEmptyText.Name = "lblEmptyText";
        lblEmptyText.Text = "Buyers only see brands the admin has verified. Send your brand's details and ownership proof to start selling.";
        lblEmptyText.TextAlign = ContentAlignment.TopCenter;
        //
        // btnSetUp
        //
        btnSetUp.Anchor = AnchorStyles.None;
        btnSetUp.Margin = new Padding(0);
        btnSetUp.Name = "btnSetUp";
        btnSetUp.Size = new Size(96, 32);
        btnSetUp.TabIndex = 0;
        btnSetUp.Text = "Set up my brand";
        btnSetUp.Click += btnSetUp_Click;
        //
        // layoutBrand
        //
        layoutBrand.AutoScroll = true;
        layoutBrand.ColumnCount = 1;
        layoutBrand.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layoutBrand.Controls.Add(flowStatus, 0, 0);
        layoutBrand.Controls.Add(lblReason, 0, 1);
        layoutBrand.Controls.Add(lblStatusText, 0, 2);
        layoutBrand.Controls.Add(flowActions, 0, 3);
        layoutBrand.Controls.Add(grpBrand, 0, 4);
        layoutBrand.Controls.Add(grpProof, 0, 5);
        layoutBrand.Dock = DockStyle.Fill;
        layoutBrand.Name = "layoutBrand";
        layoutBrand.RowCount = 7;
        layoutBrand.RowStyles.Add(new RowStyle());
        layoutBrand.RowStyles.Add(new RowStyle());
        layoutBrand.RowStyles.Add(new RowStyle());
        layoutBrand.RowStyles.Add(new RowStyle());
        layoutBrand.RowStyles.Add(new RowStyle());
        layoutBrand.RowStyles.Add(new RowStyle());
        layoutBrand.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layoutBrand.TabIndex = 1;
        //
        // flowStatus
        //
        flowStatus.AutoSize = true;
        flowStatus.Controls.Add(pillStatus);
        flowStatus.Controls.Add(lblStatusTime);
        flowStatus.Margin = new Padding(0);
        flowStatus.Name = "flowStatus";
        flowStatus.WrapContents = false;
        //
        // pillStatus
        //
        pillStatus.Anchor = AnchorStyles.Left;
        pillStatus.Margin = new Padding(0, 0, 8, 0);
        pillStatus.Name = "pillStatus";
        //
        // lblStatusTime
        //
        lblStatusTime.Anchor = AnchorStyles.Left;
        lblStatusTime.AutoSize = true;
        lblStatusTime.Margin = new Padding(0);
        lblStatusTime.Name = "lblStatusTime";
        //
        // lblReason
        //
        lblReason.Anchor = AnchorStyles.Left;
        lblReason.AutoSize = true;
        lblReason.Margin = new Padding(0, 16, 0, 0);
        lblReason.MaximumSize = new Size(640, 0);
        lblReason.Name = "lblReason";
        lblReason.Padding = new Padding(8);
        //
        // lblStatusText
        //
        lblStatusText.Anchor = AnchorStyles.Left;
        lblStatusText.AutoSize = true;
        lblStatusText.Margin = new Padding(0, 8, 0, 0);
        lblStatusText.MaximumSize = new Size(640, 0);
        lblStatusText.Name = "lblStatusText";
        //
        // flowActions
        //
        flowActions.AutoSize = true;
        flowActions.Controls.Add(btnEditAndResubmit);
        flowActions.Controls.Add(btnEditBrand);
        flowActions.Margin = new Padding(0, 16, 0, 24);
        flowActions.Name = "flowActions";
        flowActions.TabIndex = 0;
        flowActions.WrapContents = false;
        //
        // btnEditAndResubmit
        //
        btnEditAndResubmit.Margin = new Padding(0);
        btnEditAndResubmit.Name = "btnEditAndResubmit";
        btnEditAndResubmit.Size = new Size(96, 32);
        btnEditAndResubmit.TabIndex = 0;
        btnEditAndResubmit.Text = "Edit and resubmit";
        btnEditAndResubmit.Click += btnEdit_Click;
        //
        // btnEditBrand
        //
        btnEditBrand.Margin = new Padding(0);
        btnEditBrand.Name = "btnEditBrand";
        btnEditBrand.Size = new Size(96, 32);
        btnEditBrand.TabIndex = 1;
        btnEditBrand.Text = "Edit brand";
        btnEditBrand.Click += btnEdit_Click;
        //
        // grpBrand
        //
        grpBrand.AutoSize = true;
        grpBrand.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        grpBrand.Controls.Add(layoutBrandFields);
        grpBrand.Margin = new Padding(0, 0, 0, 24);
        grpBrand.MinimumSize = new Size(848, 0);
        grpBrand.Name = "grpBrand";
        grpBrand.Padding = new Padding(16, 8, 16, 16);
        grpBrand.Text = "Brand";
        //
        // layoutBrandFields
        //
        layoutBrandFields.AutoSize = true;
        layoutBrandFields.ColumnCount = 2;
        layoutBrandFields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 168F));
        layoutBrandFields.ColumnStyles.Add(new ColumnStyle());
        layoutBrandFields.Controls.Add(lblLogoCaption, 0, 0);
        layoutBrandFields.Controls.Add(pnlLogo, 1, 0);
        layoutBrandFields.Controls.Add(lblBrandNameCaption, 0, 1);
        layoutBrandFields.Controls.Add(lblBrandName, 1, 1);
        layoutBrandFields.Controls.Add(lblOwnerNameCaption, 0, 2);
        layoutBrandFields.Controls.Add(lblOwnerName, 1, 2);
        layoutBrandFields.Controls.Add(lblProvinceCaption, 0, 3);
        layoutBrandFields.Controls.Add(lblProvince, 1, 3);
        layoutBrandFields.Controls.Add(lblRegionCaption, 0, 4);
        layoutBrandFields.Controls.Add(lblRegion, 1, 4);
        layoutBrandFields.Controls.Add(lblStoryCaption, 0, 5);
        layoutBrandFields.Controls.Add(lblStory, 1, 5);
        layoutBrandFields.Dock = DockStyle.Fill;
        layoutBrandFields.Name = "layoutBrandFields";
        layoutBrandFields.RowCount = 6;
        layoutBrandFields.RowStyles.Add(new RowStyle());
        layoutBrandFields.RowStyles.Add(new RowStyle());
        layoutBrandFields.RowStyles.Add(new RowStyle());
        layoutBrandFields.RowStyles.Add(new RowStyle());
        layoutBrandFields.RowStyles.Add(new RowStyle());
        layoutBrandFields.RowStyles.Add(new RowStyle());
        //
        // lblLogoCaption
        //
        lblLogoCaption.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblLogoCaption.AutoSize = true;
        lblLogoCaption.Margin = new Padding(0, 4, 8, 4);
        lblLogoCaption.Name = "lblLogoCaption";
        lblLogoCaption.Text = "Logo";
        //
        // pnlLogo
        //
        pnlLogo.Controls.Add(lblLogoMissing);
        pnlLogo.Controls.Add(picLogo);
        pnlLogo.Margin = new Padding(0, 4, 0, 8);
        pnlLogo.Name = "pnlLogo";
        pnlLogo.Size = new Size(96, 96);
        //
        // lblLogoMissing
        //
        lblLogoMissing.Dock = DockStyle.Fill;
        lblLogoMissing.Name = "lblLogoMissing";
        lblLogoMissing.TextAlign = ContentAlignment.MiddleCenter;
        //
        // picLogo
        //
        picLogo.AccessibleName = "Logo";
        picLogo.Dock = DockStyle.Fill;
        picLogo.Name = "picLogo";
        picLogo.TabStop = false;
        //
        // lblBrandNameCaption
        //
        lblBrandNameCaption.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblBrandNameCaption.AutoSize = true;
        lblBrandNameCaption.Margin = new Padding(0, 4, 8, 4);
        lblBrandNameCaption.Name = "lblBrandNameCaption";
        lblBrandNameCaption.Text = "Brand name";
        //
        // lblBrandName
        //
        lblBrandName.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblBrandName.AutoSize = true;
        lblBrandName.Margin = new Padding(0, 4, 0, 4);
        lblBrandName.MaximumSize = new Size(640, 0);
        lblBrandName.Name = "lblBrandName";
        //
        // lblOwnerNameCaption
        //
        lblOwnerNameCaption.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblOwnerNameCaption.AutoSize = true;
        lblOwnerNameCaption.Margin = new Padding(0, 4, 8, 4);
        lblOwnerNameCaption.Name = "lblOwnerNameCaption";
        lblOwnerNameCaption.Text = "Owner name";
        //
        // lblOwnerName
        //
        lblOwnerName.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblOwnerName.AutoSize = true;
        lblOwnerName.Margin = new Padding(0, 4, 0, 4);
        lblOwnerName.MaximumSize = new Size(640, 0);
        lblOwnerName.Name = "lblOwnerName";
        //
        // lblProvinceCaption
        //
        lblProvinceCaption.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblProvinceCaption.AutoSize = true;
        lblProvinceCaption.Margin = new Padding(0, 4, 8, 4);
        lblProvinceCaption.Name = "lblProvinceCaption";
        lblProvinceCaption.Text = "Province";
        //
        // lblProvince
        //
        lblProvince.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblProvince.AutoSize = true;
        lblProvince.Margin = new Padding(0, 4, 0, 4);
        lblProvince.MaximumSize = new Size(640, 0);
        lblProvince.Name = "lblProvince";
        //
        // lblRegionCaption
        //
        lblRegionCaption.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblRegionCaption.AutoSize = true;
        lblRegionCaption.Margin = new Padding(0, 4, 8, 4);
        lblRegionCaption.Name = "lblRegionCaption";
        lblRegionCaption.Text = "Region";
        //
        // lblRegion
        //
        lblRegion.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblRegion.AutoSize = true;
        lblRegion.Margin = new Padding(0, 4, 0, 4);
        lblRegion.MaximumSize = new Size(640, 0);
        lblRegion.Name = "lblRegion";
        //
        // lblStoryCaption
        //
        lblStoryCaption.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblStoryCaption.AutoSize = true;
        lblStoryCaption.Margin = new Padding(0, 4, 8, 4);
        lblStoryCaption.Name = "lblStoryCaption";
        lblStoryCaption.Text = "Story";
        //
        // lblStory
        //
        lblStory.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblStory.AutoSize = true;
        lblStory.Margin = new Padding(0, 4, 0, 4);
        lblStory.MaximumSize = new Size(640, 0);
        lblStory.Name = "lblStory";
        //
        // grpProof
        //
        grpProof.AutoSize = true;
        grpProof.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        grpProof.Controls.Add(layoutProofFields);
        grpProof.Margin = new Padding(0, 0, 0, 24);
        grpProof.MinimumSize = new Size(848, 0);
        grpProof.Name = "grpProof";
        grpProof.Padding = new Padding(16, 8, 16, 16);
        grpProof.Text = "Ownership proof";
        //
        // layoutProofFields
        //
        layoutProofFields.AutoSize = true;
        layoutProofFields.ColumnCount = 2;
        layoutProofFields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 168F));
        layoutProofFields.ColumnStyles.Add(new ColumnStyle());
        layoutProofFields.Controls.Add(lblDtiBnNoCaption, 0, 0);
        layoutProofFields.Controls.Add(lblDtiBnNo, 1, 0);
        layoutProofFields.Controls.Add(lblBirCorNoCaption, 0, 1);
        layoutProofFields.Controls.Add(lblBirCorNo, 1, 1);
        layoutProofFields.Controls.Add(lblProofImageCaption, 0, 2);
        layoutProofFields.Controls.Add(lblProofImage, 1, 2);
        layoutProofFields.Controls.Add(lblOwnerIdImageCaption, 0, 3);
        layoutProofFields.Controls.Add(lblOwnerIdImage, 1, 3);
        layoutProofFields.Dock = DockStyle.Fill;
        layoutProofFields.Name = "layoutProofFields";
        layoutProofFields.RowCount = 4;
        layoutProofFields.RowStyles.Add(new RowStyle());
        layoutProofFields.RowStyles.Add(new RowStyle());
        layoutProofFields.RowStyles.Add(new RowStyle());
        layoutProofFields.RowStyles.Add(new RowStyle());
        //
        // lblDtiBnNoCaption
        //
        lblDtiBnNoCaption.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblDtiBnNoCaption.AutoSize = true;
        lblDtiBnNoCaption.Margin = new Padding(0, 4, 8, 4);
        lblDtiBnNoCaption.Name = "lblDtiBnNoCaption";
        lblDtiBnNoCaption.Text = "DTI business name no.";
        //
        // lblDtiBnNo
        //
        lblDtiBnNo.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblDtiBnNo.AutoSize = true;
        lblDtiBnNo.Margin = new Padding(0, 4, 0, 4);
        lblDtiBnNo.MaximumSize = new Size(640, 0);
        lblDtiBnNo.Name = "lblDtiBnNo";
        //
        // lblBirCorNoCaption
        //
        lblBirCorNoCaption.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblBirCorNoCaption.AutoSize = true;
        lblBirCorNoCaption.Margin = new Padding(0, 4, 8, 4);
        lblBirCorNoCaption.Name = "lblBirCorNoCaption";
        lblBirCorNoCaption.Text = "BIR COR no.";
        //
        // lblBirCorNo
        //
        lblBirCorNo.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblBirCorNo.AutoSize = true;
        lblBirCorNo.Margin = new Padding(0, 4, 0, 4);
        lblBirCorNo.MaximumSize = new Size(640, 0);
        lblBirCorNo.Name = "lblBirCorNo";
        //
        // lblProofImageCaption
        //
        lblProofImageCaption.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblProofImageCaption.AutoSize = true;
        lblProofImageCaption.Margin = new Padding(0, 4, 8, 4);
        lblProofImageCaption.Name = "lblProofImageCaption";
        lblProofImageCaption.Text = "Proof image";
        //
        // lblProofImage
        //
        lblProofImage.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblProofImage.AutoSize = true;
        lblProofImage.Margin = new Padding(0, 4, 0, 4);
        lblProofImage.MaximumSize = new Size(640, 0);
        lblProofImage.Name = "lblProofImage";
        //
        // lblOwnerIdImageCaption
        //
        lblOwnerIdImageCaption.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblOwnerIdImageCaption.AutoSize = true;
        lblOwnerIdImageCaption.Margin = new Padding(0, 4, 8, 4);
        lblOwnerIdImageCaption.Name = "lblOwnerIdImageCaption";
        lblOwnerIdImageCaption.Text = "Owner-ID image";
        //
        // lblOwnerIdImage
        //
        lblOwnerIdImage.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblOwnerIdImage.AutoSize = true;
        lblOwnerIdImage.Margin = new Padding(0, 4, 0, 4);
        lblOwnerIdImage.MaximumSize = new Size(640, 0);
        lblOwnerIdImage.Name = "lblOwnerIdImage";
        //
        // lblStatus
        //
        lblStatus.AutoSize = false;
        lblStatus.Dock = DockStyle.Top;
        lblStatus.Margin = new Padding(0);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(1000, 28);
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        lblStatus.Visible = false;
        //
        // BrandTab
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        Controls.Add(layoutBrand);
        Controls.Add(layoutEmpty);
        Controls.Add(lblStatus);
        Name = "BrandTab";
        Size = new Size(1000, 640);
        layoutEmpty.ResumeLayout(false);
        layoutEmpty.PerformLayout();
        layoutBrand.ResumeLayout(false);
        layoutBrand.PerformLayout();
        flowStatus.ResumeLayout(false);
        flowStatus.PerformLayout();
        flowActions.ResumeLayout(false);
        flowActions.PerformLayout();
        grpBrand.ResumeLayout(false);
        grpBrand.PerformLayout();
        layoutBrandFields.ResumeLayout(false);
        layoutBrandFields.PerformLayout();
        pnlLogo.ResumeLayout(false);
        pnlLogo.PerformLayout();
        grpProof.ResumeLayout(false);
        grpProof.PerformLayout();
        layoutProofFields.ResumeLayout(false);
        layoutProofFields.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TableLayoutPanel layoutEmpty;
    private Label lblEmptyHeading;
    private Label lblEmptyText;
    private Button btnSetUp;
    private TableLayoutPanel layoutBrand;
    private FlowLayoutPanel flowStatus;
    private BadgeLabel pillStatus;
    private Label lblStatusTime;
    private Label lblReason;
    private Label lblStatusText;
    private FlowLayoutPanel flowActions;
    private Button btnEditAndResubmit;
    private Button btnEditBrand;
    private GroupBox grpBrand;
    private TableLayoutPanel layoutBrandFields;
    private Label lblLogoCaption;
    private Panel pnlLogo;
    private Label lblLogoMissing;
    private PictureBox picLogo;
    private Label lblBrandNameCaption;
    private Label lblBrandName;
    private Label lblOwnerNameCaption;
    private Label lblOwnerName;
    private Label lblProvinceCaption;
    private Label lblProvince;
    private Label lblRegionCaption;
    private Label lblRegion;
    private Label lblStoryCaption;
    private Label lblStory;
    private GroupBox grpProof;
    private TableLayoutPanel layoutProofFields;
    private Label lblDtiBnNoCaption;
    private Label lblDtiBnNo;
    private Label lblBirCorNoCaption;
    private Label lblBirCorNo;
    private Label lblProofImageCaption;
    private Label lblProofImage;
    private Label lblOwnerIdImageCaption;
    private Label lblOwnerIdImage;
    private Label lblStatus;
}
