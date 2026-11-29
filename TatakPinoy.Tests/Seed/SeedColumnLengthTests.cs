using System.Text.RegularExpressions;
using TatakPinoy.SeedGenerator;

namespace TatakPinoy.Tests.Seed;

/// <summary>
/// The generator's text-length limits must match database/schema.sql exactly, so a value that would
/// be truncated at insert time is caught before any script is written (demo-seed spec).
/// </summary>
public partial class SeedColumnLengthTests
{
    [Fact]
    public void Max_lengths_match_every_nvarchar_column_in_the_schema()
    {
        var schema = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "schema.sql"));
        var fromSchema = new Dictionary<string, int>();
        string? table = null;
        foreach (var line in schema.Split('\n'))
        {
            var create = CreateTable().Match(line);
            if (create.Success)
            {
                table = create.Groups[1].Value;
                continue;
            }
            var column = NVarCharColumn().Match(line);
            if (table is not null && column.Success)
                fromSchema[$"{table}.{column.Groups[1].Value}"] = int.Parse(column.Groups[2].Value);
        }

        Assert.NotEmpty(fromSchema);
        Assert.Equal(fromSchema.OrderBy(p => p.Key), SeedBuilder.MaxLengths.OrderBy(p => p.Key));
    }

    [GeneratedRegex(@"^\s*CREATE TABLE (\w+)")]
    private static partial Regex CreateTable();

    [GeneratedRegex(@"^\s+(\w+)\s+NVARCHAR\((\d+)\)")]
    private static partial Regex NVarCharColumn();
}
