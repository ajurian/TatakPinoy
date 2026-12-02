using System.Data;
using Microsoft.Data.SqlClient;
using TatakPinoy.Rules;

namespace TatakPinoy.Data;

/// <summary>What happened when a Buyer sent a Rebrand report.</summary>
public enum SendReportResult
{
    Sent,

    /// <summary>The same Buyer's report on the same product or brand is still Open; nothing was saved.</summary>
    AlreadyOpen,
}

/// <summary>
/// Reads and writes Reports with parameterized SQL (ADR-0002, NFR-04). No Seller form gets one, and no query reads the
/// reporter's email or phone (NFR-05).
/// </summary>
public sealed class ReportRepository(string connectionString)
{
    /// <summary>
    /// Saves a Buyer's report with the trimmed note (FR-28), unless their report on the same target is still Open: the
    /// same product, or the same brand with no product. It deliberately skips ProductRepository.ListedCondition, so a
    /// Seller can't dodge a report by hiding the product while the dialog is open. A note the form's check
    /// refuses throws <see cref="ArgumentException"/>, and a product that isn't the brand's throws
    /// <see cref="InvalidOperationException"/>, since the dialog never sends either.
    /// </summary>
    public SendReportResult Send(int reporterUserId, int brandId, int? productId, string note, DateTime now)
    {
        if (ReportRules.CheckNote(note) is { } problem)
            throw new ArgumentException(problem, nameof(note));

        using var connection = Open();
        using var command = new SqlCommand("""
            INSERT INTO Reports (ReporterUserId, BrandId, ProductId, Note, Status, CreatedAt)
            SELECT @reporter, @brand, @product, @note, N'Open', @now
            WHERE (@product IS NULL OR EXISTS (SELECT 1 FROM Products WHERE ProductId = @product AND BrandId = @brand))
              AND NOT EXISTS (SELECT 1 FROM Reports
                              WHERE ReporterUserId = @reporter AND BrandId = @brand AND Status = N'Open'
                                AND (ProductId = @product OR (ProductId IS NULL AND @product IS NULL)))
            """, connection);
        command.Parameters.Add("@reporter", SqlDbType.Int).Value = reporterUserId;
        command.Parameters.Add("@brand", SqlDbType.Int).Value = brandId;
        command.Parameters.Add("@product", SqlDbType.Int).Value = (object?)productId ?? DBNull.Value;
        command.Parameters.Add("@note", SqlDbType.NVarChar).Value = note.Trim();
        command.Parameters.Add("@now", SqlDbType.DateTime2).Value = now;
        if (command.ExecuteNonQuery() == 1)
            return SendReportResult.Sent;
        if (productId is null)
            return SendReportResult.AlreadyOpen;

        using var check = new SqlCommand(
            "SELECT COUNT(*) FROM Products WHERE ProductId = @product AND BrandId = @brand", connection);
        check.Parameters.Add("@product", SqlDbType.Int).Value = productId;
        check.Parameters.Add("@brand", SqlDbType.Int).Value = brandId;
        return (int)check.ExecuteScalar() == 1
            ? SendReportResult.AlreadyOpen
            : throw new InvalidOperationException($"Product {productId} isn't a product of brand {brandId}.");
    }

    private SqlConnection Open()
    {
        var connection = new SqlConnection(connectionString);
        connection.Open();
        return connection;
    }
}
