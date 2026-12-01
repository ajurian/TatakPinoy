using System.Globalization;
using TatakPinoy.Data;
using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.SeedGenerator;

/// <summary>
/// Turns the seed CSVs into validated Models rows (demo-seed spec, design.md §3). It reuses the
/// app's own rules so the seed can't drift from them: Regions and Categories for the fixed lists,
/// PasswordHasher (injected) for accounts, ShippingZoneCalculator and FeeCalculator for order
/// money, OrderStatusRules for Payment status and history, and ReviewQualityCheck for reviews.
/// Every error is collected before it stops; any error means no data.
/// </summary>
public static class SeedBuilder
{
    public const string DemoPassword = "TatakPinoy2026!";

    /// <summary>The eight seed files and their exact headers.</summary>
    public static IReadOnlyDictionary<string, string[]> Files { get; } = new Dictionary<string, string[]>
    {
        ["users.csv"] = ["Email", "FullName", "Phone", "Role", "CreatedAt"],
        ["brands.csv"] = ["BrandName", "SellerEmail", "OwnerName", "Province", "Story", "DtiBnNo", "BirCorNo",
                          "Status", "StatusReason", "SubmittedAt", "ReviewedAt", "Reverification"],
        ["products.csv"] = ["ProductKey", "BrandName", "Name", "Category", "Price", "Stock", "Description",
                            "Materials", "OriginTag", "MadeIn", "IsHidden", "IsSuspended", "CreatedAt"],
        ["orders.csv"] = ["OrderKey", "BuyerEmail", "BrandName", "ShipAddress", "ShipProvince", "PaymentMethod",
                          "Status", "PlacedAt"],
        ["order_items.csv"] = ["OrderKey", "ProductKey", "Quantity", "UnitPrice"],
        ["reviews.csv"] = ["OrderKey", "ProductKey", "ProductRating", "DeliveryRating", "Text", "SellerReply", "CreatedAt"],
        ["cart_items.csv"] = ["BuyerEmail", "ProductKey", "Quantity"],
        ["reports.csv"] = ["ReporterEmail", "BrandName", "ProductKey", "Note", "Status", "AdminAction", "CreatedAt"],
    };

    /// <summary>
    /// The NVARCHAR length of every text column in database/schema.sql, as "Table.Column". A longer
    /// value would fail at insert time, after the script has already dropped the database, so the
    /// generator rejects it first. SeedColumnLengthTests keeps this in step with the schema.
    /// </summary>
    public static IReadOnlyDictionary<string, int> MaxLengths { get; } = new Dictionary<string, int>
    {
        ["Users.FullName"] = 100, ["Users.Email"] = 254, ["Users.Phone"] = 20, ["Users.Role"] = 10,
        ["Brands.BrandName"] = 100, ["Brands.OwnerName"] = 100, ["Brands.Province"] = 50, ["Brands.Region"] = 10,
        ["Brands.Story"] = 2000, ["Brands.LogoPath"] = 260, ["Brands.DtiBnNo"] = 30, ["Brands.BirCorNo"] = 30,
        ["Brands.ProofImagePath"] = 260, ["Brands.OwnerIdImagePath"] = 260, ["Brands.Status"] = 10,
        ["Brands.StatusReason"] = 500,
        ["Products.Name"] = 100, ["Products.Category"] = 30, ["Products.Description"] = 2000,
        ["Products.ImagePath"] = 260, ["Products.Materials"] = 200, ["Products.OriginTag"] = 20, ["Products.MadeIn"] = 60,
        ["Orders.ShipAddress"] = 200, ["Orders.ShipProvince"] = 50, ["Orders.PaymentMethod"] = 10,
        ["Orders.PaymentStatus"] = 10, ["Orders.Status"] = 10,
        ["OrderStatusHistory.Status"] = 10,
        ["Reviews.Text"] = 2000, ["Reviews.SellerReply"] = 1000,
        ["Reports.Note"] = 1000, ["Reports.Status"] = 10, ["Reports.AdminAction"] = 20,
    };

