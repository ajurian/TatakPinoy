using System.Globalization;
using TatakPinoy.Models;
using TatakPinoy.SeedGenerator;

namespace TatakPinoy.Tests.Seed;

public sealed class SqlScriptWriterTests : IDisposable
{
    private readonly string _dir = Directory.CreateTempSubdirectory("tp-sql-").FullName;

    public void Dispose() => Directory.Delete(_dir, recursive: true);

    [Fact]
    public void Apostrophe_and_enye_are_escaped_into_an_n_literal() =>
        Assert.Equal("N'Aling Nena''s Piña'", SqlScriptWriter.Literal("Aling Nena's Piña"));

    [Fact]
    public void Decimals_and_dates_ignore_the_windows_culture()
    {
        var saved = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("de-DE"); // comma decimal separator
            Assert.Equal("29.98", SqlScriptWriter.Literal(29.98m));
            Assert.Equal("'2026-11-20T10:05:00'", SqlScriptWriter.Literal(new DateTime(2026, 11, 20, 10, 5, 0)));
        }
        finally
        {
            CultureInfo.CurrentCulture = saved;
        }
    }

    [Fact]
    public void Other_literals()
    {
        Assert.Equal("NULL", SqlScriptWriter.Literal(null));
        Assert.Equal("0x00FF10", SqlScriptWriter.Literal(new byte[] { 0x00, 0xFF, 0x10 }));
        Assert.Equal("1", SqlScriptWriter.Literal(true));
        Assert.Equal("N'GCash'", SqlScriptWriter.Literal(PaymentMethod.GCash));
    }

    [Fact]
    public void File_starts_with_the_utf8_bom_and_keeps_special_characters()
    {
        var data = new SeedData();
        data.Users.Add(new User { UserId = 1, FullName = "Señora Piña — Admin", Email = "a@tatakpinoy.test",
            PasswordHash = new byte[32], Salt = new byte[16], Phone = "0917", Role = Role.Admin });
        var path = Path.Combine(_dir, "out.sql");

        SqlScriptWriter.WriteFile(path, data, "CREATE TABLE X (Id INT);\nGO\n");

        var bytes = File.ReadAllBytes(path);
        Assert.Equal([0xEF, 0xBB, 0xBF], bytes[..3]);
        Assert.Contains("N'Señora Piña — Admin'", File.ReadAllText(path));
    }

    [Fact]
    public void Script_drops_creates_then_schema_then_rows()
    {
        var data = new SeedData();
        data.Users.Add(new User { UserId = 1, FullName = "A", Email = "a@tatakpinoy.test",
            PasswordHash = new byte[32], Salt = new byte[16], Phone = "0917", Role = Role.Admin });

        var script = SqlScriptWriter.Build(data, "CREATE TABLE Marker (Id INT);\nGO\n");

        var drop = script.IndexOf("DROP DATABASE [TatakPinoy]", StringComparison.Ordinal);
        var create = script.IndexOf("CREATE DATABASE [TatakPinoy]", StringComparison.Ordinal);
        var schema = script.IndexOf("CREATE TABLE Marker", StringComparison.Ordinal);
        var insert = script.IndexOf("INSERT INTO Users", StringComparison.Ordinal);
        Assert.True(drop >= 0 && drop < create && create < schema && schema < insert);
        Assert.Contains("SET IDENTITY_INSERT Users ON;", script);
        Assert.Contains(":on error exit", script);
    }
}
