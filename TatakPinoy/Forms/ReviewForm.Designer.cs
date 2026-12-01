namespace TatakPinoy.Forms;

partial class ReviewForm
{
    /// <summary>Required designer variable.</summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>Clean up any resources being used.</summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
            ImageFiles.Replace(picImage, null);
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
        layoutMain = new TableLayoutPanel();
        layoutHeading = new TableLayoutPanel();
        pnlImage = new Panel();
        lblImageMissing = new Label();
        picImage = new PictureBox();
        lblTitle = new Label();
        lblFrom = new Label();
        layoutRatings = new TableLayoutPanel();
        lblProductRating = new Label();
        ratingProduct = new StarRating();
        lblProductHelp = new Label();
        lblDeliveryRating = new Label();
        ratingDelivery = new StarRating();
        lblDeliveryHelp = new Label();
        lblReview = new Label();
        txtReview = new TextBox();
        lblCount = new Label();
        lblHint = new Label();
        lblStatus = new Label();
        lblNote = new Label();
        flowFooter = new FlowLayoutPanel();
        btnSubmit = new Button();
        btnCancel = new Button();
        layoutMain.SuspendLayout();
        layoutHeading.SuspendLayout();
        pnlImage.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picImage).BeginInit();
        layoutRatings.SuspendLayout();
        flowFooter.SuspendLayout();
        SuspendLayout();
        //
        // layoutMain: the heading, the two ratings, the review box with its count and hint, then the status line
        // and the permanence note, which sit at the bottom just above the footer.
        //
        layoutMain.ColumnCount = 1;
        layoutMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layoutMain.Controls.Add(layoutHeading, 0, 0);
        layoutMain.Controls.Add(layoutRatings, 0, 1);
        layoutMain.Controls.Add(lblReview, 0, 2);
        layoutMain.Controls.Add(txtReview, 0, 3);
        layoutMain.Controls.Add(lblCount, 0, 4);
        layoutMain.Controls.Add(lblHint, 0, 5);
        layoutMain.Controls.Add(lblStatus, 0, 7);
        layoutMain.Controls.Add(lblNote, 0, 8);
        layoutMain.Dock = DockStyle.Fill;
        layoutMain.Name = "layoutMain";
        layoutMain.Padding = new Padding(16, 16, 16, 0);
        layoutMain.RowCount = 9;
        layoutMain.RowStyles.Add(new RowStyle());
        layoutMain.RowStyles.Add(new RowStyle());
        layoutMain.RowStyles.Add(new RowStyle());
        layoutMain.RowStyles.Add(new RowStyle());
        layoutMain.RowStyles.Add(new RowStyle());
        layoutMain.RowStyles.Add(new RowStyle());
        layoutMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layoutMain.RowStyles.Add(new RowStyle());
        layoutMain.RowStyles.Add(new RowStyle());
        layoutMain.TabIndex = 0;
        //
        // layoutHeading: the product image beside the title and "From order #… — …".
        //
        layoutHeading.AutoSize = true;
        layoutHeading.ColumnCount = 2;
        layoutHeading.ColumnStyles.Add(new ColumnStyle());
        layoutHeading.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layoutHeading.Controls.Add(pnlImage, 0, 0);
        layoutHeading.Controls.Add(lblTitle, 1, 0);
        layoutHeading.Controls.Add(lblFrom, 1, 1);
        layoutHeading.Dock = DockStyle.Fill;
        layoutHeading.Margin = new Padding(0, 0, 0, 24);
        layoutHeading.Name = "layoutHeading";
        layoutHeading.RowCount = 2;
        layoutHeading.RowStyles.Add(new RowStyle());
        layoutHeading.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layoutHeading.SetRowSpan(pnlImage, 2);
        layoutHeading.TabIndex = 0;
        //
        // pnlImage
        //
        pnlImage.Controls.Add(lblImageMissing);
        pnlImage.Controls.Add(picImage);
        pnlImage.Margin = new Padding(0, 0, 16, 0);
        pnlImage.Name = "pnlImage";
        pnlImage.Size = new Size(128, 96);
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
        picImage.Dock = DockStyle.Fill;
        picImage.Name = "picImage";
        picImage.TabStop = false;
        //
        // lblTitle
        //
        lblTitle.AutoSize = true;
        lblTitle.Margin = new Padding(0, 0, 0, 4);
        lblTitle.MaximumSize = new Size(520, 0);
        lblTitle.Name = "lblTitle";
        lblTitle.UseMnemonic = false;
        //
        // lblFrom
        //
        lblFrom.AutoSize = true;
        lblFrom.Margin = new Padding(0);
        lblFrom.MaximumSize = new Size(520, 0);
        lblFrom.Name = "lblFrom";
        lblFrom.UseMnemonic = false;
        //
        // layoutRatings: Product rating on the left, Delivery rating on the right, each with its help under it.
        //
        layoutRatings.AutoSize = true;
        layoutRatings.ColumnCount = 2;
        layoutRatings.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        layoutRatings.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        layoutRatings.Controls.Add(lblProductRating, 0, 0);
        layoutRatings.Controls.Add(ratingProduct, 0, 1);
        layoutRatings.Controls.Add(lblProductHelp, 0, 2);
        layoutRatings.Controls.Add(lblDeliveryRating, 1, 0);
        layoutRatings.Controls.Add(ratingDelivery, 1, 1);
        layoutRatings.Controls.Add(lblDeliveryHelp, 1, 2);
        layoutRatings.Dock = DockStyle.Fill;
        layoutRatings.Margin = new Padding(0, 0, 0, 24);
        layoutRatings.Name = "layoutRatings";
        layoutRatings.RowCount = 3;
        layoutRatings.RowStyles.Add(new RowStyle());
        layoutRatings.RowStyles.Add(new RowStyle());
        layoutRatings.RowStyles.Add(new RowStyle());
        layoutRatings.TabIndex = 1;
        //
        // lblProductRating
        //
        lblProductRating.AutoSize = true;
        lblProductRating.Margin = new Padding(0, 0, 16, 4);
        lblProductRating.Name = "lblProductRating";
        lblProductRating.TabIndex = 0;
        //
        // ratingProduct
        //
        ratingProduct.Margin = new Padding(0, 0, 16, 4);
        ratingProduct.Name = "ratingProduct";
        ratingProduct.TabIndex = 1;
        ratingProduct.ValueChanged += Review_Changed;
        //
        // lblProductHelp
        //
        lblProductHelp.AutoSize = true;
        lblProductHelp.Margin = new Padding(0, 0, 16, 0);
        lblProductHelp.MaximumSize = new Size(320, 0);
        lblProductHelp.Name = "lblProductHelp";
        //
        // lblDeliveryRating
        //
        lblDeliveryRating.AutoSize = true;
        lblDeliveryRating.Margin = new Padding(0, 0, 0, 4);
        lblDeliveryRating.Name = "lblDeliveryRating";
        lblDeliveryRating.TabIndex = 2;
        //
        // ratingDelivery
        //
        ratingDelivery.Margin = new Padding(0, 0, 0, 4);
        ratingDelivery.Name = "ratingDelivery";
        ratingDelivery.TabIndex = 3;
        ratingDelivery.ValueChanged += Review_Changed;
        //
        // lblDeliveryHelp
        //
        lblDeliveryHelp.AutoSize = true;
        lblDeliveryHelp.Margin = new Padding(0);
        lblDeliveryHelp.MaximumSize = new Size(320, 0);
        lblDeliveryHelp.Name = "lblDeliveryHelp";
        //
        // lblReview
        //
        lblReview.AutoSize = true;
        lblReview.Margin = new Padding(0, 0, 0, 4);
        lblReview.Name = "lblReview";
        lblReview.TabIndex = 2;
        //
        // txtReview: full width, 6 lines (ui-guidelines 6.2).
        //
        txtReview.AcceptsReturn = true;
        txtReview.Dock = DockStyle.Fill;
        txtReview.Margin = new Padding(0, 0, 0, 4);
        txtReview.MinimumSize = new Size(0, 144);
        txtReview.Multiline = true;
        txtReview.Name = "txtReview";
        txtReview.ScrollBars = ScrollBars.Vertical;
        txtReview.Size = new Size(688, 144);
        txtReview.TabIndex = 3;
        txtReview.TextChanged += Review_Changed;
        //
        // lblCount
        //
        lblCount.AutoSize = true;
        lblCount.Margin = new Padding(0, 0, 0, 8);
        lblCount.Name = "lblCount";
        //
        // lblHint
        //
        lblHint.AutoSize = true;
        lblHint.Margin = new Padding(0);
        lblHint.MaximumSize = new Size(688, 0);
        lblHint.MinimumSize = new Size(0, 24);
        lblHint.Name = "lblHint";
        lblHint.UseMnemonic = false;
        //
        // lblStatus
        //
        lblStatus.AutoSize = true;
        lblStatus.Margin = new Padding(0, 0, 0, 8);
        lblStatus.MaximumSize = new Size(688, 0);
        lblStatus.Name = "lblStatus";
        lblStatus.UseMnemonic = false;
        //
        // lblNote
        //
        lblNote.AutoSize = true;
        lblNote.Margin = new Padding(0);
        lblNote.MaximumSize = new Size(688, 0);
        lblNote.Name = "lblNote";
        //
        // flowFooter: [Cancel] [Submit], the primary added first so it ends up rightmost (ui-guidelines 7.3).
        //
        flowFooter.AutoSize = true;
        flowFooter.Controls.Add(btnSubmit);
        flowFooter.Controls.Add(btnCancel);
        flowFooter.Dock = DockStyle.Bottom;
        flowFooter.FlowDirection = FlowDirection.RightToLeft;
        flowFooter.Name = "flowFooter";
        flowFooter.Padding = new Padding(16);
        flowFooter.TabIndex = 1;
        flowFooter.WrapContents = false;
        //
        // btnSubmit
        //
        btnSubmit.Margin = new Padding(0);
        btnSubmit.Name = "btnSubmit";
        btnSubmit.TabIndex = 1;
        btnSubmit.Text = "Submit";
        btnSubmit.Click += btnSubmit_Click;
        //
        // btnCancel
        //
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.Margin = new Padding(0, 0, 8, 0);
        btnCancel.Name = "btnCancel";
        btnCancel.TabIndex = 0;
        btnCancel.Text = "Cancel";
        //
        // ReviewForm
        //
        AcceptButton = btnSubmit;
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnCancel;
        ClientSize = new Size(720, 640);
        Controls.Add(layoutMain);
        Controls.Add(flowFooter);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "ReviewForm";
        ShowIcon = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        layoutMain.ResumeLayout(false);
        layoutMain.PerformLayout();
        layoutHeading.ResumeLayout(false);
        layoutHeading.PerformLayout();
        pnlImage.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)picImage).EndInit();
        layoutRatings.ResumeLayout(false);
        layoutRatings.PerformLayout();
        flowFooter.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TableLayoutPanel layoutMain;
    private TableLayoutPanel layoutHeading;
    private Panel pnlImage;
    private Label lblImageMissing;
    private PictureBox picImage;
    private Label lblTitle;
    private Label lblFrom;
    private TableLayoutPanel layoutRatings;
    private Label lblProductRating;
    private StarRating ratingProduct;
    private Label lblProductHelp;
    private Label lblDeliveryRating;
    private StarRating ratingDelivery;
    private Label lblDeliveryHelp;
    private Label lblReview;
    private TextBox txtReview;
    private Label lblCount;
    private Label lblHint;
    private Label lblStatus;
    private Label lblNote;
    private FlowLayoutPanel flowFooter;
    private Button btnSubmit;
    private Button btnCancel;
}
