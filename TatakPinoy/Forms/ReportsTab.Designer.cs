namespace TatakPinoy.Forms;

partial class ReportsTab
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
        dgvReports = new DataGridView();
        colReported = new DataGridViewTextBoxColumn();
        colAbout = new DataGridViewTextBoxColumn();
        colBrand = new DataGridViewTextBoxColumn();
        colStatus = new DataGridViewTextBoxColumn();
        layoutRight = new TableLayoutPanel();
        pnlDetail = new Panel();
        layoutDetail = new TableLayoutPanel();
        flowDetailHeader = new FlowLayoutPanel();
        lblBrandName = new Label();
        lblClaimCaption = new Label();
        lblClaim = new Label();
        lblNoteCaption = new Label();
        lblNote = new Label();
        lblReporterCaption = new Label();
        lblReporter = new Label();
        lblReportedCaption = new Label();
        lblReported = new Label();
        lblProductCaption = new Label();
        lblProduct = new Label();
        lblCodeCaption = new Label();
        lblCode = new Label();
        lblOriginCaption = new Label();
        lblOrigin = new Label();
        lblCatalogCaption = new Label();
        lblCatalog = new Label();
        lblBrandReasonCaption = new Label();
        lblBrandReason = new Label();
        layoutDecision = new TableLayoutPanel();
        lblOutcome = new Label();
        layoutChoices = new TableLayoutPanel();
        rdoDismiss = new RadioButton();
        rdoSuspendProduct = new RadioButton();
        lblProductNote = new Label();
        rdoSuspendBrand = new RadioButton();
        lblBrandNote = new Label();
        lblReason = new Label();
        txtReason = new TextBox();
        lblReasonError = new Label();
        flowDecision = new FlowLayoutPanel();
        btnResolveReport = new Button();
        btnReinstate = new Button();
        layoutMaster.SuspendLayout();
        layoutRight.SuspendLayout();
        pnlDetail.SuspendLayout();
        layoutDetail.SuspendLayout();
        flowDetailHeader.SuspendLayout();
        layoutDecision.SuspendLayout();
        layoutChoices.SuspendLayout();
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
        lblEmpty.TextAlign = ContentAlignment.MiddleCenter;
        lblEmpty.Visible = false;
        //
        // layoutMaster
        //
        layoutMaster.ColumnCount = 2;
        layoutMaster.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
        layoutMaster.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
        layoutMaster.Controls.Add(dgvReports, 0, 0);
        layoutMaster.Controls.Add(layoutRight, 1, 0);
        layoutMaster.Dock = DockStyle.Fill;
        layoutMaster.Name = "layoutMaster";
        layoutMaster.RowCount = 1;
        layoutMaster.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layoutMaster.TabIndex = 0;
        //
        // dgvReports
        //
        dgvReports.AccessibleName = "Reports";
        dgvReports.Columns.AddRange(new DataGridViewColumn[] { colReported, colAbout, colBrand, colStatus });
        dgvReports.Dock = DockStyle.Fill;
        dgvReports.Margin = new Padding(0, 0, 24, 0);
        dgvReports.Name = "dgvReports";
        dgvReports.TabIndex = 0;
        dgvReports.SelectionChanged += dgvReports_SelectionChanged;
        //
        // colReported
        //
        colReported.FillWeight = 26F;
        colReported.HeaderText = "Reported";
        colReported.Name = "colReported";
        colReported.ReadOnly = true;
        colReported.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // colAbout
        //
        colAbout.FillWeight = 32F;
        colAbout.HeaderText = "About";
        colAbout.Name = "colAbout";
        colAbout.ReadOnly = true;
        colAbout.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // colBrand
        //
        colBrand.FillWeight = 26F;
        colBrand.HeaderText = "Brand";
        colBrand.Name = "colBrand";
        colBrand.ReadOnly = true;
        colBrand.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // colStatus
        //
        colStatus.FillWeight = 16F;
        colStatus.HeaderText = "Status";
        colStatus.Name = "colStatus";
        colStatus.ReadOnly = true;
        colStatus.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // layoutRight: the report's details scroll; the decision strip below them stays in view.
        //
        layoutRight.ColumnCount = 1;
        layoutRight.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layoutRight.Controls.Add(pnlDetail, 0, 0);
        layoutRight.Controls.Add(layoutDecision, 0, 1);
        layoutRight.Dock = DockStyle.Fill;
        layoutRight.Margin = new Padding(0);
        layoutRight.Name = "layoutRight";
        layoutRight.RowCount = 2;
        layoutRight.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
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
        layoutDetail.Controls.Add(lblClaimCaption, 0, 1);
        layoutDetail.Controls.Add(lblClaim, 1, 1);
        layoutDetail.Controls.Add(lblNoteCaption, 0, 2);
        layoutDetail.Controls.Add(lblNote, 1, 2);
        layoutDetail.Controls.Add(lblReporterCaption, 0, 3);
        layoutDetail.Controls.Add(lblReporter, 1, 3);
        layoutDetail.Controls.Add(lblReportedCaption, 0, 4);
        layoutDetail.Controls.Add(lblReported, 1, 4);
        layoutDetail.Controls.Add(lblProductCaption, 0, 5);
        layoutDetail.Controls.Add(lblProduct, 1, 5);
        layoutDetail.Controls.Add(lblCodeCaption, 0, 6);
        layoutDetail.Controls.Add(lblCode, 1, 6);
        layoutDetail.Controls.Add(lblOriginCaption, 0, 7);
        layoutDetail.Controls.Add(lblOrigin, 1, 7);
        layoutDetail.Controls.Add(lblCatalogCaption, 0, 8);
        layoutDetail.Controls.Add(lblCatalog, 1, 8);
        layoutDetail.Controls.Add(lblBrandReasonCaption, 0, 9);
        layoutDetail.Controls.Add(lblBrandReason, 1, 9);
        layoutDetail.Location = new Point(0, 0);
        layoutDetail.Name = "layoutDetail";
        layoutDetail.RowCount = 10;
        layoutDetail.RowStyles.Add(new RowStyle());
        layoutDetail.RowStyles.Add(new RowStyle());
        layoutDetail.RowStyles.Add(new RowStyle());
        layoutDetail.RowStyles.Add(new RowStyle());
        layoutDetail.RowStyles.Add(new RowStyle());
        layoutDetail.RowStyles.Add(new RowStyle());
        layoutDetail.RowStyles.Add(new RowStyle());
        layoutDetail.RowStyles.Add(new RowStyle());
        layoutDetail.RowStyles.Add(new RowStyle());
        layoutDetail.RowStyles.Add(new RowStyle());
        layoutDetail.SetColumnSpan(flowDetailHeader, 2);
        layoutDetail.TabIndex = 0;
        //
        // flowDetailHeader: the brand name, then its Brand status pill, added in code.
        //
        flowDetailHeader.AutoSize = true;
        flowDetailHeader.Controls.Add(lblBrandName);
        flowDetailHeader.FlowDirection = FlowDirection.TopDown;
        flowDetailHeader.Margin = new Padding(0, 0, 0, 16);
        flowDetailHeader.Name = "flowDetailHeader";
        flowDetailHeader.WrapContents = false;
        //
        // lblBrandName
        //
        lblBrandName.AutoSize = true;
        lblBrandName.Margin = new Padding(0, 0, 0, 4);
        lblBrandName.MaximumSize = new Size(520, 0);
        lblBrandName.Name = "lblBrandName";
        lblBrandName.UseMnemonic = false;
        //
        // lblClaimCaption
        //
        lblClaimCaption.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblClaimCaption.AutoSize = true;
        lblClaimCaption.Margin = new Padding(0, 4, 8, 4);
        lblClaimCaption.Name = "lblClaimCaption";
        lblClaimCaption.Text = "Claim";
        //
        // lblClaim
        //
        lblClaim.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblClaim.AutoSize = true;
        lblClaim.Margin = new Padding(0, 4, 0, 4);
        lblClaim.MaximumSize = new Size(344, 0);
        lblClaim.Name = "lblClaim";
        lblClaim.UseMnemonic = false;
        //
        // lblNoteCaption
        //
        lblNoteCaption.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblNoteCaption.AutoSize = true;
        lblNoteCaption.Margin = new Padding(0, 4, 8, 4);
        lblNoteCaption.Name = "lblNoteCaption";
        lblNoteCaption.Text = "Note";
        //
        // lblNote
        //
        lblNote.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblNote.AutoSize = true;
        lblNote.Margin = new Padding(0, 4, 0, 4);
        lblNote.MaximumSize = new Size(344, 0);
        lblNote.Name = "lblNote";
        lblNote.UseMnemonic = false;
        //
        // lblReporterCaption
        //
        lblReporterCaption.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblReporterCaption.AutoSize = true;
        lblReporterCaption.Margin = new Padding(0, 4, 8, 4);
        lblReporterCaption.Name = "lblReporterCaption";
        lblReporterCaption.Text = "Reported by";
        //
        // lblReporter
        //
        lblReporter.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblReporter.AutoSize = true;
        lblReporter.Margin = new Padding(0, 4, 0, 4);
        lblReporter.MaximumSize = new Size(344, 0);
        lblReporter.Name = "lblReporter";
        lblReporter.UseMnemonic = false;
        //
        // lblReportedCaption
        //
        lblReportedCaption.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblReportedCaption.AutoSize = true;
        lblReportedCaption.Margin = new Padding(0, 4, 8, 4);
        lblReportedCaption.Name = "lblReportedCaption";
        lblReportedCaption.Text = "Reported";
        //
        // lblReported
        //
        lblReported.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblReported.AutoSize = true;
        lblReported.Margin = new Padding(0, 4, 0, 4);
        lblReported.MaximumSize = new Size(344, 0);
        lblReported.Name = "lblReported";
        lblReported.UseMnemonic = false;
        //
        // lblProductCaption
        //
        lblProductCaption.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblProductCaption.AutoSize = true;
        lblProductCaption.Margin = new Padding(0, 4, 8, 4);
        lblProductCaption.Name = "lblProductCaption";
        lblProductCaption.Text = "Product";
        //
        // lblProduct
        //
        lblProduct.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblProduct.AutoSize = true;
        lblProduct.Margin = new Padding(0, 4, 0, 4);
        lblProduct.MaximumSize = new Size(344, 0);
        lblProduct.Name = "lblProduct";
        lblProduct.UseMnemonic = false;
        //
        // lblCodeCaption
        //
        lblCodeCaption.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblCodeCaption.AutoSize = true;
        lblCodeCaption.Margin = new Padding(0, 4, 8, 4);
        lblCodeCaption.Name = "lblCodeCaption";
        lblCodeCaption.Text = "Product code";
        //
        // lblCode
        //
        lblCode.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblCode.AutoSize = true;
        lblCode.Margin = new Padding(0, 4, 0, 4);
        lblCode.MaximumSize = new Size(344, 0);
        lblCode.Name = "lblCode";
        lblCode.UseMnemonic = false;
        //
        // lblOriginCaption
        //
        lblOriginCaption.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblOriginCaption.AutoSize = true;
        lblOriginCaption.Margin = new Padding(0, 4, 8, 4);
        lblOriginCaption.Name = "lblOriginCaption";
        lblOriginCaption.Text = "Origin";
        //
        // lblOrigin
        //
        lblOrigin.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblOrigin.AutoSize = true;
        lblOrigin.Margin = new Padding(0, 4, 0, 4);
        lblOrigin.MaximumSize = new Size(344, 0);
        lblOrigin.Name = "lblOrigin";
        lblOrigin.UseMnemonic = false;
        //
        // lblCatalogCaption
        //
        lblCatalogCaption.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblCatalogCaption.AutoSize = true;
        lblCatalogCaption.Margin = new Padding(0, 4, 8, 4);
        lblCatalogCaption.Name = "lblCatalogCaption";
        lblCatalogCaption.Text = "Catalog";
        //
        // lblCatalog
        //
        lblCatalog.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblCatalog.AutoSize = true;
        lblCatalog.Margin = new Padding(0, 4, 0, 4);
        lblCatalog.MaximumSize = new Size(344, 0);
        lblCatalog.Name = "lblCatalog";
        lblCatalog.UseMnemonic = false;
        //
        // lblBrandReasonCaption
        //
        lblBrandReasonCaption.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblBrandReasonCaption.AutoSize = true;
        lblBrandReasonCaption.Margin = new Padding(0, 4, 8, 4);
        lblBrandReasonCaption.Name = "lblBrandReasonCaption";
        lblBrandReasonCaption.Text = "Latest brand reason";
        //
        // lblBrandReason
        //
        lblBrandReason.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblBrandReason.AutoSize = true;
        lblBrandReason.Margin = new Padding(0, 4, 0, 4);
        lblBrandReason.MaximumSize = new Size(344, 0);
        lblBrandReason.Name = "lblBrandReason";
        lblBrandReason.UseMnemonic = false;
        //
        // layoutDecision: an Open report's choices, or the outcome; the reason when one can be given; then one primary button.
        //
        layoutDecision.AutoSize = true;
        layoutDecision.ColumnCount = 2;
        layoutDecision.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        layoutDecision.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layoutDecision.Controls.Add(lblOutcome, 0, 0);
        layoutDecision.Controls.Add(layoutChoices, 0, 1);
        layoutDecision.Controls.Add(lblReason, 0, 2);
        layoutDecision.Controls.Add(txtReason, 0, 3);
        layoutDecision.Controls.Add(lblReasonError, 1, 3);
        layoutDecision.Controls.Add(flowDecision, 0, 4);
        layoutDecision.Dock = DockStyle.Fill;
        layoutDecision.Margin = new Padding(0, 16, 0, 0);
        layoutDecision.Name = "layoutDecision";
        layoutDecision.RowCount = 5;
        layoutDecision.RowStyles.Add(new RowStyle());
        layoutDecision.RowStyles.Add(new RowStyle());
        layoutDecision.RowStyles.Add(new RowStyle());
        layoutDecision.RowStyles.Add(new RowStyle());
        layoutDecision.RowStyles.Add(new RowStyle());
        layoutDecision.SetColumnSpan(lblOutcome, 2);
        layoutDecision.SetColumnSpan(layoutChoices, 2);
        layoutDecision.SetColumnSpan(lblReason, 2);
        layoutDecision.SetColumnSpan(flowDecision, 2);
        layoutDecision.TabIndex = 1;
        //
        // lblOutcome
        //
        lblOutcome.AutoSize = true;
        lblOutcome.Margin = new Padding(0, 0, 0, 16);
        lblOutcome.Name = "lblOutcome";
        //
        // layoutChoices
        //
        layoutChoices.AccessibleName = "Decision";
        layoutChoices.AccessibleRole = AccessibleRole.Grouping;
        layoutChoices.AutoSize = true;
        layoutChoices.ColumnCount = 2;
        layoutChoices.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        layoutChoices.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        layoutChoices.Controls.Add(rdoDismiss, 0, 0);
        layoutChoices.Controls.Add(rdoSuspendProduct, 0, 1);
        layoutChoices.Controls.Add(lblProductNote, 1, 1);
        layoutChoices.Controls.Add(rdoSuspendBrand, 0, 2);
        layoutChoices.Controls.Add(lblBrandNote, 1, 2);
        layoutChoices.Margin = new Padding(0, 0, 0, 8);
        layoutChoices.Name = "layoutChoices";
        layoutChoices.RowCount = 3;
        layoutChoices.RowStyles.Add(new RowStyle());
        layoutChoices.RowStyles.Add(new RowStyle());
        layoutChoices.RowStyles.Add(new RowStyle());
        layoutChoices.TabIndex = 0;
        //
        // rdoDismiss
        //
        rdoDismiss.AutoSize = true;
        rdoDismiss.Checked = true;
        rdoDismiss.Margin = new Padding(0, 0, 8, 8);
        rdoDismiss.MinimumSize = new Size(0, 24);
        rdoDismiss.Name = "rdoDismiss";
        rdoDismiss.TabIndex = 0;
        rdoDismiss.UseVisualStyleBackColor = true;
        rdoDismiss.CheckedChanged += Decision_CheckedChanged;
        //
        // rdoSuspendProduct
        //
        rdoSuspendProduct.AutoSize = true;
        rdoSuspendProduct.Margin = new Padding(0, 0, 8, 8);
        rdoSuspendProduct.MinimumSize = new Size(0, 24);
        rdoSuspendProduct.Name = "rdoSuspendProduct";
        rdoSuspendProduct.TabIndex = 1;
        rdoSuspendProduct.UseVisualStyleBackColor = true;
        rdoSuspendProduct.CheckedChanged += Decision_CheckedChanged;
        //
        // lblProductNote
        //
        lblProductNote.Anchor = AnchorStyles.Left;
        lblProductNote.AutoSize = true;
        lblProductNote.Margin = new Padding(0, 0, 0, 8);
        lblProductNote.Name = "lblProductNote";
        lblProductNote.Visible = false;
        //
        // rdoSuspendBrand
        //
        rdoSuspendBrand.AutoSize = true;
        rdoSuspendBrand.Margin = new Padding(0, 0, 8, 8);
        rdoSuspendBrand.MinimumSize = new Size(0, 24);
        rdoSuspendBrand.Name = "rdoSuspendBrand";
        rdoSuspendBrand.TabIndex = 2;
        rdoSuspendBrand.UseVisualStyleBackColor = true;
        rdoSuspendBrand.CheckedChanged += Decision_CheckedChanged;
        //
        // lblBrandNote
        //
        lblBrandNote.Anchor = AnchorStyles.Left;
        lblBrandNote.AutoSize = true;
        lblBrandNote.Margin = new Padding(0, 0, 0, 8);
        lblBrandNote.Name = "lblBrandNote";
        lblBrandNote.Visible = false;
        //
        // lblReason
        //
        lblReason.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblReason.AutoSize = true;
        lblReason.Margin = new Padding(0, 0, 0, 4);
        lblReason.Name = "lblReason";
        //
        // txtReason
        //
        txtReason.AcceptsReturn = true;
        txtReason.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        txtReason.Margin = new Padding(0, 0, 8, 0);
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
        lblReasonError.Margin = new Padding(0);
        lblReasonError.Name = "lblReasonError";
        //
        // flowDecision
        //
        flowDecision.AutoSize = true;
        flowDecision.Controls.Add(btnResolveReport);
        flowDecision.Controls.Add(btnReinstate);
        flowDecision.Margin = new Padding(0, 16, 0, 16);
        flowDecision.Name = "flowDecision";
        flowDecision.TabIndex = 2;
        flowDecision.WrapContents = false;
        //
        // btnResolveReport
        //
        btnResolveReport.Margin = new Padding(0);
        btnResolveReport.Name = "btnResolveReport";
        btnResolveReport.Size = new Size(96, 32);
        btnResolveReport.TabIndex = 0;
        btnResolveReport.Click += btnResolveReport_Click;
        //
        // btnReinstate
        //
        btnReinstate.Margin = new Padding(0);
        btnReinstate.Name = "btnReinstate";
        btnReinstate.Size = new Size(96, 32);
        btnReinstate.TabIndex = 1;
        btnReinstate.UseMnemonic = false;
        btnReinstate.Click += btnReinstate_Click;
        //
        // ReportsTab
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        Controls.Add(layoutMaster);
        Controls.Add(lblEmpty);
        Controls.Add(lblStatus);
        Name = "ReportsTab";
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
        layoutDecision.ResumeLayout(false);
        layoutDecision.PerformLayout();
        layoutChoices.ResumeLayout(false);
        layoutChoices.PerformLayout();
        flowDecision.ResumeLayout(false);
        flowDecision.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblStatus;
    private Label lblEmpty;
    private TableLayoutPanel layoutMaster;
    private DataGridView dgvReports;
    private DataGridViewTextBoxColumn colReported;
    private DataGridViewTextBoxColumn colAbout;
    private DataGridViewTextBoxColumn colBrand;
    private DataGridViewTextBoxColumn colStatus;
    private TableLayoutPanel layoutRight;
    private Panel pnlDetail;
    private TableLayoutPanel layoutDetail;
    private FlowLayoutPanel flowDetailHeader;
    private Label lblBrandName;
    private Label lblClaimCaption;
    private Label lblClaim;
    private Label lblNoteCaption;
    private Label lblNote;
    private Label lblReporterCaption;
    private Label lblReporter;
    private Label lblReportedCaption;
    private Label lblReported;
    private Label lblProductCaption;
    private Label lblProduct;
    private Label lblCodeCaption;
    private Label lblCode;
    private Label lblOriginCaption;
    private Label lblOrigin;
    private Label lblCatalogCaption;
    private Label lblCatalog;
    private Label lblBrandReasonCaption;
    private Label lblBrandReason;
    private TableLayoutPanel layoutDecision;
    private Label lblOutcome;
    private TableLayoutPanel layoutChoices;
    private RadioButton rdoDismiss;
    private RadioButton rdoSuspendProduct;
    private Label lblProductNote;
    private RadioButton rdoSuspendBrand;
    private Label lblBrandNote;
    private Label lblReason;
    private TextBox txtReason;
    private Label lblReasonError;
    private FlowLayoutPanel flowDecision;
    private Button btnResolveReport;
    private Button btnReinstate;
}
