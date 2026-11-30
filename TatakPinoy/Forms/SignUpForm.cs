using Microsoft.Data.SqlClient;
using TatakPinoy.Data;
using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.Forms;

/// <summary>
/// Creates a Buyer or Seller account (FR-01, user-accounts spec). Every check and message comes from
/// AccountService and InputChecks; this form only shows each error beside its field.
/// </summary>
public partial class SignUpForm : Form
{
    private readonly AccountService _accounts;
    private readonly Dictionary<SignUpField, (Control Field, Label Error)> _fields;

    public SignUpForm(AccountService accounts)
    {
        InitializeComponent();
        ScreenFit.Attach(this); // layoutFields scrolls when the screen is smaller than the form
        _accounts = accounts;
        _fields = new()
        {
            [SignUpField.FullName] = (txtFullName, lblFullNameError),
            [SignUpField.Email] = (txtEmail, lblEmailError),
            [SignUpField.Password] = (txtPassword, lblPasswordError),
            [SignUpField.ConfirmPassword] = (txtConfirmPassword, lblConfirmPasswordError),
            [SignUpField.Phone] = (txtPhone, lblPhoneError),
        };

        Theme.StyleSurface(this);
        Theme.StyleTitle(lblTitle);
        Theme.StyleMuted(lblSellerNote);
        Theme.StylePrimary(btnSignUp);
        Theme.StyleSecondary(btnCancel);
        foreach (var (field, error) in _fields.Values)
            Theme.ShowFieldError(error, field, null);
        lblStatus.Text = "";
        ActiveControl = txtFullName;
    }

    /// <summary>The trimmed email of the account just created, for LoginForm to fill in.</summary>
    public string CreatedEmail { get; private set; } = "";

    private void rdoSeller_CheckedChanged(object? sender, EventArgs e) =>
        lblSellerNote.Visible = rdoSeller.Checked;

    // A blank email isn't flagged on Leave; [Sign up] reports it.
    private void txtEmail_Leave(object? sender, EventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(txtEmail.Text))
            Theme.ShowFieldError(lblEmailError, txtEmail, InputChecks.Email(txtEmail.Text));
    }

    private void txtFullName_TextChanged(object? sender, EventArgs e) => ClearError(SignUpField.FullName);
    private void txtEmail_TextChanged(object? sender, EventArgs e) => ClearError(SignUpField.Email);
    private void txtPassword_TextChanged(object? sender, EventArgs e) => ClearError(SignUpField.Password);
    private void txtConfirmPassword_TextChanged(object? sender, EventArgs e) => ClearError(SignUpField.ConfirmPassword);
    private void txtPhone_TextChanged(object? sender, EventArgs e) => ClearError(SignUpField.Phone);

    private void ClearError(SignUpField field)
    {
        var (control, error) = _fields[field];
        Theme.ShowFieldError(error, control, null);
    }

    private void btnSignUp_Click(object? sender, EventArgs e)
    {
        var input = new SignUpInput(txtFullName.Text, txtEmail.Text, txtPassword.Text, txtConfirmPassword.Text,
            txtPhone.Text, rdoSeller.Checked ? Role.Seller : Role.Buyer);

        SignUpResult result;
        btnSignUp.Enabled = false;
        UseWaitCursor = true;
        Cursor.Current = Cursors.WaitCursor;
        lblStatus.Text = "";
        try
        {
            result = _accounts.SignUp(input, DateTime.Now);
        }
        catch (SqlException)
        {
            // Every entry stays, so trying again is one click.
            Theme.ShowStatus(lblStatus, InputChecks.SignUpFailed, failed: true);
            return;
        }
        finally
        {
            UseWaitCursor = false;
            btnSignUp.Enabled = true;
        }

        switch (result)
        {
            case SignUpResult.Created:
                CreatedEmail = txtEmail.Text.Trim();
                DialogResult = DialogResult.OK;
                break;

            case SignUpResult.Invalid invalid:
                foreach (var (field, (control, error)) in _fields)
                    Theme.ShowFieldError(error, control, invalid.Errors.GetValueOrDefault(field));
                // SignUpField is declared in screen order, so the first error is the first failing field.
                _fields[invalid.Errors.Keys.Min()].Field.Focus();
                break;
        }
    }
}
