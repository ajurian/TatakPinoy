using System.Security.Cryptography;
using Microsoft.Data.SqlClient;
using TatakPinoy.Data;
using TatakPinoy.Models;
using TatakPinoy.Rules;
using static TatakPinoy.Tests.Data.ProductTestData;

namespace TatakPinoy.Tests.Data;

/// <summary>CartItemRepository against TatakPinoy_Test. Each test makes its own Buyer, Seller, Brand and products.</summary>
[Collection("Database")]
public sealed class CartItemRepositoryTests(DatabaseFixture db)
{
    private readonly CartItemRepository _cart = new(db.ConnectionString);

    private int NewBuyer() =>
        new UserRepository(db.ConnectionString).Insert("Ana Reyes", $"buyer-{Guid.NewGuid():N}@example.com",
            "09171230002", Role.Buyer,
            new HashedPassword(RandomNumberGenerator.GetBytes(32), RandomNumberGenerator.GetBytes(16)),
            Created)!.Value;

    private int NewListedProduct(int stock = 12, string name = "Inabel Throw", decimal price = 1250m, int? brandId = null) =>
        NewProduct(db.ConnectionString, brandId ?? NewBrand(db.ConnectionString),
            Draft with { Stock = stock, Name = name, Price = price });

    // The Buyer's stored rows, in CartItemId order.
    private List<(int ProductId, int Quantity)> Rows(int buyer)
    {
        using var connection = new SqlConnection(db.ConnectionString);
        connection.Open();
        using var command = new SqlCommand(
            "SELECT ProductId, Quantity FROM CartItems WHERE BuyerUserId = @b ORDER BY CartItemId", connection);
        command.Parameters.AddWithValue("@b", buyer);
        using var r = command.ExecuteReader();
        var rows = new List<(int, int)>();
        while (r.Read())
            rows.Add((r.GetInt32(0), r.GetInt32(1)));
        return rows;
    }

    // A row as SSMS would put it there, whatever the product's state; returns its CartItemId.
    private int InsertRow(int buyer, int productId, int quantity)
    {
        using var connection = new SqlConnection(db.ConnectionString);
        connection.Open();
        using var command = new SqlCommand("""
            INSERT INTO CartItems (BuyerUserId, ProductId, Quantity) OUTPUT INSERTED.CartItemId
            VALUES (@b, @p, @q)
            """, connection);
        command.Parameters.AddWithValue("@b", buyer);
        command.Parameters.AddWithValue("@p", productId);
        command.Parameters.AddWithValue("@q", quantity);
        return (int)command.ExecuteScalar();
    }

    // --- Add ---

    [Fact]
    public void Add_inserts_a_line()
    {
        var buyer = NewBuyer();
        var product = NewListedProduct(stock: 12);

        var result = _cart.Add(buyer, product, 2);

        Assert.Equal(new CartAddResult.Added(2, 2, 12), result);
        Assert.Equal([(product, 2)], Rows(buyer));
    }

    [Fact]
    public void Adding_the_same_product_again_raises_that_one_line()
    {
        var buyer = NewBuyer();
        var product = NewListedProduct(stock: 12);
        _cart.Add(buyer, product, 2);

        var result = _cart.Add(buyer, product, 3);

        Assert.Equal(new CartAddResult.Added(3, 5, 12), result);
        Assert.Equal([(product, 5)], Rows(buyer));
    }

    [Fact]
    public void Add_above_the_stock_left_stores_only_up_to_the_stock()
    {
        var buyer = NewBuyer();
        var product = NewListedProduct(stock: 12);
        _cart.Add(buyer, product, 10);
        SetStock(db.ConnectionString, product, 11);

        var result = _cart.Add(buyer, product, 3);

        Assert.Equal(new CartAddResult.Added(1, 11, 11), result);
        Assert.Equal([(product, 11)], Rows(buyer));
    }

    [Fact]
    public void Add_when_the_stock_fell_after_the_page_opened_adds_what_is_left()
    {
        var buyer = NewBuyer();
        var product = NewListedProduct(stock: 12);
        SetStock(db.ConnectionString, product, 2);

        Assert.Equal(new CartAddResult.Added(2, 2, 2), _cart.Add(buyer, product, 3));
        Assert.Equal([(product, 2)], Rows(buyer));
    }

    [Fact]
    public void Add_when_the_cart_holds_all_the_stock_returns_NoneLeft_and_writes_nothing()
    {
        var buyer = NewBuyer();
        var product = NewListedProduct(stock: 2);
        _cart.Add(buyer, product, 2);

        Assert.Equal(new CartAddResult.NoneLeft(2, 2), _cart.Add(buyer, product, 1));
        Assert.Equal([(product, 2)], Rows(buyer));
    }

