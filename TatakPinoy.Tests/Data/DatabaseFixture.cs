using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using TatakPinoy.Data;

namespace TatakPinoy.Tests.Data;

/// <summary>
/// Rebuilds TatakPinoy_Test from schema.sql once per test run, with no seed rows (ADR-0005).
/// Every integration test class joins the "Database" collection to share it. It never touches
/// the demo database TatakPinoy.
/// </summary>
public sealed partial class DatabaseFixture
{
    public const string DatabaseName = "TatakPinoy_Test";

    public string ConnectionString { get; }

    public DatabaseFixture()
    {
        var config = AppConfig.Load(AppContext.BaseDirectory);
        ConnectionString = config.ForDatabase(DatabaseName);

        using (var master = new SqlConnection(config.ForDatabase("master")))
        {
            master.Open();
            Execute(master, $"""
                IF DB_ID(N'{DatabaseName}') IS NOT NULL
                BEGIN
                    ALTER DATABASE [{DatabaseName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
                    DROP DATABASE [{DatabaseName}];
                END
                CREATE DATABASE [{DatabaseName}];
                """);
        }

        // A freshly created database can refuse logins for a moment; clear pooled connections first.
        SqlConnection.ClearAllPools();

        using var db = Open();
        var schema = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "schema.sql"));
        foreach (var batch in GoSeparator().Split(schema).Where(b => !string.IsNullOrWhiteSpace(b)))
            Execute(db, batch);
    }

    public SqlConnection Open()
    {
        var connection = new SqlConnection(ConnectionString);
        connection.Open();
        return connection;
    }

    private static void Execute(SqlConnection connection, string sql)
    {
        using var command = new SqlCommand(sql, connection);
        command.ExecuteNonQuery();
    }

    // A line holding only GO (any case) ends a batch, as in sqlcmd.
    [GeneratedRegex(@"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase)]
    private static partial Regex GoSeparator();
}

[CollectionDefinition("Database")]
public sealed class DatabaseCollection : ICollectionFixture<DatabaseFixture>;