    // Which table a CSV file's same-named columns are stored in. Reference columns such as
    // SellerEmail or products.csv's BrandName have no column of that name, so they aren't checked.
    private static readonly Dictionary<string, string> TableByFile = new()
    {
        ["users.csv"] = "Users", ["brands.csv"] = "Brands", ["products.csv"] = "Products",
        ["orders.csv"] = "Orders", ["reviews.csv"] = "Reviews", ["reports.csv"] = "Reports",
    };

    public static SeedResult Build(IReadOnlyDictionary<string, string> csvTextByFile, Func<string, HashedPassword> hash)
    {
        var errors = new List<SeedError>();
        var tables = new Dictionary<string, CsvTable>();
        foreach (var (file, headers) in Files)
        {
            if (!csvTextByFile.TryGetValue(file, out var text))
            {
                errors.Add(new SeedError(file, 0, "", "", $"{file} is missing from seed/."));
                continue;
            }
            try
            {
                tables[file] = CsvReader.Parse(file, text, headers);
            }
            catch (CsvFormatException ex)
            {
                errors.Add(new SeedError(file, 0, "", "", ex.Message));
            }
        }
        if (errors.Count > 0)
            return new SeedResult(null, errors);

        var builder = new Builder(errors, hash);
        builder.Users(tables["users.csv"]);
        builder.Brands(tables["brands.csv"]);
        builder.Products(tables["products.csv"]);
        builder.Orders(tables["orders.csv"], tables["order_items.csv"]);
        builder.Reviews(tables["reviews.csv"]);
        builder.CartItems(tables["cart_items.csv"]);
        builder.Reports(tables["reports.csv"]);

        return errors.Count == 0 ? new SeedResult(builder.Data, errors) : new SeedResult(null, errors);
    }

    public static string ProductCodeFor(int productId) => $"TP-{productId:D6}";

    public static string ProductImagePath(Product p) => $"{ImageStore.RootFolder}/{ImageStore.FolderFor(ImageKind.Product)}/seed-{p.ProductCode}.png";
    public static string LogoPath(int brandId) => $"{ImageStore.RootFolder}/{ImageStore.FolderFor(ImageKind.Logo)}/seed-brand-{brandId:D2}-logo.png";
    public static string ProofPath(int brandId) => $"{ImageStore.RootFolder}/{ImageStore.FolderFor(ImageKind.Proof)}/seed-brand-{brandId:D2}-proof.png";
    public static string OwnerIdPath(int brandId) => $"{ImageStore.RootFolder}/{ImageStore.FolderFor(ImageKind.OwnerId)}/seed-brand-{brandId:D2}-id.png";

    private sealed class Builder(List<SeedError> errors, Func<string, HashedPassword> hash)
    {
        public SeedData Data { get; } = new();

        private readonly Dictionary<string, User> _usersByEmail = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, Brand> _brandsByName = new(StringComparer.Ordinal);
        private readonly Dictionary<string, Product> _productsByKey = new(StringComparer.Ordinal);
        private readonly Dictionary<string, Order> _ordersByKey = new(StringComparer.Ordinal);
        private readonly Dictionary<int, List<OrderItem>> _itemsByOrder = [];
        private readonly Dictionary<int, DateTime> _completedAt = [];

        // ---------- users.csv ----------

        public void Users(CsvTable table)
        {
            foreach (var row in table.Rows)
            {
                var email = Required(row, "Email");
                if (email.Length > 0 && !email.Contains('@'))
                    Error(row, "Email", "is not an email address.");
                else if (email.Length > 0 && _usersByEmail.ContainsKey(email))
                    Error(row, "Email", "is already used by an earlier row.");

                var user = new User
                {
                    UserId = Data.Users.Count + 1,
                    Email = email,
                    FullName = Required(row, "FullName"),
                    Phone = Required(row, "Phone"),
                    Role = EnumValue<Role>(row, "Role"),
                    CreatedAt = Date(row, "CreatedAt"),
                };
                var hashed = hash(DemoPassword);
                user.PasswordHash = hashed.Hash;
                user.Salt = hashed.Salt;

                if (user.Role == Role.Admin && Data.Users.Any(u => u.Role == Role.Admin))
                    Error(row, "Role", "there must be exactly one Admin account.");

                Data.Users.Add(user);
                if (email.Length > 0)
                    _usersByEmail.TryAdd(email, user);
            }

            if (!Data.Users.Any(u => u.Role == Role.Admin))
                errors.Add(new SeedError(table.FileName, 0, "Role", "", "there must be exactly one Admin account."));
        }

