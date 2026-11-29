using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace TatakPinoy.Data;

/// <summary>
/// The app's one config file, appsettings.json beside the exe (NFR-02). It holds the only
/// connection string; tests derive theirs with <see cref="ForDatabase"/> (ADR-0005).
/// </summary>
public sealed class AppConfig
{
    public const string FileName = "appsettings.json";
    private const string Key = "TatakPinoy";

    public string ConnectionString { get; }

    private AppConfig(string connectionString) => ConnectionString = connectionString;

    /// <summary>
    /// Reads appsettings.json from <paramref name="directory"/>. Throws <see cref="InvalidOperationException"/>
    /// naming the file when it is missing, unreadable or has no connection string.
    /// </summary>
    public static AppConfig Load(string directory)
    {
        var path = Path.Combine(directory, FileName);
        if (!File.Exists(path))
            throw new InvalidOperationException($"The config file {FileName} is missing. Expected it at {path}.");

        string? value = null;
        try
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(path));
            if (doc.RootElement.ValueKind == JsonValueKind.Object
                && doc.RootElement.TryGetProperty("ConnectionStrings", out var strings)
                && strings.ValueKind == JsonValueKind.Object
                && strings.TryGetProperty(Key, out var entry)
                && entry.ValueKind == JsonValueKind.String)
            {
                value = entry.GetString();
            }
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
        {
            throw new InvalidOperationException($"The config file {FileName} can't be read: {ex.Message}", ex);
        }

        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidOperationException($"The config file {FileName} has no ConnectionStrings:{Key} value.");

        // A typo such as "Sever=" or "Connect Timeout=abc" would otherwise throw later, outside the
        // startup check, and crash the app instead of showing this message.
        try
        {
            _ = new SqlConnectionStringBuilder(value);
        }
        catch (Exception ex) when (ex is ArgumentException or FormatException or KeyNotFoundException)
        {
            throw new InvalidOperationException(
                $"The connection string in {FileName} is not valid: {ex.Message}", ex);
        }

        return new AppConfig(value);
    }

    /// <summary>The same connection string with only the database name replaced.</summary>
    public string ForDatabase(string databaseName) =>
        new SqlConnectionStringBuilder(ConnectionString) { InitialCatalog = databaseName }.ConnectionString;
}
