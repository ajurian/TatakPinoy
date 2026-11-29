namespace TatakPinoy.Models;

/// <summary>Brands.Status. Member names equal the database CHECK values (ADR-0003).</summary>
public enum BrandStatus
{
    Pending,
    Approved,
    Rejected,
    Suspended,
}
