namespace TatakPinoy.Rules;

/// <summary>A stored password: Users.PasswordHash VARBINARY(32) and Users.Salt VARBINARY(16).</summary>
public sealed record HashedPassword(byte[] Hash, byte[] Salt);
