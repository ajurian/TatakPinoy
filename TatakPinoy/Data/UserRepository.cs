using System.Data;
using Microsoft.Data.SqlClient;
using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.Data;

/// <summary>
/// Reads and writes Users with parameterized SQL (ADR-0002, NFR-04). Emails are trimmed here; the
/// database's case-insensitive collation makes every match and the unique email ignore case.
/// </summary>
public sealed class UserRepository(string connectionString)
{
    private const string Columns = "UserId, FullName, Email, PasswordHash, Salt, Phone, Role, CreatedAt";

    /// <summary>The account with this email, ignoring case and surrounding spaces, or null.</summary>
    public User? FindByEmail(string email)
    {
        using var connection = Open();
        using var command = new SqlCommand($"SELECT {Columns} FROM Users WHERE Email = @email", connection);
        AddEmail(command, email);
        using var reader = command.ExecuteReader();
        return reader.Read() ? Read(reader) : null;
    }

    /// <summary>Whether any account has this email, ignoring case and surrounding spaces.</summary>
    public bool EmailExists(string email)
    {
        using var connection = Open();
        using var command = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Email = @email", connection);
        AddEmail(command, email);
        return (int)command.ExecuteScalar() > 0;
    }

    /// <summary>
    /// Inserts an account and returns its UserId, or null when another account already has the
    /// email (the unique constraint refused it).
    /// </summary>
    public int? Insert(string fullName, string email, string phone, Role role, HashedPassword password,
                       DateTime createdAt)
    {
        using var connection = Open();
        using var command = new SqlCommand("""
            INSERT INTO Users (FullName, Email, PasswordHash, Salt, Phone, Role, CreatedAt)
            OUTPUT INSERTED.UserId
            VALUES (@fullName, @email, @hash, @salt, @phone, @role, @createdAt)
            """, connection);
        command.Parameters.Add("@fullName", SqlDbType.NVarChar, FieldLimits.FullName).Value = fullName;
        AddEmail(command, email);
        command.Parameters.Add("@hash", SqlDbType.VarBinary, 32).Value = password.Hash;
        command.Parameters.Add("@salt", SqlDbType.VarBinary, 16).Value = password.Salt;
        command.Parameters.Add("@phone", SqlDbType.NVarChar, 20).Value = phone;
        command.Parameters.Add("@role", SqlDbType.NVarChar, 10).Value = role.ToString();
        command.Parameters.Add("@createdAt", SqlDbType.DateTime2).Value = createdAt;

        try
        {
            return (int)command.ExecuteScalar();
        }
        catch (SqlException ex) when (SqlErrors.IsUniqueViolation(ex))
        {
            return null;
        }
    }

    private SqlConnection Open()
    {
        var connection = new SqlConnection(connectionString);
        connection.Open();
        return connection;
    }

    private static void AddEmail(SqlCommand command, string email) =>
        command.Parameters.Add("@email", SqlDbType.NVarChar, FieldLimits.Email).Value = email.Trim();

    private static User Read(SqlDataReader r) => new()
    {
        UserId = r.GetInt32(0),
        FullName = r.GetString(1),
        Email = r.GetString(2),
        PasswordHash = (byte[])r[3],
        Salt = (byte[])r[4],
        Phone = r.GetString(5),
        Role = Enum.Parse<Role>(r.GetString(6)),
        CreatedAt = r.GetDateTime(7),
    };
}
