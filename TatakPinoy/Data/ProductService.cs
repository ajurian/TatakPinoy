using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.Data;

public abstract record ProductSaveResult
{
    public sealed record Added(int ProductId) : ProductSaveResult;

    public sealed record Saved : ProductSaveResult;

    /// <summary>The Brand left Approved while the add form was open (FR-06); nothing was added.</summary>
    public sealed record BrandNotApproved : ProductSaveResult;

    /// <summary>The stock moved while the edit form was open; nothing was saved.</summary>
    public sealed record StockChanged(int CurrentStock) : ProductSaveResult;
}

/// <summary>
/// The Seller's product save with its image (FR-06, FR-10, NFR-12). A newly chosen image is copied into
/// Images/products, then one guarded write runs: the insert only while the Brand is Approved, the update
/// only while the stock is what the form loaded. A refused or failed write deletes the copy again.
/// Expected outcomes come back as results; real faults throw (ADR-0006).
/// </summary>
public sealed class ProductService(string connectionString, ImageStore images)
{
    private readonly ProductRepository _products = new(connectionString);

    /// <summary>Adds a product with <paramref name="draft"/>.ImagePath a source file to copy.</summary>
    public ProductSaveResult Add(int brandId, ProductDraft draft, DateTime now)
    {
        var copy = images.Save(draft.ImagePath, ImageKind.Product);
        try
        {
            if (_products.Insert(brandId, draft with { ImagePath = copy }, now) is { } id)
                return new ProductSaveResult.Added(id);

            Delete(copy);
            return new ProductSaveResult.BrandNotApproved();
        }
        catch
        {
            Delete(copy);
            throw;
        }
    }

    /// <summary>
    /// Saves <paramref name="after"/> over <paramref name="current"/>, guarded on current.Stock. The image
    /// is new exactly when its path differs from the stored one.
    /// </summary>
    public ProductSaveResult Edit(Product current, ProductDraft after)
    {
        var isNewImage = !string.Equals(after.ImagePath, current.ImagePath, StringComparison.Ordinal);
        var copy = isNewImage ? images.Save(after.ImagePath, ImageKind.Product) : null;
        try
        {
            var stored = copy is null ? after : after with { ImagePath = copy };
            if (_products.Update(current.ProductId, current.BrandId, current.Stock, stored))
                return new ProductSaveResult.Saved();

            Delete(copy);
            return new ProductSaveResult.StockChanged(_products.StockOf(current.ProductId) ?? 0);
        }
        catch
        {
            Delete(copy);
            throw;
        }
    }

    private void Delete(string? relative)
    {
        if (relative is null)
            return;
        try
        {
            File.Delete(images.Resolve(relative));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // An unused file left in Images is harmless (design: Non-Goals).
        }
    }
}
