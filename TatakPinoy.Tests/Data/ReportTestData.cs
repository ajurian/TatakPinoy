using Microsoft.Data.SqlClient;
using TatakPinoy.Models;

namespace TatakPinoy.Tests.Data;

/// <summary>Arranges and reads Reports rows in TatakPinoy_Test for the report tests.</summary>
internal static class ReportTestData
{
    /// <summary>Inserts a report directly, whatever its status; returns the ReportId.</summary>
    public static int NewReport(string connectionString, int reporter, int brandId, int? productId = null,
                                DateTime? createdAt = null, ReportStatus status = ReportStatus.Open,
                                AdminAction? action = null, DateTime? resolvedAt = null, string note = "Looks imported.") =>
        ProductTestData.Scalar<int>(connectionString, """
            INSERT INTO Reports (ReporterUserId, BrandId, ProductId, Note, Status, AdminAction, CreatedAt, ResolvedAt)
            OUTPUT INSERTED.ReportId
            VALUES (@reporter, @brand, @product, @note, @status, @action, @created, @resolved)
            """,
            ("@reporter", reporter), ("@brand", brandId), ("@product", (object?)productId ?? DBNull.Value),
            ("@note", note), ("@status", status.ToString()), ("@action", (object?)action?.ToString() ?? DBNull.Value),
            ("@created", createdAt ?? ProductTestData.Created), ("@resolved", (object?)resolvedAt ?? DBNull.Value));

    /// <summary>The Brand's Reports rows, on it or on its products, in the order they were added.</summary>
    public static List<Report> ReportsOf(string connectionString, int brandId)
    {
        using var connection = new SqlConnection(connectionString);
        connection.Open();
        using var command = new SqlCommand("""
            SELECT ReportId, ReporterUserId, BrandId, ProductId, Note, Status, AdminAction, CreatedAt, ResolvedAt
            FROM Reports WHERE BrandId = @brand ORDER BY ReportId
            """, connection);
        command.Parameters.AddWithValue("@brand", brandId);
        using var r = command.ExecuteReader();
        var reports = new List<Report>();
        while (r.Read())
            reports.Add(new Report
            {
                ReportId = r.GetInt32(0),
                ReporterUserId = r.GetInt32(1),
                BrandId = r.GetInt32(2),
                ProductId = r.IsDBNull(3) ? null : r.GetInt32(3),
                Note = r.GetString(4),
                Status = Enum.Parse<ReportStatus>(r.GetString(5)),
                AdminAction = r.IsDBNull(6) ? null : Enum.Parse<AdminAction>(r.GetString(6)),
                CreatedAt = r.GetDateTime(7),
                ResolvedAt = r.IsDBNull(8) ? null : r.GetDateTime(8),
            });
        return reports;
    }
}
