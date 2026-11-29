using TatakPinoy.Rules;

namespace TatakPinoy.Tests.Rules;

/// <summary>Each hash costs about 0.25 s (600,000 iterations), so this file keeps to four (ADR-0006).</summary>
public class PasswordHasherTests
{
    [Fact]
    public void Right_password_verifies_and_wrong_case_does_not()
    {
        var stored = PasswordHasher.Hash("Demo123!");

        Assert.True(PasswordHasher.Verify("Demo123!", stored));
        Assert.False(PasswordHasher.Verify("demo123!", stored));
    }

    [Fact]
    public void Hash_is_32_bytes_and_salt_is_16()
    {
        var stored = PasswordHasher.Hash("Demo123!");

        Assert.Equal(32, stored.Hash.Length);
        Assert.Equal(16, stored.Salt.Length);
    }

    [Fact]
    public void Same_password_gets_a_different_salt_and_hash()
    {
        var first = PasswordHasher.Hash("Demo123!");
        var second = PasswordHasher.Hash("Demo123!");

        Assert.NotEqual(first.Salt, second.Salt);
        Assert.NotEqual(first.Hash, second.Hash);
    }

    [Fact]
    public void Wrong_length_stored_hash_does_not_verify() =>
        Assert.False(PasswordHasher.Verify("Demo123!", new HashedPassword(new byte[31], new byte[16])));
}