        // ---------- brands.csv ----------

        public void Brands(CsvTable table)
        {
            var sellersWithBrand = new HashSet<int>();
            foreach (var row in table.Rows)
            {
                var name = Required(row, "BrandName");
                if (name.Length > 0 && _brandsByName.ContainsKey(name))
                    Error(row, "BrandName", "is already used by an earlier row.");

                var seller = UserRef(row, "SellerEmail", Role.Seller);
                if (seller is not null && !sellersWithBrand.Add(seller.UserId))
                    Error(row, "SellerEmail", "already has a brand; a Seller has exactly one.");

                var province = Required(row, "Province");
                var region = "";
                if (province.Length > 0)
                {
                    if (Regions.IsProvince(province))
                        region = Regions.RegionOf(province);
                    else
                        Error(row, "Province", "is not on the province list (use the current PSGC name).");
                }

                var status = EnumValue<BrandStatus>(row, "Status");
                var reason = Optional(row, "StatusReason");
                if (status is BrandStatus.Rejected or BrandStatus.Suspended && reason is null)
                    Error(row, "StatusReason", $"a {status} brand needs a reason.");

                var reviewedAt = OptionalDate(row, "ReviewedAt");
                if (status == BrandStatus.Pending && reviewedAt is not null)
                    Error(row, "ReviewedAt", "a Pending brand has not been reviewed yet; leave it blank.");
                if (status != BrandStatus.Pending && reviewedAt is null && row["ReviewedAt"].Length == 0)
                    Error(row, "ReviewedAt", $"a {status} brand needs the date the Admin decided.");

                var reverification = Flag(row, "Reverification");
                if (reverification && status != BrandStatus.Pending)
                    Error(row, "Reverification", "only a Pending brand can be a Re-verification.");

                var brand = new Brand
                {
                    BrandId = Data.Brands.Count + 1,
                    SellerUserId = seller?.UserId ?? 0,
                    BrandName = name,
                    OwnerName = Required(row, "OwnerName"),
                    Province = province,
                    Region = region,
                    Story = Required(row, "Story"),
                    DtiBnNo = Required(row, "DtiBnNo"),
                    BirCorNo = Required(row, "BirCorNo"),
                    Status = status,
                    StatusReason = reason,
                    SubmittedAt = Date(row, "SubmittedAt"),
                    ReviewedAt = reviewedAt,
                };
                brand.LogoPath = LogoPath(brand.BrandId);
                brand.ProofImagePath = ProofPath(brand.BrandId);
                brand.OwnerIdImagePath = OwnerIdPath(brand.BrandId);

                Data.Brands.Add(brand);
                if (reverification)
                    Data.ReverificationBrandIds.Add(brand.BrandId);
                if (name.Length > 0)
                    _brandsByName.TryAdd(name, brand);
            }

            foreach (var seller in Data.Users.Where(u => u.Role == Role.Seller && !sellersWithBrand.Contains(u.UserId)))
                errors.Add(new SeedError(table.FileName, 0, "SellerEmail", seller.Email,
                    $"Seller {seller.Email} has no brand; every Seller has exactly one."));
        }

        // ---------- products.csv ----------

