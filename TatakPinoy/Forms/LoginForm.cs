using Microsoft.Data.SqlClient;
using TatakPinoy.Data;
using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.Forms;

/// <summary>
/// The app's lifetime form (FR-02, FR-04). A successful login hides it and shows the role's main
/// form; [Log out] there brings it back cleared, and the close box there ends the app (design §1).
/// The "Check a product code" group shows anyone a product's current origin card, with no login (FR-34).
/// </summary>
public partial class LoginForm : Form
{
    private readonly AppConfig _config;
    private readonly AccountService _accounts;
    private readonly ProductRepository _products;

    public LoginForm(AppConfig config)
    {
        InitializeComponent();
        _config = config;
        _accounts = new AccountService(config.ConnectionString);
        _products = new ProductRepository(config.ConnectionString);

        Theme.StyleSurface(this);
        Theme.StyleTitle(lblTitle);
        Theme.StylePrimary(btnLogin);
        Theme.StyleLink(lnkSignUp);
        txtCode.Font = Theme.Mono;
        Theme.StyleSecondary(btnCheckCode);
        ClearForm();
    }

    private void btnLogin_Click(object? sender, EventArgs e) => LogIn();

    // Enter is a dialog key for a TextBox; marking it an input key lets txtPassword.KeyDown see it.
    private void txtPassword_PreviewKeyDown(object? sender, PreviewKeyDownEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
            e.IsInputKey = true;
    }

    private void txtPassword_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter)
            return;
        e.SuppressKeyPress = true;
        LogIn();
    }

    private void txtEmail_TextChanged(object? sender, EventArgs e) =>
        Theme.ShowFieldError(lblEmailError, txtEmail, null);

    private void txtPassword_TextChanged(object? sender, EventArgs e) =>
        Theme.ShowFieldError(lblPasswordError, txtPassword, null);

    private void lnkSignUp_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        using var signUp = new SignUpForm(_accounts);
        if (signUp.ShowDialog(this) != DialogResult.OK)
            return;

        ClearForm();
        txtEmail.Text = signUp.CreatedEmail;
        Theme.ShowStatus(lblStatus, InputChecks.AccountCreated, failed: false);
        ActiveControl = txtPassword;
    }

    private void btnCheckCode_Click(object? sender, EventArgs e) => CheckCode();

    // As txtPassword: Enter in the code box runs the check, not the form's AcceptButton [Log in].
    private void txtCode_PreviewKeyDown(object? sender, PreviewKeyDownEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
            e.IsInputKey = true;
    }

    private void txtCode_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter)
            return;
        e.SuppressKeyPress = true;
        CheckCode();
    }

    private void txtCode_TextChanged(object? sender, EventArgs e) =>
        Theme.ShowFieldError(lblCodeError, txtCode, null);

    // US06-D1 → P2 → D2: only trimming is applied; the lookup skips the listed filter. The login fields
    // and status line are never touched.
    private void CheckCode()
    {
        var code = txtCode.Text.Trim();
        if (code.Length == 0)
        {
            Theme.ShowFieldError(lblCodeError, txtCode, InputChecks.EnterProductCode);
            txtCode.Focus();
            return;
        }

        OriginCardFacts? facts;
        btnCheckCode.Enabled = false;
        UseWaitCursor = true;
        Cursor.Current = Cursors.WaitCursor;
        try
        {
            facts = _products.FindOriginCard(code);
        }
        catch (SqlException)
        {
            // The code stays in the box, so trying again is one click.
            Theme.ShowFieldError(lblCodeError, txtCode, InputChecks.CodeCheckFailed);
            return;
        }
        finally
        {
            UseWaitCursor = false;
            btnCheckCode.Enabled = true;
        }

        if (facts is null)
        {
            TaskDialog.ShowDialog(this, new TaskDialogPage
            {
                Caption = "Origin card",
                Heading = OriginCardFormatter.NotFound(code),
                Text = InputChecks.CodeNotFoundHelp,
                Buttons = { TaskDialogButton.Close },
                AllowCancel = true,
            });
            txtCode.Focus();
            txtCode.SelectAll();
            return;
        }

        using var dialog = new OriginCardDialog(OriginCardFormatter.Format(facts, DateOnly.FromDateTime(DateTime.Today)));
        dialog.ShowDialog(this);
    }

    private void LogIn()
    {
        lblStatus.Text = "";
        var emailError = string.IsNullOrWhiteSpace(txtEmail.Text) ? InputChecks.EnterEmail : null;
        var passwordError = txtPassword.Text.Length == 0 ? InputChecks.EnterPassword : null;
        Theme.ShowFieldError(lblEmailError, txtEmail, emailError);
        Theme.ShowFieldError(lblPasswordError, txtPassword, passwordError);
        if (emailError is not null || passwordError is not null)
        {
            (emailError is not null ? txtEmail : txtPassword).Focus();
            return;
        }

        User? user;
        btnLogin.Enabled = false;
        UseWaitCursor = true;
        Cursor.Current = Cursors.WaitCursor;
        try
        {
            user = _accounts.LogIn(txtEmail.Text, txtPassword.Text);
        }
        catch (SqlException)
        {
            // Both entries stay, so trying again is one click.
            Theme.ShowStatus(lblStatus, InputChecks.LogInFailed, failed: true);
            return;
        }
        finally
        {
            UseWaitCursor = false;
            btnLogin.Enabled = true;
        }

        if (user is null)
        {
            // Clear first: the TextChanged handler would otherwise clear the error just shown.
            txtPassword.Clear();
            Theme.ShowFieldError(lblPasswordError, txtPassword, InputChecks.WrongLogin);
            txtPassword.Focus();
            return;
        }

        OpenMainForm(user);
    }

    private void OpenMainForm(User user)
    {
        MainForm main = user.Role switch
        {
            Role.Buyer => new BuyerMainForm(user, _config),
            Role.Seller => new SellerMainForm(user, _config),
            Role.Admin => new AdminMainForm(user, _config),
            _ => throw new InvalidOperationException($"Unknown role {user.Role}."),
        };
        main.FormClosed += MainForm_FormClosed;
        Hide();
        main.Show();
    }

    private void MainForm_FormClosed(object? sender, FormClosedEventArgs e)
    {
        var main = (MainForm)sender!;
        if (!main.LoggedOut)
        {
            Close();
            return;
        }

        ClearForm();
        Show();
        Activate();
    }

    private void ClearForm()
    {
        txtEmail.Clear();
        txtPassword.Clear();
        Theme.ShowFieldError(lblEmailError, txtEmail, null);
        Theme.ShowFieldError(lblPasswordError, txtPassword, null);
        txtCode.Clear();
        Theme.ShowFieldError(lblCodeError, txtCode, null);
        lblStatus.Text = "";
        ActiveControl = txtEmail;
    }
}
