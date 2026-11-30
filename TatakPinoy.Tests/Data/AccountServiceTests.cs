using TatakPinoy.Data;
using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.Tests.Data;

/// <summary>Sign-up and login against TatakPinoy_Test. Each PBKDF2 run takes about 0.3 s, so these stay few.</summary>
[Collection("Database")]
public sealed class AccountServiceTests(DatabaseFixture db)
{
    private readonly AccountService _accounts = new(db.ConnectionString);
    private readonly UserRepository _users = new(db.ConnectionString);

    private static readonly DateTime Now = new(2026, 11, 30, 10, 0, 0);

    private static string UniqueEmail() => $"Ana.Cruz.{Guid.NewGuid():N}@Example.com";

    private static SignUpInput Valid(string email, Role role = Role.Buyer) =>
        new("  Ana Cruz ", " " + email + " ", "Demo123!", "Demo123!", "0917 123 4567", role);

    [Fact]
    public void Valid_sign_up_creates_the_account_with_a_normalized_phone_and_a_hash()
    {
        var email = UniqueEmail();

        var result = _accounts.SignUp(Valid(email, Role.Seller), Now);

        var created = Assert.IsType<SignUpResult.Created>(result);
        var user = _users.FindByEmail(email)!;
        Assert.Equal(created.UserId, user.UserId);
        Assert.Equal("Ana Cruz", user.FullName);
        Assert.Equal(email, user.Email);
        Assert.Equal("09171234567", user.Phone);
        Assert.Equal(Role.Seller, user.Role);
        Assert.Equal(Now, user.CreatedAt);
        Assert.True(PasswordHasher.Verify("Demo123!", new HashedPassword(user.PasswordHash, user.Salt)));
    }

    [Fact]
    public void Invalid_input_returns_every_failing_fields_message_and_creates_nothing()
    {
        var email = $"bad-{Guid.NewGuid():N}@";
        var input = new SignUpInput(" ", email, "Demo12!", "Demo123?", "(02) 8123 4567", Role.Buyer);

        var result = _accounts.SignUp(input, Now);

        var invalid = Assert.IsType<SignUpResult.Invalid>(result);
        Assert.Equal(new Dictionary<SignUpField, string>
        {
            [SignUpField.FullName] = "Enter your full name.",
            [SignUpField.Email] = "Enter an email like ana@example.com.",
            [SignUpField.Password] = "Use at least 8 characters.",
            [SignUpField.ConfirmPassword] = "The passwords don't match.",
            [SignUpField.Phone] = "Enter a mobile number like 0917 123 4567.",
        }, invalid.Errors);
        Assert.False(_users.EmailExists(email));
    }

    [Fact]
    public void Email_already_used_in_other_case_is_refused()
    {
        var email = UniqueEmail();
        _accounts.SignUp(Valid(email), Now);

        var result = _accounts.SignUp(Valid(email.ToLowerInvariant()) with { FullName = "Someone Else" }, Now);

        var invalid = Assert.IsType<SignUpResult.Invalid>(result);
        Assert.Equal("An account with this email already exists.", invalid.Errors[SignUpField.Email]);
        Assert.Single(invalid.Errors);
        Assert.Equal("Ana Cruz", _users.FindByEmail(email)!.FullName);
    }

    [Fact]
    public void Email_already_used_is_reported_with_the_other_errors()
    {
        var email = UniqueEmail();
        _accounts.SignUp(Valid(email), Now);

        var result = _accounts.SignUp(new SignUpInput(" ", email, "short", "other", "(02) 8123 4567", Role.Seller), Now);

        var invalid = Assert.IsType<SignUpResult.Invalid>(result);
        Assert.Equal("An account with this email already exists.", invalid.Errors[SignUpField.Email]);
        Assert.Equal("Enter your full name.", invalid.Errors[SignUpField.FullName]);
        Assert.Equal(5, invalid.Errors.Count);
    }

    [Fact]
    public void Admin_role_throws() =>
        Assert.Throws<ArgumentException>(() => _accounts.SignUp(Valid(UniqueEmail(), Role.Admin), Now));

    [Fact]
    public void LogIn_finds_the_user_ignoring_case_and_spaces_and_checks_the_password()
    {
        var email = UniqueEmail();
        var id = ((SignUpResult.Created)_accounts.SignUp(Valid(email), Now)).UserId;

        Assert.Equal(id, _accounts.LogIn("  " + email.ToUpperInvariant() + " ", "Demo123!")?.UserId);
        Assert.Null(_accounts.LogIn(email, "demo123!"));
    }

    [Fact]
    public void LogIn_with_an_unknown_email_returns_null() =>
        Assert.Null(_accounts.LogIn("nobody-" + Guid.NewGuid().ToString("N") + "@example.com", "Demo123!"));
}
