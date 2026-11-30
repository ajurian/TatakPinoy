namespace TatakPinoy.Forms;

partial class BrandStoryForm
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
        flowContent = new FlowLayoutPanel();
        flowHeader = new FlowLayoutPanel();
        pnlLogo = new Panel();
        lblLogoMissing = new Label();
        picLogo = new PictureBox();
        flowTitle = new FlowLayoutPanel();
        lblBrandName = new Label();
        lblBasedIn = new Label();
        lblStory = new Label();
        lblProductsHeading = new Label();
        lblEmpty = new Label();
        flowCards = new FlowLayoutPanel();
        flowFooter = new FlowLayoutPanel();
        btnClose = new Button();
        pnlContent.SuspendLayout();
        flowContent.SuspendLayout();
        flowHeader.SuspendLayout();
        pnlLogo.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
        flowTitle.SuspendLayout();
        flowFooter.SuspendLayout();
        SuspendLayout();
        //
        // pnlContent
        //
        pnlContent.AutoScroll = true;
        pnlContent.Controls.Add(flowContent);
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Name = "pnlContent";
        pnlContent.Padding = new Padding(24, 24, 24, 0);
        pnlContent.TabIndex = 0;
        pnlContent.Resize += pnlContent_Resize;
        //
        // flowContent
        //
        flowContent.AutoSize = true;
        flowContent.Controls.Add(flowHeader);
        flowContent.Controls.Add(lblStory);
        flowContent.Controls.Add(lblProductsHeading);
        flowContent.Controls.Add(lblEmpty);
        flowContent.Controls.Add(flowCards);
        flowContent.FlowDirection = FlowDirection.TopDown;
        flowContent.Location = new Point(24, 24);
        flowContent.Margin = new Padding(0);
        flowContent.Name = "flowContent";
        flowContent.TabIndex = 0;
        flowContent.WrapContents = false;
        //
        // flowHeader
        //
        flowHeader.AutoSize = true;
        flowHeader.Controls.Add(pnlLogo);
        flowHeader.Controls.Add(flowTitle);
        flowHeader.Margin = new Padding(0, 0, 0, 16);
        flowHeader.Name = "flowHeader";
        flowHeader.WrapContents = false;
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
        picLogo.Dock = DockStyle.Fill;
        picLogo.Name = "picLogo";
        picLogo.TabStop = false;
        //
        // flowTitle
        //
        flowTitle.Anchor = AnchorStyles.Left;
        flowTitle.AutoSize = true;
        flowTitle.Controls.Add(lblBrandName);
        flowTitle.Controls.Add(lblBasedIn);
        flowTitle.FlowDirection = FlowDirection.TopDown;
        flowTitle.Margin = new Padding(0);
        flowTitle.Name = "flowTitle";
        flowTitle.WrapContents = false;
        //
        // lblBrandName
        //
        lblBrandName.AutoSize = true;
        lblBrandName.Margin = new Padding(0, 0, 0, 8);
        lblBrandName.Name = "lblBrandName";
        lblBrandName.UseMnemonic = false;
        //
        // lblBasedIn
        //
        lblBasedIn.AutoSize = true;
        lblBasedIn.Margin = new Padding(0, 8, 0, 0);
        lblBasedIn.Name = "lblBasedIn";
        //
        // lblStory
        //
        lblStory.AutoSize = true;
        lblStory.Margin = new Padding(0, 0, 0, 24);
        lblStory.MaximumSize = new Size(640, 0);
        lblStory.Name = "lblStory";
        lblStory.UseMnemonic = false;
        //
        // lblProductsHeading
        //
        lblProductsHeading.AutoSize = true;
        lblProductsHeading.Margin = new Padding(0, 0, 0, 8);
        lblProductsHeading.Name = "lblProductsHeading";
        lblProductsHeading.Text = "Products";
        //
        // lblEmpty
        //
        lblEmpty.AutoSize = true;
        lblEmpty.Margin = new Padding(0, 16, 0, 0);
        lblEmpty.Name = "lblEmpty";
        lblEmpty.Visible = false;
        //
        // flowCards
        //
        flowCards.AccessibleName = "Products";
        flowCards.AutoSize = true;
        flowCards.Margin = new Padding(0);
        flowCards.Name = "flowCards";
        flowCards.TabIndex = 0;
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
        // BrandStoryForm
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnClose;
        ClientSize = new Size(1100, 680);
        Controls.Add(pnlContent);
        Controls.Add(flowFooter);
        MinimizeBox = false;
        MinimumSize = new Size(960, 640);
        Name = "BrandStoryForm";
        ShowIcon = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        pnlContent.ResumeLayout(false);
        pnlContent.PerformLayout();
        flowContent.ResumeLayout(false);
        flowContent.PerformLayout();
        flowHeader.ResumeLayout(false);
        flowHeader.PerformLayout();
        pnlLogo.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
        flowTitle.ResumeLayout(false);
        flowTitle.PerformLayout();
        flowFooter.ResumeLayout(false);
        flowFooter.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Panel pnlContent;
    private FlowLayoutPanel flowContent;
    private FlowLayoutPanel flowHeader;
    private Panel pnlLogo;
    private Label lblLogoMissing;
    private PictureBox picLogo;
    private FlowLayoutPanel flowTitle;
    private Label lblBrandName;
    private Label lblBasedIn;
    private Label lblStory;
    private Label lblProductsHeading;
    private Label lblEmpty;
    private FlowLayoutPanel flowCards;
    private FlowLayoutPanel flowFooter;
    private Button btnClose;
}
