namespace TatakPinoy.Rules;

/// <summary>What someone asks an order to do. Advance is the Seller's; Cancel and ConfirmReceived are the Buyer's.</summary>
public enum OrderAction
{
    Advance,
    Cancel,
    ConfirmReceived,
}
