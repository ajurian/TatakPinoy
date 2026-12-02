using System.Data;
using Microsoft.Data.SqlClient;
using TatakPinoy.Models;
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
/// A report as the Admin's Reports tab shows it (FR-29), with the reporter's full name only (NFR-05). Product is null
/// for a brand report. BrandReason is the brand's latest reason.
/// </summary>
public sealed record ReportListItem(int ReportId, ReportStatus Status, AdminAction? Action, string Note,
                                    DateTime CreatedAt, DateTime? ResolvedAt, string ReporterName,
                                    int BrandId, string BrandName, BrandStatus BrandStatus, string? BrandReason,
                                    ReportedProduct? Product);

/// <summary>What ReportService needs of a report it has locked. ProductId is null for a brand report.</summary>
public sealed record ReportForResolve(ReportStatus Status, int BrandId, int? ProductId);

/// <summary>The product a product report is about, with the flags its catalog state depends on.</summary>
public sealed record ReportedProduct(int ProductId, string Code, string Name, OriginTag Tag, string MadeIn,
                                     bool IsHidden, bool IsSuspended);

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
        using var command = new SqlCommand($"""
            INSERT INTO Reports (ReporterUserId, BrandId, ProductId, Note, Status, CreatedAt)
            SELECT @reporter, @brand, @product, @note, N'{nameof(ReportStatus.Open)}', @now
            WHERE (@product IS NULL OR EXISTS (SELECT 1 FROM Products WHERE ProductId = @product AND BrandId = @brand))
              AND NOT EXISTS (SELECT 1 FROM Reports
                              WHERE ReporterUserId = @reporter AND BrandId = @brand AND Status = N'{nameof(ReportStatus.Open)}'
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

    /// <summary>Every report: Open ones oldest first, then resolved ones latest resolved first (FR-29).</summary>
    public IReadOnlyList<ReportListItem> ListAll()
    {
        using var connection = Open();
        using var command = new SqlCommand($"""
            SELECT r.ReportId, r.Status, r.AdminAction, r.Note, r.CreatedAt, r.ResolvedAt, u.FullName,
                   b.BrandId, b.BrandName, b.Status, b.StatusReason,
                   p.ProductId, p.ProductCode, p.Name, p.OriginTag, p.MadeIn, p.IsHidden, p.IsSuspended
            FROM Reports r
            JOIN Users u ON u.UserId = r.ReporterUserId
            JOIN Brands b ON b.BrandId = r.BrandId
            LEFT JOIN Products p ON p.ProductId = r.ProductId
            ORDER BY CASE WHEN r.Status = N'{nameof(ReportStatus.Open)}' THEN 0 ELSE 1 END,
                     CASE WHEN r.Status = N'{nameof(ReportStatus.Open)}' THEN r.CreatedAt END,
                     r.ResolvedAt DESC, r.ReportId
            """, connection);
        using var reader = command.ExecuteReader();
        var reports = new List<ReportListItem>();
        while (reader.Read())
            reports.Add(Read(reader));
        return reports;
    }

    private static ReportListItem Read(SqlDataReader r) => new(
        r.GetInt32(0), Enum.Parse<ReportStatus>(r.GetString(1)),
        r.IsDBNull(2) ? null : Enum.Parse<AdminAction>(r.GetString(2)), r.GetString(3), r.GetDateTime(4),
        r.IsDBNull(5) ? null : r.GetDateTime(5), r.GetString(6), r.GetInt32(7), r.GetString(8),
        Enum.Parse<BrandStatus>(r.GetString(9)), r.IsDBNull(10) ? null : r.GetString(10),
        r.IsDBNull(11)
            ? null
            : new ReportedProduct(r.GetInt32(11), r.GetString(12), r.GetString(13), OriginTagText.Parse(r.GetString(14)),
                r.GetString(15), r.GetBoolean(16), r.GetBoolean(17)));

    // --- Resolving: inside ReportService's transaction (ADR-0002) ---

    /// <summary>
    /// The report, locked until the transaction ends. An unknown id throws <see cref="InvalidOperationException"/>:
    /// reports are never deleted, so it can only be a bug.
    /// </summary>
    public static ReportForResolve ReadForResolve(SqlConnection connection, SqlTransaction transaction, int reportId)
    {
        using var command = new SqlCommand(
            "SELECT Status, BrandId, ProductId FROM Reports WITH (UPDLOCK, ROWLOCK) WHERE ReportId = @id",
            connection, transaction);
        command.Parameters.Add("@id", SqlDbType.Int).Value = reportId;
        using var r = command.ExecuteReader();
        if (!r.Read())
            throw new InvalidOperationException($"There is no report {reportId}.");
        return new ReportForResolve(Enum.Parse<ReportStatus>(r.GetString(0)), r.GetInt32(1),
            r.IsDBNull(2) ? null : r.GetInt32(2));
    }

    /// <summary>Sets this one report to Dismissed with no action.</summary>
    public static void Dismiss(SqlConnection connection, SqlTransaction transaction, int reportId, DateTime now)
    {
        using var command = new SqlCommand($"""
            UPDATE Reports SET Status = N'{nameof(ReportStatus.Dismissed)}', ResolvedAt = @now
            WHERE ReportId = @id AND Status = N'{nameof(ReportStatus.Open)}'
            """, connection, transaction);
        command.Parameters.Add("@id", SqlDbType.Int).Value = reportId;
        command.Parameters.Add("@now", SqlDbType.DateTime2).Value = now;
        command.ExecuteNonQuery();
    }

    /// <summary>Sets every Open report on the product to Actioned with the action; returns how many.</summary>
    public static int ResolveForProduct(SqlConnection connection, SqlTransaction transaction, int productId,
                                        AdminAction action, DateTime now) =>
        SetActioned(connection, transaction, "ProductId = @target", productId, action, now);

    /// <summary>
    /// Sets every Open report on the brand or any of its products to Actioned with the action; returns how many.
    /// Product reports carry their BrandId too, so this needs no join.
    /// </summary>
    public static int ResolveForBrand(SqlConnection connection, SqlTransaction transaction, int brandId,
                                      AdminAction action, DateTime now) =>
        SetActioned(connection, transaction, "BrandId = @target", brandId, action, now);

    private static int SetActioned(SqlConnection connection, SqlTransaction transaction, string target, int targetId,
                                   AdminAction action, DateTime now)
    {
        using var command = new SqlCommand($"""
            UPDATE Reports SET Status = N'{nameof(ReportStatus.Actioned)}', AdminAction = @action, ResolvedAt = @now
            WHERE {target} AND Status = N'{nameof(ReportStatus.Open)}'
            """, connection, transaction);
        command.Parameters.Add("@target", SqlDbType.Int).Value = targetId;
        command.Parameters.Add("@action", SqlDbType.NVarChar).Value = action.ToString();
        command.Parameters.Add("@now", SqlDbType.DateTime2).Value = now;
        return command.ExecuteNonQuery();
    }

    private SqlConnection Open()
    {
        var connection = new SqlConnection(connectionString);
        connection.Open();
        return connection;
    }
}
