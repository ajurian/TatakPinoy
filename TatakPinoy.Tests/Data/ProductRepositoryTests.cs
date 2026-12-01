using Microsoft.Data.SqlClient;
using TatakPinoy.Data;
using TatakPinoy.Models;
using TatakPinoy.Rules;
using static TatakPinoy.Tests.Data.ProductTestData;

namespace TatakPinoy.Tests.Data;

/// <summary>ProductRepository against TatakPinoy_Test. Each test inserts its own Seller and Brand.</summary>
[Collection("Database")]
public sealed class ProductRepositoryTests(DatabaseFixture db)
{
    private readonly ProductRepository _products = new(db.ConnectionString);

    private Product Stored(int brandId, int productId) =>
        _products.ListByBrand(brandId).Single(p => p.ProductId == productId);

    // --- Seller side: Insert ---

    [Fact]
    public void Insert_for_an_Approved_brand_stores_every_field_with_a_product_code()
    {
        var brand = NewBrand(db.ConnectionString);

        var id = _products.Insert(brand, Draft, Created);

        Assert.NotNull(id);
        var p = Stored(brand, id.Value);
        Assert.Equal(brand, p.BrandId);
        Assert.Equal($"TP-{id.Value:D6}", p.ProductCode);
        Assert.Equal(Draft, new ProductDraft(p.Name, p.Category, p.Price, p.Stock, p.Description, p.Materials,
            p.ImagePath, p.OriginTag, p.MadeIn));
        Assert.False(p.IsHidden);
        Assert.False(p.IsSuspended);
        Assert.Equal(Created, p.CreatedAt);
    }

    [Theory]
    [InlineData(BrandStatus.Pending)]
    [InlineData(BrandStatus.Rejected)]
    [InlineData(BrandStatus.Suspended)]
    public void Insert_for_a_brand_that_isnt_Approved_adds_nothing(BrandStatus status)
    {
        var brand = NewBrand(db.ConnectionString, status);

        Assert.Null(_products.Insert(brand, Draft, Created));
        Assert.Empty(_products.ListByBrand(brand));
    }

    [Fact]
    public void Insert_stores_the_PH_Designed_tag_text()
    {
        var brand = NewBrand(db.ConnectionString);

        var id = _products.Insert(brand, Draft with { OriginTag = OriginTag.PhDesigned, MadeIn = "Vietnam" }, Created)!.Value;

        var p = Stored(brand, id);
        Assert.Equal((OriginTag.PhDesigned, "Vietnam"), (p.OriginTag, p.MadeIn));
    }

    // --- ListByBrand ---

    [Fact]
    public void ListByBrand_returns_only_that_brands_products_newest_first()
    {
        var brand = NewBrand(db.ConnectionString);
        var other = NewBrand(db.ConnectionString);
        var older = NewProduct(db.ConnectionString, brand, createdAt: Created);
        var newer = NewProduct(db.ConnectionString, brand, createdAt: Created.AddHours(1), hidden: true);
        var sameTimeLaterId = NewProduct(db.ConnectionString, brand, createdAt: Created.AddHours(1), suspended: true);
        NewProduct(db.ConnectionString, other);

        var list = _products.ListByBrand(brand);

        Assert.Equal([sameTimeLaterId, newer, older], list.Select(p => p.ProductId));
        Assert.True(list[1].IsHidden);
        Assert.True(list[0].IsSuspended);
    }

    // --- Update ---

    [Fact]
    public void Update_with_the_right_stock_writes_every_field_and_keeps_the_flags_and_CreatedAt()
    {
        var brand = NewBrand(db.ConnectionString);
        var id = NewProduct(db.ConnectionString, brand, hidden: true, suspended: true);
        var after = new ProductDraft("Inabel Runner", "Fashion", 990.50m, 3, "New.", "Abaca",
            "Images/products/new.png", OriginTag.DisclosedImport, "China");

        Assert.True(_products.Update(id, brand, Draft.Stock, after));

        var p = Stored(brand, id);
        Assert.Equal(after, new ProductDraft(p.Name, p.Category, p.Price, p.Stock, p.Description, p.Materials,
            p.ImagePath, p.OriginTag, p.MadeIn));
        Assert.True(p.IsHidden);
        Assert.True(p.IsSuspended);
        Assert.Equal(Created, p.CreatedAt);
    }

