using TatakPinoy.Models;

namespace TatakPinoy.Rules;

/// <summary>The checkout spec's messages, exactly as written there and in the US-04 flow.</summary>
public static partial class InputChecks
{
    // --- CheckoutForm (FR-18) ---
    public const string ProvincePlaceholder = "Pick a province";

    public const string ProvinceHelp =
        "In a city? Pick its province: Baguio → Benguet, Davao City → Davao del Sur. Every Metro Manila city → Metro Manila.";

    public const string CodNote = "Pay the courier when it arrives. The order stays Unpaid until it is Delivered.";
    public const string SimulatedPaymentNote = "A simulated confirmation opens when you place the order. No real money moves.";
    public const string PickProvinceFirst = "Pick a delivery province first.";
    public const string PickProvinceForTotals = "Pick a delivery province to see shipping and the total.";
    public const string EnterStreetAddress = "Enter the street address.";

    /// <summary>"Order 1 of 2 — Habi Co.": the heading of one Order's block.</summary>
    public static string OrderHeading(int index, int count, string brandName) => $"Order {index} of {count} — {brandName}";

    /// <summary>"Same region", "Same island group" or "Different island group": SRS Section 5's zone names.</summary>
    public static string ZoneName(ShippingZone zone) => zone switch
    {
        ShippingZone.SameRegion => "Same region",
        ShippingZone.SameIslandGroup => "Same island group",
        ShippingZone.DifferentIslandGroup => "Different island group",
        _ => throw new ArgumentOutOfRangeException(nameof(zone), zone, null),
    };

    /// <summary>
    /// An Order's Shipping caption: "Shipping" while no province is picked, then "Shipping (Same region)" and so on.
    /// </summary>
    public static string ShippingCaption(ShippingZone? zone) =>
        zone is null ? "Shipping" : $"Shipping ({ZoneName(zone.Value)})";

    // --- Simulated payment (FR-19) ---

    /// <summary>"GCash payment (simulated)" or "Card payment (simulated)". COD has no payment dialog.</summary>
    public static string PaymentTitle(PaymentMethod method) => method switch
    {
        PaymentMethod.GCash => "GCash payment (simulated)",
        PaymentMethod.Card => "Card payment (simulated)",
        _ => throw new ArgumentException("COD has no payment dialog.", nameof(method)),
    };

    /// <summary>"Pay ₱2,750.00 to Tatak Pinoy for 2 orders." ("for 1 order." for one).</summary>
    public static string PayFor(decimal checkoutTotal, int orderCount) =>
        $"Pay {DisplayFormat.Money(checkoutTotal)} to Tatak Pinoy for {DisplayFormat.Count(orderCount, "order", "orders")}.";

    public const string DemoNoMoney = "This is a demo. No real money moves.";

    // --- Orders placed ---
    public const string OrdersPlaced = "Orders placed";

    /// <summary>"Your Checkout made 2 orders:" ("1 order:" for one).</summary>
    public static string CheckoutMade(int orderCount) =>
        $"Your Checkout made {DisplayFormat.Count(orderCount, "order", "orders")}:";

    /// <summary>"Order #1042 — Habi Co. — ₱1,260.00 — Paid", or "— Unpaid (pay the courier on delivery)" for COD.</summary>
    public static string PlacedLine(int orderId, string brandName, decimal orderTotal, PaymentStatus payment) =>
        $"Order #{orderId} — {brandName} — {DisplayFormat.Money(orderTotal)} — " +
        (payment == PaymentStatus.Paid ? "Paid" : "Unpaid (pay the courier on delivery)");

    /// <summary>"Checkout total ₱2,750.00".</summary>
    /// <summary>"Checkout total ₱2,750.00", or "Checkout total —" while no province is picked.</summary>
    public static string CheckoutTotalLine(decimal? checkoutTotal) => $"Checkout total {DisplayFormat.MoneyOrDash(checkoutTotal)}";

    public const string EachBrandShips = "Each brand ships its own order. Track them in My Orders.";

    // --- Order not placed (Section 5 "Placing an order" steps 1 and 2) ---
    public const string NotPlaced = "Your order wasn't placed";

    /// <summary>"These items are no longer available: Inabel Throw. Remove them from your cart and try again."</summary>
    public static string NoLongerAvailable(IEnumerable<string> names) =>
        $"These items are no longer available: {string.Join(", ", names)}. Remove them from your cart and try again.";

    /// <summary>
    /// "Only 3 of Piña Barong are left. Change the quantity and try again.", or at 0
    /// "Coco Bowl is out of stock. Remove it from your cart and try again."
    /// </summary>
    public static string OnlyLeftAtCheckout(int left, string name) => left <= 0
        ? $"{name} is out of stock. Remove it from your cart and try again."
        : $"Only {left} of {name} are left. Change the quantity and try again.";

    public const string NoPaymentTaken = "No payment was taken.";
    public const string PlaceOrderFailed = "Couldn't place your order. Nothing was saved. Try again.";
}