    [Fact]
    public void Add_at_stock_0_returns_NoneLeft_and_writes_nothing()
    {
        var buyer = NewBuyer();
        var product = NewListedProduct(stock: 0);

        Assert.Equal(new CartAddResult.NoneLeft(0, 0), _cart.Add(buyer, product, 1));
        Assert.Empty(Rows(buyer));
    }

    [Theory]
    [InlineData(BrandStatus.Approved, true, false)]
    [InlineData(BrandStatus.Approved, false, true)]
    [InlineData(BrandStatus.Pending, false, false)]
    [InlineData(BrandStatus.Rejected, false, false)]
    [InlineData(BrandStatus.Suspended, false, false)]
    public void Add_for_an_Unlisted_product_returns_Unlisted_and_writes_nothing(BrandStatus status, bool hidden,
                                                                                bool suspended)
    {
        var buyer = NewBuyer();
        var product = NewProduct(db.ConnectionString, NewBrand(db.ConnectionString, status),
            hidden: hidden, suspended: suspended);

        Assert.IsType<CartAddResult.Unlisted>(_cart.Add(buyer, product, 1));
        Assert.Empty(Rows(buyer));
    }

    [Fact]
    public void Add_for_an_unknown_product_returns_Unlisted() =>
        Assert.IsType<CartAddResult.Unlisted>(_cart.Add(NewBuyer(), -1, 1));

