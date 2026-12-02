using TatakPinoy.Models;

namespace TatakPinoy.Rules;

/// <summary>A listed product as a catalog card shows it (FR-12), with its brand's name.</summary>
public sealed record CatalogItem(int ProductId, string ProductCode, string Name, string Category, decimal Price,
                                 int Stock, string ImagePath, OriginTag OriginTag, string MadeIn,
                                 int BrandId, string BrandName, DateTime CreatedAt);