        public void Products(CsvTable table)
        {
            foreach (var row in table.Rows)
            {
                var key = Required(row, "ProductKey");
                if (key.Length > 0 && _productsByKey.ContainsKey(key))
                    Error(row, "ProductKey", "is already used by an earlier row.");

                var brand = BrandRef(row, "BrandName");

                var category = Required(row, "Category");
                if (category.Length > 0 && !Categories.IsCategory(category))
                    Error(row, "Category", $"is not a category. Use one of: {string.Join(", ", Categories.All)}.");

                var tagText = Required(row, "OriginTag");
                OriginTag tag = default;
                var tagOk = tagText.Length > 0 && OriginTagText.TryParse(tagText, out tag);
                if (tagText.Length > 0 && !tagOk)
                    Error(row, "OriginTag", $"is not an origin tag. Use one of: {string.Join(", ", OriginTagText.All)}.");

                var madeIn = Required(row, "MadeIn");
                if (tagOk && madeIn.Length > 0)
                {
                    if (tag == OriginTag.PhMade && !Regions.IsProvince(madeIn))
                        Error(row, "MadeIn", "a PH-Made product needs the province where it was made.");
                    else if (tag != OriginTag.PhMade && IsPhilippines(madeIn))
                        Error(row, "MadeIn", $"a {tagText} product is made outside the Philippines; give that country.");
                    else if (tag != OriginTag.PhMade && Regions.IsProvince(madeIn))
                        Error(row, "MadeIn", $"a {tagText} product needs a country, not a province.");
                }

                var product = new Product
                {
                    ProductId = Data.Products.Count + 1,
                    BrandId = brand?.BrandId ?? 0,
                    Name = Required(row, "Name"),
                    Category = category,
                    Price = Money(row, "Price", allowZero: false),
                    Stock = Int(row, "Stock", min: 0),
                    Description = Required(row, "Description"),
                    Materials = Required(row, "Materials"),
                    OriginTag = tag,
                    MadeIn = madeIn,
                    IsHidden = Flag(row, "IsHidden"),
                    IsSuspended = Flag(row, "IsSuspended"),
                    CreatedAt = Date(row, "CreatedAt"),
                };
                product.ProductCode = ProductCodeFor(product.ProductId);
                product.ImagePath = ProductImagePath(product);

                Data.Products.Add(product);
                if (key.Length > 0)
                    _productsByKey.TryAdd(key, product);
            }
        }

        // ---------- orders.csv and order_items.csv ----------

        public void Orders(CsvTable orders, CsvTable items)
        {
            var orderRows = new Dictionary<int, CsvRow>();
            foreach (var row in orders.Rows)
            {
                var key = Required(row, "OrderKey");
                if (key.Length > 0 && _ordersByKey.ContainsKey(key))
                    Error(row, "OrderKey", "is already used by an earlier row.");

                var buyer = UserRef(row, "BuyerEmail", Role.Buyer);
                var brand = BrandRef(row, "BrandName");
                if (brand?.Status == BrandStatus.Rejected)
                    Error(row, "BrandName", "a Rejected brand was never Approved, so it can't have orders.");
                else if (brand?.Status == BrandStatus.Pending && !Data.ReverificationBrandIds.Contains(brand.BrandId))
                    Error(row, "BrandName", "a new Pending brand was never Approved, so it can't have orders. Mark it Reverification=yes if it was.");

                var province = Required(row, "ShipProvince");
                if (province.Length > 0 && !Regions.IsProvince(province))
                    Error(row, "ShipProvince", "is not on the province list (use the current PSGC name).");

                var order = new Order
                {
                    OrderId = Data.Orders.Count + 1,
                    BuyerUserId = buyer?.UserId ?? 0,
                    BrandId = brand?.BrandId ?? 0,
                    ShipAddress = Required(row, "ShipAddress"),
                    ShipProvince = province,
                    PaymentMethod = EnumValue<PaymentMethod>(row, "PaymentMethod"),
                    Status = EnumValue<OrderStatus>(row, "Status"),
                    PlacedAt = Date(row, "PlacedAt"),
                };
                Data.Orders.Add(order);
                orderRows[order.OrderId] = row;
                _itemsByOrder[order.OrderId] = [];
                if (key.Length > 0)
                    _ordersByKey.TryAdd(key, order);
            }

            foreach (var row in items.Rows)
            {
                var order = OrderRef(row, "OrderKey");
                var product = ProductRef(row, "ProductKey");
                if (order is not null && product is not null)
                {
                    if (order.BrandId != 0 && product.BrandId != order.BrandId)
                        Error(row, "ProductKey", "belongs to a different brand than the order; an order is from one brand.");
                    else if (_itemsByOrder[order.OrderId].Any(i => i.ProductId == product.ProductId))
                        Error(row, "ProductKey", "is already in this order; use one row with a larger quantity.");
                }

                var unitPrice = row["UnitPrice"].Length == 0 ? product?.Price ?? 0m : Money(row, "UnitPrice", allowZero: false);
                var item = new OrderItem
                {
                    OrderItemId = Data.OrderItems.Count + 1,
                    OrderId = order?.OrderId ?? 0,
                    ProductId = product?.ProductId ?? 0,
                    Quantity = Int(row, "Quantity", min: 1),
                    UnitPrice = unitPrice,
                };
                Data.OrderItems.Add(item);
                if (order is not null)
                    _itemsByOrder[order.OrderId].Add(item);
            }

            foreach (var order in Data.Orders)
            {
                var row = orderRows[order.OrderId];
                var lines = _itemsByOrder[order.OrderId];
                if (lines.Count == 0)
                {
                    Error(row, "OrderKey", "has no rows in order_items.csv.");
                    continue;
                }
                var brand = order.BrandId == 0 ? null : Data.Brands[order.BrandId - 1];
                if (brand is null || !Regions.IsRegion(brand.Region) || !Regions.IsProvince(order.ShipProvince)
                    || lines.Any(l => l.Quantity < 1 || l.UnitPrice <= 0))
                    continue; // already reported; money can't be computed

                var shipping = ShippingZoneCalculator.FeeFor(brand.Region, order.ShipProvince);
                var money = FeeCalculator.ForOrder(lines.Select(l => (l.UnitPrice, l.Quantity)), shipping);
                order.Subtotal = money.ItemSubtotal;
                order.ShippingFee = money.ShippingFee;
                order.PlatformFee = money.PlatformFee;
                order.Total = money.OrderTotal;

                ReplayStatus(order);
            }
        }

