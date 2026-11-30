namespace TatakPinoy.Forms;

partial class AdminMainForm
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
        tabPendingBrands = new TabPage();
        pendingBrandsTab = new PendingBrandsTab();
        tabReports = new TabPage();
        lblReportsSoon = new Label();
        tabSummary = new TabPage();
        lblSummarySoon = new Label();
        tabControl.SuspendLayout();
        tabPendingBrands.SuspendLayout();
        tabReports.SuspendLayout();
        tabSummary.SuspendLayout();
        SuspendLayout();
        //
        // tabControl
        //
        tabControl.Controls.Add(tabPendingBrands);
        tabControl.Controls.Add(tabReports);
        tabControl.Controls.Add(tabSummary);
        tabControl.Dock = DockStyle.Fill;
        tabControl.Name = "tabControl";
        tabControl.Padding = new Point(16, 6);
        tabControl.SelectedIndex = 0;
        tabControl.TabIndex = 1;
        tabControl.SelectedIndexChanged += tabControl_SelectedIndexChanged;
        //
        // tabPendingBrands
        //
        tabPendingBrands.Controls.Add(pendingBrandsTab);
        tabPendingBrands.Name = "tabPendingBrands";
        tabPendingBrands.Padding = new Padding(24);
        tabPendingBrands.TabIndex = 0;
        tabPendingBrands.Text = "Pending brands";
        tabPendingBrands.UseVisualStyleBackColor = true;
        //
        // pendingBrandsTab
        //
        pendingBrandsTab.Dock = DockStyle.Fill;
        pendingBrandsTab.Name = "pendingBrandsTab";
        pendingBrandsTab.TabIndex = 0;
        //
        // tabReports
        //
        tabReports.Controls.Add(lblReportsSoon);
        tabReports.Name = "tabReports";
        tabReports.Padding = new Padding(24);
        tabReports.TabIndex = 1;
        tabReports.Text = "Reports";
        tabReports.UseVisualStyleBackColor = true;
        //
        // lblReportsSoon
        //
        lblReportsSoon.AutoSize = true;
        lblReportsSoon.Location = new Point(24, 24);
        lblReportsSoon.Margin = new Padding(0);
        lblReportsSoon.Name = "lblReportsSoon";
        lblReportsSoon.TabIndex = 0;
        lblReportsSoon.Text = "Coming in a later update.";
        //
        // tabSummary
        //
        tabSummary.Controls.Add(lblSummarySoon);
        tabSummary.Name = "tabSummary";
        tabSummary.Padding = new Padding(24);
        tabSummary.TabIndex = 2;
        tabSummary.Text = "Summary";
        tabSummary.UseVisualStyleBackColor = true;
        //
        // lblSummarySoon
        //
        lblSummarySoon.AutoSize = true;
        lblSummarySoon.Location = new Point(24, 24);
        lblSummarySoon.Margin = new Padding(0);
        lblSummarySoon.Name = "lblSummarySoon";
        lblSummarySoon.TabIndex = 0;
        lblSummarySoon.Text = "Coming in a later update.";
        //
        // AdminMainForm
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1280, 720);
        Controls.Add(tabControl);
        Name = "AdminMainForm";
        Text = "Tatak Pinoy — Admin";
        tabControl.ResumeLayout(false);
        tabPendingBrands.ResumeLayout(false);
        tabReports.ResumeLayout(false);
        tabReports.PerformLayout();
        tabSummary.ResumeLayout(false);
        tabSummary.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private TabControl tabControl;
    private TabPage tabPendingBrands;
    private PendingBrandsTab pendingBrandsTab;
    private TabPage tabReports;
    private Label lblReportsSoon;
    private TabPage tabSummary;
    private Label lblSummarySoon;
}
