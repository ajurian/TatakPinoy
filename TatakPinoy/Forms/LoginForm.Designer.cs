namespace TatakPinoy.Forms;

partial class LoginForm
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
        lblStatus = new Label();
        grpLogIn = new GroupBox();
        layoutLogIn = new TableLayoutPanel();
        lblEmail = new Label();
        txtEmail = new TextBox();
        lblEmailError = new Label();
        lblPassword = new Label();
        txtPassword = new TextBox();
        lblPasswordError = new Label();
        flowActions = new FlowLayoutPanel();
        btnLogin = new Button();
        lnkSignUp = new LinkLabel();
        layoutMain.SuspendLayout();
        grpLogIn.SuspendLayout();
        layoutLogIn.SuspendLayout();
        flowActions.SuspendLayout();
        SuspendLayout();
        //
        // layoutMain
        //
        layoutMain.ColumnCount = 1;
        layoutMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layoutMain.Controls.Add(lblTitle, 0, 0);
        layoutMain.Controls.Add(lblStatus, 0, 1);
        layoutMain.Controls.Add(grpLogIn, 0, 2);
        layoutMain.Dock = DockStyle.Fill;
        layoutMain.Location = new Point(24, 24);
        layoutMain.Name = "layoutMain";
        layoutMain.RowCount = 4;
        layoutMain.RowStyles.Add(new RowStyle());
        layoutMain.RowStyles.Add(new RowStyle());
        layoutMain.RowStyles.Add(new RowStyle());
        layoutMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layoutMain.Size = new Size(752, 432);
        layoutMain.TabIndex = 0;
        //
        // lblTitle
        //
        lblTitle.AutoSize = true;
        lblTitle.Margin = new Padding(0, 0, 0, 8);
        lblTitle.Name = "lblTitle";
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Tatak Pinoy";
        //
        // lblStatus
        //
        lblStatus.AutoSize = true;
        lblStatus.Margin = new Padding(0, 0, 0, 8);
        lblStatus.MinimumSize = new Size(0, 28);
        lblStatus.Name = "lblStatus";
        lblStatus.TabIndex = 1;
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        //
        // grpLogIn
        //
        grpLogIn.AutoSize = true;
        grpLogIn.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        grpLogIn.Controls.Add(layoutLogIn);
        grpLogIn.Margin = new Padding(0);
        grpLogIn.Name = "grpLogIn";
        grpLogIn.Padding = new Padding(16, 8, 16, 16);
        grpLogIn.TabIndex = 2;
        grpLogIn.TabStop = false;
        grpLogIn.Text = "Log in";
        //
        // layoutLogIn
        //
        layoutLogIn.AutoSize = true;
        layoutLogIn.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        layoutLogIn.ColumnCount = 3;
        layoutLogIn.ColumnStyles.Add(new ColumnStyle());
        layoutLogIn.ColumnStyles.Add(new ColumnStyle());
        layoutLogIn.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 280F));
        layoutLogIn.Controls.Add(lblEmail, 0, 0);
        layoutLogIn.Controls.Add(txtEmail, 1, 0);
        layoutLogIn.Controls.Add(lblEmailError, 2, 0);
        layoutLogIn.Controls.Add(lblPassword, 0, 1);
        layoutLogIn.Controls.Add(txtPassword, 1, 1);
        layoutLogIn.Controls.Add(lblPasswordError, 2, 1);
        layoutLogIn.Controls.Add(flowActions, 1, 2);
        layoutLogIn.Dock = DockStyle.Fill;
        layoutLogIn.Name = "layoutLogIn";
        layoutLogIn.RowCount = 3;
        layoutLogIn.RowStyles.Add(new RowStyle());
        layoutLogIn.RowStyles.Add(new RowStyle());
        layoutLogIn.RowStyles.Add(new RowStyle());
        layoutLogIn.TabIndex = 0;
        //
        // lblEmail
        //
        lblEmail.Anchor = AnchorStyles.Left;
        lblEmail.AutoSize = true;
        lblEmail.Margin = new Padding(0, 4, 8, 4);
        lblEmail.Name = "lblEmail";
        lblEmail.TabIndex = 0;
        lblEmail.Text = "Email";
        //
        // txtEmail
        //
        txtEmail.AccessibleName = "Email";
        txtEmail.Anchor = AnchorStyles.Left;
        txtEmail.Margin = new Padding(0, 4, 8, 4);
        txtEmail.MaxLength = 254;
        txtEmail.Name = "txtEmail";
        txtEmail.Size = new Size(300, 25);
        txtEmail.TabIndex = 1;
        txtEmail.TextChanged += txtEmail_TextChanged;
        //
        // lblEmailError
        //
        lblEmailError.Anchor = AnchorStyles.Left;
        lblEmailError.AutoSize = true;
        lblEmailError.Margin = new Padding(0, 4, 0, 4);
        lblEmailError.Name = "lblEmailError";
        lblEmailError.TabIndex = 2;
        //
        // lblPassword
        //
        lblPassword.Anchor = AnchorStyles.Left;
        lblPassword.AutoSize = true;
        lblPassword.Margin = new Padding(0, 4, 8, 4);
        lblPassword.Name = "lblPassword";
        lblPassword.TabIndex = 3;
        lblPassword.Text = "Password";
        //
        // txtPassword
        //
        txtPassword.AccessibleName = "Password";
        txtPassword.Anchor = AnchorStyles.Left;
        txtPassword.Margin = new Padding(0, 4, 8, 4);
        txtPassword.MaxLength = 128;
        txtPassword.Name = "txtPassword";
        txtPassword.Size = new Size(300, 25);
        txtPassword.TabIndex = 4;
        txtPassword.UseSystemPasswordChar = true;
        txtPassword.TextChanged += txtPassword_TextChanged;
        txtPassword.KeyDown += txtPassword_KeyDown;
        txtPassword.PreviewKeyDown += txtPassword_PreviewKeyDown;
        //
        // lblPasswordError
        //
        lblPasswordError.Anchor = AnchorStyles.Left;
        lblPasswordError.AutoSize = true;
        lblPasswordError.Margin = new Padding(0, 4, 0, 4);
        lblPasswordError.Name = "lblPasswordError";
        lblPasswordError.TabIndex = 5;
        //
        // flowActions
        //
        flowActions.AutoSize = true;
        flowActions.Controls.Add(btnLogin);
        flowActions.Controls.Add(lnkSignUp);
        flowActions.Margin = new Padding(0, 12, 0, 0);
        flowActions.Name = "flowActions";
        flowActions.TabIndex = 6;
        flowActions.WrapContents = false;
        //
        // btnLogin
        //
        btnLogin.Margin = new Padding(0, 0, 16, 0);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(96, 32);
        btnLogin.TabIndex = 0;
        btnLogin.Text = "Log in";
        btnLogin.Click += btnLogin_Click;
        //
        // lnkSignUp
        //
        lnkSignUp.Anchor = AnchorStyles.Left;
        lnkSignUp.AutoSize = true;
        lnkSignUp.Margin = new Padding(0);
        lnkSignUp.Name = "lnkSignUp";
        lnkSignUp.TabIndex = 1;
        lnkSignUp.TabStop = true;
        lnkSignUp.Text = "Sign up";
        lnkSignUp.LinkClicked += lnkSignUp_LinkClicked;
        //
        // LoginForm
        //
        AcceptButton = btnLogin;
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 480);
        Controls.Add(layoutMain);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "LoginForm";
        Padding = new Padding(24);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Tatak Pinoy";
        layoutMain.ResumeLayout(false);
        layoutMain.PerformLayout();
        grpLogIn.ResumeLayout(false);
        grpLogIn.PerformLayout();
        layoutLogIn.ResumeLayout(false);
        layoutLogIn.PerformLayout();
        flowActions.ResumeLayout(false);
        flowActions.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel layoutMain;
    private Label lblTitle;
    private Label lblStatus;
    private GroupBox grpLogIn;
    private TableLayoutPanel layoutLogIn;
    private Label lblEmail;
    private TextBox txtEmail;
    private Label lblEmailError;
    private Label lblPassword;
    private TextBox txtPassword;
    private Label lblPasswordError;
    private FlowLayoutPanel flowActions;
    private Button btnLogin;
    private LinkLabel lnkSignUp;
}
