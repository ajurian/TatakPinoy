using System.Data;
using Microsoft.Data.SqlClient;

namespace TatakPinoy.Data;

/// <summary>
/// One item of an Order as the order detail shows it, at the price stored at Checkout. My Orders also uses
/// its ids, image and Reviewed flag for the Review column and the ReviewForm (FR-23).
/// </summary>
public sealed record OrderLine(int OrderItemId, int ProductId, string ProductName, string ImagePath, int Quantity,
                               decimal UnitPrice, bool Reviewed);

/// <summary>Reads and writes OrderItems with parameterized SQL (ADR-0002, NFR-04).</summary>
public sealed class OrderItemRepository(string connectionString)
{
    /// <summary>Inserts one item inside the caller's transaction, at <paramref name="unitPrice"/> (the price at Checkout).</summary>
    public static void Insert(SqlConnection connection, SqlTransaction transaction, int orderId, int productId,
                              int quantity, decimal unitPrice)
    {
        using var command = new SqlCommand("""
            INSERT INTO OrderItems (OrderId, ProductId, Quantity, UnitPrice) VALUES (@order, @product, @quantity, @price)
            """, connection, transaction);
        command.Parameters.Add("@order", SqlDbType.Int).Value = orderId;
        command.Parameters.Add("@product", SqlDbType.Int).Value = productId;
        command.Parameters.Add("@quantity", SqlDbType.Int).Value = quantity;
        OrderRepository.AddMoney(command, "@price", unitPrice);
        command.ExecuteNonQuery();
    }

    /// <summary>
    /// The Order's items in the order they were inserted, with each product's current name and image, and
    /// whether the item already has its review.
    /// </summary>
    public IReadOnlyList<OrderLine> ListForOrder(int orderId)
    {
        using var connection = new SqlConnection(connectionString);
        connection.Open();
        using var command = new SqlCommand("""
            SELECT oi.OrderItemId, oi.ProductId, p.Name, p.ImagePath, oi.Quantity, oi.UnitPrice,
                   CAST(CASE WHEN EXISTS (SELECT 1 FROM Reviews r WHERE r.OrderItemId = oi.OrderItemId)
                             THEN 1 ELSE 0 END AS BIT)
            FROM OrderItems oi JOIN Products p ON p.ProductId = oi.ProductId
            WHERE oi.OrderId = @order
            ORDER BY oi.OrderItemId
            """, connection);
        command.Parameters.Add("@order", SqlDbType.Int).Value = orderId;
        using var r = command.ExecuteReader();
        var lines = new List<OrderLine>();
        while (r.Read())
            lines.Add(new OrderLine(r.GetInt32(0), r.GetInt32(1), r.GetString(2), r.GetString(3), r.GetInt32(4),
                r.GetDecimal(5), r.GetBoolean(6)));
        return lines;
    }
}