    [Fact]
    public void Update_with_a_stale_stock_changes_nothing()
    {
        var brand = NewBrand(db.ConnectionString);
        var id = NewProduct(db.ConnectionString, brand);
        SetStock(db.ConnectionString, id, 10);

        Assert.False(_products.Update(id, brand, 12, Draft with { Name = "Stale", Stock = 12 }));

        var p = Stored(brand, id);
        Assert.Equal(("Inabel Throw", 10), (p.Name, p.Stock));
    }

    [Fact]
    public void Update_with_another_brands_id_changes_nothing()
    {
        var brand = NewBrand(db.ConnectionString);
        var other = NewBrand(db.ConnectionString);
        var id = NewProduct(db.ConnectionString, brand);

        Assert.False(_products.Update(id, other, Draft.Stock, Draft with { Name = "Taken over" }));
        Assert.Equal("Inabel Throw", Stored(brand, id).Name);
    }

    [Fact]
    public void StockOf_returns_the_current_stock_or_null()
    {
        var brand = NewBrand(db.ConnectionString);
        var id = NewProduct(db.ConnectionString, brand);
        SetStock(db.ConnectionString, id, 7);

        Assert.Equal(7, _products.StockOf(id));
        Assert.Null(_products.StockOf(-1));
    }

    // --- SetHidden ---

    [Fact]
    public void SetHidden_sets_and_clears_the_flag()
    {
        var brand = NewBrand(db.ConnectionString);
        var id = NewProduct(db.ConnectionString, brand);

        Assert.True(_products.SetHidden(id, brand, true));
        Assert.True(Stored(brand, id).IsHidden);
        Assert.True(_products.SetHidden(id, brand, false));
        Assert.False(Stored(brand, id).IsHidden);
    }

    [Fact]
    public void SetHidden_refuses_an_Admin_suspended_product()
    {
        var brand = NewBrand(db.ConnectionString);
        var id = NewProduct(db.ConnectionString, brand, suspended: true);

        Assert.False(_products.SetHidden(id, brand, true));
        Assert.False(Stored(brand, id).IsHidden);
    }

    [Fact]
    public void SetHidden_refuses_another_brands_product()
    {
        var brand = NewBrand(db.ConnectionString);
        var other = NewBrand(db.ConnectionString);
        var id = NewProduct(db.ConnectionString, brand);

        Assert.False(_products.SetHidden(id, other, true));
        Assert.False(Stored(brand, id).IsHidden);
    }

    // --- Buyer side: Search ---

    /// <summary>Text no other test's rows contain, so a search for it sees only this test's products.</summary>
    private static string Token() => "zq" + Guid.NewGuid().ToString("N")[..10];

    private IReadOnlyList<CatalogItem> Search(string token, Func<CatalogFilter, CatalogFilter>? change = null) =>
        _products.Search((change ?? (f => f))(CatalogFilter.Default with { Search = token }));

    private static ProductDraft Named(string name) => Draft with { Name = name };

    [Fact]
    public void Search_returns_exactly_the_products_IsListed_accepts()
    {
        var token = Token();
        var expected = new HashSet<int>();
        var all = new HashSet<int>();
        foreach (var status in Enum.GetValues<BrandStatus>())
        {
            var brand = NewBrand(db.ConnectionString, status);
            foreach (var hidden in new[] { false, true })
            foreach (var suspended in new[] { false, true })
            {
                var id = NewProduct(db.ConnectionString, brand, Named($"{token} {status} {hidden} {suspended}"),
                    hidden: hidden, suspended: suspended);
                all.Add(id);
                if (ProductRules.IsListed(status, hidden, suspended))
                    expected.Add(id);
            }
        }

        var found = Search(token).Select(i => i.ProductId).ToHashSet();

        Assert.Equal(16, all.Count);
        Assert.Single(expected);
        Assert.Equal(expected, found);
    }

    [Fact]
    public void Search_by_exact_name_never_finds_an_Unlisted_product()
    {
        var token = Token();
        var approved = NewBrand(db.ConnectionString);
        var suspendedBrand = NewBrand(db.ConnectionString, BrandStatus.Suspended);
        NewProduct(db.ConnectionString, approved, Named($"{token} hidden"), hidden: true);
        NewProduct(db.ConnectionString, approved, Named($"{token} suspended"), suspended: true);
        NewProduct(db.ConnectionString, suspendedBrand, Named($"{token} brand"));

        Assert.Empty(Search($"{token} hidden"));
        Assert.Empty(Search($"{token} suspended"));
        Assert.Empty(Search($"{token} brand"));
    }