    [Fact]
    public void Add_refuses_a_quantity_below_1() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => _cart.Add(NewBuyer(), NewListedProduct(), 0));

    // --- ListForBuyer, QuantityOf, CountFor ---

    [Fact]
    public void ListForBuyer_returns_only_that_Buyers_lines_in_added_order_with_current_facts()
    {
        var buyer = NewBuyer();
        var other = NewBuyer();
        var brand = NewBrand(db.ConnectionString, brandName: $"Habi {Guid.NewGuid():N}"[..20], province: "Benguet");
        var suspendedBrand = NewBrand(db.ConnectionString, province: "Cebu");
        var listed = NewListedProduct(stock: 7, name: "Inabel Throw", price: 1250m, brandId: brand);
        var hidden = NewProduct(db.ConnectionString, brand, Draft with { Name = "Abaca Tote" }, hidden: true);
        var ofSuspended = NewProduct(db.ConnectionString, suspendedBrand, Draft with { Name = "Coco Bowl" });
        var idListed = InsertRow(buyer, listed, 2);
        var idHidden = InsertRow(buyer, hidden, 1);
        var idSuspended = InsertRow(buyer, ofSuspended, 3);
        InsertRow(other, listed, 4);
        BrandRepositoryTests.SetStatus(db.ConnectionString, suspendedBrand, BrandStatus.Suspended, "Report confirmed");
        ProductTestData.Execute(db.ConnectionString, "UPDATE Products SET Price = 1300 WHERE ProductId = @id",
            ("@id", listed));

        var lines = _cart.ListForBuyer(buyer);

        Assert.Equal([idListed, idHidden, idSuspended], lines.Select(l => l.CartItemId));
        var brandName = new BrandRepository(db.ConnectionString).FindById(brand)!.BrandName;
        Assert.Equal(new CartLine(idListed, listed, "Inabel Throw", brand, brandName, "CAR", 1300m, 2, 7, true), lines[0]);
        Assert.Equal((false, "CAR"), (lines[1].IsListed, lines[1].BrandRegion));
        Assert.Equal((false, "VII", 3), (lines[2].IsListed, lines[2].BrandRegion, lines[2].Quantity));
        Assert.Equal(ProductRules.IsListed(BrandStatus.Approved, true, false), lines[1].IsListed);
        Assert.Equal(ProductRules.IsListed(BrandStatus.Suspended, false, false), lines[2].IsListed);
    }

    [Fact]
    public void ListForBuyer_of_an_empty_cart_is_empty() => Assert.Empty(_cart.ListForBuyer(NewBuyer()));

    [Fact]
    public void QuantityOf_and_CountFor()
    {
        var buyer = NewBuyer();
        var a = NewListedProduct();
        var b = NewListedProduct();
        var c = NewProduct(db.ConnectionString, NewBrand(db.ConnectionString), hidden: true);
        InsertRow(buyer, a, 2);
        InsertRow(buyer, c, 4);
        InsertRow(NewBuyer(), b, 9);

        Assert.Equal(2, _cart.QuantityOf(buyer, a));
        Assert.Equal(0, _cart.QuantityOf(buyer, b));
        Assert.Equal(6, _cart.CountFor(buyer));
        Assert.Equal(0, _cart.CountFor(NewBuyer()));
    }

    // --- SetQuantity ---

    [Fact]
    public void SetQuantity_within_stock_is_Saved()
    {
        var buyer = NewBuyer();
        var product = NewListedProduct(stock: 5);
        var id = InsertRow(buyer, product, 1);

        Assert.IsType<CartChangeResult.Saved>(_cart.SetQuantity(buyer, id, 5));
        Assert.Equal([(product, 5)], Rows(buyer));
    }

    [Fact]
    public void SetQuantity_above_the_stock_now_is_Short_with_the_fresh_stock_and_changes_nothing()
    {
        var buyer = NewBuyer();
        var product = NewListedProduct(stock: 5);
        var id = InsertRow(buyer, product, 1);
        SetStock(db.ConnectionString, product, 2);

        Assert.Equal(new CartChangeResult.Short(2), _cart.SetQuantity(buyer, id, 4));
        Assert.Equal([(product, 1)], Rows(buyer));
    }

    [Fact]
    public void SetQuantity_on_an_Unlisted_line_is_Unavailable_and_changes_nothing()
    {
        var buyer = NewBuyer();
        var product = NewProduct(db.ConnectionString, NewBrand(db.ConnectionString), hidden: true);
        var id = InsertRow(buyer, product, 1);

        Assert.IsType<CartChangeResult.Unavailable>(_cart.SetQuantity(buyer, id, 2));
        Assert.Equal([(product, 1)], Rows(buyer));
    }

    [Fact]
    public void SetQuantity_on_a_removed_line_is_Gone()
    {
        var buyer = NewBuyer();
        var id = InsertRow(buyer, NewListedProduct(), 1);
        _cart.Remove(buyer, id);

        Assert.IsType<CartChangeResult.Gone>(_cart.SetQuantity(buyer, id, 2));
    }

    [Fact]
    public void SetQuantity_on_another_Buyers_line_is_Gone_and_changes_nothing()
    {
        var owner = NewBuyer();
        var product = NewListedProduct();
        var id = InsertRow(owner, product, 1);

        Assert.IsType<CartChangeResult.Gone>(_cart.SetQuantity(NewBuyer(), id, 2));
        Assert.Equal([(product, 1)], Rows(owner));
    }

    [Fact]
    public void SetQuantity_refuses_a_quantity_below_1()
    {
        var buyer = NewBuyer();
        var id = InsertRow(buyer, NewListedProduct(), 1);

        Assert.Throws<ArgumentOutOfRangeException>(() => _cart.SetQuantity(buyer, id, 0));
    }

    // --- Remove ---

    [Fact]
    public void Remove_deletes_the_Buyers_own_line()
    {
        var buyer = NewBuyer();
        var keep = NewListedProduct();
        var id = InsertRow(buyer, NewListedProduct(), 1);
        InsertRow(buyer, keep, 2);

        Assert.True(_cart.Remove(buyer, id));
        Assert.Equal([(keep, 2)], Rows(buyer));
        Assert.False(_cart.Remove(buyer, id));
    }

    [Fact]
    public void Remove_leaves_another_Buyers_line()
    {
        var owner = NewBuyer();
        var product = NewListedProduct();
        var id = InsertRow(owner, product, 1);

        Assert.False(_cart.Remove(NewBuyer(), id));
        Assert.Equal([(product, 1)], Rows(owner));
    }

    // --- Checkout: inside the coordinator's transaction ---

    [Fact]
    public void ListForBuyer_in_a_transaction_returns_the_same_lines()
    {
        var buyer = NewBuyer();
        var brand = NewBrand(db.ConnectionString);
        _cart.Add(buyer, NewListedProduct(brandId: brand, name: "Inabel Throw"), 2);
        _cart.Add(buyer, NewListedProduct(name: "Coco Bowl"), 1);
        InsertRow(buyer, NewProduct(db.ConnectionString, brand, Draft, hidden: true), 1);

        using var connection = db.Open();
        using var transaction = connection.BeginTransaction();
        var locked = CartItemRepository.ListForBuyer(connection, transaction, buyer);
        transaction.Commit();

        Assert.Equal(_cart.ListForBuyer(buyer), locked);
        Assert.Equal(3, locked.Count);
    }

    [Fact]
    public void ClearForBuyer_deletes_only_that_buyers_lines()
    {
        var buyer = NewBuyer();
        var other = NewBuyer();
        var product = NewListedProduct();
        _cart.Add(buyer, product, 1);
        _cart.Add(buyer, NewListedProduct(), 1);
        _cart.Add(other, product, 1);

        using (var connection = db.Open())
        {
            using var transaction = connection.BeginTransaction();
            CartItemRepository.ClearForBuyer(connection, transaction, buyer);
            transaction.Commit();
        }

        Assert.Empty(Rows(buyer));
        Assert.Equal([(product, 1)], Rows(other));
    }
}
