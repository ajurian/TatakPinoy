using TatakPinoy.Models;
using TatakPinoy.Rules;
using TatakPinoy.SeedGenerator;

namespace TatakPinoy.Tests.Seed;

/// <summary>
/// Builds the real seed/ content in memory and checks NFR-11 coverage and the Section 5 rules on it
/// (demo-seed spec). Uses a fake hasher except where a test proves the demo password verifies.
/// </summary>
public class SeedCoverageTests
{
    private static readonly Lazy<SeedData> Seed = new(() => Load(SeedValidationTests.FakeHash));

    private static SeedData Data => Seed.Value;

    internal static string SeedFolder()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
            if (File.Exists(Path.Combine(dir.FullName, "TatakPinoy.slnx")))
                return Path.Combine(dir.FullName, "seed");
        throw new InvalidOperationException("Can't find the repository root.");
    }

    private static SeedData Load(Func<string, HashedPassword> hash)
    {
        var folder = SeedFolder();
        var files = SeedBuilder.Files.Keys.ToDictionary(f => f, f => File.ReadAllText(Path.Combine(folder, f)));
        var result = SeedBuilder.Build(files, hash);
        Assert.True(result.Succeeded, "seed/ has errors:\n" + string.Join("\n", result.Errors));
        return result.Data!;
    }

    private static Brand BrandOf(Order o) => Data.Brands.Single(b => b.BrandId == o.BrandId);

    // --- Accounts ---

    [Fact]
    public void Exactly_one_admin() => Assert.Single(Data.Users, u => u.Role == Role.Admin);

    [Fact]
    public void Every_seller_has_exactly_one_brand() =>
        Assert.All(Data.Users.Where(u => u.Role == Role.Seller),
            s => Assert.Single(Data.Brands, b => b.SellerUserId == s.UserId));

    [Fact]
    public void No_two_accounts_share_a_salt() =>
        Assert.Equal(Data.Users.Count, Data.Users.Select(u => Convert.ToHexString(u.Salt)).Distinct().Count());

    [Fact]
    public void Demo_password_verifies_against_a_seeded_account()
    {
        var calls = 0;
        var data = Load(p => calls++ == 0 ? PasswordHasher.Hash(p) : SeedValidationTests.FakeHash(p));
        var first = data.Users[0];

        Assert.True(PasswordHasher.Verify(SeedBuilder.DemoPassword, new HashedPassword(first.PasswordHash, first.Salt)));
        Assert.False(PasswordHasher.Verify("wrong password", new HashedPassword(first.PasswordHash, first.Salt)));
    }

    [Fact]
    public void All_emails_use_the_test_domain() =>
        Assert.All(Data.Users, u => Assert.EndsWith(".test", u.Email));

    // --- Brands ---

    [Fact]
    public void Fifteen_to_twenty_brands_in_every_status()
    {
        Assert.InRange(Data.Brands.Count, 15, 20);
        foreach (var status in Enum.GetValues<BrandStatus>())
            Assert.Contains(Data.Brands, b => b.Status == status);
    }

    [Fact]
    public void Rejected_and_suspended_brands_carry_a_reason() =>
        Assert.All(Data.Brands.Where(b => b.Status is BrandStatus.Rejected or BrandStatus.Suspended),
            b => Assert.False(string.IsNullOrWhiteSpace(b.StatusReason)));

    [Fact]
    public void Pending_brands_are_submitted_but_not_reviewed() =>
        Assert.All(Data.Brands.Where(b => b.Status == BrandStatus.Pending), b => Assert.Null(b.ReviewedAt));

    [Fact]
    public void Brands_span_all_three_island_groups() =>
        Assert.Equal(3, Data.Brands.Select(b => Regions.IslandGroupOf(b.Region)).Distinct().Count());

    // --- Products ---

    [Fact]
    public void At_least_60_products_across_every_category_and_tag()
    {
        Assert.True(Data.Products.Count >= 60, $"Only {Data.Products.Count} products.");
        foreach (var category in Categories.All)
            Assert.Contains(Data.Products, p => p.Category == category);
        foreach (var tag in Enum.GetValues<OriginTag>())
            Assert.Contains(Data.Products, p => p.OriginTag == tag);
    }

    [Fact]
    public void Hidden_admin_suspended_and_out_of_stock_products_exist()
    {
        bool Approved(Product p) => Data.Brands[p.BrandId - 1].Status == BrandStatus.Approved;

        Assert.Contains(Data.Products, p => p.IsHidden && Approved(p));
        Assert.Contains(Data.Products, p => p.IsSuspended && Approved(p));
        Assert.Contains(Data.Products, p => p.Stock == 0 && !p.IsHidden && !p.IsSuspended && Approved(p));
        Assert.Contains(Data.Products, p => !Approved(p));
    }

    // --- Orders ---

    [Fact]
    public void Every_order_status_appears()
    {
        foreach (var status in Enum.GetValues<OrderStatus>())
            Assert.Contains(Data.Orders, o => o.Status == status);
    }

    [Fact]
    public void Every_payment_method_appears()
    {
        foreach (var method in Enum.GetValues<PaymentMethod>())
            Assert.Contains(Data.Orders, o => o.PaymentMethod == method);
    }

    [Fact]
    public void All_three_zones_and_each_fee_matches_its_zone()
    {
        Assert.Equal([60m, 90m, 130m], Data.Orders.Select(o => o.ShippingFee).Distinct().Order());
        Assert.All(Data.Orders, o =>
            Assert.Equal(ShippingZoneCalculator.FeeFor(BrandOf(o).Region, o.ShipProvince), o.ShippingFee));
    }

    [Fact]
    public void Section_5_example_benguet_and_davao_del_sur_brands_delivered_to_benguet()
    {
        var pair = Data.Orders
            .Where(o => o.ShipProvince == "Benguet")
            .GroupBy(o => (o.BuyerUserId, o.PlacedAt))
            .Select(g => g.ToList())
            .Single(g => g.Any(o => BrandOf(o).Province == "Benguet") && g.Any(o => BrandOf(o).Province == "Davao del Sur"));

        Assert.Equal(60m, pair.Single(o => BrandOf(o).Province == "Benguet").ShippingFee);
        Assert.Equal(130m, pair.Single(o => BrandOf(o).Province == "Davao del Sur").ShippingFee);
    }

    [Fact]
    public void Money_follows_the_section_5_rules() =>
        Assert.All(Data.Orders, o =>
        {
            var items = Data.OrderItems.Where(i => i.OrderId == o.OrderId).ToList();
            Assert.NotEmpty(items);
            Assert.Equal(items.Sum(i => i.UnitPrice * i.Quantity), o.Subtotal);
            Assert.Equal(Math.Round(o.Subtotal * 0.05m, 2, MidpointRounding.AwayFromZero), o.PlatformFee);
            Assert.Equal(o.Subtotal + o.ShippingFee, o.Total);
            Assert.All(items, i => Assert.Equal(o.BrandId, Data.Products[i.ProductId - 1].BrandId));
        });

    [Fact]
    public void Cod_payment_follows_the_status() =>
        Assert.All(Data.Orders.Where(o => o.PaymentMethod == PaymentMethod.COD), o =>
            Assert.Equal(
                o.Status is OrderStatus.Delivered or OrderStatus.Completed ? PaymentStatus.Paid : PaymentStatus.Unpaid,
                o.PaymentStatus));

    [Fact]
    public void Gcash_and_card_are_always_paid() =>
        Assert.All(Data.Orders.Where(o => o.PaymentMethod != PaymentMethod.COD),
            o => Assert.Equal(PaymentStatus.Paid, o.PaymentStatus));

    [Fact]
    public void A_paid_order_was_cancelled() =>
        Assert.Contains(Data.Orders, o => o.Status == OrderStatus.Cancelled && o.PaymentStatus == PaymentStatus.Paid);

    [Fact]
    public void Completed_history_is_the_full_chain_with_rising_times() =>
        Assert.All(Data.Orders.Where(o => o.Status == OrderStatus.Completed), o =>
        {
            var history = Data.History.Where(h => h.OrderId == o.OrderId).ToList();
            Assert.Equal(
                [OrderStatus.Placed, OrderStatus.Packed, OrderStatus.Shipped, OrderStatus.Delivered, OrderStatus.Completed],
                history.Select(h => h.Status));
            Assert.Equal(history.Select(h => h.ChangedAt).Order(), history.Select(h => h.ChangedAt));
            Assert.Equal(o.PlacedAt, history[0].ChangedAt);
        });

    [Fact]
    public void Cancelled_history_is_placed_then_cancelled() =>
        Assert.All(Data.Orders.Where(o => o.Status == OrderStatus.Cancelled), o =>
            Assert.Equal([OrderStatus.Placed, OrderStatus.Cancelled],
                Data.History.Where(h => h.OrderId == o.OrderId).Select(h => h.Status)));

    [Fact]
    public void Every_order_ends_on_its_own_status() =>
        Assert.All(Data.Orders, o => Assert.Equal(o.Status, Data.History.Last(h => h.OrderId == o.OrderId).Status));

    [Fact]
    public void No_orders_for_brands_that_were_never_approved() =>
        Assert.All(Data.Orders, o =>
        {
            var brand = BrandOf(o);
            Assert.NotEqual(BrandStatus.Rejected, brand.Status);
            if (brand.Status == BrandStatus.Pending)
                Assert.Contains(brand.BrandId, Data.ReverificationBrandIds);
        });

    // --- Reviews ---

    [Fact]
    public void Reviews_sit_on_completed_orders_of_the_same_buyer() =>
        Assert.All(Data.Reviews, r =>
        {
            var item = Data.OrderItems.Single(i => i.OrderItemId == r.OrderItemId);
            var order = Data.Orders.Single(o => o.OrderId == item.OrderId);
            Assert.Equal(OrderStatus.Completed, order.Status);
            Assert.Equal(order.BuyerUserId, r.BuyerUserId);
            Assert.Equal(item.ProductId, r.ProductId);
            Assert.True(ReviewQualityCheck.Evaluate(r.ProductRating, r.DeliveryRating, r.Text).Passed);
        });

    [Fact]
    public void One_review_per_order_item() =>
        Assert.Equal(Data.Reviews.Count, Data.Reviews.Select(r => r.OrderItemId).Distinct().Count());

    [Fact]
    public void An_earlier_review_pair_exists() =>
        Assert.Contains(Data.Reviews.GroupBy(r => (r.BuyerUserId, r.ProductId)), g => g.Count() >= 2);

    [Fact]
    public void A_seller_reply_exists() =>
        Assert.Contains(Data.Reviews, r => r.SellerReply is not null && r.ReplyAt > r.CreatedAt);

    [Fact]
    public void A_completed_order_item_is_left_to_review() =>
        Assert.Contains(Data.OrderItems, i =>
            Data.Orders[i.OrderId - 1].Status == OrderStatus.Completed && Data.Reviews.All(r => r.OrderItemId != i.OrderItemId));

    // --- Carts and reports ---

    [Fact]
    public void A_cart_holds_an_unlisted_product() =>
        Assert.Contains(Data.CartItems, c =>
        {
            var p = Data.Products[c.ProductId - 1];
            return p.IsHidden || p.IsSuspended || Data.Brands[p.BrandId - 1].Status != BrandStatus.Approved;
        });

    [Fact]
    public void Reports_cover_every_status() =>
        Assert.All(Enum.GetValues<ReportStatus>(), s => Assert.Contains(Data.Reports, r => r.Status == s));

    // As if the Admin had suspended them in the app, so [Reinstate …] is reachable for every Suspended brand (FR-29).
    [Fact]
    public void Every_seeded_suspension_has_the_report_behind_it()
    {
        var suspendedBrands = Data.Brands.Where(b => b.Status == BrandStatus.Suspended).ToList();
        Assert.NotEmpty(suspendedBrands);
        Assert.All(suspendedBrands, b => Assert.Contains(Data.Reports, r => r.BrandId == b.BrandId
            && r is { Status: ReportStatus.Actioned, AdminAction: AdminAction.SuspendBrand }));

        var approved = Data.Brands.Where(b => b.Status == BrandStatus.Approved).Select(b => b.BrandId).ToHashSet();
        var suspendedProducts = Data.Products.Where(p => p.IsSuspended && approved.Contains(p.BrandId)).ToList();
        Assert.NotEmpty(suspendedProducts);
        Assert.All(suspendedProducts, p => Assert.Contains(Data.Reports, r => r.ProductId == p.ProductId
            && r is { Status: ReportStatus.Actioned, AdminAction: AdminAction.SuspendProduct }));

        Assert.Contains(Data.Reports, r => r is { Status: ReportStatus.Open, ProductId: not null }
            && approved.Contains(r.BrandId));
    }
}