    [Fact]
    public void Search_returns_every_CatalogItem_field()
    {
        var token = Token();
        var brand = NewBrand(db.ConnectionString, brandName: $"{token} Co.");
        var id = NewProduct(db.ConnectionString, brand, Draft with { Stock = 0 });

        var item = Assert.Single(Search(token));

        Assert.Equal(new CatalogItem(id, $"TP-{id:D6}", Draft.Name, Draft.Category, Draft.Price, 0, Draft.ImagePath,
            Draft.OriginTag, Draft.MadeIn, brand, $"{token} Co.", Created), item);
    }

    [Fact]
    public void Search_matches_the_brand_name_too()
    {
        var token = Token();
        var brand = NewBrand(db.ConnectionString, brandName: $"Habi {token}");
        var id = NewProduct(db.ConnectionString, brand, Named("Abaca Tote"));

        Assert.Equal([id], Search(token).Select(i => i.ProductId));
    }

    [Fact]
    public void Search_ignores_case_and_surrounding_spaces()
    {
        var token = Token();
        var brand = NewBrand(db.ConnectionString);
        var id = NewProduct(db.ConnectionString, brand, Named($"Inabel {token} Throw"));

        Assert.Equal([id], Search($"  {token.ToUpperInvariant()} ").Select(i => i.ProductId));
        Assert.Equal([id], Search($"inabel {token}").Select(i => i.ProductId));
    }

    [Fact]
    public void Wildcard_characters_match_themselves()
    {
        var token = Token();
        var brand = NewBrand(db.ConnectionString);
        var percent = NewProduct(db.ConnectionString, brand, Named($"{token} 100% abaca"));
        NewProduct(db.ConnectionString, brand, Named($"{token} 100 abaca"));
        var underscore = NewProduct(db.ConnectionString, brand, Named($"{token} a_b"));
        NewProduct(db.ConnectionString, brand, Named($"{token} axb"));
        var bracket = NewProduct(db.ConnectionString, brand, Named($"{token} [x]"));

        Assert.Equal([percent], Search($"{token} 100%").Select(i => i.ProductId));
        Assert.Equal([underscore], Search($"{token} a_b").Select(i => i.ProductId));
        Assert.Equal([bracket], Search($"{token} [x]").Select(i => i.ProductId));
    }

    [Fact]
    public void Out_of_stock_listed_products_are_returned()
    {
        var token = Token();
        var brand = NewBrand(db.ConnectionString);
        var id = NewProduct(db.ConnectionString, brand, Named(token) with { Stock = 0 });

        Assert.Equal(0, Assert.Single(Search(token), i => i.ProductId == id).Stock);
    }

    [Fact]
    public void Category_filter()
    {
        var token = Token();
        var brand = NewBrand(db.ConnectionString);
        var bag = NewProduct(db.ConnectionString, brand, Named(token) with { Category = "Bags & Accessories" });
        NewProduct(db.ConnectionString, brand, Named(token) with { Category = "Fashion" });

        Assert.Equal([bag], Search(token, f => f with { Category = "Bags & Accessories" }).Select(i => i.ProductId));
    }

    [Fact]
    public void Region_filter_uses_the_Brand_region_not_the_Made_in_place()
    {
        var token = Token();
        var benguet = NewBrand(db.ConnectionString, province: "Benguet");
        var ilocos = NewBrand(db.ConnectionString, province: "Ilocos Norte");
        var fromCar = NewProduct(db.ConnectionString, benguet, Named(token) with { MadeIn = "Ilocos Norte" });
        var fromI = NewProduct(db.ConnectionString, ilocos, Named(token) with { MadeIn = "Benguet" });

        Assert.Equal([fromCar], Search(token, f => f with { RegionCode = "CAR" }).Select(i => i.ProductId));
        Assert.Equal([fromI], Search(token, f => f with { RegionCode = "I" }).Select(i => i.ProductId));
    }

    [Fact]
    public void Each_Origin_tag_alone_and_combined_with_OR()
    {
        var token = Token();
        var brand = NewBrand(db.ConnectionString);
        var made = NewProduct(db.ConnectionString, brand, Named(token) with { OriginTag = OriginTag.PhMade });
        var designed = NewProduct(db.ConnectionString, brand,
            Named(token) with { OriginTag = OriginTag.PhDesigned, MadeIn = "Vietnam" });
        var import = NewProduct(db.ConnectionString, brand,
            Named(token) with { OriginTag = OriginTag.DisclosedImport, MadeIn = "China" });

        int[] Tags(params OriginTag[] tags) =>
            Search(token, f => f with { OriginTags = tags.ToHashSet() }).Select(i => i.ProductId).Order().ToArray();

        Assert.Equal([made], Tags(OriginTag.PhMade));
        Assert.Equal([designed], Tags(OriginTag.PhDesigned));
        Assert.Equal([import], Tags(OriginTag.DisclosedImport));
        Assert.Equal(new[] { designed, import }.Order(), Tags(OriginTag.PhDesigned, OriginTag.DisclosedImport));
        Assert.Equal(new[] { made, designed, import }.Order(), Tags());
    }

