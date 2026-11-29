using TatakPinoy.Models;

namespace TatakPinoy.Rules;

/// <summary>The result of an allowed status change: the new status and payment, and whether stock comes back.</summary>
public sealed record OrderChange(OrderStatus Status, PaymentStatus Payment, bool RestoresStock);
