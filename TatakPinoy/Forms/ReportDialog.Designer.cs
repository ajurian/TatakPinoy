namespace TatakPinoy.Forms;

partial class ReportDialog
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
        grpClaim = new GroupBox();
        flowClaim = new FlowLayoutPanel();
        rdoProduct = new RadioButton();
        rdoBrand = new RadioButton();
        lblTagged = new Label();
        lblTagHelp = new Label();
        grpNote = new GroupBox();
        layoutNote = new TableLayoutPanel();
        txtNote = new TextBox();
        lblNoteError = new Label();
        lblPrivate = new Label();
        lblStatus = new Label();
        flowFooter = new FlowLayoutPanel();
        btnSend = new Button();
        btnCancel = new Button();
        layoutMain.SuspendLayout();
        grpClaim.SuspendLayout();
        flowClaim.SuspendLayout();
        grpNote.SuspendLayout();
        layoutNote.SuspendLayout();
        flowFooter.SuspendLayout();
        SuspendLayout();
        //
        // layoutMain: the title, the claim, the note, who sees the report, then the status line above the footer.
        //
        layoutMain.ColumnCount = 1;
        layoutMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layoutMain.Controls.Add(lblTitle, 0, 0);
        layoutMain.Controls.Add(grpClaim, 0, 1);
        layoutMain.Controls.Add(grpNote, 0, 2);
        layoutMain.Controls.Add(lblPrivate, 0, 3);
        layoutMain.Controls.Add(lblStatus, 0, 4);
        layoutMain.Dock = DockStyle.Fill;
        layoutMain.Name = "layoutMain";
        layoutMain.Padding = new Padding(16, 16, 16, 0);
        layoutMain.RowCount = 5;
        layoutMain.RowStyles.Add(new RowStyle());
        layoutMain.RowStyles.Add(new RowStyle());
        layoutMain.RowStyles.Add(new RowStyle());
        layoutMain.RowStyles.Add(new RowStyle());
        layoutMain.RowStyles.Add(new RowStyle());
        layoutMain.TabIndex = 0;
        //
        // lblTitle
        //
        lblTitle.AutoSize = true;
        lblTitle.Margin = new Padding(0, 0, 0, 16);
        lblTitle.Name = "lblTitle";
        //
        // grpClaim
        //
        grpClaim.AutoSize = true;
        grpClaim.Controls.Add(flowClaim);
        grpClaim.Dock = DockStyle.Fill;
        grpClaim.Margin = new Padding(0, 0, 0, 24);
        grpClaim.Name = "grpClaim";
        grpClaim.Padding = new Padding(16, 8, 16, 16);
        grpClaim.TabIndex = 0;
        grpClaim.TabStop = false;
        //
        // flowClaim
        //
        flowClaim.AutoSize = true;
        flowClaim.Controls.Add(lblTagged);
        flowClaim.Controls.Add(lblTagHelp);
        flowClaim.Controls.Add(rdoProduct);
        flowClaim.Controls.Add(rdoBrand);
        flowClaim.Dock = DockStyle.Fill;
        flowClaim.FlowDirection = FlowDirection.TopDown;
        flowClaim.Name = "flowClaim";
        flowClaim.TabIndex = 0;
        flowClaim.WrapContents = false;
        //
        // rdoProduct
        //
        rdoProduct.AutoSize = true;
        rdoProduct.Checked = true;
        rdoProduct.Margin = new Padding(0, 0, 0, 8);
        rdoProduct.MinimumSize = new Size(0, 24);
        rdoProduct.Name = "rdoProduct";
        rdoProduct.TabIndex = 0;
        rdoProduct.TabStop = true;
        rdoProduct.UseMnemonic = false;
        rdoProduct.UseVisualStyleBackColor = true;
        rdoProduct.CheckedChanged += rdoProduct_CheckedChanged;
        //
        // rdoBrand
        //
        rdoBrand.AutoSize = true;
        rdoBrand.Margin = new Padding(0);
        rdoBrand.MinimumSize = new Size(0, 24);
        rdoBrand.Name = "rdoBrand";
        rdoBrand.TabIndex = 1;
        rdoBrand.UseMnemonic = false;
        rdoBrand.UseVisualStyleBackColor = true;
        //
        // lblTagged
        //
        lblTagged.AutoSize = true;
        lblTagged.Margin = new Padding(0, 0, 0, 4);
        lblTagged.MaximumSize = new Size(800, 0);
        lblTagged.Name = "lblTagged";
        lblTagged.UseMnemonic = false;
        //
        // lblTagHelp
        //
        lblTagHelp.AutoSize = true;
        lblTagHelp.Margin = new Padding(0, 0, 0, 16);
        lblTagHelp.MaximumSize = new Size(800, 0);
        lblTagHelp.Name = "lblTagHelp";
        //
        // grpNote
        //
        grpNote.AutoSize = true;
        grpNote.Controls.Add(layoutNote);
        grpNote.Dock = DockStyle.Fill;
        grpNote.Margin = new Padding(0, 0, 0, 8);
        grpNote.Name = "grpNote";
        grpNote.Padding = new Padding(16, 8, 16, 16);
        grpNote.TabIndex = 1;
        grpNote.TabStop = false;
        //
        // layoutNote: the field and error columns of ui-guidelines 7.2. The group's caption is the field's label.
        //
        layoutNote.AutoSize = true;
        layoutNote.ColumnCount = 2;
        layoutNote.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 368F));
        layoutNote.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layoutNote.Controls.Add(txtNote, 0, 0);
        layoutNote.Controls.Add(lblNoteError, 1, 0);
        layoutNote.Dock = DockStyle.Fill;
        layoutNote.Name = "layoutNote";
        layoutNote.RowCount = 1;
        layoutNote.RowStyles.Add(new RowStyle());
        layoutNote.TabIndex = 0;
        //
        // txtNote
        //
        txtNote.AcceptsReturn = true;
        txtNote.Margin = new Padding(0, 0, 8, 0);
        txtNote.Multiline = true;
        txtNote.Name = "txtNote";
        txtNote.ScrollBars = ScrollBars.Vertical;
        txtNote.Size = new Size(360, 144);
        txtNote.TabIndex = 0;
        txtNote.TextChanged += txtNote_TextChanged;
        //
        // lblNoteError
        //
        lblNoteError.AutoSize = true;
        lblNoteError.Margin = new Padding(0, 4, 0, 0);
        lblNoteError.Name = "lblNoteError";
        //
        // lblPrivate
        //
        lblPrivate.AutoSize = true;
        lblPrivate.Margin = new Padding(0, 0, 0, 8);
        lblPrivate.Name = "lblPrivate";
        //
        // lblStatus: two lines are reserved, so a long name rarely moves the footer.
        //
        lblStatus.AutoSize = true;
        lblStatus.Margin = new Padding(0);
        lblStatus.MaximumSize = new Size(848, 0);
        lblStatus.MinimumSize = new Size(0, 40);
        lblStatus.Name = "lblStatus";
        lblStatus.UseMnemonic = false;
        //
        // flowFooter: [Cancel] [Send report], the primary added first so it ends up rightmost (ui-guidelines 7.3).
        //
        flowFooter.AutoSize = true;
        flowFooter.Controls.Add(btnSend);
        flowFooter.Controls.Add(btnCancel);
        flowFooter.Dock = DockStyle.Bottom;
        flowFooter.FlowDirection = FlowDirection.RightToLeft;
        flowFooter.Name = "flowFooter";
        flowFooter.Padding = new Padding(16);
        flowFooter.TabIndex = 1;
        flowFooter.WrapContents = false;
        //
        // btnSend
        //
        btnSend.Margin = new Padding(0);
        btnSend.Name = "btnSend";
        btnSend.TabIndex = 1;
        btnSend.Click += btnSend_Click;
        //
        // btnCancel
        //
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.Margin = new Padding(0, 0, 8, 0);
        btnCancel.Name = "btnCancel";
        btnCancel.TabIndex = 0;
        btnCancel.Text = "Cancel";
        //
        // ReportDialog
        //
        AcceptButton = btnSend;
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnCancel;
        ClientSize = new Size(880, 560);
        Controls.Add(layoutMain);
        Controls.Add(flowFooter);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "ReportDialog";
        ShowIcon = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        layoutMain.ResumeLayout(false);
        layoutMain.PerformLayout();
        grpClaim.ResumeLayout(false);
        grpClaim.PerformLayout();
        flowClaim.ResumeLayout(false);
        flowClaim.PerformLayout();
        grpNote.ResumeLayout(false);
        grpNote.PerformLayout();
        layoutNote.ResumeLayout(false);
        layoutNote.PerformLayout();
        flowFooter.ResumeLayout(false);
        flowFooter.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TableLayoutPanel layoutMain;
    private Label lblTitle;
    private GroupBox grpClaim;
    private FlowLayoutPanel flowClaim;
    private RadioButton rdoProduct;
    private RadioButton rdoBrand;
    private Label lblTagged;
    private Label lblTagHelp;
    private GroupBox grpNote;
    private TableLayoutPanel layoutNote;
    private TextBox txtNote;
    private Label lblNoteError;
    private Label lblPrivate;
    private Label lblStatus;
    private FlowLayoutPanel flowFooter;
    private Button btnSend;
    private Button btnCancel;
}
