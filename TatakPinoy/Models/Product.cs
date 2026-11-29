namespace TatakPinoy.Models;

/// <summary>
/// One row of Products (SRS Section 9). ProductCode is computed by the database from ProductId.
/// MadeIn holds the province for PH-Made and the country for the other two tags.
/// </summary>
public sealed class Product
{
    public int ProductId { get; set; }
    public int BrandId { get; set; }
    public string ProductCode { get; set; } = "";
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public string Description { get; set; } = "";
    public string ImagePath { get; set; } = "";
    public string Materials { get; set; } = "";
    public OriginTag OriginTag { get; set; }
    public string MadeIn { get; set; } = "";
    public bool IsHidden { get; set; }
    public bool IsSuspended { get; set; }
    public DateTime CreatedAt { get; set; }
}
