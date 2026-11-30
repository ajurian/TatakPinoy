using System.Security.Cryptography;
using TatakPinoy.Data;
using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.Tests.Data;

[Collection("Database")]
public sealed class UserRepositoryTests(DatabaseFixture db)
{
    private readonly UserRepository _users = new(db.ConnectionString);

    private static readonly DateTime CreatedAt = new(2026, 11, 30, 9, 15, 0);

    // Random bytes of the stored sizes: these tests check storage, not PBKDF2.
    private static HashedPassword AnyPassword() =>
        new(RandomNumberGenerator.GetBytes(32), RandomNumberGenerator.GetBytes(16));

    private static string UniqueEmail() => $"user-{Guid.NewGuid():N}@example.com";

    [Fact]
    public void Insert_returns_the_new_id_and_stores_every_field()
    {
        var email = UniqueEmail();
        var password = AnyPassword();

        var id = _users.Insert("Ana Cruz", email, "09171234567", Role.Seller, password, CreatedAt);

        Assert.NotNull(id);
        var user = _users.FindByEmail(email)!;
        Assert.Equal(id, user.UserId);
        Assert.Equal("Ana Cruz", user.FullName);
        Assert.Equal(email, user.Email);
        Assert.Equal("09171234567", user.Phone);
        Assert.Equal(Role.Seller, user.Role);
        Assert.Equal(password.Hash, user.PasswordHash);
        Assert.Equal(password.Salt, user.Salt);
        Assert.Equal(32, user.PasswordHash.Length);
        Assert.Equal(16, user.Salt.Length);
        Assert.Equal(CreatedAt, user.CreatedAt);
    }

    [Fact]
    public void Insert_with_the_same_email_in_other_case_returns_null()
    {
        var email = UniqueEmail();
        _users.Insert("Ana Cruz", email, "09171234567", Role.Buyer, AnyPassword(), CreatedAt);

        var second = _users.Insert("Ana Again", email.ToUpperInvariant(), "09171234568", Role.Seller,
            AnyPassword(), CreatedAt);

        Assert.Null(second);
        Assert.Equal("Ana Cruz", _users.FindByEmail(email)!.FullName);
    }

    [Fact]
    public void FindByEmail_ignores_case_and_surrounding_spaces()
    {
        var email = UniqueEmail();
        var id = _users.Insert("Ana Cruz", email, "09171234567", Role.Buyer, AnyPassword(), CreatedAt);

        Assert.Equal(id, _users.FindByEmail("  " + email.ToUpperInvariant() + " ")?.UserId);
    }

    [Fact]
    public void FindByEmail_returns_null_for_an_unknown_email() =>
        Assert.Null(_users.FindByEmail(UniqueEmail()));

    [Fact]
    public void EmailExists_says_whether_an_account_has_the_email()
    {
        var email = UniqueEmail();
        _users.Insert("Ana Cruz", email, "09171234567", Role.Buyer, AnyPassword(), CreatedAt);

        Assert.True(_users.EmailExists(" " + email.ToUpperInvariant()));
        Assert.False(_users.EmailExists(UniqueEmail()));
    }
}
