namespace TatakPinoy.Forms;

partial class DashboardTab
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
        grpMargin = new GroupBox();
        marginCalculator = new MarginCalculator();
        grpMargin.SuspendLayout();
        SuspendLayout();
        //
        // grpMargin
        //
        grpMargin.AutoSize = true;
        grpMargin.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        grpMargin.Controls.Add(marginCalculator);
        grpMargin.Dock = DockStyle.Top;
        grpMargin.Margin = new Padding(0);
        grpMargin.Name = "grpMargin";
        grpMargin.Padding = new Padding(16, 8, 16, 16);
        grpMargin.TabIndex = 0;
        grpMargin.TabStop = false;
        grpMargin.Text = "Margin calculator";
        //
        // marginCalculator
        //
        marginCalculator.Dock = DockStyle.Fill;
        marginCalculator.Name = "marginCalculator";
        marginCalculator.TabIndex = 0;
        //
        // DashboardTab
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        AutoScroll = true;
        Controls.Add(grpMargin);
        Name = "DashboardTab";
        Size = new Size(1000, 560);
        grpMargin.ResumeLayout(false);
        grpMargin.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private GroupBox grpMargin;
    private MarginCalculator marginCalculator;
}
