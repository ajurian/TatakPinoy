using System.Text;

namespace TatakPinoy.SeedGenerator;

/// <summary>A CSV file whose structure (quoting, field counts, headers) is broken.</summary>
public sealed class CsvFormatException(string message) : Exception(message);

/// <summary>One data row. Its number counts the header as row 1, as a spreadsheet shows it.</summary>
public sealed class CsvRow(string fileName, int rowNumber, IReadOnlyDictionary<string, string> fields)
{
    public string FileName { get; } = fileName;
    public int RowNumber { get; } = rowNumber;
    public string this[string column] => fields[column];
}

public sealed class CsvTable(string fileName, IReadOnlyList<CsvRow> rows)
{
    public string FileName { get; } = fileName;
    public IReadOnlyList<CsvRow> Rows { get; } = rows;
}

/// <summary>
/// A small RFC 4180 reader for the seed content: quoted fields may hold commas, doubled quotes and
/// newlines. Fields are trimmed and blank lines skipped. The header must hold exactly the expected
/// column names, in any order.
/// </summary>
public static class CsvReader
{
    public static CsvTable Parse(string fileName, string text, IReadOnlyList<string> headers)
    {
        if (text.Length > 0 && text[0] == '﻿')
            text = text[1..];

        var records = SplitRecords(fileName, text);
        if (records.Count == 0)
            throw new CsvFormatException($"{fileName} is empty; it needs a header row.");

        var header = records[0].Fields;
        var unknown = header.Where(h => !headers.Contains(h, StringComparer.Ordinal)).ToList();
        var missing = headers.Where(h => !header.Contains(h, StringComparer.Ordinal)).ToList();
        var duplicate = header.GroupBy(h => h).Where(g => g.Count() > 1).Select(g => g.Key).ToList();
        if (unknown.Count > 0 || missing.Count > 0 || duplicate.Count > 0)
        {
            var problems = new List<string>();
            if (unknown.Count > 0) problems.Add($"unknown column(s) {string.Join(", ", unknown)}");
            if (missing.Count > 0) problems.Add($"missing column(s) {string.Join(", ", missing)}");
            if (duplicate.Count > 0) problems.Add($"repeated column(s) {string.Join(", ", duplicate)}");
            throw new CsvFormatException($"{fileName} header: {string.Join("; ", problems)}. Expected: {string.Join(", ", headers)}.");
        }

        var rows = new List<CsvRow>();
        foreach (var record in records.Skip(1))
        {
            if (record.Fields.Count == 1 && record.Fields[0].Length == 0)
                continue; // blank line
            if (record.Fields.Count != header.Count)
                throw new CsvFormatException(
                    $"{fileName} row {record.RowNumber}: has {record.Fields.Count} fields but the header has {header.Count}.");

            var fields = new Dictionary<string, string>(StringComparer.Ordinal);
            for (var i = 0; i < header.Count; i++)
                fields[header[i]] = record.Fields[i];
            rows.Add(new CsvRow(fileName, record.RowNumber, fields));
        }

        return new CsvTable(fileName, rows);
    }

    private sealed record Record(int RowNumber, List<string> Fields);

    private static List<Record> SplitRecords(string fileName, string text)
    {
        var records = new List<Record>();
        var fields = new List<string>();
        var field = new StringBuilder();
        var inQuotes = false;
        var any = false;
        var row = 1;

        void EndField()
        {
            fields.Add(field.ToString().Trim());
            field.Clear();
        }

        void EndRecord()
        {
            EndField();
            records.Add(new Record(row++, fields));
            fields = [];
            any = false;
        }

        for (var i = 0; i < text.Length; i++)
        {
            var c = text[i];
            if (inQuotes)
            {
                if (c == '"')
                {
                    if (i + 1 < text.Length && text[i + 1] == '"')
                    {
                        field.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = false;
                    }
                }
                else
                {
                    field.Append(c);
                }
                continue;
            }

            switch (c)
            {
                case '"':
                    inQuotes = true;
                    any = true;
                    break;
                case ',':
                    EndField();
                    any = true;
                    break;
                case '\r':
                    break;
                case '\n':
                    EndRecord();
                    break;
                default:
                    field.Append(c);
                    any = true;
                    break;
            }
        }

        if (inQuotes)
            throw new CsvFormatException($"{fileName} row {row}: a quoted field is never closed.");
        if (any || field.Length > 0)
            EndRecord();

        return records;
    }
}
