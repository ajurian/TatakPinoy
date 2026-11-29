using TatakPinoy.Models;

namespace TatakPinoy.SeedGenerator;

/// <summary>
/// The validated seed, as the app's own Models rows with IDs assigned from 1 in file order.
/// ProductCode is filled in the same way the database computes it, for image names and checks.
/// </summary>
public sealed class SeedData
{
    public List<User> Users { get; } = [];
    public List<Brand> Brands { get; } = [];
    public List<Product> Products { get; } = [];
    public List<Order> Orders { get; } = [];
    public List<OrderItem> OrderItems { get; } = [];
    public List<OrderStatusHistoryEntry> History { get; } = [];
    public List<Review> Reviews { get; } = [];
    public List<CartItem> CartItems { get; } = [];
    public List<Report> Reports { get; } = [];

    /// <summary>Pending brands marked as a Re-verification in brands.csv (they may have orders).</summary>
    public HashSet<int> ReverificationBrandIds { get; } = [];
}

/// <summary>One bad CSV value: the file, its row (header = 1), the column and the value.</summary>
public sealed record SeedError(string File, int Row, string Column, string Value, string Message)
{
    public override string ToString() =>
        Row > 0 ? $"{File} row {Row}, {Column} '{Value}': {Message}" : $"{File}: {Message}";
}

public sealed class SeedResult(SeedData? data, IReadOnlyList<SeedError> errors)
{
    /// <summary>The seed, or null when there are any errors.</summary>
    public SeedData? Data { get; } = data;
    public IReadOnlyList<SeedError> Errors { get; } = errors;
    public bool Succeeded => Errors.Count == 0;
}
