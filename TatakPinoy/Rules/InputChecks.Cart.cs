namespace TatakPinoy.Rules;

/// <summary>The shopping-cart spec's messages, exactly as written there.</summary>
public static partial class InputChecks
{
    // --- Add to cart on the product page (FR-17) ---
    public const string AddToCartFailed = "Couldn't add to your cart. Try again.";

    /// <summary>"Added 2 × Inabel Throw to your cart.", with the number actually added.</summary>
    public static string AddedToCart(int quantity, string name) => $"Added {quantity} × {name} to your cart.";

    /// <summary>Beside the disabled [Add to cart] when the cart already holds all the stock.</summary>
    public static string AllInCart(int stock) => $"All {stock} are already in your cart";

    // --- CartForm (FR-17, Section 5 "Product visibility") ---
    public const string QuantityAtLeastOne = "Quantity must be at least 1. Use Remove to take it out.";
    public const string CartLoadFailed = "Couldn't load your cart. Try again.";
    public const string CartUpdateFailed = "Couldn't update your cart. Try again.";
    public const string CartEmpty = "Your cart is empty.";
    public const string ShippingAtCheckout = "Shipping: calculated at checkout";

    /// <summary>"Only 3 left": the mark beside a cart line whose quantity is above the stock.</summary>
    public static string OnlyLeft(int stock) => $"Only {stock} left";

    /// <summary>"Only 3 left of Piña Barong.": a quantity edit above the stock.</summary>
    public static string OnlyLeftOf(int stock, string name) => $"Only {stock} left of {name}.";

    public static string RemoveUnavailable(IEnumerable<string> names) =>
        $"Remove unavailable items to check out: {string.Join(", ", names)}.";

    public static string RemoveOutOfStock(IEnumerable<string> names) =>
        $"Remove items that are out of stock: {string.Join(", ", names)}.";

    /// <summary>"Lower the quantity of: Piña Barong (only 3 left), Abaca Tote (only 1 left)."</summary>
    public static string LowerQuantity(IEnumerable<(string Name, int Stock)> lines) =>
        $"Lower the quantity of: {string.Join(", ", lines.Select(l => $"{l.Name} (only {l.Stock} left)"))}.";
}
