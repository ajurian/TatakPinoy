namespace TatakPinoy.Forms;

partial class OriginCardDialog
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
        layoutMain = new TableLayoutPanel();
        lblTitle = new Label();
        lblCard = new Label();
        lblNote = new Label();
        btnClose = new Button();
        layoutMain.SuspendLayout();
        SuspendLayout();
        //
        // layoutMain
        //
        layoutMain.ColumnCount = 1;
        layoutMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layoutMain.Controls.Add(lblTitle, 0, 0);
        layoutMain.Controls.Add(lblCard, 0, 1);
        layoutMain.Controls.Add(lblNote, 0, 2);
        layoutMain.Controls.Add(btnClose, 0, 3);
        layoutMain.Dock = DockStyle.Fill;
        layoutMain.Margin = new Padding(0);
        layoutMain.Name = "layoutMain";
        layoutMain.RowCount = 4;
        layoutMain.RowStyles.Add(new RowStyle());
        layoutMain.RowStyles.Add(new RowStyle());
        layoutMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layoutMain.RowStyles.Add(new RowStyle());
        layoutMain.TabIndex = 0;
        //
        // lblTitle
        //
        lblTitle.AutoSize = true;
        lblTitle.Margin = new Padding(0, 0, 0, 16);
        lblTitle.Name = "lblTitle";
        lblTitle.Text = "Origin card";
        //
        // lblCard
        //
        lblCard.AccessibleName = "Origin card text";
        lblCard.AutoSize = true;
        lblCard.Margin = new Padding(0, 0, 0, 16);
        lblCard.MaximumSize = new Size(512, 0);
        lblCard.Name = "lblCard";
        lblCard.UseMnemonic = false;
        //
        // lblNote
        //
        lblNote.AutoSize = true;
        lblNote.Margin = new Padding(0, 0, 0, 16);
        lblNote.MaximumSize = new Size(512, 0);
        lblNote.Name = "lblNote";
        //
        // btnClose
        //
        btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnClose.DialogResult = DialogResult.Cancel;
        btnClose.Margin = new Padding(0);
        btnClose.Name = "btnClose";
        btnClose.TabIndex = 0;
        btnClose.Text = "Close";
        //
        // OriginCardDialog
        //
        AcceptButton = btnClose;
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnClose;
        ClientSize = new Size(560, 480);
        Controls.Add(layoutMain);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "OriginCardDialog";
        Padding = new Padding(24);
        ShowIcon = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Origin card";
        layoutMain.ResumeLayout(false);
        layoutMain.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TableLayoutPanel layoutMain;
    private Label lblTitle;
    private Label lblCard;
    private Label lblNote;
    private Button btnClose;
}
