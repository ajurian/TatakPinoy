namespace TatakPinoy.Forms;

partial class BuyerMainForm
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
        lblCatalogSoon = new Label();
        pnlContent.SuspendLayout();
        SuspendLayout();
        //
        // pnlContent
        //
        pnlContent.Controls.Add(lblCatalogSoon);
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Name = "pnlContent";
        pnlContent.Padding = new Padding(24);
        pnlContent.TabIndex = 1;
        //
        // lblCatalogSoon
        //
        lblCatalogSoon.AutoSize = true;
        lblCatalogSoon.Location = new Point(24, 24);
        lblCatalogSoon.Margin = new Padding(0);
        lblCatalogSoon.Name = "lblCatalogSoon";
        lblCatalogSoon.TabIndex = 0;
        lblCatalogSoon.Text = "Coming in a later update.";
        //
        // BuyerMainForm
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1280, 720);
        Controls.Add(pnlContent);
        Name = "BuyerMainForm";
        Text = "Tatak Pinoy";
        pnlContent.ResumeLayout(false);
        pnlContent.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private Panel pnlContent;
    private Label lblCatalogSoon;
}
