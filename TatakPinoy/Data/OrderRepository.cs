using System.Data;
using Microsoft.Data.SqlClient;
using TatakPinoy.Models;
using TatakPinoy.Rules;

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

/// <summary>What OrderStatusService needs to decide a change: the stored status, payment method and payment status.</summary>
public sealed record OrderForChange(OrderStatus Status, PaymentMethod Method, PaymentStatus Payment);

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

    /// <summary>
    /// Reads the Order's status and payment inside the caller's transaction, holding an update lock on the row until
    /// it ends, so no other change can slip in between this read and <see cref="SetStatus"/>. An unknown id throws.
    /// </summary>
    public static OrderForChange ReadForChange(SqlConnection connection, SqlTransaction transaction, int orderId)
    {
        using var command = new SqlCommand("""
            SELECT Status, PaymentMethod, PaymentStatus FROM Orders WITH (UPDLOCK, ROWLOCK) WHERE OrderId = @id
            """, connection, transaction);
        command.Parameters.Add("@id", SqlDbType.Int).Value = orderId;
        using var r = command.ExecuteReader();
        if (!r.Read())
            throw new InvalidOperationException($"Order {orderId} doesn't exist.");
        return new OrderForChange(Enum.Parse<OrderStatus>(r.GetString(0)), Enum.Parse<PaymentMethod>(r.GetString(1)),
            Enum.Parse<PaymentStatus>(r.GetString(2)));
    }

    /// <summary>
    /// Moves the Order from <paramref name="from"/> to <paramref name="to"/> with the given payment status, only while
    /// it is still at <paramref name="from"/>. Returns false, changing nothing, once it has moved on.
    /// </summary>
    public static bool SetStatus(SqlConnection connection, SqlTransaction transaction, int orderId, OrderStatus from,
                                 OrderStatus to, PaymentStatus payment)
    {
        using var command = new SqlCommand("""
            UPDATE Orders SET Status = @to, PaymentStatus = @payment WHERE OrderId = @id AND Status = @from
            """, connection, transaction);
        command.Parameters.Add("@id", SqlDbType.Int).Value = orderId;
        command.Parameters.Add("@from", SqlDbType.NVarChar).Value = from.ToString();
        command.Parameters.Add("@to", SqlDbType.NVarChar).Value = to.ToString();
        command.Parameters.Add("@payment", SqlDbType.NVarChar).Value = payment.ToString();
        return command.ExecuteNonQuery() == 1;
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

    /// <summary>
    /// The Brand's order count and stored amounts per Order status, for the Dashboard tab (FR-30). A status with no
    /// orders has no row. It adds up stored columns and never recomputes a fee (ADR-0004), and it reads only Orders,
    /// so no buyer data can reach the tab (NFR-05).
    /// </summary>
    public IReadOnlyList<StatusTotals> TotalsByStatus(int brandId)
    {
        using var connection = Open();
        using var command = new SqlCommand("""
            SELECT Status, COUNT(*), SUM(Subtotal), SUM(PlatformFee), SUM(ShippingFee)
            FROM Orders WHERE BrandId = @brand GROUP BY Status
            """, connection);
        command.Parameters.Add("@brand", SqlDbType.Int).Value = brandId;
        using var r = command.ExecuteReader();
        var totals = new List<StatusTotals>();
        while (r.Read())
        {
            totals.Add(new StatusTotals(Enum.Parse<OrderStatus>(r.GetString(0)), r.GetInt32(1),
                r.GetDecimal(2), r.GetDecimal(3), r.GetDecimal(4)));
        }
        return totals;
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