        /// <summary>Walks the order from Placed to its CSV status through OrderStatusRules, one history row per step, one day apart.</summary>
        private void ReplayStatus(Order order)
        {
            var change = OrderStatusRules.Placed(order.PaymentMethod);
            var at = order.PlacedAt;
            AddHistory(order, change.Status, at);

            var path = order.Status switch
            {
                OrderStatus.Placed => Array.Empty<OrderAction>(),
                OrderStatus.Packed => [OrderAction.Advance],
                OrderStatus.Shipped => [OrderAction.Advance, OrderAction.Advance],
                OrderStatus.Delivered => [OrderAction.Advance, OrderAction.Advance, OrderAction.Advance],
                OrderStatus.Completed => [OrderAction.Advance, OrderAction.Advance, OrderAction.Advance, OrderAction.ConfirmReceived],
                OrderStatus.Cancelled => [OrderAction.Cancel],
                _ => [],
            };
            foreach (var action in path)
            {
                change = OrderStatusRules.Apply(change.Status, action, order.PaymentMethod, change.Payment);
                at = at.AddDays(1);
                AddHistory(order, change.Status, at);
            }

            order.PaymentStatus = change.Payment;
            if (order.Status == OrderStatus.Completed)
                _completedAt[order.OrderId] = at;
        }

        private void AddHistory(Order order, OrderStatus status, DateTime at) =>
            Data.History.Add(new OrderStatusHistoryEntry
            {
                HistoryId = Data.History.Count + 1,
                OrderId = order.OrderId,
                Status = status,
                ChangedAt = at,
            });

        // ---------- reviews.csv ----------

        public void Reviews(CsvTable table)
        {
            var reviewed = new HashSet<int>();
            foreach (var row in table.Rows)
            {
                var order = OrderRef(row, "OrderKey");
                var product = ProductRef(row, "ProductKey");
                OrderItem? item = null;
                if (order is not null && product is not null)
                {
                    item = _itemsByOrder[order.OrderId].FirstOrDefault(i => i.ProductId == product.ProductId);
                    if (item is null)
                        Error(row, "ProductKey", "is not in that order.");
                    else if (!reviewed.Add(item.OrderItemId))
                        Error(row, "ProductKey", "is already reviewed for this order; one review per product per order.");
                }
                if (order is not null && order.Status != OrderStatus.Completed)
                    Error(row, "OrderKey", $"the order is {order.Status}; reviews open only once it is Completed.");

                var productRating = OptionalInt(row, "ProductRating");
                var deliveryRating = OptionalInt(row, "DeliveryRating");
                var text = row["Text"];
                CheckLength(row, "Text");
                var check = ReviewQualityCheck.Evaluate(productRating, deliveryRating, text);
                if (!check.Passed)
                {
                    var column = check.Hint == ReviewQualityCheck.RateBothHint ? "ProductRating" : "Text";
                    Error(row, column, $"fails the Review quality check: {check.Hint}");
                }

                var createdAt = Date(row, "CreatedAt");
                if (order is not null && _completedAt.TryGetValue(order.OrderId, out var completed) && createdAt <= completed)
                    Error(row, "CreatedAt", $"must be after the order was Completed ({completed:yyyy-MM-ddTHH:mm}).");

                var reply = Optional(row, "SellerReply");
                Data.Reviews.Add(new Review
                {
                    ReviewId = Data.Reviews.Count + 1,
                    OrderItemId = item?.OrderItemId ?? 0,
                    ProductId = product?.ProductId ?? 0,
                    BuyerUserId = order?.BuyerUserId ?? 0,
                    ProductRating = productRating ?? 0,
                    DeliveryRating = deliveryRating ?? 0,
                    Text = text,
                    SellerReply = reply,
                    ReplyAt = reply is null ? null : createdAt.AddDays(1),
                    CreatedAt = createdAt,
                });
            }
        }

