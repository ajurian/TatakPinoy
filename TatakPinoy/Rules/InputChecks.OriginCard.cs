namespace TatakPinoy.Rules;

/// <summary>The origin-card spec's messages, exactly as written there.</summary>
public static partial class InputChecks
{
    // --- "Check a product code" on LoginForm (FR-34) ---
    public const string EnterProductCode = "Enter a product code, for example TP-000123.";
    public const string CodeCheckFailed = "Couldn't check the code. Try again.";
    public const string CodeNotFoundHelp = "Check the code on the product page. It starts with TP- and has 6 digits.";
    public const string OriginCardTodayNote = "This is the status today.";
}
