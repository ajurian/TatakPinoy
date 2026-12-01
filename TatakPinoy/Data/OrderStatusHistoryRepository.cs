using System.Data;
using Microsoft.Data.SqlClient;
using TatakPinoy.Models;

namespace TatakPinoy.Data;

/// <summary>Reads and writes OrderStatusHistory with parameterized SQL (ADR-0002, NFR-04). One row per status change.</summary>
public sealed class OrderStatusHistoryRepository(string connectionString)
{
    /// <summary>Records <paramref name="status"/> at <paramref name="changedAt"/> inside the caller's transaction.</summary>
    public static void Insert(SqlConnection connection, SqlTransaction transaction, int orderId, OrderStatus status,
                              DateTime changedAt)
    {
        using var command = new SqlCommand("""
            INSERT INTO OrderStatusHistory (OrderId, Status, ChangedAt) VALUES (@order, @status, @changedAt)
            """, connection, transaction);
        command.Parameters.Add("@order", SqlDbType.Int).Value = orderId;
        command.Parameters.Add("@status", SqlDbType.NVarChar).Value = status.ToString();
        command.Parameters.Add("@changedAt", SqlDbType.DateTime2).Value = changedAt;
        command.ExecuteNonQuery();
    }

    /// <summary>The Order's history, oldest first (FR-21).</summary>
    public IReadOnlyList<OrderStatusHistoryEntry> ListForOrder(int orderId)
    {
        using var connection = new SqlConnection(connectionString);
        connection.Open();
        using var command = new SqlCommand("""
            SELECT HistoryId, OrderId, Status, ChangedAt FROM OrderStatusHistory
            WHERE OrderId = @order
            ORDER BY ChangedAt, HistoryId
            """, connection);
        command.Parameters.Add("@order", SqlDbType.Int).Value = orderId;
        using var r = command.ExecuteReader();
        var history = new List<OrderStatusHistoryEntry>();
        while (r.Read())
        {
            history.Add(new OrderStatusHistoryEntry
            {
                HistoryId = r.GetInt32(0),
                OrderId = r.GetInt32(1),
                Status = Enum.Parse<OrderStatus>(r.GetString(2)),
                ChangedAt = r.GetDateTime(3),
            });
        }
        return history;
    }
}