    [Fact]
    public void Price_bounds_are_inclusive()
    {
        var token = Token();
        var brand = NewBrand(db.ConnectionString);
        var ids = new Dictionary<decimal, int>();
        foreach (var price in new[] { 799m, 800m, 1250m, 1300m, 1350m })
            ids[price] = NewProduct(db.ConnectionString, brand, Named(token) with { Price = price });

        var found = Search(token, f => f with { MinPrice = 800m, MaxPrice = 1300m }).Select(i => i.ProductId).ToHashSet();

        Assert.Equal(new[] { ids[800m], ids[1250m], ids[1300m] }.ToHashSet(), found);
    }

    [Fact]
    public void Filter_groups_combine_with_AND()
    {
        var token = Token();
        var brand = NewBrand(db.ConnectionString);
        var match = NewProduct(db.ConnectionString, brand,
            Named($"{token} tote") with { Category = "Bags & Accessories", OriginTag = OriginTag.PhMade });
        NewProduct(db.ConnectionString, brand,
            Named($"{token} tote") with { Category = "Fashion", OriginTag = OriginTag.PhMade });
        NewProduct(db.ConnectionString, brand,
            Named($"{token} tote") with { Category = "Bags & Accessories", OriginTag = OriginTag.PhDesigned, MadeIn = "Vietnam" });
        NewProduct(db.ConnectionString, brand,
            Named($"{token} pouch") with { Category = "Bags & Accessories", OriginTag = OriginTag.PhMade });

        var found = Search($"{token} tote", f => f with
        {
            Category = "Bags & Accessories", OriginTags = new HashSet<OriginTag> { OriginTag.PhMade },
        });

        Assert.Equal([match], found.Select(i => i.ProductId));
    }

    [Fact]
    public void Search_returns_newest_first()
    {
        var token = Token();
        var brand = NewBrand(db.ConnectionString);
        var old = NewProduct(db.ConnectionString, brand, Named(token), createdAt: Created);
        var newest = NewProduct(db.ConnectionString, brand, Named(token), createdAt: Created.AddDays(2));
        var middle = NewProduct(db.ConnectionString, brand, Named(token), createdAt: Created.AddDays(1));
        var middleLater = NewProduct(db.ConnectionString, brand, Named(token), createdAt: Created.AddDays(1));

        Assert.Equal([newest, middleLater, middle, old], Search(token).Select(i => i.ProductId));
    }

    // --- FindListed and ListListedByBrand ---

    [Fact]
    public void FindListed_returns_the_product_with_its_page_facts()
    {
        var token = Token();
        var brand = NewBrand(db.ConnectionString, brandName: $"{token} Co.", province: "Benguet");
        var id = NewProduct(db.ConnectionString, brand);

        var page = _products.FindListed(id);

        Assert.NotNull(page);
        Assert.Equal(new CatalogItem(id, $"TP-{id:D6}", Draft.Name, Draft.Category, Draft.Price, Draft.Stock,
            Draft.ImagePath, Draft.OriginTag, Draft.MadeIn, brand, $"{token} Co.", Created), page.Item);
        Assert.Equal((Draft.Description, Draft.Materials), (page.Description, page.Materials));
        Assert.Equal("CAR", page.BrandRegion);
    }

    [Theory]
    [InlineData(BrandStatus.Approved, true, false)]
    [InlineData(BrandStatus.Approved, false, true)]
    [InlineData(BrandStatus.Pending, false, false)]
    [InlineData(BrandStatus.Suspended, false, false)]
    public void FindListed_returns_null_for_an_Unlisted_product(BrandStatus status, bool hidden, bool suspended)
    {
        var brand = NewBrand(db.ConnectionString, status);
        var id = NewProduct(db.ConnectionString, brand, hidden: hidden, suspended: suspended);

        Assert.Null(_products.FindListed(id));
    }

    [Fact]
    public void FindListed_returns_null_for_an_unknown_id() => Assert.Null(_products.FindListed(-1));

