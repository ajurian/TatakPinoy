namespace TatakPinoy.Forms;

partial class SellerMainForm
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
        tabControl = new TabControl();
        tabBrand = new TabPage();
        brandTab = new BrandTab();
        tabProducts = new TabPage();
        lblProductsSoon = new Label();
        tabOrders = new TabPage();
        lblOrdersSoon = new Label();
        tabReviews = new TabPage();
        lblReviewsSoon = new Label();
        tabDashboard = new TabPage();
        lblDashboardSoon = new Label();
        tabControl.SuspendLayout();
        tabBrand.SuspendLayout();
        tabProducts.SuspendLayout();
        tabOrders.SuspendLayout();
        tabReviews.SuspendLayout();
        tabDashboard.SuspendLayout();
        SuspendLayout();
        //
        // tabControl
        //
        tabControl.Controls.Add(tabBrand);
        tabControl.Controls.Add(tabProducts);
        tabControl.Controls.Add(tabOrders);
        tabControl.Controls.Add(tabReviews);
        tabControl.Controls.Add(tabDashboard);
        tabControl.Dock = DockStyle.Fill;
        tabControl.Name = "tabControl";
        tabControl.Padding = new Point(16, 6);
        tabControl.SelectedIndex = 0;
        tabControl.TabIndex = 1;
        tabControl.SelectedIndexChanged += tabControl_SelectedIndexChanged;
        //
        // tabBrand
        //
        tabBrand.Controls.Add(brandTab);
        tabBrand.Name = "tabBrand";
        tabBrand.Padding = new Padding(24);
        tabBrand.TabIndex = 0;
        tabBrand.Text = "Brand";
        tabBrand.UseVisualStyleBackColor = true;
        //
        // brandTab
        //
        brandTab.Dock = DockStyle.Fill;
        brandTab.Name = "brandTab";
        brandTab.TabIndex = 0;
        //
        // tabProducts
        //
        tabProducts.Controls.Add(lblProductsSoon);
        tabProducts.Name = "tabProducts";
        tabProducts.Padding = new Padding(24);
        tabProducts.TabIndex = 1;
        tabProducts.Text = "Products";
        tabProducts.UseVisualStyleBackColor = true;
        //
        // lblProductsSoon
        //
        lblProductsSoon.AutoSize = true;
        lblProductsSoon.Location = new Point(24, 24);
        lblProductsSoon.Margin = new Padding(0);
        lblProductsSoon.Name = "lblProductsSoon";
        lblProductsSoon.TabIndex = 0;
        lblProductsSoon.Text = "Coming in a later update.";
        //
        // tabOrders
        //
        tabOrders.Controls.Add(lblOrdersSoon);
        tabOrders.Name = "tabOrders";
        tabOrders.Padding = new Padding(24);
        tabOrders.TabIndex = 2;
        tabOrders.Text = "Orders";
        tabOrders.UseVisualStyleBackColor = true;
        //
        // lblOrdersSoon
        //
        lblOrdersSoon.AutoSize = true;
        lblOrdersSoon.Location = new Point(24, 24);
        lblOrdersSoon.Margin = new Padding(0);
        lblOrdersSoon.Name = "lblOrdersSoon";
        lblOrdersSoon.TabIndex = 0;
        lblOrdersSoon.Text = "Coming in a later update.";
        //
        // tabReviews
        //
        tabReviews.Controls.Add(lblReviewsSoon);
        tabReviews.Name = "tabReviews";
        tabReviews.Padding = new Padding(24);
        tabReviews.TabIndex = 3;
        tabReviews.Text = "Reviews";
        tabReviews.UseVisualStyleBackColor = true;
        //
        // lblReviewsSoon
        //
        lblReviewsSoon.AutoSize = true;
        lblReviewsSoon.Location = new Point(24, 24);
        lblReviewsSoon.Margin = new Padding(0);
        lblReviewsSoon.Name = "lblReviewsSoon";
        lblReviewsSoon.TabIndex = 0;
        lblReviewsSoon.Text = "Coming in a later update.";
        //
        // tabDashboard
        //
        tabDashboard.Controls.Add(lblDashboardSoon);
        tabDashboard.Name = "tabDashboard";
        tabDashboard.Padding = new Padding(24);
        tabDashboard.TabIndex = 4;
        tabDashboard.Text = "Dashboard";
        tabDashboard.UseVisualStyleBackColor = true;
        //
        // lblDashboardSoon
        //
        lblDashboardSoon.AutoSize = true;
        lblDashboardSoon.Location = new Point(24, 24);
        lblDashboardSoon.Margin = new Padding(0);
        lblDashboardSoon.Name = "lblDashboardSoon";
        lblDashboardSoon.TabIndex = 0;
        lblDashboardSoon.Text = "Coming in a later update.";
        //
        // SellerMainForm
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1280, 720);
        Controls.Add(tabControl);
        Name = "SellerMainForm";
        Text = "Tatak Pinoy — Seller";
        tabControl.ResumeLayout(false);
        tabBrand.ResumeLayout(false);
        tabProducts.ResumeLayout(false);
        tabProducts.PerformLayout();
        tabOrders.ResumeLayout(false);
        tabOrders.PerformLayout();
        tabReviews.ResumeLayout(false);
        tabReviews.PerformLayout();
        tabDashboard.ResumeLayout(false);
        tabDashboard.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private TabControl tabControl;
    private TabPage tabBrand;
    private BrandTab brandTab;
    private TabPage tabProducts;
    private Label lblProductsSoon;
    private TabPage tabOrders;
    private Label lblOrdersSoon;
    private TabPage tabReviews;
    private Label lblReviewsSoon;
    private TabPage tabDashboard;
    private Label lblDashboardSoon;
}
