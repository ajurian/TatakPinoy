using Microsoft.Data.SqlClient;
using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.Data;

/// <summary>One Order as it was stored: its id, brand, Order total and Payment status ("Orders placed").</summary>
public sealed record PlacedOrder(int OrderId, string BrandName, decimal OrderTotal, PaymentStatus Payment);

/// <summary>What happened when the Buyer placed the order.</summary>
public abstract record PlaceOrderResult
{
    /// <summary>Every Order was saved, in cart order, with the stored totals.</summary>
    public sealed record Placed(IReadOnlyList<PlacedOrder> Orders, decimal CheckoutTotal) : PlaceOrderResult;

    /// <summary>These items are Unlisted now (Section 5 step 1); nothing was saved.</summary>
    public sealed record Blocked(IReadOnlyList<string> ProductNames) : PlaceOrderResult;

    /// <summary>Only <paramref name="Left"/> of this item remain (Section 5 step 2); nothing was saved.</summary>
    public sealed record Short(string ProductName, int Left) : PlaceOrderResult;
}

/// <summary>
/// Places a Buyer's cart as one Order per Brand in one transaction (FR-18, FR-19, NFR-07, SRS Section 5 "Placing an
/// order"). It locks the cart's Products before the CartItems, the same order as CartItemRepository.Add, re-reads the
/// cart inside the transaction (it never trusts the form's copy), quotes it with CheckoutQuote, takes the stock with
/// the guarded UPDATE, inserts the Orders, OrderItems and first history rows, and empties the cart. Blocked and Short
/// roll back and return a result; any exception rolls back and is rethrown.
/// </summary>
public sealed class CheckoutService(string connectionString)
{
    public PlaceOrderResult PlaceOrder(int buyerUserId, string shipAddress, string deliveryProvince,
                                       PaymentMethod method, DateTime now)
    {
        // Backstops: CheckoutForm has already checked both beside the field.
        var address = shipAddress?.Trim() ?? "";
        if (address.Length == 0 || address.Length > FieldLimits.ShipAddress)
            throw new ArgumentException($"The ship address must be 1 to {FieldLimits.ShipAddress} characters.", nameof(shipAddress));
        if (string.IsNullOrWhiteSpace(deliveryProvince) || !Regions.IsProvince(deliveryProvince))
            throw new ArgumentException($"'{deliveryProvince}' is not a province.", nameof(deliveryProvince));

        using var connection = new SqlConnection(connectionString);
        connection.Open();
        // Disposing without Commit rolls back, including after an exception.
        using var transaction = connection.BeginTransaction();

        ProductRepository.LockForCart(connection, transaction, buyerUserId);
        var lines = CartItemRepository.ListForBuyer(connection, transaction, buyerUserId);
        if (lines.Count == 0)
            throw new InvalidOperationException("Checkout can't place an empty cart.");

        var quote = CheckoutQuote.For(lines, deliveryProvince);
        if (quote.Unavailable.Count > 0)
        {
            transaction.Rollback();
            return new PlaceOrderResult.Blocked(quote.Unavailable.Select(l => l.ProductName).ToList());
        }

        foreach (var line in quote.Orders.SelectMany(o => o.Lines))
        {
            if (!ProductRepository.TakeStock(connection, transaction, line.ProductId, line.Quantity))
            {
                var left = ProductRepository.StockOf(connection, transaction, line.ProductId);
                transaction.Rollback();
                return new PlaceOrderResult.Short(line.ProductName, left);
            }
        }

        var placed = OrderStatusRules.Placed(method);
        var orders = new List<PlacedOrder>();
        foreach (var order in quote.Orders)
        {
            var money = order.Money!;
            var orderId = OrderRepository.Insert(connection, transaction, new Order
            {
                BuyerUserId = buyerUserId,
                BrandId = order.BrandId,
                ShipAddress = address,
                ShipProvince = deliveryProvince,
                PaymentMethod = method,
                PaymentStatus = placed.Payment,
                Status = placed.Status,
                Subtotal = money.ItemSubtotal,
                ShippingFee = money.ShippingFee,
                PlatformFee = money.PlatformFee,
                Total = money.OrderTotal,
                PlacedAt = now,
            });
            foreach (var line in order.Lines)
                OrderItemRepository.Insert(connection, transaction, orderId, line.ProductId, line.Quantity, line.UnitPrice);
            OrderStatusHistoryRepository.Insert(connection, transaction, orderId, placed.Status, now);
            orders.Add(new PlacedOrder(orderId, order.BrandName, money.OrderTotal, placed.Payment));
        }

        CartItemRepository.ClearForBuyer(connection, transaction, buyerUserId);
        transaction.Commit();
        return new PlaceOrderResult.Placed(orders, quote.CheckoutTotal!.Value);
    }
}
