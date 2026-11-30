using System.Security.Cryptography;
using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.Data;

/// <summary>A sign-up field, so the form can show each error beside its own field.</summary>
public enum SignUpField { FullName, Email, Password, ConfirmPassword, Phone }

/// <summary>What the sign-up form sends, as typed.</summary>
public sealed record SignUpInput(string FullName, string Email, string Password, string ConfirmPassword,
                                 string Phone, Role Role);

public abstract record SignUpResult
{
    public sealed record Created(int UserId) : SignUpResult;
    public sealed record Invalid(IReadOnlyDictionary<SignUpField, string> Errors) : SignUpResult;
}

/// <summary>
/// Sign-up and login (FR-01 to FR-03). Expected outcomes come back as results; only real faults
/// throw (ADR-0006).
/// </summary>
public sealed class AccountService(string connectionString)
{
    // Checked when no account has the email, so both login failures cost one PBKDF2 run (NFR-04).
    private static readonly Lazy<HashedPassword> Dummy =
        new(() => PasswordHasher.Hash(Convert.ToHexString(RandomNumberGenerator.GetBytes(16))));

    private readonly UserRepository _users = new(connectionString);

    /// <summary>The account for this email and password, or null for an unknown email or a wrong password.</summary>
    public User? LogIn(string email, string password)
    {
        var user = _users.FindByEmail(email.Trim());
        if (user is null)
        {
            PasswordHasher.Verify(password, Dummy.Value);
            return null;
        }

        return PasswordHasher.Verify(password, new HashedPassword(user.PasswordHash, user.Salt)) ? user : null;
    }

    /// <summary>
    /// Checks every field and, when the email is well formed, its uniqueness, then stores the account with the phone
    /// normalized and the password hashed. A role other than Buyer or Seller throws: the form offers none.
    /// </summary>
    public SignUpResult SignUp(SignUpInput input, DateTime now)
    {
        if (input.Role is not (Role.Buyer or Role.Seller))
            throw new ArgumentException("Only Buyer and Seller accounts can be signed up.", nameof(input));

        var errors = new Dictionary<SignUpField, string>();
        void Check(SignUpField field, string? message)
        {
            if (message is not null)
                errors[field] = message;
        }

        Check(SignUpField.FullName, InputChecks.Text(input.FullName, FieldLimits.FullName, InputChecks.EnterFullName));
        Check(SignUpField.Email, InputChecks.Email(input.Email));
        Check(SignUpField.Password, InputChecks.Password(input.Password));
        Check(SignUpField.ConfirmPassword, InputChecks.PasswordConfirm(input.Password, input.ConfirmPassword));
        Check(SignUpField.Phone, InputChecks.Phone(input.Phone));

        // A well-formed email is checked against existing accounts even when other fields fail,
        // so a used email shows with the rest instead of after they are fixed.
        var email = input.Email.Trim();
        if (!errors.ContainsKey(SignUpField.Email) && _users.EmailExists(email))
            errors[SignUpField.Email] = InputChecks.EmailTaken;
        if (errors.Count > 0)
            return new SignUpResult.Invalid(errors);

        var id = _users.Insert(input.FullName.Trim(), email, InputChecks.NormalizePhone(input.Phone)!, input.Role,
            PasswordHasher.Hash(input.Password), now);
        return id is { } userId ? new SignUpResult.Created(userId) : EmailTaken();
    }

    private static SignUpResult.Invalid EmailTaken() =>
        new(new Dictionary<SignUpField, string> { [SignUpField.Email] = InputChecks.EmailTaken });
}
