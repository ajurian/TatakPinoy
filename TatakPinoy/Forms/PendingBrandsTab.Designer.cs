namespace TatakPinoy.Forms;

partial class PendingBrandsTab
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
        lblEmpty = new Label();
        layoutMaster = new TableLayoutPanel();
        dgvPending = new DataGridView();
        colBrandName = new DataGridViewTextBoxColumn();
        colOwnerName = new DataGridViewTextBoxColumn();
        colProvince = new DataGridViewTextBoxColumn();
        colSubmitted = new DataGridViewTextBoxColumn();
        pnlDetail = new Panel();
        layoutDetail = new TableLayoutPanel();
        flowDetailHeader = new FlowLayoutPanel();
        pnlLogo = new Panel();
        lblLogoMissing = new Label();
        picLogo = new PictureBox();
        lblBrandName = new Label();
        lblOwnerNameCaption = new Label();
        lblOwnerName = new Label();
        lblProvinceCaption = new Label();
        lblProvince = new Label();
        lblStoryCaption = new Label();
        lblStory = new Label();
        lblDtiBnNoCaption = new Label();
        lblDtiBnNo = new Label();
        lblBirCorNoCaption = new Label();
        lblBirCorNo = new Label();
        layoutImages = new TableLayoutPanel();
        lblProofCaption = new Label();
        lblOwnerIdCaption = new Label();
        pnlProof = new Panel();
        lblProofMissing = new Label();
        picProof = new PictureBox();
        pnlOwnerId = new Panel();
        lblOwnerIdMissing = new Label();
        picOwnerId = new PictureBox();
        btnViewProof = new Button();
        btnViewOwnerId = new Button();
        layoutRight = new TableLayoutPanel();
        layoutDecision = new TableLayoutPanel();
        lblReason = new Label();
        txtReason = new TextBox();
        lblReasonError = new Label();
        flowDecision = new FlowLayoutPanel();
        btnReject = new Button();
        btnApprove = new Button();
        layoutMaster.SuspendLayout();
        layoutRight.SuspendLayout();
        pnlDetail.SuspendLayout();
        layoutDetail.SuspendLayout();
        flowDetailHeader.SuspendLayout();
        pnlLogo.SuspendLayout();
        layoutImages.SuspendLayout();
        pnlProof.SuspendLayout();
        pnlOwnerId.SuspendLayout();
        layoutDecision.SuspendLayout();
        flowDecision.SuspendLayout();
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
        // lblEmpty
        //
        lblEmpty.Dock = DockStyle.Fill;
        lblEmpty.Name = "lblEmpty";
        lblEmpty.Text = "No brands are waiting for verification.";
        lblEmpty.TextAlign = ContentAlignment.MiddleCenter;
        lblEmpty.Visible = false;
        //
        // layoutMaster
        //
        layoutMaster.ColumnCount = 2;
        layoutMaster.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
        layoutMaster.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
        layoutMaster.Controls.Add(dgvPending, 0, 0);
        layoutMaster.Controls.Add(layoutRight, 1, 0);
        layoutMaster.Dock = DockStyle.Fill;
        layoutMaster.Name = "layoutMaster";
        layoutMaster.RowCount = 1;
        layoutMaster.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layoutMaster.TabIndex = 0;
        //
        // dgvPending
        //
        dgvPending.AccessibleName = "Pending brands";
        dgvPending.Columns.AddRange(new DataGridViewColumn[] { colBrandName, colOwnerName, colProvince, colSubmitted });
        dgvPending.Dock = DockStyle.Fill;
        dgvPending.Margin = new Padding(0, 0, 24, 0);
        dgvPending.Name = "dgvPending";
        dgvPending.TabIndex = 0;
        dgvPending.SelectionChanged += dgvPending_SelectionChanged;
        //
        // colBrandName
        //
        colBrandName.FillWeight = 30F;
        colBrandName.HeaderText = "Brand name";
        colBrandName.Name = "colBrandName";
        colBrandName.ReadOnly = true;
        colBrandName.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // colOwnerName
        //
        colOwnerName.FillWeight = 25F;
        colOwnerName.HeaderText = "Owner name";
        colOwnerName.Name = "colOwnerName";
        colOwnerName.ReadOnly = true;
        colOwnerName.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // colProvince
        //
        colProvince.FillWeight = 20F;
        colProvince.HeaderText = "Province";
        colProvince.Name = "colProvince";
        colProvince.ReadOnly = true;
        colProvince.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // colSubmitted
        //
        colSubmitted.FillWeight = 25F;
        colSubmitted.HeaderText = "Submitted";
        colSubmitted.Name = "colSubmitted";
        colSubmitted.ReadOnly = true;
        colSubmitted.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // layoutRight: the brand's details scroll; the decision below them stays in view.
        //
        layoutRight.ColumnCount = 1;
        layoutRight.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layoutRight.Controls.Add(pnlDetail, 0, 0);
        layoutRight.Controls.Add(layoutDecision, 0, 1);
        layoutRight.Controls.Add(flowDecision, 0, 2);
        layoutRight.Dock = DockStyle.Fill;
        layoutRight.Margin = new Padding(0);
        layoutRight.Name = "layoutRight";
        layoutRight.RowCount = 3;
        layoutRight.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layoutRight.RowStyles.Add(new RowStyle());
        layoutRight.RowStyles.Add(new RowStyle());
        layoutRight.TabIndex = 1;
        //
        // pnlDetail
        //
        pnlDetail.AutoScroll = true;
        pnlDetail.Controls.Add(layoutDetail);
        pnlDetail.Dock = DockStyle.Fill;
        pnlDetail.Margin = new Padding(0);
        pnlDetail.Name = "pnlDetail";
        pnlDetail.TabIndex = 0;
        //
        // layoutDetail
        //
        layoutDetail.AutoSize = true;
        layoutDetail.ColumnCount = 2;
        layoutDetail.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 168F));
        layoutDetail.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        layoutDetail.Controls.Add(flowDetailHeader, 0, 0);
        layoutDetail.Controls.Add(lblOwnerNameCaption, 0, 1);
        layoutDetail.Controls.Add(lblOwnerName, 1, 1);
        layoutDetail.Controls.Add(lblProvinceCaption, 0, 2);
        layoutDetail.Controls.Add(lblProvince, 1, 2);
        layoutDetail.Controls.Add(lblStoryCaption, 0, 3);
        layoutDetail.Controls.Add(lblStory, 1, 3);
        layoutDetail.Controls.Add(lblDtiBnNoCaption, 0, 4);
        layoutDetail.Controls.Add(lblDtiBnNo, 1, 4);
        layoutDetail.Controls.Add(lblBirCorNoCaption, 0, 5);
        layoutDetail.Controls.Add(lblBirCorNo, 1, 5);
        layoutDetail.Controls.Add(layoutImages, 0, 6);
        layoutDetail.Location = new Point(0, 0);
        layoutDetail.Name = "layoutDetail";
        layoutDetail.RowCount = 7;
        layoutDetail.RowStyles.Add(new RowStyle());
        layoutDetail.RowStyles.Add(new RowStyle());
        layoutDetail.RowStyles.Add(new RowStyle());
        layoutDetail.RowStyles.Add(new RowStyle());
        layoutDetail.RowStyles.Add(new RowStyle());
        layoutDetail.RowStyles.Add(new RowStyle());
        layoutDetail.RowStyles.Add(new RowStyle());
        layoutDetail.SetColumnSpan(flowDetailHeader, 2);
        layoutDetail.SetColumnSpan(layoutImages, 2);
        layoutDetail.TabIndex = 0;
        //
        // flowDetailHeader
        //
        flowDetailHeader.AutoSize = true;
        flowDetailHeader.Controls.Add(pnlLogo);
        flowDetailHeader.Controls.Add(lblBrandName);
        flowDetailHeader.Margin = new Padding(0, 0, 0, 16);
        flowDetailHeader.Name = "flowDetailHeader";
        flowDetailHeader.WrapContents = false;
        //
        // pnlLogo
        //
        pnlLogo.Controls.Add(lblLogoMissing);
        pnlLogo.Controls.Add(picLogo);
        pnlLogo.Margin = new Padding(0, 0, 16, 0);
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
        // lblBrandName
        //
        lblBrandName.Anchor = AnchorStyles.Left;
        lblBrandName.AutoSize = true;
        lblBrandName.Margin = new Padding(0);
        lblBrandName.MaximumSize = new Size(420, 0);
        lblBrandName.Name = "lblBrandName";
        lblBrandName.UseMnemonic = false;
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
        lblOwnerName.MaximumSize = new Size(420, 0);
        lblOwnerName.Name = "lblOwnerName";
        lblOwnerName.UseMnemonic = false;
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
        lblProvince.MaximumSize = new Size(420, 0);
        lblProvince.Name = "lblProvince";
        lblProvince.UseMnemonic = false;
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
        lblStory.MaximumSize = new Size(420, 0);
        lblStory.Name = "lblStory";
        lblStory.UseMnemonic = false;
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
        lblDtiBnNo.MaximumSize = new Size(420, 0);
        lblDtiBnNo.Name = "lblDtiBnNo";
        lblDtiBnNo.UseMnemonic = false;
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
        lblBirCorNo.MaximumSize = new Size(420, 0);
        lblBirCorNo.Name = "lblBirCorNo";
        lblBirCorNo.UseMnemonic = false;
        //
        // layoutImages
        //
        layoutImages.AutoSize = true;
        layoutImages.ColumnCount = 2;
        layoutImages.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        layoutImages.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        layoutImages.Controls.Add(lblProofCaption, 0, 0);
        layoutImages.Controls.Add(lblOwnerIdCaption, 1, 0);
        layoutImages.Controls.Add(pnlProof, 0, 1);
        layoutImages.Controls.Add(pnlOwnerId, 1, 1);
        layoutImages.Controls.Add(btnViewProof, 0, 2);
        layoutImages.Controls.Add(btnViewOwnerId, 1, 2);
        layoutImages.Margin = new Padding(0, 16, 0, 16);
        layoutImages.Name = "layoutImages";
        layoutImages.RowCount = 3;
        layoutImages.RowStyles.Add(new RowStyle());
        layoutImages.RowStyles.Add(new RowStyle());
        layoutImages.RowStyles.Add(new RowStyle());
        layoutImages.TabIndex = 0;
        //
        // lblProofCaption
        //
        lblProofCaption.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblProofCaption.AutoSize = true;
        lblProofCaption.Margin = new Padding(0, 0, 16, 4);
        lblProofCaption.Name = "lblProofCaption";
        lblProofCaption.Text = "Proof image";
        //
        // lblOwnerIdCaption
        //
        lblOwnerIdCaption.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblOwnerIdCaption.AutoSize = true;
        lblOwnerIdCaption.Margin = new Padding(0, 0, 0, 4);
        lblOwnerIdCaption.Name = "lblOwnerIdCaption";
        lblOwnerIdCaption.Text = "Owner-ID image";
        //
        // pnlProof
        //
        pnlProof.Controls.Add(lblProofMissing);
        pnlProof.Controls.Add(picProof);
        pnlProof.Margin = new Padding(0, 0, 16, 8);
        pnlProof.Name = "pnlProof";
        pnlProof.Size = new Size(240, 180);
        //
        // lblProofMissing
        //
        lblProofMissing.Dock = DockStyle.Fill;
        lblProofMissing.Name = "lblProofMissing";
        lblProofMissing.TextAlign = ContentAlignment.MiddleCenter;
        lblProofMissing.Visible = false;
        //
        // picProof
        //
        picProof.AccessibleName = "Proof image";
        picProof.Dock = DockStyle.Fill;
        picProof.Name = "picProof";
        picProof.TabStop = false;
        //
        // pnlOwnerId
        //
        pnlOwnerId.Controls.Add(lblOwnerIdMissing);
        pnlOwnerId.Controls.Add(picOwnerId);
        pnlOwnerId.Margin = new Padding(0, 0, 0, 8);
        pnlOwnerId.Name = "pnlOwnerId";
        pnlOwnerId.Size = new Size(240, 180);
        //
        // lblOwnerIdMissing
        //
        lblOwnerIdMissing.Dock = DockStyle.Fill;
        lblOwnerIdMissing.Name = "lblOwnerIdMissing";
        lblOwnerIdMissing.TextAlign = ContentAlignment.MiddleCenter;
        lblOwnerIdMissing.Visible = false;
        //
        // picOwnerId
        //
        picOwnerId.AccessibleName = "Owner-ID image";
        picOwnerId.Dock = DockStyle.Fill;
        picOwnerId.Name = "picOwnerId";
        picOwnerId.TabStop = false;
        //
        // btnViewProof
        //
        btnViewProof.AccessibleName = "View the proof image full size";
        btnViewProof.Margin = new Padding(0);
        btnViewProof.Name = "btnViewProof";
        btnViewProof.Size = new Size(96, 32);
        btnViewProof.TabIndex = 0;
        btnViewProof.Text = "View full size";
        btnViewProof.Click += btnViewProof_Click;
        //
        // btnViewOwnerId
        //
        btnViewOwnerId.AccessibleName = "View the owner-ID image full size";
        btnViewOwnerId.Margin = new Padding(0);
        btnViewOwnerId.Name = "btnViewOwnerId";
        btnViewOwnerId.Size = new Size(96, 32);
        btnViewOwnerId.TabIndex = 1;
        btnViewOwnerId.Text = "View full size";
        btnViewOwnerId.Click += btnViewOwnerId_Click;
        //
        // layoutDecision
        //
        layoutDecision.AutoSize = true;
        layoutDecision.ColumnCount = 2;
        layoutDecision.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        layoutDecision.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layoutDecision.Controls.Add(lblReason, 0, 0);
        layoutDecision.Controls.Add(txtReason, 0, 1);
        layoutDecision.Controls.Add(lblReasonError, 1, 1);
        layoutDecision.Dock = DockStyle.Fill;
        layoutDecision.Margin = new Padding(0, 16, 0, 0);
        layoutDecision.Name = "layoutDecision";
        layoutDecision.RowCount = 2;
        layoutDecision.RowStyles.Add(new RowStyle());
        layoutDecision.RowStyles.Add(new RowStyle());
        layoutDecision.TabIndex = 1;
        //
        // lblReason
        //
        lblReason.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblReason.AutoSize = true;
        lblReason.Margin = new Padding(0, 0, 0, 4);
        lblReason.Name = "lblReason";
        lblReason.Text = "Reason (required to reject)";
        //
        // txtReason
        //
        txtReason.AcceptsReturn = true;
        txtReason.AccessibleName = "Reason (required to reject)";
        txtReason.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        txtReason.Margin = new Padding(0, 4, 8, 4);
        txtReason.MaxLength = 500;
        txtReason.Multiline = true;
        txtReason.Name = "txtReason";
        txtReason.ScrollBars = ScrollBars.Vertical;
        txtReason.Size = new Size(360, 96);
        txtReason.TabIndex = 1;
        txtReason.TextChanged += txtReason_TextChanged;
        //
        // lblReasonError
        //
        lblReasonError.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblReasonError.AutoSize = true;
        lblReasonError.Margin = new Padding(0, 4, 0, 4);
        lblReasonError.Name = "lblReasonError";
        //
        // flowDecision
        //
        flowDecision.AutoSize = true;
        flowDecision.Controls.Add(btnReject);
        flowDecision.Controls.Add(btnApprove);
        flowDecision.Margin = new Padding(0, 16, 0, 16);
        flowDecision.Name = "flowDecision";
        flowDecision.TabIndex = 2;
        flowDecision.WrapContents = false;
        //
        // btnReject
        //
        btnReject.Margin = new Padding(0, 0, 8, 0);
        btnReject.Name = "btnReject";
        btnReject.Size = new Size(96, 32);
        btnReject.TabIndex = 0;
        btnReject.Text = "Reject";
        btnReject.Click += btnReject_Click;
        //
        // btnApprove
        //
        btnApprove.Margin = new Padding(0);
        btnApprove.Name = "btnApprove";
        btnApprove.Size = new Size(96, 32);
        btnApprove.TabIndex = 1;
        btnApprove.Text = "Approve";
        btnApprove.UseMnemonic = false;
        btnApprove.Click += btnApprove_Click;
        //
        // PendingBrandsTab
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        Controls.Add(layoutMaster);
        Controls.Add(lblEmpty);
        Controls.Add(lblStatus);
        Name = "PendingBrandsTab";
        Size = new Size(1200, 640);
        layoutMaster.ResumeLayout(false);
        layoutMaster.PerformLayout();
        layoutRight.ResumeLayout(false);
        layoutRight.PerformLayout();
        pnlDetail.ResumeLayout(false);
        pnlDetail.PerformLayout();
        layoutDetail.ResumeLayout(false);
        layoutDetail.PerformLayout();
        flowDetailHeader.ResumeLayout(false);
        flowDetailHeader.PerformLayout();
        pnlLogo.ResumeLayout(false);
        pnlLogo.PerformLayout();
        layoutImages.ResumeLayout(false);
        layoutImages.PerformLayout();
        pnlProof.ResumeLayout(false);
        pnlProof.PerformLayout();
        pnlOwnerId.ResumeLayout(false);
        pnlOwnerId.PerformLayout();
        layoutDecision.ResumeLayout(false);
        layoutDecision.PerformLayout();
        flowDecision.ResumeLayout(false);
        flowDecision.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblStatus;
    private Label lblEmpty;
    private TableLayoutPanel layoutMaster;
    private DataGridView dgvPending;
    private DataGridViewTextBoxColumn colBrandName;
    private DataGridViewTextBoxColumn colOwnerName;
    private DataGridViewTextBoxColumn colProvince;
    private DataGridViewTextBoxColumn colSubmitted;
    private TableLayoutPanel layoutRight;
    private Panel pnlDetail;
    private TableLayoutPanel layoutDetail;
    private FlowLayoutPanel flowDetailHeader;
    private Panel pnlLogo;
    private Label lblLogoMissing;
    private PictureBox picLogo;
    private Label lblBrandName;
    private Label lblOwnerNameCaption;
    private Label lblOwnerName;
    private Label lblProvinceCaption;
    private Label lblProvince;
    private Label lblStoryCaption;
    private Label lblStory;
    private Label lblDtiBnNoCaption;
    private Label lblDtiBnNo;
    private Label lblBirCorNoCaption;
    private Label lblBirCorNo;
    private TableLayoutPanel layoutImages;
    private Label lblProofCaption;
    private Label lblOwnerIdCaption;
    private Panel pnlProof;
    private Label lblProofMissing;
    private PictureBox picProof;
    private Panel pnlOwnerId;
    private Label lblOwnerIdMissing;
    private PictureBox picOwnerId;
    private Button btnViewProof;
    private Button btnViewOwnerId;
    private TableLayoutPanel layoutDecision;
    private Label lblReason;
    private TextBox txtReason;
    private Label lblReasonError;
    private FlowLayoutPanel flowDecision;
    private Button btnReject;
    private Button btnApprove;
}
