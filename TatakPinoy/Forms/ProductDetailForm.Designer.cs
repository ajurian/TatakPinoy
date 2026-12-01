namespace TatakPinoy.Forms;

partial class ProductDetailForm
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
        flowLeft = new FlowLayoutPanel();
        pnlImage = new Panel();
        lblImageMissing = new Label();
        picImage = new PictureBox();
        pnlQr = new Panel();
        lblQrUnavailable = new Label();
        picQr = new PictureBox();
        lblCode = new Label();
        lblQrCaption = new Label();
        lnkShowCard = new LinkLabel();
        lblCardText = new Label();
        flowFacts = new FlowLayoutPanel();
        lblName = new Label();
        lblPrice = new Label();
        lblCategory = new Label();
        flowBrand = new FlowLayoutPanel();
        lnkBrand = new LinkLabel();
        lblOrigin = new Label();
        lblMaterials = new Label();
        lblDescription = new Label();
        lblStock = new Label();
        flowReviews = new FlowLayoutPanel();
        lblReviewsHeading = new Label();
        lblAverage = new Label();
        flowFooter = new FlowLayoutPanel();
        btnClose = new Button();
        pnlContent.SuspendLayout();
        layoutContent.SuspendLayout();
        flowLeft.SuspendLayout();
        pnlImage.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picImage).BeginInit();
        pnlQr.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picQr).BeginInit();
        flowFacts.SuspendLayout();
        flowBrand.SuspendLayout();
        flowReviews.SuspendLayout();
        flowFooter.SuspendLayout();
        SuspendLayout();
        //
        // pnlContent
        //
        pnlContent.AutoScroll = true;
        pnlContent.Controls.Add(layoutContent);
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Name = "pnlContent";
        pnlContent.Padding = new Padding(24, 24, 24, 0);
        pnlContent.TabIndex = 0;
        //
        // layoutContent
        //
        layoutContent.AutoSize = true;
        layoutContent.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        layoutContent.ColumnCount = 2;
        layoutContent.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        layoutContent.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        layoutContent.Controls.Add(flowLeft, 0, 0);
        layoutContent.Controls.Add(flowFacts, 1, 0);
        layoutContent.Controls.Add(flowReviews, 0, 1);
        layoutContent.SetColumnSpan(flowReviews, 2);
        layoutContent.Location = new Point(24, 24);
        layoutContent.Name = "layoutContent";
        layoutContent.RowCount = 2;
        layoutContent.RowStyles.Add(new RowStyle());
        layoutContent.RowStyles.Add(new RowStyle());
        layoutContent.TabIndex = 0;
        //
        // flowLeft
        //
        flowLeft.AutoSize = true;
        flowLeft.Controls.Add(pnlImage);
        flowLeft.Controls.Add(pnlQr);
        flowLeft.Controls.Add(lblCode);
        flowLeft.Controls.Add(lblQrCaption);
        flowLeft.Controls.Add(lnkShowCard);
        flowLeft.Controls.Add(lblCardText);
        flowLeft.FlowDirection = FlowDirection.TopDown;
        flowLeft.Margin = new Padding(0, 0, 24, 24);
        flowLeft.Name = "flowLeft";
        flowLeft.TabIndex = 0;
        flowLeft.WrapContents = false;
        //
        // pnlImage
        //
        pnlImage.Controls.Add(lblImageMissing);
        pnlImage.Controls.Add(picImage);
        pnlImage.Margin = new Padding(0, 0, 0, 24);
        pnlImage.Name = "pnlImage";
        pnlImage.Size = new Size(360, 270);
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
        // pnlQr
        //
        pnlQr.Controls.Add(lblQrUnavailable);
        pnlQr.Controls.Add(picQr);
        pnlQr.Margin = new Padding(0, 0, 0, 8);
        pnlQr.Name = "pnlQr";
        pnlQr.Size = new Size(240, 240);
        //
        // lblQrUnavailable
        //
        lblQrUnavailable.Dock = DockStyle.Fill;
        lblQrUnavailable.Name = "lblQrUnavailable";
        lblQrUnavailable.TextAlign = ContentAlignment.MiddleCenter;
        lblQrUnavailable.Visible = false;
        //
        // picQr
        //
        picQr.Dock = DockStyle.Fill;
        picQr.Name = "picQr";
        picQr.SizeMode = PictureBoxSizeMode.CenterImage;
        picQr.TabStop = false;
        //
        // lblCode
        //
        lblCode.AutoSize = true;
        lblCode.Margin = new Padding(0, 0, 0, 4);
        lblCode.Name = "lblCode";
        //
        // lblQrCaption
        //
        lblQrCaption.AutoSize = true;
        lblQrCaption.Margin = new Padding(0, 0, 0, 8);
        lblQrCaption.MaximumSize = new Size(360, 0);
        lblQrCaption.Name = "lblQrCaption";
        //
        // lnkShowCard
        //
        lnkShowCard.AutoSize = true;
        lnkShowCard.Margin = new Padding(0, 0, 0, 8);
        lnkShowCard.Name = "lnkShowCard";
        lnkShowCard.TabIndex = 0;
        lnkShowCard.TabStop = true;
        lnkShowCard.Text = "Show card text";
        lnkShowCard.LinkClicked += lnkShowCard_LinkClicked;
        //
        // lblCardText
        //
        lblCardText.AutoSize = true;
        lblCardText.Margin = new Padding(0);
        lblCardText.MaximumSize = new Size(360, 0);
        lblCardText.Name = "lblCardText";
        lblCardText.UseMnemonic = false;
        lblCardText.Visible = false;
        //
        // flowFacts
        //
        flowFacts.AutoSize = true;
        flowFacts.Controls.Add(lblName);
        flowFacts.Controls.Add(lblPrice);
        flowFacts.Controls.Add(lblCategory);
        flowFacts.Controls.Add(flowBrand);
        flowFacts.Controls.Add(lblOrigin);
        flowFacts.Controls.Add(lblMaterials);
        flowFacts.Controls.Add(lblDescription);
        flowFacts.Controls.Add(lblStock);
        flowFacts.FlowDirection = FlowDirection.TopDown;
        flowFacts.Margin = new Padding(0, 0, 0, 24);
        flowFacts.Name = "flowFacts";
        flowFacts.TabIndex = 0;
        flowFacts.WrapContents = false;
        //
        // lblName
        //
        lblName.AutoSize = true;
        lblName.Margin = new Padding(0, 0, 0, 8);
        lblName.MaximumSize = new Size(620, 0);
        lblName.Name = "lblName";
        lblName.UseMnemonic = false;
        //
        // lblPrice
        //
        lblPrice.AutoSize = true;
        lblPrice.Margin = new Padding(0, 0, 0, 4);
        lblPrice.Name = "lblPrice";
        //
        // lblCategory
        //
        lblCategory.AutoSize = true;
        lblCategory.Margin = new Padding(0, 0, 0, 16);
        lblCategory.Name = "lblCategory";
        lblCategory.UseMnemonic = false;
        //
        // flowBrand
        //
        flowBrand.AutoSize = true;
        flowBrand.Controls.Add(lnkBrand);
        flowBrand.Margin = new Padding(0, 0, 0, 8);
        flowBrand.Name = "flowBrand";
        flowBrand.TabIndex = 0;
        flowBrand.WrapContents = false;
        //
        // lnkBrand
        //
        lnkBrand.Anchor = AnchorStyles.Left;
        lnkBrand.AutoSize = true;
        lnkBrand.Margin = new Padding(0, 0, 8, 0);
        lnkBrand.Name = "lnkBrand";
        lnkBrand.TabIndex = 0;
        lnkBrand.TabStop = true;
        lnkBrand.UseMnemonic = false;
        lnkBrand.LinkClicked += lnkBrand_LinkClicked;
        //
        // lblOrigin
        //
        lblOrigin.AutoSize = true;
        lblOrigin.Margin = new Padding(0, 0, 0, 8);
        lblOrigin.MaximumSize = new Size(620, 0);
        lblOrigin.Name = "lblOrigin";
        //
        // lblMaterials
        //
        lblMaterials.AutoSize = true;
        lblMaterials.Margin = new Padding(0, 0, 0, 8);
        lblMaterials.MaximumSize = new Size(620, 0);
        lblMaterials.Name = "lblMaterials";
        lblMaterials.UseMnemonic = false;
        //
        // lblDescription
        //
        lblDescription.AutoSize = true;
        lblDescription.Margin = new Padding(0, 0, 0, 16);
        lblDescription.MaximumSize = new Size(620, 0);
        lblDescription.Name = "lblDescription";
        lblDescription.UseMnemonic = false;
        //
        // lblStock
        //
        lblStock.AutoSize = true;
        lblStock.Margin = new Padding(0);
        lblStock.Name = "lblStock";
        //
        // flowReviews
        //
        flowReviews.AutoSize = true;
        flowReviews.Controls.Add(lblReviewsHeading);
        flowReviews.Controls.Add(lblAverage);
        flowReviews.FlowDirection = FlowDirection.TopDown;
        flowReviews.Margin = new Padding(0, 0, 0, 24);
        flowReviews.Name = "flowReviews";
        flowReviews.TabIndex = 1;
        flowReviews.WrapContents = false;
        //
        // lblReviewsHeading
        //
        lblReviewsHeading.AutoSize = true;
        lblReviewsHeading.Margin = new Padding(0, 0, 0, 4);
        lblReviewsHeading.Name = "lblReviewsHeading";
        lblReviewsHeading.Text = "Reviews";
        //
        // lblAverage
        //
        lblAverage.AutoSize = true;
        lblAverage.Margin = new Padding(0, 0, 0, 16);
        lblAverage.Name = "lblAverage";
        //
        // flowFooter
        //
        flowFooter.AutoSize = true;
        flowFooter.Controls.Add(btnClose);
        flowFooter.Dock = DockStyle.Bottom;
        flowFooter.FlowDirection = FlowDirection.RightToLeft;
        flowFooter.Name = "flowFooter";
        flowFooter.Padding = new Padding(16);
        flowFooter.TabIndex = 1;
        //
        // btnClose
        //
        btnClose.DialogResult = DialogResult.Cancel;
        btnClose.Margin = new Padding(0);
        btnClose.Name = "btnClose";
        btnClose.TabIndex = 0;
        btnClose.Text = "Close";
        //
        // ProductDetailForm
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnClose;
        ClientSize = new Size(1100, 680);
        Controls.Add(pnlContent);
        Controls.Add(flowFooter);
        MinimizeBox = false;
        MinimumSize = new Size(960, 640);
        Name = "ProductDetailForm";
        ShowIcon = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        pnlContent.ResumeLayout(false);
        pnlContent.PerformLayout();
        layoutContent.ResumeLayout(false);
        layoutContent.PerformLayout();
        flowLeft.ResumeLayout(false);
        flowLeft.PerformLayout();
        pnlImage.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)picImage).EndInit();
        pnlQr.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)picQr).EndInit();
        flowFacts.ResumeLayout(false);
        flowFacts.PerformLayout();
        flowBrand.ResumeLayout(false);
        flowBrand.PerformLayout();
        flowReviews.ResumeLayout(false);
        flowReviews.PerformLayout();
        flowFooter.ResumeLayout(false);
        flowFooter.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Panel pnlContent;
    private TableLayoutPanel layoutContent;
    private FlowLayoutPanel flowLeft;
    private Panel pnlImage;
    private Label lblImageMissing;
    private PictureBox picImage;
    private Panel pnlQr;
    private Label lblQrUnavailable;
    private PictureBox picQr;
    private Label lblCode;
    private Label lblQrCaption;
    private LinkLabel lnkShowCard;
    private Label lblCardText;
    private FlowLayoutPanel flowFacts;
    private Label lblName;
    private Label lblPrice;
    private Label lblCategory;
    private FlowLayoutPanel flowBrand;
    private LinkLabel lnkBrand;
    private Label lblOrigin;
    private Label lblMaterials;
    private Label lblDescription;
    private Label lblStock;
    private FlowLayoutPanel flowReviews;
    private Label lblReviewsHeading;
    private Label lblAverage;
    private FlowLayoutPanel flowFooter;
    private Button btnClose;
}
