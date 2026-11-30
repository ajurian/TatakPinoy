namespace TatakPinoy.Forms;

partial class SignUpForm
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
        layoutFields = new TableLayoutPanel();
        lblTitle = new Label();
        lblFullName = new Label();
        txtFullName = new TextBox();
        lblFullNameError = new Label();
        lblEmail = new Label();
        txtEmail = new TextBox();
        lblEmailError = new Label();
        lblPassword = new Label();
        txtPassword = new TextBox();
        lblPasswordError = new Label();
        lblConfirmPassword = new Label();
        txtConfirmPassword = new TextBox();
        lblConfirmPasswordError = new Label();
        lblPhone = new Label();
        txtPhone = new TextBox();
        lblPhoneError = new Label();
        lblRole = new Label();
        flowRole = new FlowLayoutPanel();
        rdoBuyer = new RadioButton();
        rdoSeller = new RadioButton();
        lblSellerNote = new Label();
        lblStatus = new Label();
        flowFooter = new FlowLayoutPanel();
        btnSignUp = new Button();
        btnCancel = new Button();
        layoutFields.SuspendLayout();
        flowRole.SuspendLayout();
        flowFooter.SuspendLayout();
        SuspendLayout();
        //
        // layoutFields
        //
        layoutFields.ColumnCount = 3;
        layoutFields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 168F));
        layoutFields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 368F));
        layoutFields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 280F));
        layoutFields.Controls.Add(lblTitle, 0, 0);
        layoutFields.Controls.Add(lblFullName, 0, 1);
        layoutFields.Controls.Add(txtFullName, 1, 1);
        layoutFields.Controls.Add(lblFullNameError, 2, 1);
        layoutFields.Controls.Add(lblEmail, 0, 2);
        layoutFields.Controls.Add(txtEmail, 1, 2);
        layoutFields.Controls.Add(lblEmailError, 2, 2);
        layoutFields.Controls.Add(lblPassword, 0, 3);
        layoutFields.Controls.Add(txtPassword, 1, 3);
        layoutFields.Controls.Add(lblPasswordError, 2, 3);
        layoutFields.Controls.Add(lblConfirmPassword, 0, 4);
        layoutFields.Controls.Add(txtConfirmPassword, 1, 4);
        layoutFields.Controls.Add(lblConfirmPasswordError, 2, 4);
        layoutFields.Controls.Add(lblPhone, 0, 5);
        layoutFields.Controls.Add(txtPhone, 1, 5);
        layoutFields.Controls.Add(lblPhoneError, 2, 5);
        layoutFields.Controls.Add(lblRole, 0, 6);
        layoutFields.Controls.Add(flowRole, 1, 6);
        layoutFields.Controls.Add(lblSellerNote, 1, 7);
        layoutFields.Controls.Add(lblStatus, 1, 8);
        layoutFields.SetColumnSpan(lblTitle, 3);
        layoutFields.SetColumnSpan(lblStatus, 2);
        layoutFields.AutoScroll = true;
        layoutFields.Dock = DockStyle.Fill;
        layoutFields.Name = "layoutFields";
        layoutFields.Padding = new Padding(16, 16, 16, 0);
        layoutFields.RowCount = 9;
        layoutFields.RowStyles.Add(new RowStyle());
        layoutFields.RowStyles.Add(new RowStyle());
        layoutFields.RowStyles.Add(new RowStyle());
        layoutFields.RowStyles.Add(new RowStyle());
        layoutFields.RowStyles.Add(new RowStyle());
        layoutFields.RowStyles.Add(new RowStyle());
        layoutFields.RowStyles.Add(new RowStyle());
        layoutFields.RowStyles.Add(new RowStyle());
        layoutFields.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layoutFields.TabIndex = 0;
        //
        // lblTitle
        //
        lblTitle.AutoSize = true;
        lblTitle.Margin = new Padding(0, 0, 0, 16);
        lblTitle.Name = "lblTitle";
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Sign up";
        //
        // lblFullName
        //
        lblFullName.Anchor = AnchorStyles.Left;
        lblFullName.AutoSize = true;
        lblFullName.Margin = new Padding(0, 4, 8, 4);
        lblFullName.Name = "lblFullName";
        lblFullName.TabIndex = 1;
        lblFullName.Text = "Full name";
        //
        // txtFullName
        //
        txtFullName.AccessibleName = "Full name";
        txtFullName.Anchor = AnchorStyles.Left;
        txtFullName.Margin = new Padding(0, 4, 8, 4);
        txtFullName.MaxLength = 100;
        txtFullName.Name = "txtFullName";
        txtFullName.Size = new Size(360, 25);
        txtFullName.TabIndex = 2;
        txtFullName.TextChanged += txtFullName_TextChanged;
        //
        // lblFullNameError
        //
        lblFullNameError.Anchor = AnchorStyles.Left;
        lblFullNameError.AutoSize = true;
        lblFullNameError.Margin = new Padding(0, 4, 0, 4);
        lblFullNameError.Name = "lblFullNameError";
        lblFullNameError.TabIndex = 3;
        //
        // lblEmail
        //
        lblEmail.Anchor = AnchorStyles.Left;
        lblEmail.AutoSize = true;
        lblEmail.Margin = new Padding(0, 4, 8, 4);
        lblEmail.Name = "lblEmail";
        lblEmail.TabIndex = 4;
        lblEmail.Text = "Email";
        //
        // txtEmail
        //
        txtEmail.AccessibleName = "Email";
        txtEmail.Anchor = AnchorStyles.Left;
        txtEmail.Margin = new Padding(0, 4, 8, 4);
        txtEmail.MaxLength = 254;
        txtEmail.Name = "txtEmail";
        txtEmail.Size = new Size(360, 25);
        txtEmail.TabIndex = 5;
        txtEmail.TextChanged += txtEmail_TextChanged;
        txtEmail.Leave += txtEmail_Leave;
        //
        // lblEmailError
        //
        lblEmailError.Anchor = AnchorStyles.Left;
        lblEmailError.AutoSize = true;
        lblEmailError.Margin = new Padding(0, 4, 0, 4);
        lblEmailError.Name = "lblEmailError";
        lblEmailError.TabIndex = 6;
        //
        // lblPassword
        //
        lblPassword.Anchor = AnchorStyles.Left;
        lblPassword.AutoSize = true;
        lblPassword.Margin = new Padding(0, 4, 8, 4);
        lblPassword.Name = "lblPassword";
        lblPassword.TabIndex = 7;
        lblPassword.Text = "Password";
        //
        // txtPassword
        //
        txtPassword.AccessibleName = "Password";
        txtPassword.Anchor = AnchorStyles.Left;
        txtPassword.Margin = new Padding(0, 4, 8, 4);
        txtPassword.MaxLength = 128;
        txtPassword.Name = "txtPassword";
        txtPassword.Size = new Size(360, 25);
        txtPassword.TabIndex = 8;
        txtPassword.UseSystemPasswordChar = true;
        txtPassword.TextChanged += txtPassword_TextChanged;
        //
        // lblPasswordError
        //
        lblPasswordError.Anchor = AnchorStyles.Left;
        lblPasswordError.AutoSize = true;
        lblPasswordError.Margin = new Padding(0, 4, 0, 4);
        lblPasswordError.Name = "lblPasswordError";
        lblPasswordError.TabIndex = 9;
        //
        // lblConfirmPassword
        //
        lblConfirmPassword.Anchor = AnchorStyles.Left;
        lblConfirmPassword.AutoSize = true;
        lblConfirmPassword.Margin = new Padding(0, 4, 8, 4);
        lblConfirmPassword.Name = "lblConfirmPassword";
        lblConfirmPassword.TabIndex = 10;
        lblConfirmPassword.Text = "Confirm password";
        //
        // txtConfirmPassword
        //
        txtConfirmPassword.AccessibleName = "Confirm password";
        txtConfirmPassword.Anchor = AnchorStyles.Left;
        txtConfirmPassword.Margin = new Padding(0, 4, 8, 4);
        txtConfirmPassword.MaxLength = 128;
        txtConfirmPassword.Name = "txtConfirmPassword";
        txtConfirmPassword.Size = new Size(360, 25);
        txtConfirmPassword.TabIndex = 11;
        txtConfirmPassword.UseSystemPasswordChar = true;
        txtConfirmPassword.TextChanged += txtConfirmPassword_TextChanged;
        //
        // lblConfirmPasswordError
        //
        lblConfirmPasswordError.Anchor = AnchorStyles.Left;
        lblConfirmPasswordError.AutoSize = true;
        lblConfirmPasswordError.Margin = new Padding(0, 4, 0, 4);
        lblConfirmPasswordError.Name = "lblConfirmPasswordError";
        lblConfirmPasswordError.TabIndex = 12;
        //
        // lblPhone
        //
        lblPhone.Anchor = AnchorStyles.Left;
        lblPhone.AutoSize = true;
        lblPhone.Margin = new Padding(0, 4, 8, 4);
        lblPhone.Name = "lblPhone";
        lblPhone.TabIndex = 13;
        lblPhone.Text = "Mobile number";
        //
        // txtPhone
        //
        txtPhone.AccessibleName = "Mobile number";
        txtPhone.Anchor = AnchorStyles.Left;
        txtPhone.Margin = new Padding(0, 4, 8, 4);
        txtPhone.MaxLength = 20;
        txtPhone.Name = "txtPhone";
        txtPhone.PlaceholderText = "0917 123 4567";
        txtPhone.Size = new Size(360, 25);
        txtPhone.TabIndex = 14;
        txtPhone.TextChanged += txtPhone_TextChanged;
        //
        // lblPhoneError
        //
        lblPhoneError.Anchor = AnchorStyles.Left;
        lblPhoneError.AutoSize = true;
        lblPhoneError.Margin = new Padding(0, 4, 0, 4);
        lblPhoneError.Name = "lblPhoneError";
        lblPhoneError.TabIndex = 15;
        //
        // lblRole
        //
        lblRole.Anchor = AnchorStyles.Left;
        lblRole.AutoSize = true;
        lblRole.Margin = new Padding(0, 12, 8, 4);
        lblRole.Name = "lblRole";
        lblRole.TabIndex = 16;
        lblRole.Text = "Account type";
        //
        // flowRole
        //
        flowRole.AccessibleName = "Account type";
        flowRole.AccessibleRole = AccessibleRole.Grouping;
        flowRole.AutoSize = true;
        flowRole.Controls.Add(rdoBuyer);
        flowRole.Controls.Add(rdoSeller);
        flowRole.Margin = new Padding(0, 12, 8, 4);
        flowRole.Name = "flowRole";
        flowRole.TabIndex = 17;
        flowRole.WrapContents = false;
        //
        // rdoBuyer
        //
        rdoBuyer.AutoSize = true;
        rdoBuyer.Checked = true;
        rdoBuyer.Margin = new Padding(0, 0, 8, 0);
        rdoBuyer.MinimumSize = new Size(0, 24);
        rdoBuyer.Name = "rdoBuyer";
        rdoBuyer.TabIndex = 0;
        rdoBuyer.TabStop = true;
        rdoBuyer.Text = "Buyer";
        rdoBuyer.UseVisualStyleBackColor = true;
        //
        // rdoSeller
        //
        rdoSeller.AutoSize = true;
        rdoSeller.Margin = new Padding(8, 0, 0, 0);
        rdoSeller.MinimumSize = new Size(0, 24);
        rdoSeller.Name = "rdoSeller";
        rdoSeller.TabIndex = 1;
        rdoSeller.Text = "Seller";
        rdoSeller.UseVisualStyleBackColor = true;
        rdoSeller.CheckedChanged += rdoSeller_CheckedChanged;
        //
        // lblSellerNote
        //
        lblSellerNote.AutoSize = true;
        lblSellerNote.Margin = new Padding(0, 4, 8, 4);
        lblSellerNote.MaximumSize = new Size(360, 0);
        lblSellerNote.Name = "lblSellerNote";
        lblSellerNote.TabIndex = 18;
        lblSellerNote.Text = "After you sign up, log in and set up your brand. Buyers see your products only after the admin verifies it. One account runs one brand.";
        lblSellerNote.Visible = false;
        //
        // lblStatus
        //
        lblStatus.AutoSize = true;
        lblStatus.Margin = new Padding(0, 8, 8, 4);
        lblStatus.MaximumSize = new Size(640, 0);
        lblStatus.Name = "lblStatus";
        lblStatus.TabIndex = 19;
        //
        // flowFooter
        //
        flowFooter.AutoSize = true;
        flowFooter.Controls.Add(btnSignUp);
        flowFooter.Controls.Add(btnCancel);
        flowFooter.Dock = DockStyle.Bottom;
        flowFooter.FlowDirection = FlowDirection.RightToLeft;
        flowFooter.Name = "flowFooter";
        flowFooter.Padding = new Padding(16);
        flowFooter.TabIndex = 1;
        //
        // btnSignUp
        //
        btnSignUp.Margin = new Padding(8, 0, 0, 0);
        btnSignUp.Name = "btnSignUp";
        btnSignUp.Size = new Size(96, 32);
        btnSignUp.TabIndex = 1;
        btnSignUp.Text = "Sign up";
        btnSignUp.Click += btnSignUp_Click;
        //
        // btnCancel
        //
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.Margin = new Padding(0);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(96, 32);
        btnCancel.TabIndex = 0;
        btnCancel.Text = "Cancel";
        //
        // SignUpForm
        //
        AcceptButton = btnSignUp;
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnCancel;
        ClientSize = new Size(848, 440);
        Controls.Add(layoutFields);
        Controls.Add(flowFooter);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "SignUpForm";
        ShowIcon = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Sign up";
        layoutFields.ResumeLayout(false);
        layoutFields.PerformLayout();
        flowRole.ResumeLayout(false);
        flowRole.PerformLayout();
        flowFooter.ResumeLayout(false);
        flowFooter.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TableLayoutPanel layoutFields;
    private Label lblTitle;
    private Label lblFullName;
    private TextBox txtFullName;
    private Label lblFullNameError;
    private Label lblEmail;
    private TextBox txtEmail;
    private Label lblEmailError;
    private Label lblPassword;
    private TextBox txtPassword;
    private Label lblPasswordError;
    private Label lblConfirmPassword;
    private TextBox txtConfirmPassword;
    private Label lblConfirmPasswordError;
    private Label lblPhone;
    private TextBox txtPhone;
    private Label lblPhoneError;
    private Label lblRole;
    private FlowLayoutPanel flowRole;
    private RadioButton rdoBuyer;
    private RadioButton rdoSeller;
    private Label lblSellerNote;
    private Label lblStatus;
    private FlowLayoutPanel flowFooter;
    private Button btnSignUp;
    private Button btnCancel;
}
