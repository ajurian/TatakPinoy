using Microsoft.Data.SqlClient;

namespace TatakPinoy.Data;

/// <summary>SQL Server error numbers the repositories turn into expected outcomes.</summary>
internal static class SqlErrors
{
    private const int UniqueConstraint = 2627;
    private const int UniqueIndex = 2601;

    /// <summary>A UNIQUE constraint or unique index refused the row.</summary>
    public static bool IsUniqueViolation(SqlException ex) =>
        ex.Errors.Cast<SqlError>().Any(e => e.Number is UniqueConstraint or UniqueIndex);
}
