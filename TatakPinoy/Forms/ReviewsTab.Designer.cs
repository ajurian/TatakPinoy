namespace TatakPinoy.Forms;

partial class ReviewsTab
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
        layoutEmpty = new TableLayoutPanel();
        lblEmpty = new Label();
        lblEmptyHelp = new Label();
        layoutMaster = new TableLayoutPanel();
        layoutList = new TableLayoutPanel();
        chkUnanswered = new CheckBox();
        lblFilterEmpty = new Label();
        dgvReviews = new DataGridView();
        colDate = new DataGridViewTextBoxColumn();
        colProduct = new DataGridViewTextBoxColumn();
        colBuyer = new DataGridViewTextBoxColumn();
        colProductRating = new DataGridViewTextBoxColumn();
        colDeliveryRating = new DataGridViewTextBoxColumn();
        colText = new DataGridViewTextBoxColumn();
        colReply = new DataGridViewTextBoxColumn();
        pnlDetail = new Panel();
        layoutDetail = new TableLayoutPanel();
        lblDetailHeading = new Label();
        lblBuyerCaption = new Label();
        lblBuyer = new Label();
        lblDateCaption = new Label();
        lblDate = new Label();
        lblProductRatingCaption = new Label();
        lblProductRating = new Label();
        lblDeliveryRatingCaption = new Label();
        lblDeliveryRating = new Label();
        lblText = new Label();
        lblReplyCaption = new Label();
        lblReply = new Label();
        flowReply = new FlowLayoutPanel();
        btnReply = new Button();
        lblReplyNote = new Label();
        layoutReplyBox = new TableLayoutPanel();
        lblReplyLabel = new Label();
        txtReply = new TextBox();
        lblReplyError = new Label();
        lblReplyPermanent = new Label();
        flowReplyActions = new FlowLayoutPanel();
        btnCancelReply = new Button();
        btnPostReply = new Button();
        layoutEmpty.SuspendLayout();
        layoutMaster.SuspendLayout();
        layoutList.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvReviews).BeginInit();
        pnlDetail.SuspendLayout();
        layoutDetail.SuspendLayout();
        flowReply.SuspendLayout();
        layoutReplyBox.SuspendLayout();
        flowReplyActions.SuspendLayout();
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
        // layoutEmpty: "No reviews yet." with its help, centered.
        //
        layoutEmpty.ColumnCount = 1;
        layoutEmpty.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layoutEmpty.Controls.Add(lblEmpty, 0, 1);
        layoutEmpty.Controls.Add(lblEmptyHelp, 0, 2);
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
        lblEmpty.Margin = new Padding(0, 0, 0, 8);
        lblEmpty.Name = "lblEmpty";
        //
        // lblEmptyHelp
        //
        lblEmptyHelp.Anchor = AnchorStyles.None;
        lblEmptyHelp.AutoSize = true;
        lblEmptyHelp.Margin = new Padding(0);
        lblEmptyHelp.Name = "lblEmptyHelp";
        //
        // layoutMaster: the filter and reviews on the left (55%), the selected review on the right (ui-guidelines 7.1).
        //
        layoutMaster.ColumnCount = 2;
        layoutMaster.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
        layoutMaster.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
        layoutMaster.Controls.Add(layoutList, 0, 0);
        layoutMaster.Controls.Add(pnlDetail, 1, 0);
        layoutMaster.Dock = DockStyle.Fill;
        layoutMaster.Margin = new Padding(0);
        layoutMaster.Name = "layoutMaster";
        layoutMaster.RowCount = 1;
        layoutMaster.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layoutMaster.TabIndex = 0;
        //
        // layoutList: the filter, the "every review has a reply" line, then the grid.
        //
        layoutList.ColumnCount = 1;
        layoutList.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layoutList.Controls.Add(chkUnanswered, 0, 0);
        layoutList.Controls.Add(lblFilterEmpty, 0, 1);
        layoutList.Controls.Add(dgvReviews, 0, 2);
        layoutList.Dock = DockStyle.Fill;
        layoutList.Margin = new Padding(0, 0, 24, 0);
        layoutList.Name = "layoutList";
        layoutList.RowCount = 3;
        layoutList.RowStyles.Add(new RowStyle());
        layoutList.RowStyles.Add(new RowStyle());
        layoutList.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layoutList.TabIndex = 0;
        //
        // chkUnanswered
        //
        chkUnanswered.AutoSize = true;
        chkUnanswered.Margin = new Padding(0, 0, 0, 8);
        chkUnanswered.MinimumSize = new Size(0, 24);
        chkUnanswered.Name = "chkUnanswered";
        chkUnanswered.TabIndex = 0;
        chkUnanswered.CheckedChanged += chkUnanswered_CheckedChanged;
        //
        // lblFilterEmpty
        //
        lblFilterEmpty.AutoSize = true;
        lblFilterEmpty.Margin = new Padding(0, 16, 0, 0);
        lblFilterEmpty.Name = "lblFilterEmpty";
        lblFilterEmpty.Visible = false;
        //
        // dgvReviews
        //
        dgvReviews.AccessibleName = "Reviews";
        dgvReviews.Columns.AddRange(new DataGridViewColumn[] { colDate, colProduct, colBuyer, colProductRating, colDeliveryRating, colText, colReply });
        dgvReviews.Dock = DockStyle.Fill;
        dgvReviews.Margin = new Padding(0);
        dgvReviews.Name = "dgvReviews";
        dgvReviews.TabIndex = 1;
        dgvReviews.SelectionChanged += dgvReviews_SelectionChanged;
        //
        // colDate
        //
        colDate.FillWeight = 12F;
        colDate.HeaderText = "Date";
        colDate.Name = "colDate";
        colDate.ReadOnly = true;
        colDate.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // colProduct
        //
        colProduct.FillWeight = 17F;
        colProduct.HeaderText = "Product";
        colProduct.Name = "colProduct";
        colProduct.ReadOnly = true;
        colProduct.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // colBuyer
        //
        colBuyer.FillWeight = 14F;
        colBuyer.HeaderText = "Buyer";
        colBuyer.Name = "colBuyer";
        colBuyer.ReadOnly = true;
        colBuyer.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // colProductRating
        //
        colProductRating.FillWeight = 13F;
        colProductRating.HeaderText = "Product rating";
        colProductRating.Name = "colProductRating";
        colProductRating.ReadOnly = true;
        colProductRating.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // colDeliveryRating
        //
        colDeliveryRating.FillWeight = 15F;
        colDeliveryRating.HeaderText = "Delivery rating";
        colDeliveryRating.Name = "colDeliveryRating";
        colDeliveryRating.ReadOnly = true;
        colDeliveryRating.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // colText
        //
        colText.FillWeight = 19F;
        colText.HeaderText = "Text";
        colText.Name = "colText";
        colText.ReadOnly = true;
        colText.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // colReply
        //
        colReply.FillWeight = 10F;
        colReply.HeaderText = "Reply";
        colReply.Name = "colReply";
        colReply.ReadOnly = true;
        colReply.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // pnlDetail: scrolls when a long review and its reply box outgrow the height.
        //
        pnlDetail.AutoScroll = true;
        pnlDetail.Controls.Add(layoutDetail);
        pnlDetail.Dock = DockStyle.Fill;
        pnlDetail.Margin = new Padding(0);
        pnlDetail.Name = "pnlDetail";
        pnlDetail.TabIndex = 1;
        pnlDetail.Resize += pnlDetail_Resize;
        //
        // layoutDetail: the review in full, its reply, then [Reply] or the reply box.
        //
        layoutDetail.AutoSize = true;
        layoutDetail.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        layoutDetail.ColumnCount = 2;
        layoutDetail.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 128F));
        layoutDetail.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layoutDetail.Controls.Add(lblDetailHeading, 0, 0);
        layoutDetail.Controls.Add(lblBuyerCaption, 0, 1);
        layoutDetail.Controls.Add(lblBuyer, 1, 1);
        layoutDetail.Controls.Add(lblDateCaption, 0, 2);
        layoutDetail.Controls.Add(lblDate, 1, 2);
        layoutDetail.Controls.Add(lblProductRatingCaption, 0, 3);
        layoutDetail.Controls.Add(lblProductRating, 1, 3);
        layoutDetail.Controls.Add(lblDeliveryRatingCaption, 0, 4);
        layoutDetail.Controls.Add(lblDeliveryRating, 1, 4);
        layoutDetail.Controls.Add(lblText, 0, 5);
        layoutDetail.Controls.Add(lblReplyCaption, 0, 6);
        layoutDetail.Controls.Add(lblReply, 0, 7);
        layoutDetail.Controls.Add(flowReply, 0, 8);
        layoutDetail.Controls.Add(layoutReplyBox, 0, 9);
        layoutDetail.Location = new Point(0, 0);
        layoutDetail.Margin = new Padding(0);
        layoutDetail.Name = "layoutDetail";
        layoutDetail.RowCount = 10;
        for (var i = 0; i < 10; i++)
            layoutDetail.RowStyles.Add(new RowStyle());
        layoutDetail.SetColumnSpan(lblDetailHeading, 2);
        layoutDetail.SetColumnSpan(lblText, 2);
        layoutDetail.SetColumnSpan(lblReplyCaption, 2);
        layoutDetail.SetColumnSpan(lblReply, 2);
        layoutDetail.SetColumnSpan(flowReply, 2);
        layoutDetail.SetColumnSpan(layoutReplyBox, 2);
        layoutDetail.TabIndex = 0;
        //
        // lblDetailHeading
        //
        lblDetailHeading.AutoSize = true;
        lblDetailHeading.Margin = new Padding(0, 0, 0, 8);
        lblDetailHeading.Name = "lblDetailHeading";
        lblDetailHeading.UseMnemonic = false;
        //
        // lblBuyerCaption
        //
        lblBuyerCaption.AutoSize = true;
        lblBuyerCaption.Margin = new Padding(0, 0, 8, 4);
        lblBuyerCaption.Name = "lblBuyerCaption";
        lblBuyerCaption.Text = "Buyer";
        //
        // lblBuyer
        //
        lblBuyer.AutoSize = true;
        lblBuyer.Margin = new Padding(0, 0, 0, 4);
        lblBuyer.Name = "lblBuyer";
        lblBuyer.UseMnemonic = false;
        //
        // lblDateCaption
        //
        lblDateCaption.AutoSize = true;
        lblDateCaption.Margin = new Padding(0, 0, 8, 4);
        lblDateCaption.Name = "lblDateCaption";
        lblDateCaption.Text = "Date";
        //
        // lblDate
        //
        lblDate.AutoSize = true;
        lblDate.Margin = new Padding(0, 0, 0, 4);
        lblDate.Name = "lblDate";
        //
        // lblProductRatingCaption
        //
        lblProductRatingCaption.AutoSize = true;
        lblProductRatingCaption.Margin = new Padding(0, 0, 8, 4);
        lblProductRatingCaption.Name = "lblProductRatingCaption";
        lblProductRatingCaption.Text = "Product rating";
        //
        // lblProductRating
        //
        lblProductRating.AutoSize = true;
        lblProductRating.Margin = new Padding(0, 0, 0, 4);
        lblProductRating.Name = "lblProductRating";
        //
        // lblDeliveryRatingCaption
        //
        lblDeliveryRatingCaption.AutoSize = true;
        lblDeliveryRatingCaption.Margin = new Padding(0, 0, 8, 8);
        lblDeliveryRatingCaption.Name = "lblDeliveryRatingCaption";
        lblDeliveryRatingCaption.Text = "Delivery rating";
        //
        // lblDeliveryRating
        //
        lblDeliveryRating.AutoSize = true;
        lblDeliveryRating.Margin = new Padding(0, 0, 0, 8);
        lblDeliveryRating.Name = "lblDeliveryRating";
        //
        // lblText: the full review, wrapped to the detail's width.
        //
        lblText.AutoSize = true;
        lblText.Margin = new Padding(0, 0, 0, 16);
        lblText.MaximumSize = new Size(560, 0);
        lblText.Name = "lblText";
        lblText.UseMnemonic = false;
        //
        // lblReplyCaption
        //
        lblReplyCaption.AutoSize = true;
        lblReplyCaption.Margin = new Padding(24, 0, 0, 4);
        lblReplyCaption.Name = "lblReplyCaption";
        lblReplyCaption.UseMnemonic = false;
        //
        // lblReply
        //
        lblReply.AutoSize = true;
        lblReply.Margin = new Padding(24, 0, 0, 16);
        lblReply.MaximumSize = new Size(536, 0);
        lblReply.Name = "lblReply";
        lblReply.UseMnemonic = false;
        //
        // flowReply: [Reply], or disabled with "Already replied" beside it.
        //
        flowReply.AutoSize = true;
        flowReply.Controls.Add(btnReply);
        flowReply.Controls.Add(lblReplyNote);
        flowReply.Margin = new Padding(0, 0, 0, 8);
        flowReply.Name = "flowReply";
        flowReply.TabIndex = 0;
        flowReply.WrapContents = false;
        //
        // btnReply
        //
        btnReply.Margin = new Padding(0);
        btnReply.Name = "btnReply";
        btnReply.TabIndex = 0;
        btnReply.Text = "Reply";
        btnReply.Click += btnReply_Click;
        //
        // lblReplyNote
        //
        lblReplyNote.Anchor = AnchorStyles.Left;
        lblReplyNote.AutoSize = true;
        lblReplyNote.Margin = new Padding(8, 0, 0, 0);
        lblReplyNote.Name = "lblReplyNote";
        lblReplyNote.Visible = false;
        //
        // layoutReplyBox: the reply text with its error beside it, the note, then [Cancel] [Post reply].
        //
        layoutReplyBox.AutoSize = true;
        layoutReplyBox.ColumnCount = 2;
        layoutReplyBox.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layoutReplyBox.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 280F));
        layoutReplyBox.Controls.Add(lblReplyLabel, 0, 0);
        layoutReplyBox.Controls.Add(txtReply, 0, 1);
        layoutReplyBox.Controls.Add(lblReplyError, 1, 1);
        layoutReplyBox.Controls.Add(lblReplyPermanent, 0, 2);
        layoutReplyBox.Controls.Add(flowReplyActions, 0, 3);
        layoutReplyBox.Dock = DockStyle.Fill;
        layoutReplyBox.Margin = new Padding(0);
        layoutReplyBox.Name = "layoutReplyBox";
        layoutReplyBox.RowCount = 4;
        layoutReplyBox.RowStyles.Add(new RowStyle());
        layoutReplyBox.RowStyles.Add(new RowStyle());
        layoutReplyBox.RowStyles.Add(new RowStyle());
        layoutReplyBox.RowStyles.Add(new RowStyle());
        layoutReplyBox.SetColumnSpan(lblReplyLabel, 2);
        layoutReplyBox.SetColumnSpan(lblReplyPermanent, 2);
        layoutReplyBox.SetColumnSpan(flowReplyActions, 2);
        layoutReplyBox.TabIndex = 1;
        layoutReplyBox.Visible = false;
        //
        // lblReplyLabel
        //
        lblReplyLabel.AutoSize = true;
        lblReplyLabel.Margin = new Padding(0, 0, 0, 4);
        lblReplyLabel.Name = "lblReplyLabel";
        lblReplyLabel.TabIndex = 0;
        //
        // txtReply: 4 lines (ui-guidelines 6.2).
        //
        txtReply.AcceptsReturn = true;
        txtReply.Dock = DockStyle.Fill;
        txtReply.Margin = new Padding(0, 0, 8, 4);
        txtReply.MinimumSize = new Size(0, 96);
        txtReply.Multiline = true;
        txtReply.Name = "txtReply";
        txtReply.ScrollBars = ScrollBars.Vertical;
        txtReply.Size = new Size(300, 96);
        txtReply.TabIndex = 1;
        txtReply.KeyDown += txtReply_KeyDown;
        txtReply.TextChanged += txtReply_TextChanged;
        //
        // lblReplyError
        //
        lblReplyError.AutoSize = true;
        lblReplyError.Margin = new Padding(0);
        lblReplyError.Name = "lblReplyError";
        lblReplyError.UseMnemonic = false;
        //
        // lblReplyPermanent
        //
        lblReplyPermanent.AutoSize = true;
        lblReplyPermanent.Margin = new Padding(0, 0, 0, 8);
        lblReplyPermanent.Name = "lblReplyPermanent";
        //
        // flowReplyActions: [Cancel] [Post reply].
        //
        flowReplyActions.AutoSize = true;
        flowReplyActions.Controls.Add(btnCancelReply);
        flowReplyActions.Controls.Add(btnPostReply);
        flowReplyActions.Margin = new Padding(0);
        flowReplyActions.Name = "flowReplyActions";
        flowReplyActions.TabIndex = 2;
        flowReplyActions.WrapContents = false;
        //
        // btnCancelReply
        //
        btnCancelReply.Margin = new Padding(0, 0, 8, 0);
        btnCancelReply.Name = "btnCancelReply";
        btnCancelReply.TabIndex = 0;
        btnCancelReply.Text = "Cancel";
        btnCancelReply.Click += btnCancelReply_Click;
        //
        // btnPostReply
        //
        btnPostReply.Margin = new Padding(0);
        btnPostReply.Name = "btnPostReply";
        btnPostReply.TabIndex = 1;
        btnPostReply.Text = "Post reply";
        btnPostReply.Click += btnPostReply_Click;
        //
        // ReviewsTab
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        Controls.Add(layoutMaster);
        Controls.Add(layoutEmpty);
        Controls.Add(lblStatus);
        Name = "ReviewsTab";
        Size = new Size(1000, 560);
        layoutEmpty.ResumeLayout(false);
        layoutEmpty.PerformLayout();
        layoutMaster.ResumeLayout(false);
        layoutList.ResumeLayout(false);
        layoutList.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvReviews).EndInit();
        pnlDetail.ResumeLayout(false);
        pnlDetail.PerformLayout();
        layoutDetail.ResumeLayout(false);
        layoutDetail.PerformLayout();
        flowReply.ResumeLayout(false);
        flowReply.PerformLayout();
        layoutReplyBox.ResumeLayout(false);
        layoutReplyBox.PerformLayout();
        flowReplyActions.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private Label lblStatus;
    private TableLayoutPanel layoutEmpty;
    private Label lblEmpty;
    private Label lblEmptyHelp;
    private TableLayoutPanel layoutMaster;
    private TableLayoutPanel layoutList;
    private CheckBox chkUnanswered;
    private Label lblFilterEmpty;
    private DataGridView dgvReviews;
    private DataGridViewTextBoxColumn colDate;
    private DataGridViewTextBoxColumn colProduct;
    private DataGridViewTextBoxColumn colBuyer;
    private DataGridViewTextBoxColumn colProductRating;
    private DataGridViewTextBoxColumn colDeliveryRating;
    private DataGridViewTextBoxColumn colText;
    private DataGridViewTextBoxColumn colReply;
    private Panel pnlDetail;
    private TableLayoutPanel layoutDetail;
    private Label lblDetailHeading;
    private Label lblBuyerCaption;
    private Label lblBuyer;
    private Label lblDateCaption;
    private Label lblDate;
    private Label lblProductRatingCaption;
    private Label lblProductRating;
    private Label lblDeliveryRatingCaption;
    private Label lblDeliveryRating;
    private Label lblText;
    private Label lblReplyCaption;
    private Label lblReply;
    private FlowLayoutPanel flowReply;
    private Button btnReply;
    private Label lblReplyNote;
    private TableLayoutPanel layoutReplyBox;
    private Label lblReplyLabel;
    private TextBox txtReply;
    private Label lblReplyError;
    private Label lblReplyPermanent;
    private FlowLayoutPanel flowReplyActions;
    private Button btnCancelReply;
    private Button btnPostReply;
}
