using System.Security.Cryptography;
using Microsoft.Data.SqlClient;
using TatakPinoy.Data;
using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.Tests.Data;

/// <summary>Arranges brands and products in TatakPinoy_Test for the product and review tests.</summary>
internal static class ProductTestData
{
    public static readonly DateTime Created = new(2026, 11, 30, 9, 0, 0);

    public static readonly ProductDraft Draft = new(
        "Inabel Throw", "Crafts & Home", 1250m, 12, "Handwoven in Ilocos.", "Cotton",
        "Images/products/throw.png", OriginTag.PhMade, "Ilocos Norte");

    /// <summary>A new Seller with a Brand in <paramref name="status"/>; returns the BrandId.</summary>
    public static int NewBrand(string connectionString, BrandStatus status = BrandStatus.Approved,
                               string? brandName = null, string province = "Benguet")
    {
        var brands = new BrandRepository(connectionString);
        var seller = BrandRepositoryTests.NewSeller(connectionString);
        var profile = BrandRepositoryTests.Profile with
        {
            BrandName = brandName ?? $"Brand {Guid.NewGuid():N}"[..30], Province = province,
        };
        var id = brands.Insert(seller, profile, Created)!.Value;
        if (status != BrandStatus.Pending)
            BrandRepositoryTests.SetStatus(connectionString, id, status, null);
        return id;
    }

    /// <summary>Inserts a product directly, whatever the Brand status, with the given flags.</summary>
    public static int NewProduct(string connectionString, int brandId, ProductDraft? draft = null,
                                 DateTime? createdAt = null, bool hidden = false, bool suspended = false)
    {
        var d = draft ?? Draft;
        using var connection = new SqlConnection(connectionString);
        connection.Open();
        using var command = new SqlCommand("""
            INSERT INTO Products (BrandId, Name, Category, Price, Stock, Description, ImagePath, Materials,
                                  OriginTag, MadeIn, IsHidden, IsSuspended, CreatedAt)
            OUTPUT INSERTED.ProductId
            VALUES (@brand, @name, @category, @price, @stock, @description, @image, @materials,
                    @tag, @madeIn, @hidden, @suspended, @created)
            """, connection);
        command.Parameters.AddWithValue("@brand", brandId);
        command.Parameters.AddWithValue("@name", d.Name);
        command.Parameters.AddWithValue("@category", d.Category);
        command.Parameters.AddWithValue("@price", d.Price);
        command.Parameters.AddWithValue("@stock", d.Stock);
        command.Parameters.AddWithValue("@description", d.Description);
        command.Parameters.AddWithValue("@image", d.ImagePath);
        command.Parameters.AddWithValue("@materials", d.Materials);
        command.Parameters.AddWithValue("@tag", OriginTagText.ToText(d.OriginTag));
        command.Parameters.AddWithValue("@madeIn", d.MadeIn);
        command.Parameters.AddWithValue("@hidden", hidden);
        command.Parameters.AddWithValue("@suspended", suspended);
        command.Parameters.AddWithValue("@created", createdAt ?? Created);
        return (int)command.ExecuteScalar();
    }

    /// <summary>A new Buyer account; returns the UserId.</summary>
    public static int NewBuyer(string connectionString, string fullName = "Ana Reyes") =>
        new UserRepository(connectionString).Insert(fullName, $"buyer-{Guid.NewGuid():N}@example.com",
            "09171230002", Role.Buyer,
            new HashedPassword(RandomNumberGenerator.GetBytes(32), RandomNumberGenerator.GetBytes(16)),
            Created)!.Value;

    public static T Scalar<T>(string connectionString, string sql, params (string Name, object Value)[] parameters)
    {
        using var connection = new SqlConnection(connectionString);
        connection.Open();
        using var command = new SqlCommand(sql, connection);
        foreach (var (name, value) in parameters)
            command.Parameters.AddWithValue(name, value);
        return (T)command.ExecuteScalar();
    }

    public static void Execute(string connectionString, string sql, params (string Name, object Value)[] parameters)
    {
        using var connection = new SqlConnection(connectionString);
        connection.Open();
        using var command = new SqlCommand(sql, connection);
        foreach (var (name, value) in parameters)
            command.Parameters.AddWithValue(name, value);
        command.ExecuteNonQuery();
    }

    public static void SetStock(string connectionString, int productId, int stock) =>
        Execute(connectionString, "UPDATE Products SET Stock = @stock WHERE ProductId = @id",
            ("@stock", stock), ("@id", productId));

    public static void SetSuspended(string connectionString, int productId, bool suspended) =>
        Execute(connectionString, "UPDATE Products SET IsSuspended = @s WHERE ProductId = @id",
            ("@s", suspended), ("@id", productId));
}
