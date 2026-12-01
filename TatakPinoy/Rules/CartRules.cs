namespace TatakPinoy.Rules;

/// <summary>
/// One line of a Buyer's cart, with the product's current price and stock and whether it is listed
/// (ADR-0006). CartItemId and Stock serve the cart; change 5's CheckoutQuote ignores them.
/// </summary>
public sealed record CartLine(int CartItemId, int ProductId, string ProductName, int BrandId, string BrandName,
                              string BrandRegion, decimal UnitPrice, int Quantity, int Stock, bool IsListed);

/// <summary>What blocks a cart line from Checkout, if anything.</summary>
public enum CartLineState
{
    Ok,
    Unavailable,
    OutOfStock,
    OverStock,
}

/// <summary>How many more the product page may add. Max 0 disables [Add to cart]; Note explains it, or is null.</summary>
public sealed record AddLimit(int Max, string? Note);

/// <summary>The cart as CartForm shows it: lines grouped by brand, the items total, the header count and the note.</summary>
public sealed record CartSummary(IReadOnlyList<CartLine> Lines, decimal ItemsTotal, int ItemCount, string? BlockedNote);

/// <summary>
/// The cart's rules (FR-17, SRS Section 5 "Product visibility"): the stock cap on adding, the quantity
/// check, each line's state, the totals and the note naming the lines that must change. The database
/// enforces the same caps again with fresh stock (CartItemRepository).
/// </summary>
public static class CartRules
{
    /// <summary>The product page's quantity cap: the stock minus what this Buyer already holds.</summary>
    public static AddLimit AddLimitFor(int stock, int inCart)
    {
        var max = Math.Max(0, stock - inCart);
        // At stock 0 the stock line already says "Out of stock" (ui-guidelines Section 11.2).
        return new AddLimit(max, max == 0 && stock > 0 ? InputChecks.AllInCart(stock) : null);
    }

    /// <summary>How many of <paramref name="requested"/> can be added: at most stock − inCart, never below 0.</summary>
    public static int Addable(int requested, int stock, int inCart) =>
        Math.Max(0, Math.Min(requested, stock - inCart));

    /// <summary>A cart quantity edit: null when it is a whole number from 1 to the stock, else the message.</summary>
    public static string? CheckQuantity(int? quantity, int stock, string productName)
    {
        if (quantity is not { } q || q < 1)
            return InputChecks.QuantityAtLeastOne;
        return q > stock ? InputChecks.OnlyLeftOf(stock, productName) : null;
    }

    /// <summary>Unavailable when Unlisted, whatever the stock; then OutOfStock, OverStock or Ok.</summary>
    public static CartLineState StateOf(CartLine line) =>
        !line.IsListed ? CartLineState.Unavailable
        : line.Stock <= 0 ? CartLineState.OutOfStock
        : line.Quantity > line.Stock ? CartLineState.OverStock
        : CartLineState.Ok;

    /// <summary>The unit price times the quantity, or null for an Unavailable line ("—").</summary>
    public static decimal? LineTotal(CartLine line) =>
        StateOf(line) == CartLineState.Unavailable ? null : line.UnitPrice * line.Quantity;

    /// <summary>"Only 3 left" or "Out of stock" beside a listed line's quantity, or null.</summary>
    public static string? StockMark(CartLine line) => StateOf(line) switch
    {
        CartLineState.OutOfStock => DisplayFormat.Stock(0),
        CartLineState.OverStock => InputChecks.OnlyLeft(line.Stock),
        _ => null,
    };

    /// <summary>
    /// Orders the lines by brand, in the order each brand's first line was added, keeping the added order
    /// within a brand; totals every line that isn't Unavailable; counts every quantity; and builds the note.
    /// </summary>
    public static CartSummary Summarize(IReadOnlyList<CartLine> linesInAddedOrder)
    {
        // GroupBy keeps the order of first appearance, and the order within each group.
        var lines = linesInAddedOrder.GroupBy(l => l.BrandId).SelectMany(g => g).ToList();
        var itemsTotal = lines.Sum(l => LineTotal(l) ?? 0m);
        var itemCount = lines.Sum(l => l.Quantity);
        return new CartSummary(lines, itemsTotal, itemCount, BlockedNote(lines));
    }

    // One sentence per kind, in the spec's fixed order, joined by a space.
    private static string? BlockedNote(IReadOnlyList<CartLine> lines)
    {
        var unavailable = lines.Where(l => StateOf(l) == CartLineState.Unavailable).Select(l => l.ProductName).ToList();
        var outOfStock = lines.Where(l => StateOf(l) == CartLineState.OutOfStock).Select(l => l.ProductName).ToList();
        var overStock = lines.Where(l => StateOf(l) == CartLineState.OverStock).Select(l => (l.ProductName, l.Stock)).ToList();

        var sentences = new List<string>();
        if (unavailable.Count > 0)
            sentences.Add(InputChecks.RemoveUnavailable(unavailable));
        if (outOfStock.Count > 0)
            sentences.Add(InputChecks.RemoveOutOfStock(outOfStock));
        if (overStock.Count > 0)
            sentences.Add(InputChecks.LowerQuantity(overStock));
        return sentences.Count == 0 ? null : string.Join(" ", sentences);
    }
}