        // ---------- cart_items.csv ----------

        public void CartItems(CsvTable table)
        {
            // UQ_CartItems_Buyer_Product: one line per product per Buyer, so a duplicate fails here, not in sqlcmd.
            var seen = new HashSet<(int, int)>();
            foreach (var row in table.Rows)
            {
                var buyer = UserRef(row, "BuyerEmail", Role.Buyer);
                var product = ProductRef(row, "ProductKey");
                if (buyer is not null && product is not null && !seen.Add((buyer.UserId, product.ProductId)))
                {
                    Error(row, "ProductKey",
                        $"{row["BuyerEmail"]} already has {row["ProductKey"]} on an earlier row; a Buyer's cart holds one line per product.");
                    continue;
                }
                Data.CartItems.Add(new CartItem
                {
                    CartItemId = Data.CartItems.Count + 1,
                    BuyerUserId = buyer?.UserId ?? 0,
                    ProductId = product?.ProductId ?? 0,
                    Quantity = Int(row, "Quantity", min: 1),
                });
            }
        }

        // ---------- reports.csv ----------

        public void Reports(CsvTable table)
        {
            foreach (var row in table.Rows)
            {
                var reporter = UserRef(row, "ReporterEmail", Role.Buyer);
                var brand = BrandRef(row, "BrandName");
                Product? product = null;
                if (row["ProductKey"].Length > 0)
                {
                    product = ProductRef(row, "ProductKey");
                    if (product is not null && brand is not null && product.BrandId != brand.BrandId)
                        Error(row, "ProductKey", "belongs to a different brand than the report.");
                }

                var status = EnumValue<ReportStatus>(row, "Status");
                AdminAction? action = null;
                if (row["AdminAction"].Length > 0)
                    action = EnumValue<AdminAction>(row, "AdminAction");
                if (status == ReportStatus.Actioned && action is null)
                    Error(row, "AdminAction", "an Actioned report needs SuspendProduct or SuspendBrand.");
                if (status != ReportStatus.Actioned && action is not null)
                    Error(row, "AdminAction", $"only an Actioned report has an action; this one is {status}.");
                if (action == AdminAction.SuspendProduct && product is null)
                    Error(row, "AdminAction", "SuspendProduct needs a ProductKey.");

                var createdAt = Date(row, "CreatedAt");
                Data.Reports.Add(new Report
                {
                    ReportId = Data.Reports.Count + 1,
                    ReporterUserId = reporter?.UserId ?? 0,
                    BrandId = brand?.BrandId ?? 0,
                    ProductId = product?.ProductId,
                    Note = Required(row, "Note"),
                    Status = status,
                    AdminAction = action,
                    CreatedAt = createdAt,
                    ResolvedAt = status == ReportStatus.Open ? null : createdAt.AddDays(1),
                });
            }
        }

        // ---------- references ----------

        private User? UserRef(CsvRow row, string column, Role role)
        {
            var email = Required(row, column);
            if (email.Length == 0)
                return null;
            if (!_usersByEmail.TryGetValue(email, out var user))
            {
                Error(row, column, "is not in users.csv.");
                return null;
            }
            if (user.Role != role)
            {
                Error(row, column, $"is a {user.Role}; this needs a {role}.");
                return null;
            }
            return user;
        }

