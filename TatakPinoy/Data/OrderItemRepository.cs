using System.Data;
using Microsoft.Data.SqlClient;

namespace TatakPinoy.Data;

/// <summary>One item of an Order as the order detail shows it, at the price stored at Checkout.</summary>
public sealed record OrderLine(string ProductName, int Quantity, decimal UnitPrice);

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

    /// <summary>The Order's items in the order they were inserted, with each product's current name.</summary>
    public IReadOnlyList<OrderLine> ListForOrder(int orderId)
    {
        using var connection = new SqlConnection(connectionString);
        connection.Open();
        using var command = new SqlCommand("""
            SELECT p.Name, oi.Quantity, oi.UnitPrice
            FROM OrderItems oi JOIN Products p ON p.ProductId = oi.ProductId
            WHERE oi.OrderId = @order
            ORDER BY oi.OrderItemId
            """, connection);
        command.Parameters.Add("@order", SqlDbType.Int).Value = orderId;
        using var r = command.ExecuteReader();
        var lines = new List<OrderLine>();
        while (r.Read())
            lines.Add(new OrderLine(r.GetString(0), r.GetInt32(1), r.GetDecimal(2)));
        return lines;
    }
}