    // --- FindOriginCard: no listed filter (FR-34, US06-P2) ---

    [Fact]
    public void FindOriginCard_returns_the_facts_for_an_exact_code()
    {
        var token = Token();
        var brand = NewBrand(db.ConnectionString, brandName: $"{token} Co.", province: "Benguet");
        var id = NewProduct(db.ConnectionString, brand, Draft with { OriginTag = OriginTag.PhDesigned, MadeIn = "Vietnam" });

        var facts = _products.FindOriginCard($"TP-{id:D6}");

        Assert.Equal(new OriginCardFacts($"TP-{id:D6}", $"{token} Co.", BrandStatus.Approved, OriginTag.PhDesigned,
            "Vietnam", "CAR"), facts);
    }

    [Fact]
    public void FindOriginCard_ignores_case()
    {
        var id = NewProduct(db.ConnectionString, NewBrand(db.ConnectionString));

        Assert.Equal($"TP-{id:D6}", _products.FindOriginCard($"tp-{id:D6}")?.ProductCode);
    }

    [Fact]
    public void FindOriginCard_doesnt_expand_padding_or_the_short_form()
    {
        var id = NewProduct(db.ConnectionString, NewBrand(db.ConnectionString));

        Assert.Null(_products.FindOriginCard($"TP-{id}"));
        Assert.Null(_products.FindOriginCard($"{id}"));
        Assert.Null(_products.FindOriginCard($"{id:D6}"));
    }

    [Theory]
    [InlineData(BrandStatus.Approved, true, false)]
    [InlineData(BrandStatus.Approved, false, true)]
    [InlineData(BrandStatus.Pending, false, false)]
    [InlineData(BrandStatus.Rejected, false, false)]
    [InlineData(BrandStatus.Suspended, false, false)]
    public void FindOriginCard_finds_Unlisted_products_with_the_real_brand_status(BrandStatus status, bool hidden,
                                                                                  bool suspended)
    {
        var brand = NewBrand(db.ConnectionString, status, province: "Cebu");
        var id = NewProduct(db.ConnectionString, brand, hidden: hidden, suspended: suspended);

        var facts = _products.FindOriginCard($"TP-{id:D6}");

        Assert.NotNull(facts);
        Assert.Equal((status, "VII"), (facts.BrandStatus, facts.BrandRegion));
    }

    [Fact]
    public void FindOriginCard_returns_null_for_an_unknown_code() =>
        Assert.Null(_products.FindOriginCard("TP-999999"));

    [Fact]
    public void ListListedByBrand_returns_only_that_brands_listed_products_newest_first()
    {
        var brand = NewBrand(db.ConnectionString);
        var other = NewBrand(db.ConnectionString);
        var older = NewProduct(db.ConnectionString, brand, createdAt: Created);
        var newer = NewProduct(db.ConnectionString, brand, createdAt: Created.AddDays(1));
        NewProduct(db.ConnectionString, brand, hidden: true);
        NewProduct(db.ConnectionString, brand, suspended: true);
        NewProduct(db.ConnectionString, other);

        Assert.Equal([newer, older], _products.ListListedByBrand(brand).Select(i => i.ProductId));
    }

    [Fact]
    public void ListListedByBrand_is_empty_for_a_brand_that_isnt_Approved()
    {
        var brand = NewBrand(db.ConnectionString, BrandStatus.Suspended);
        NewProduct(db.ConnectionString, brand);

        Assert.Empty(_products.ListListedByBrand(brand));
    }

    [Fact]
    public void Twenty_searches_over_100_listed_products_each_take_under_a_second()
    {
        var token = Token();
        var brand = NewBrand(db.ConnectionString, province: "Benguet");
        for (var i = 0; i < 100; i++)
        {
            NewProduct(db.ConnectionString, brand, Named($"{token} item {i}") with
            {
                Category = Categories.All[i % 5], Price = 100m + i * 50m,
                OriginTag = (OriginTag)(i % 3), MadeIn = i % 3 == 0 ? "Benguet" : "Vietnam",
            }, createdAt: Created.AddMinutes(i));
        }
        _products.Search(CatalogFilter.Default); // warm up the connection pool and plan cache

        var filters = Enumerable.Range(0, 20).Select(i => CatalogFilter.Default with
        {
            Search = i % 4 == 0 ? "" : token[..Math.Min(token.Length, 2 + i % 10)],
            Category = i % 3 == 0 ? null : Categories.All[i % 5],
            RegionCode = i % 2 == 0 ? null : "CAR",
            OriginTags = i % 5 == 0 ? new HashSet<OriginTag>() : new HashSet<OriginTag> { (OriginTag)(i % 3) },
            MinPrice = i * 100m,
            MaxPrice = i % 2 == 0 ? CatalogFilter.PriceCeiling : 5000m,
        });

        foreach (var filter in filters)
        {
            var watch = System.Diagnostics.Stopwatch.StartNew();
            _products.Search(filter);
            Assert.True(watch.ElapsedMilliseconds < 1000, $"{watch.ElapsedMilliseconds} ms for {filter}");
        }
        Assert.Equal(100, Search(token).Count);
    }

