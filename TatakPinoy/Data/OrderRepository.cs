using System.Data;
using Microsoft.Data.SqlClient;
using TatakPinoy.Models;

namespace TatakPinoy.Data;

/// <summary>
/// One Order as My Orders and the Seller's Orders tab list it, with the ship-to and money for the detail.
/// BuyerName is the buyer's full name on the Seller side and "" on the Buyer side. It has no email or phone
/// field, so neither can reach the Seller (NFR-05).
/// </summary>
public sealed record OrderListItem(int OrderId, int BrandId, string BrandName, string BuyerName, DateTime PlacedAt,
                                   OrderStatus Status, PaymentMethod Method, PaymentStatus Payment,
                                   string ShipAddress, string ShipProvince,
                                   decimal Subtotal, decimal ShippingFee, decimal Total);

/// <summary>
/// Reads and writes Orders with parameterized SQL (ADR-0002, NFR-04). The writes take the coordinator's open
/// connection and transaction (CheckoutService, OrderStatusService). Status and payment values are written with
/// ToString() and read with Enum.Parse, so they always equal the CHECK values (ADR-0003).
/// </summary>
public sealed class OrderRepository(string connectionString)
{
    private const string ListColumns = """
        o.OrderId, o.BrandId, b.BrandName, {0}, o.PlacedAt, o.Status, o.PaymentMethod, o.PaymentStatus,
        o.ShipAddress, o.ShipProvince, o.Subtotal, o.ShippingFee, o.Total
        """;

    // Newest Checkout first; within one Checkout (same PlacedAt) in the order its Orders were inserted.
    private const string ListOrder = "ORDER BY o.PlacedAt DESC, o.OrderId ASC";

    /// <summary>Inserts the Orders row inside the caller's transaction; returns the new OrderId.</summary>
    public static int Insert(SqlConnection connection, SqlTransaction transaction, Order order)
    {
        using var command = new SqlCommand("""
            INSERT INTO Orders (BuyerUserId, BrandId, ShipAddress, ShipProvince, PaymentMethod, PaymentStatus, Status,
                                Subtotal, ShippingFee, PlatformFee, Total, PlacedAt)
            OUTPUT INSERTED.OrderId
            VALUES (@buyer, @brand, @address, @province, @method, @payment, @status,
                    @subtotal, @shipping, @fee, @total, @placedAt)
            """, connection, transaction);
        command.Parameters.Add("@buyer", SqlDbType.Int).Value = order.BuyerUserId;
        command.Parameters.Add("@brand", SqlDbType.Int).Value = order.BrandId;
        // No Size, so SQL Server refuses an over-long value instead of SqlClient truncating it.
        command.Parameters.Add("@address", SqlDbType.NVarChar).Value = order.ShipAddress;
        command.Parameters.Add("@province", SqlDbType.NVarChar).Value = order.ShipProvince;
        command.Parameters.Add("@method", SqlDbType.NVarChar).Value = order.PaymentMethod.ToString();
        command.Parameters.Add("@payment", SqlDbType.NVarChar).Value = order.PaymentStatus.ToString();
        command.Parameters.Add("@status", SqlDbType.NVarChar).Value = order.Status.ToString();
        AddMoney(command, "@subtotal", order.Subtotal);
        AddMoney(command, "@shipping", order.ShippingFee);
        AddMoney(command, "@fee", order.PlatformFee);
        AddMoney(command, "@total", order.Total);
        command.Parameters.Add("@placedAt", SqlDbType.DateTime2).Value = order.PlacedAt;
        return (int)command.ExecuteScalar();
    }

    /// <summary>The Buyer's own Orders for My Orders, newest Checkout first, with each brand's name.</summary>
    public IReadOnlyList<OrderListItem> ListForBuyer(int buyerUserId)
    {
        using var connection = Open();
        using var command = new SqlCommand($"""
            SELECT {string.Format(ListColumns, "N''")}
            FROM Orders o JOIN Brands b ON b.BrandId = o.BrandId
            WHERE o.BuyerUserId = @buyer
            {ListOrder}
            """, connection);
        command.Parameters.Add("@buyer", SqlDbType.Int).Value = buyerUserId;
        return ReadList(command);
    }

    /// <summary>
    /// The Brand's Orders for the Seller's Orders tab, newest first, with the buyer's full name. It selects
    /// only u.FullName from Users, never Email or Phone (NFR-05).
    /// </summary>
    public IReadOnlyList<OrderListItem> ListForBrand(int brandId)
    {
        using var connection = Open();
        using var command = new SqlCommand($"""
            SELECT {string.Format(ListColumns, "u.FullName")}
            FROM Orders o
            JOIN Brands b ON b.BrandId = o.BrandId
            JOIN Users u ON u.UserId = o.BuyerUserId
            WHERE o.BrandId = @brand
            {ListOrder}
            """, connection);
        command.Parameters.Add("@brand", SqlDbType.Int).Value = brandId;
        return ReadList(command);
    }

    private static IReadOnlyList<OrderListItem> ReadList(SqlCommand command)
    {
        using var r = command.ExecuteReader();
        var list = new List<OrderListItem>();
        while (r.Read())
        {
            list.Add(new OrderListItem(r.GetInt32(0), r.GetInt32(1), r.GetString(2), r.GetString(3), r.GetDateTime(4),
                Enum.Parse<OrderStatus>(r.GetString(5)), Enum.Parse<PaymentMethod>(r.GetString(6)),
                Enum.Parse<PaymentStatus>(r.GetString(7)), r.GetString(8), r.GetString(9),
                r.GetDecimal(10), r.GetDecimal(11), r.GetDecimal(12)));
        }
        return list;
    }

    internal static void AddMoney(SqlCommand command, string name, decimal value)
    {
        var parameter = command.Parameters.Add(name, SqlDbType.Decimal);
        parameter.Precision = 10;
        parameter.Scale = 2;
        parameter.Value = value;
    }

    private SqlConnection Open()
    {
        var connection = new SqlConnection(connectionString);
        connection.Open();
        return connection;
    }
}
