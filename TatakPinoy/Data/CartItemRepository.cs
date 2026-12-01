using System.Data;
using Microsoft.Data.SqlClient;
using TatakPinoy.Rules;

namespace TatakPinoy.Data;

/// <summary>What happened when the product page added to the cart.</summary>
public abstract record CartAddResult
{
    /// <summary><paramref name="Quantity"/> was added; the line now holds <paramref name="InCart"/> of <paramref name="Stock"/>.</summary>
    public sealed record Added(int Quantity, int InCart, int Stock) : CartAddResult;

    /// <summary>The cart already holds all the stock (or the stock is 0); nothing was written.</summary>
    public sealed record NoneLeft(int InCart, int Stock) : CartAddResult;

    /// <summary>The product isn't listed (any more); nothing was written.</summary>
    public sealed record Unlisted : CartAddResult;
}

/// <summary>What happened when CartForm saved a quantity.</summary>
public abstract record CartChangeResult
{
    public sealed record Saved : CartChangeResult;

    /// <summary>The quantity is above the stock in the database now; nothing was saved.</summary>
    public sealed record Short(int Left) : CartChangeResult;

    /// <summary>The product is no longer listed; nothing was saved.</summary>
    public sealed record Unavailable : CartChangeResult;

    /// <summary>The line no longer exists, or isn't this Buyer's.</summary>
    public sealed record Gone : CartChangeResult;
}

/// <summary>
/// Reads and writes CartItems with parameterized SQL (ADR-0002, NFR-04). Every statement is limited to the
/// given Buyer, so one Buyer never reads or touches another's cart. The stock cap (FR-17) is applied again
/// here with the stock in the database at the moment of writing; CartRules holds the arithmetic. The unique
/// index UQ_CartItems_Buyer_Product keeps one line per product per Buyer, and Add raises an existing line
/// rather than inserting a second one (ADR-0006, 2026-12-01 change 5 note).
/// </summary>
public sealed class CartItemRepository(string connectionString)
{
    /// <summary>The Buyer's lines in the order added (CartItemId), with current price, stock, region and IsListed.</summary>
    public IReadOnlyList<CartLine> ListForBuyer(int buyerUserId)
    {
        using var connection = Open();
        using var command = new SqlCommand(LinesQuery(""), connection);
        return ReadLines(command, buyerUserId);
    }

    /// <summary>
    /// The same lines inside Checkout's transaction, with the Buyer's CartItems rows locked (UPDLOCK, HOLDLOCK)
    /// until it ends. Checkout locks the products first (ProductRepository.LockForCart), so the price, stock and
    /// IsListed read here can't change before commit.
    /// </summary>
    public static IReadOnlyList<CartLine> ListForBuyer(SqlConnection connection, SqlTransaction transaction, int buyerUserId)
    {
        using var command = new SqlCommand(LinesQuery("WITH (UPDLOCK, HOLDLOCK)"), connection, transaction);
        return ReadLines(command, buyerUserId);
    }

    /// <summary>Empties the Buyer's cart inside Checkout's transaction (Section 5 "Placing an order" step 4).</summary>
    public static void ClearForBuyer(SqlConnection connection, SqlTransaction transaction, int buyerUserId)
    {
        using var command = new SqlCommand("DELETE FROM CartItems WHERE BuyerUserId = @buyer", connection, transaction);
        command.Parameters.Add("@buyer", SqlDbType.Int).Value = buyerUserId;
        command.ExecuteNonQuery();
    }

    private static string LinesQuery(string cartHint) => $"""
        SELECT c.CartItemId, p.ProductId, p.Name, b.BrandId, b.BrandName, b.Region, p.Price, c.Quantity, p.Stock,
               CASE WHEN {ProductRepository.ListedCondition} THEN 1 ELSE 0 END AS IsListed
        FROM CartItems c {cartHint}
        JOIN Products p ON p.ProductId = c.ProductId
        JOIN Brands b ON b.BrandId = p.BrandId
        WHERE c.BuyerUserId = @buyer
        ORDER BY c.CartItemId
        """;

    private static IReadOnlyList<CartLine> ReadLines(SqlCommand command, int buyerUserId)
    {
        command.Parameters.Add("@buyer", SqlDbType.Int).Value = buyerUserId;
        using var r = command.ExecuteReader();
        var lines = new List<CartLine>();
        while (r.Read())
        {
            lines.Add(new CartLine(r.GetInt32(0), r.GetInt32(1), r.GetString(2), r.GetInt32(3), r.GetString(4),
                r.GetString(5), r.GetDecimal(6), r.GetInt32(7), r.GetInt32(8), r.GetInt32(9) == 1));
        }
        return lines;
    }

    /// <summary>How many of the product the Buyer's cart holds; 0 when there is no line.</summary>
    public int QuantityOf(int buyerUserId, int productId)
    {
        using var connection = Open();
        using var command = new SqlCommand("""
            SELECT COALESCE(SUM(Quantity), 0) FROM CartItems WHERE BuyerUserId = @buyer AND ProductId = @product
            """, connection);
        command.Parameters.Add("@buyer", SqlDbType.Int).Value = buyerUserId;
        command.Parameters.Add("@product", SqlDbType.Int).Value = productId;
        return (int)command.ExecuteScalar();
    }

    /// <summary>The header's count: the total quantity of every line in the Buyer's cart.</summary>
    public int CountFor(int buyerUserId)
    {
        using var connection = Open();
        using var command = new SqlCommand(
            "SELECT COALESCE(SUM(Quantity), 0) FROM CartItems WHERE BuyerUserId = @buyer", connection);
        command.Parameters.Add("@buyer", SqlDbType.Int).Value = buyerUserId;
        return (int)command.ExecuteScalar();
    }