    // --- Checkout and Cancel: inside the coordinator's transaction ---

    private T InTransaction<T>(Func<SqlConnection, SqlTransaction, T> work)
    {
        using var connection = db.Open();
        using var transaction = connection.BeginTransaction();
        var result = work(connection, transaction);
        transaction.Commit();
        return result;
    }

    [Fact]
    public void TakeStock_lowers_the_stock_when_enough_remains()
    {
        var product = NewProduct(db.ConnectionString, NewBrand(db.ConnectionString), Draft with { Stock = 5 });

        Assert.True(InTransaction((c, t) => ProductRepository.TakeStock(c, t, product, 3)));
        Assert.Equal(2, _products.StockOf(product));
    }

    [Fact]
    public void TakeStock_returns_false_and_changes_nothing_when_short()
    {
        var product = NewProduct(db.ConnectionString, NewBrand(db.ConnectionString), Draft with { Stock = 3 });

        Assert.False(InTransaction((c, t) => ProductRepository.TakeStock(c, t, product, 5)));
        Assert.Equal(3, _products.StockOf(product));
    }

    [Fact]
    public void StockOf_in_a_transaction_reads_the_stock()
    {
        var product = NewProduct(db.ConnectionString, NewBrand(db.ConnectionString), Draft with { Stock = 7 });

        Assert.Equal(7, InTransaction((c, t) => ProductRepository.StockOf(c, t, product)));
    }

    [Fact]
    public void ReturnStock_adds_each_items_quantity_back_even_for_a_hidden_product()
    {
        var brand = NewBrand(db.ConnectionString);
        var shown = NewProduct(db.ConnectionString, brand, Draft with { Stock = 5 });
        var hidden = NewProduct(db.ConnectionString, brand, Draft with { Stock = 0 }, hidden: true);
        var order = InTransaction((c, t) =>
        {
            var id = OrderRepository.Insert(c, t, new Order
            {
                BuyerUserId = NewBuyer(db.ConnectionString), BrandId = brand, ShipAddress = "1 Road",
                ShipProvince = "Benguet", PaymentMethod = PaymentMethod.COD, PaymentStatus = PaymentStatus.Unpaid,
                Status = OrderStatus.Placed, Subtotal = 100m, ShippingFee = 60m, PlatformFee = 5m, Total = 160m,
                PlacedAt = Created,
            });
            OrderItemRepository.Insert(c, t, id, shown, 2, 50m);
            OrderItemRepository.Insert(c, t, id, hidden, 1, 50m);
            return id;
        });

        InTransaction((c, t) => { ProductRepository.ReturnStock(c, t, order); return 0; });

        Assert.Equal(7, _products.StockOf(shown));
        Assert.Equal(1, _products.StockOf(hidden));
    }

    [Fact]
    public void LockForCart_holds_the_carts_products_until_commit()
    {
        var buyer = NewBuyer(db.ConnectionString);
        var product = NewProduct(db.ConnectionString, NewBrand(db.ConnectionString));
        Execute(db.ConnectionString, "INSERT INTO CartItems (BuyerUserId, ProductId, Quantity) VALUES (@b, @p, 1)",
            ("@b", buyer), ("@p", product));

        using var connection = db.Open();
        using var transaction = connection.BeginTransaction();
        ProductRepository.LockForCart(connection, transaction, buyer);

        using var other = db.Open();
        using var wait = new SqlCommand(
            "SET LOCK_TIMEOUT 200; SELECT Stock FROM Products WITH (UPDLOCK) WHERE ProductId = @p", other);
        wait.Parameters.AddWithValue("@p", product);
        var ex = Assert.Throws<SqlException>(() => wait.ExecuteScalar());
        Assert.Equal(1222, ex.Number);  // Lock request time out period exceeded
        transaction.Rollback();
    }
}
