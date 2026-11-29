using TatakPinoy.SeedGenerator;

namespace TatakPinoy.Tests.Seed;

public class CsvReaderTests
{
    private static CsvTable Read(string text, params string[] headers) => CsvReader.Parse("test.csv", text, headers);

    [Fact]
    public void Reads_plain_rows_by_header_name()
    {
        var table = Read("A,B\n1,2\n3,4\n", "A", "B");

        Assert.Equal(2, table.Rows.Count);
        Assert.Equal("2", table.Rows[0]["B"]);
        Assert.Equal("3", table.Rows[1]["A"]);
    }

    [Fact]
    public void Row_numbers_count_the_header_as_row_1()
    {
        var table = Read("A\nx\ny\n", "A");

        Assert.Equal([2, 3], table.Rows.Select(r => r.RowNumber));
    }

    [Fact]
    public void Quoted_field_may_hold_commas_doubled_quotes_and_newlines()
    {
        var table = Read("Name,Story\r\n\"Habi, Co.\",\"She said \"\"salamat\"\"\nand smiled\"\r\n", "Name", "Story");

        Assert.Equal("Habi, Co.", table.Rows[0]["Name"]);
        Assert.Equal("She said \"salamat\"\nand smiled", table.Rows[0]["Story"]);
    }

    [Fact]
    public void Utf8_text_and_bom_are_handled()
    {
        var table = Read("﻿Name\nPiña — Aklan\n", "Name");

        Assert.Equal("Piña — Aklan", table.Rows[0]["Name"]);
    }

    [Fact]
    public void Fields_are_trimmed_and_blank_lines_skipped()
    {
        var table = Read("A,B\n  x , y \n\n", "A", "B");

        Assert.Single(table.Rows);
        Assert.Equal("x", table.Rows[0]["A"]);
        Assert.Equal("y", table.Rows[0]["B"]);
    }

    [Fact]
    public void Header_order_does_not_matter()
    {
        var table = Read("B,A\n2,1\n", "A", "B");

        Assert.Equal("1", table.Rows[0]["A"]);
    }

    [Fact]
    public void Unknown_header_is_an_error()
    {
        var ex = Assert.Throws<CsvFormatException>(() => Read("A,Extra\n1,2\n", "A"));

        Assert.Contains("test.csv", ex.Message);
        Assert.Contains("Extra", ex.Message);
    }

    [Fact]
    public void Missing_header_is_an_error()
    {
        var ex = Assert.Throws<CsvFormatException>(() => Read("A\n1\n", "A", "B"));

        Assert.Contains("B", ex.Message);
    }

    [Fact]
    public void Wrong_field_count_names_the_row()
    {
        var ex = Assert.Throws<CsvFormatException>(() => Read("A,B\n1,2\n3\n", "A", "B"));

        Assert.Contains("row 3", ex.Message);
    }

    [Fact]
    public void Unterminated_quote_is_an_error() =>
        Assert.Throws<CsvFormatException>(() => Read("A\n\"open\n", "A"));
}
