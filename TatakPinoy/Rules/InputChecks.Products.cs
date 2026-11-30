namespace TatakPinoy.Rules;

/// <summary>The product-management and product-catalog specs' messages, exactly as written there.</summary>
public static partial class InputChecks
{
    // --- ProductEditForm fields (product-management spec) ---
    public const string EnterProductName = "Enter the product name.";
    public const string PickCategory = "Pick a category.";
    public const string EnterPrice = "Enter a price above ₱0.00.";
    public const string DescribeProduct = "Describe the product.";
    public const string ListMaterials = "List the materials.";
    public const string ChooseProductImage = "Choose a product image.";
    public const string PickOriginTag = "Pick an origin tag.";
    public const string PickMadeProvince = "Pick the province where it's made.";
    public const string EnterMadeCountry = "Enter the country where it's made.";
    public const string MadeInPhilippines = "Pick PH-Made for a product made in the Philippines.";

    // --- Saving, hiding and loading products (product-management spec) ---
    public const string BrandNotApproved = "Your brand isn't approved right now, so the product wasn't added.";
    public const string ProductSaveFailed = "The product couldn't be saved. Nothing was changed.";
    public const string ProductsLoadFailed = "Couldn't load your products. Select the Products tab again to retry.";
    public const string SuspendedByAdminNote = "Suspended by admin — only the admin can change this.";
    public const string NoProductsYet = "You haven't added any products yet.";

    // --- Catalog, product page and brand page (product-catalog spec) ---
    public const string ProductNoLongerListed = "This product is no longer in the catalog.";
    public const string BrandNoLongerListed = "This brand is no longer in the catalog.";
    public const string CatalogRefreshFailed = "Couldn't refresh the catalog. Try again.";
    public const string NoProductsMatch = "No products match these filters";
    public const string BrandHasNoProducts = "This brand has no products in the catalog right now.";
    public const string SearchPlaceholder = "Search products or brands";

    /// <summary>Beside the stock field when a sale or cancel moved the stock while the form was open.</summary>
    public static string StockChanged(int currentStock) =>
        $"The stock changed to {currentStock} while you were editing. Check it and save again.";

    public static string ProductAdded(string name) => $"{name} added.";
    public static string ProductSaved(string name) => $"{name} saved.";
    public static string ProductHidden(string name) => $"{name} is hidden. Buyers can't see it now.";
    public static string ProductUnhidden(string name) => $"{name} is no longer hidden.";
    public static string ProductChangeFailed(string name) => $"Couldn't change {name}. Try again.";
}