    /// <summary>
    /// Adds up to <paramref name="quantity"/> of a listed product, capped at its stock minus what the cart
    /// already holds, in one transaction: the product row and the Buyer's line are locked while the cap is
    /// worked out, then the line is raised or inserted.
    /// </summary>
    public CartAddResult Add(int buyerUserId, int productId, int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(quantity, 1);

        using var connection = Open();
        using var transaction = connection.BeginTransaction();

        int stock;
        bool isListed;
        using (var read = new SqlCommand($"""
            SELECT p.Stock, CASE WHEN {ProductRepository.ListedCondition} THEN 1 ELSE 0 END
            FROM Products p WITH (UPDLOCK) JOIN Brands b ON b.BrandId = p.BrandId
            WHERE p.ProductId = @product
            """, connection, transaction))
        {
            read.Parameters.Add("@product", SqlDbType.Int).Value = productId;
            using var r = read.ExecuteReader();
            if (!r.Read())
                return new CartAddResult.Unlisted();
            (stock, isListed) = (r.GetInt32(0), r.GetInt32(1) == 1);
        }
        if (!isListed)
            return new CartAddResult.Unlisted();

        int? cartItemId = null;
        var inCart = 0;
        using (var line = new SqlCommand("""
            SELECT TOP 1 CartItemId, Quantity FROM CartItems WITH (UPDLOCK, HOLDLOCK)
            WHERE BuyerUserId = @buyer AND ProductId = @product
            ORDER BY CartItemId
            """, connection, transaction))
        {
            line.Parameters.Add("@buyer", SqlDbType.Int).Value = buyerUserId;
            line.Parameters.Add("@product", SqlDbType.Int).Value = productId;
            using var r = line.ExecuteReader();
            if (r.Read())
                (cartItemId, inCart) = (r.GetInt32(0), r.GetInt32(1));
        }

        var added = CartRules.Addable(quantity, stock, inCart);
        if (added == 0)
            return new CartAddResult.NoneLeft(inCart, stock);

        if (cartItemId is { } id)
        {
            using var update = new SqlCommand(
                "UPDATE CartItems SET Quantity = @quantity WHERE CartItemId = @id", connection, transaction);
            update.Parameters.Add("@quantity", SqlDbType.Int).Value = inCart + added;
            update.Parameters.Add("@id", SqlDbType.Int).Value = id;
            update.ExecuteNonQuery();
        }
        else
        {
            using var insert = new SqlCommand("""
                INSERT INTO CartItems (BuyerUserId, ProductId, Quantity) VALUES (@buyer, @product, @quantity)
                """, connection, transaction);
            insert.Parameters.Add("@buyer", SqlDbType.Int).Value = buyerUserId;
            insert.Parameters.Add("@product", SqlDbType.Int).Value = productId;
            insert.Parameters.Add("@quantity", SqlDbType.Int).Value = added;
            insert.ExecuteNonQuery();
        }
        transaction.Commit();
        return new CartAddResult.Added(added, inCart + added, stock);
    }

    /// <summary>
    /// Sets the line's quantity only while the product is listed and its stock in the database covers it.
    /// When nothing changes, the line is read again to say why.
    /// </summary>
    public CartChangeResult SetQuantity(int buyerUserId, int cartItemId, int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(quantity, 1);

        using var connection = Open();
        using (var update = new SqlCommand($"""
            UPDATE c SET Quantity = @quantity
            FROM CartItems c
            JOIN Products p ON p.ProductId = c.ProductId
            JOIN Brands b ON b.BrandId = p.BrandId
            WHERE c.CartItemId = @id AND c.BuyerUserId = @buyer AND p.Stock >= @quantity
              AND {ProductRepository.ListedCondition}
            """, connection))
        {
            update.Parameters.Add("@quantity", SqlDbType.Int).Value = quantity;
            update.Parameters.Add("@id", SqlDbType.Int).Value = cartItemId;
            update.Parameters.Add("@buyer", SqlDbType.Int).Value = buyerUserId;
            if (update.ExecuteNonQuery() == 1)
                return new CartChangeResult.Saved();
        }

        using var read = new SqlCommand($"""
            SELECT p.Stock, CASE WHEN {ProductRepository.ListedCondition} THEN 1 ELSE 0 END
            FROM CartItems c
            JOIN Products p ON p.ProductId = c.ProductId
            JOIN Brands b ON b.BrandId = p.BrandId
            WHERE c.CartItemId = @id AND c.BuyerUserId = @buyer
            """, connection);
        read.Parameters.Add("@id", SqlDbType.Int).Value = cartItemId;
        read.Parameters.Add("@buyer", SqlDbType.Int).Value = buyerUserId;
        using var r = read.ExecuteReader();
        if (!r.Read())
            return new CartChangeResult.Gone();
        return r.GetInt32(1) == 1 ? new CartChangeResult.Short(r.GetInt32(0)) : new CartChangeResult.Unavailable();
    }

    /// <summary>Deletes the Buyer's own line; false when it is already gone or belongs to another Buyer.</summary>
    public bool Remove(int buyerUserId, int cartItemId)
    {
        using var connection = Open();
        using var command = new SqlCommand(
            "DELETE FROM CartItems WHERE CartItemId = @id AND BuyerUserId = @buyer", connection);
        command.Parameters.Add("@id", SqlDbType.Int).Value = cartItemId;
        command.Parameters.Add("@buyer", SqlDbType.Int).Value = buyerUserId;
        return command.ExecuteNonQuery() == 1;
    }

    private SqlConnection Open()
    {
        var connection = new SqlConnection(connectionString);
        connection.Open();
        return connection;
    }
}
