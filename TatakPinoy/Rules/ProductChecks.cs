using TatakPinoy.Models;

namespace TatakPinoy.Rules;

/// <summary>The ProductEditForm fields that can show an error, in screen order.</summary>
public enum ProductField
{
    Name,
    Category,
    Price,
    Description,
    Materials,
    Image,
    OriginTag,
    Province,
    Country,
}

/// <summary>
/// What ProductEditForm read from its controls. Price and Stock are the NumericUpDown values. Province
/// and Country are both passed; only the one the Origin tag calls for is read. ImagePath is the stored
/// relative path or a newly chosen source file.
/// </summary>
public sealed record ProductInput(string? Name, string? Category, decimal Price, int Stock, string? Description,
                                  string? Materials, string? ImagePath, OriginTag? OriginTag,
                                  string? Province, string? Country);

/// <summary>A checked product, trimmed, with MadeIn set from the field the Origin tag calls for.</summary>
public sealed record ProductDraft(string Name, string Category, decimal Price, int Stock, string Description,
                                  string Materials, string ImagePath, OriginTag OriginTag, string MadeIn);

/// <summary>Every field error at once; Draft is set only when there are none.</summary>
public sealed record ProductCheck(IReadOnlyDictionary<ProductField, string> Errors, ProductDraft? Draft);

/// <summary>Every ProductEditForm field check and its message (FR-10, NFR-06, SRS Section 5 "Origin tags").</summary>
public static class ProductChecks
{
    public const decimal MaxPrice = 100_000m;
    public const int MaxStock = 10_000;

    /// <summary>
    /// Checks every field and returns all failures at once. Price and stock outside the controls' ranges
    /// (₱0–₱100,000 in centavos, 0–10,000) can only come from a bug, so they throw.
    /// </summary>
    public static ProductCheck Check(ProductInput input)
    {
        if (input.Price < 0 || input.Price > MaxPrice || decimal.Round(input.Price, 2) != input.Price)
            throw new ArgumentOutOfRangeException(nameof(input), input.Price, "Price must be ₱0 to ₱100,000 in centavos.");
        if (input.Stock < 0 || input.Stock > MaxStock)
            throw new ArgumentOutOfRangeException(nameof(input), input.Stock, "Stock must be 0 to 10,000.");

        var errors = new Dictionary<ProductField, string>();
        void Add(ProductField field, string? message)
        {
            if (message is not null)
                errors[field] = message;
        }

        Add(ProductField.Name, InputChecks.Text(input.Name, FieldLimits.ProductName, InputChecks.EnterProductName));
        Add(ProductField.Category,
            input.Category is { } category && Categories.IsCategory(category) ? null : InputChecks.PickCategory);
        Add(ProductField.Price, input.Price > 0 ? null : InputChecks.EnterPrice);
        Add(ProductField.Description,
            InputChecks.Text(input.Description, FieldLimits.Description, InputChecks.DescribeProduct));
        Add(ProductField.Materials, InputChecks.Text(input.Materials, FieldLimits.Materials, InputChecks.ListMaterials));
        Add(ProductField.Image, string.IsNullOrWhiteSpace(input.ImagePath) ? InputChecks.ChooseProductImage : null);

        string? madeIn = null;
        switch (input.OriginTag)
        {
            case null:
                Add(ProductField.OriginTag, InputChecks.PickOriginTag);
                break;
            case OriginTag.PhMade:
                if (input.Province is { } province && Regions.IsProvince(province))
                    madeIn = province;
                else
                    Add(ProductField.Province, InputChecks.PickMadeProvince);
                break;
            default:
                var country = input.Country?.Trim() ?? "";
                var error = InputChecks.Text(country, FieldLimits.MadeIn, InputChecks.EnterMadeCountry)
                            ?? (ProductRules.IsPhilippines(country) ? InputChecks.MadeInPhilippines : null);
                Add(ProductField.Country, error);
                madeIn = country;
                break;
        }

        if (errors.Count > 0)
            return new ProductCheck(errors, null);

        var draft = new ProductDraft(input.Name!.Trim(), input.Category!, input.Price, input.Stock,
            input.Description!.Trim(), input.Materials!.Trim(), input.ImagePath!.Trim(), input.OriginTag!.Value, madeIn!);
        return new ProductCheck(errors, draft);
    }
}