        private Brand? BrandRef(CsvRow row, string column) => Lookup(row, column, _brandsByName, "brands.csv");
        private Product? ProductRef(CsvRow row, string column) => Lookup(row, column, _productsByKey, "products.csv");
        private Order? OrderRef(CsvRow row, string column) => Lookup(row, column, _ordersByKey, "orders.csv");

        private T? Lookup<T>(CsvRow row, string column, Dictionary<string, T> map, string source) where T : class
        {
            var key = Required(row, column);
            if (key.Length == 0)
                return null;
            if (map.TryGetValue(key, out var value))
                return value;
            Error(row, column, $"is not in {source}.");
            return null;
        }

        // ---------- value parsing ----------

        private string Required(CsvRow row, string column)
        {
            var value = row[column];
            if (value.Length == 0)
                Error(row, column, "is required.");
            CheckLength(row, column);
            return value;
        }

        private string? Optional(CsvRow row, string column)
        {
            CheckLength(row, column);
            return row[column].Length == 0 ? null : row[column];
        }

        /// <summary>Rejects text longer than its database column (see <see cref="MaxLengths"/>).</summary>
        private void CheckLength(CsvRow row, string column)
        {
            if (TableByFile.TryGetValue(row.FileName, out var table)
                && MaxLengths.TryGetValue($"{table}.{column}", out var max)
                && row[column].Length > max)
                Error(row, column, $"is {row[column].Length} characters; {table}.{column} holds at most {max}.");
        }

        private bool Flag(CsvRow row, string column)
        {
            var value = row[column];
            if (value.Length == 0) return false;
            if (value == "yes") return true;
            Error(row, column, "must be 'yes' or blank.");
            return false;
        }

        private T EnumValue<T>(CsvRow row, string column) where T : struct, Enum
        {
            var value = Required(row, column);
            if (value.Length == 0)
                return default;
            if (Enum.GetNames<T>().Contains(value, StringComparer.Ordinal))
                return Enum.Parse<T>(value);
            Error(row, column, $"must be one of: {string.Join(", ", Enum.GetNames<T>())}.");
            return default;
        }

        private DateTime Date(CsvRow row, string column)
        {
            var value = Required(row, column);
            return value.Length == 0 ? default : ParseDate(row, column, value) ?? default;
        }

        private DateTime? OptionalDate(CsvRow row, string column)
        {
            var value = row[column];
            return value.Length == 0 ? null : ParseDate(row, column, value);
        }

        private DateTime? ParseDate(CsvRow row, string column, string value)
        {
            if (DateTime.TryParseExact(value, ["yyyy-MM-ddTHH:mm", "yyyy-MM-dd"], CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out var date))
                return date;
            Error(row, column, "must be a date like 2026-11-20T10:00.");
            return null;
        }

        private decimal Money(CsvRow row, string column, bool allowZero)
        {
            var value = Required(row, column);
            if (value.Length == 0)
                return 0m;
            if (!decimal.TryParse(value, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var amount)
                || decimal.Round(amount, 2) != amount)
            {
                Error(row, column, "must be an amount like 850.00, with no peso sign or commas.");
                return 0m;
            }
            if (amount == 0 && !allowZero)
            {
                Error(row, column, "must be more than 0.");
                return 0m;
            }
            return amount;
        }

        private int Int(CsvRow row, string column, int min)
        {
            var value = Required(row, column);
            if (value.Length == 0)
                return 0;
            if (!int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var number) || number < min)
            {
                Error(row, column, $"must be a whole number of at least {min}.");
                return 0;
            }
            return number;
        }

        private int? OptionalInt(CsvRow row, string column) =>
            int.TryParse(row[column], NumberStyles.None, CultureInfo.InvariantCulture, out var n) ? n : null;

        private static bool IsPhilippines(string place) =>
            place.Trim().Equals("Philippines", StringComparison.OrdinalIgnoreCase)
            || place.Trim().Equals("PH", StringComparison.OrdinalIgnoreCase);

        private void Error(CsvRow row, string column, string message) =>
            errors.Add(new SeedError(row.FileName, row.RowNumber, column, row[column], message));
    }
}
