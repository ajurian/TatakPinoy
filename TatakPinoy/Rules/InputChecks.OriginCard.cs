namespace TatakPinoy.Rules;

/// <summary>The origin-card spec's messages, exactly as written there.</summary>
public static partial class InputChecks
{
    // --- "Check a product code" on LoginForm (FR-34) ---
    public const string EnterProductCode = "Enter a product code, for example TP-000123.";
    public const string CodeCheckFailed = "Couldn't check the code. Try again.";
    public const string CodeNotFoundHelp = "Check the code printed under the QR. It starts with TP- and has 6 digits.";
    public const string OriginCardTodayNote =
        "This is the status today. A printed card shows the status on its 'Status as of' date.";

    // --- The QR panel on the product page (FR-32) ---
    public const string QrUnavailable = "QR unavailable";
    public const string QrCaption = "Scan with any phone camera to see where this product was made.";
}
