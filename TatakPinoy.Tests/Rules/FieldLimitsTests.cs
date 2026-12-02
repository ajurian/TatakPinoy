using System.Text.RegularExpressions;
using TatakPinoy.Rules;

namespace TatakPinoy.Tests.Rules;

/// <summary>
/// Each text limit a form enforces must equal its column's NVARCHAR size in database/schema.sql,
/// so a form can't accept more than the database stores.
/// </summary>
public partial class FieldLimitsTests
{
    public static TheoryData<string, int> Limits() => new()
    {
        { "Users.FullName", FieldLimits.FullName },
        { "Users.Email", FieldLimits.Email },
        { "Brands.BrandName", FieldLimits.BrandName },
        { "Brands.OwnerName", FieldLimits.OwnerName },
        { "Brands.Story", FieldLimits.Story },
        { "Brands.DtiBnNo", FieldLimits.DtiBnNo },
        { "Brands.BirCorNo", FieldLimits.BirCorNo },
        { "Brands.StatusReason", FieldLimits.StatusReason },
        { "Products.Name", FieldLimits.ProductName },
        { "Products.Description", FieldLimits.Description },
        { "Products.Materials", FieldLimits.Materials },
        { "Products.MadeIn", FieldLimits.MadeIn },
        { "Orders.ShipAddress", FieldLimits.ShipAddress },
        { "Reviews.Text", FieldLimits.ReviewText },
        { "Reviews.SellerReply", FieldLimits.SellerReply },
        { "Reports.Note", FieldLimits.ReportNote },
    };

    [Theory]
    [MemberData(nameof(Limits))]
    public void Limit_equals_the_column_size(string column, int limit) =>
        Assert.Equal(SchemaColumnSizes()[column], limit);

    [Fact]
    public void Password_limits_are_8_to_128()
    {
        Assert.Equal(8, FieldLimits.PasswordMin);
        Assert.Equal(128, FieldLimits.PasswordMax);
    }

    private static Dictionary<string, int> SchemaColumnSizes()
    {
        var schema = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "schema.sql"));
        var sizes = new Dictionary<string, int>();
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
                sizes[$"{table}.{column.Groups[1].Value}"] = int.Parse(column.Groups[2].Value);
        }
        return sizes;
    }

    [GeneratedRegex(@"^\s*CREATE TABLE (\w+)")]
    private static partial Regex CreateTable();

    [GeneratedRegex(@"^\s+(\w+)\s+NVARCHAR\((\d+)\)")]
    private static partial Regex NVarCharColumn();
}
