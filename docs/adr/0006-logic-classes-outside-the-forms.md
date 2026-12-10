# Logic classes outside the forms

The Section 5 rules live in eight pure static classes in a new `Rules` folder (namespace `TatakPinoy.Rules`). They reference neither WinForms nor `Microsoft.Data.SqlClient`. Three transaction coordinators, `CheckoutService`, `OrderStatusService` and `ReportService` (change 8), sit in `Data` beside the repositories because they open a `SqlTransaction` across several tables (ADR-0002). So the project has NFR-10's Forms, Models and Data folders plus `Rules`. Change 2 added three more pure classes for field checks and display text (`InputChecks`, `FieldLimits`, `DisplayFormat`) and two services, `AccountService` and `BrandService`, beside the repositories. Change 3 added four pure classes for products and the catalog (`ProductRules`, `ProductChecks`, `ProductRatings`, `CatalogFilter`) and `ProductService` (see the 2026-11-30 notes).

Each class has a small interface that hides one rule set. Forms read input, call a rule class or a coordinator, and show the result. Tests cross the same interface the forms use (ADR-0005): `TatakPinoy.Tests/Rules/` holds unit tests and `TatakPinoy.Tests/Data/` holds integration tests against `TatakPinoy_Test`.

General conventions:

- **Rule classes are static**: they are pure functions, so no instances or dependency injection are needed. A coordinator takes its connection string in the constructor, so tests point it at `TatakPinoy_Test`.
- **Inputs a form can get wrong are validated beside the field first (NFR-06).** A rule class throws `ArgumentException` or `InvalidOperationException` only as a backstop for a bug, never as the normal way to report a user mistake.
- **Coordinators report expected failures as a result record** (`Placed`, `Blocked`, `Short`, `NotAllowed`). They throw only for real faults such as a SQL error, and always after the rollback.
- **Dates and times are passed in** wherever they reach the output (`OriginCardFormatter`), so tests stay deterministic.

## Rules (pure, unit tested)

### PasswordHasher (FR-03, NFR-04)

```csharp
public sealed record HashedPassword(byte[] Hash, byte[] Salt);

public static class PasswordHasher
{
    public static HashedPassword Hash(string password);
    public static bool Verify(string password, HashedPassword stored);
}
```

- **Hides:** PBKDF2 through `Rfc2898DeriveBytes.Pbkdf2` with SHA-256 and **600,000 iterations** (OWASP's current figure), a 16-byte salt from `RandomNumberGenerator`, a 32-byte hash, UTF-8 encoding, and a constant-time comparison (`CryptographicOperations.FixedTimeEquals`).
- **Storage:** `Users.PasswordHash VARBINARY(32)` and `Users.Salt VARBINARY(16)`. The iteration count is not stored, so changing it invalidates every hash; rebuild the database from the seed script.
- **Callers:** sign-up and login (through `AccountService`), and the seed generator, which hashes the shared demo password with a fresh salt per account (NFR-02).
- **Tests (`Rules/PasswordHasherTests`):** the right password verifies; a wrong one doesn't; two hashes of the same password differ; the hash and salt lengths are 32 and 16. Each hash takes about 0.2–0.3 s, so keep these tests few.

### ReviewQualityCheck (FR-25, US-05)

```csharp
public sealed record ReviewQualityResult(bool Passed, string? Hint); // Hint is null exactly when Passed

public static class ReviewQualityCheck
{
    public static ReviewQualityResult Evaluate(int? productRating, int? deliveryRating, string text);
}
```

- **Hides:** the four checks in Section 5 order, with the hint for the first failure copied verbatim.
  1. Both ratings chosen. A value outside 1–5 counts as not chosen.
  2. At least 40 characters after trimming. N in the hint is 40 minus the trimmed length.
  3. No letter appears 5 or more times in a row, compared ignoring case. Letters are `char.IsLetter`, so ñ counts while digits and punctuation don't ("₱100000" and "....." pass).
  4. The filler check. Lowercase the text, turn punctuation into spaces and collapse whitespace. Remove every Appendix A filler phrase, longest first, matching on word boundaries only, so "ty seller" doesn't eat the end of "quality seller". Then **at least 20 letters or digits** must remain; spaces and punctuation don't count.
- **Owns:** the filler phrase list (Appendix A), as a private constant.
- **Callers:** ReviewForm's `ValidateReview()` on every text or rating change, and again just before the insert. The seed generator also runs it to check that seeded reviews pass.
- **Tests (`Rules/ReviewQualityCheckTests`):**
  - each check's edge: 39 against 40 characters, and 4 against 5 repeated letters;
  - digits and punctuation runs allowed;
  - the US-05 sentence fails with "Tell others about the fit, material or quality.";
  - "maayos ang tahi" and "quality seller" survive the filler check;
  - when several checks fail, the first one's hint shows.

### FeeCalculator (Money rules, FR-31)

```csharp
public sealed record OrderMoney(decimal ItemSubtotal, decimal PlatformFee, decimal NetEarnings,
                                decimal ShippingFee, decimal OrderTotal);
public sealed record MarginResult(decimal PlatformFee, decimal NetProfit, decimal? MarginPercent);

public static class FeeCalculator
{
    public const decimal PlatformRate = 0.05m;
    public static OrderMoney ForOrder(IEnumerable<(decimal UnitPrice, int Quantity)> items, decimal shippingFee);
    public static MarginResult ForMargin(decimal price, decimal productCost, decimal packagingCost);
}
```

- **Hides:**
  - the fee rounding `Math.Round(subtotal * 0.05m, 2, MidpointRounding.AwayFromZero)` (ADR-0004);
  - Net earnings = Item subtotal − Platform fee, excluding shipping;
  - Order total = Item subtotal + Shipping fee, so the fee is never added to what the Buyer pays;
  - for the margin: the fee is on the price, net profit = price − fee − product cost − packaging cost, and margin % = net profit ÷ price × 100. Margin % is not rounded here (display rounds it) and is null when the price is 0.
- **Errors:** a negative amount or a quantity below 1 throws `ArgumentOutOfRangeException`.
- **Callers:** `CheckoutQuote` and the MarginCalculator panel. The FR-20 panel was dropped with change 9; it would have read `NetEarnings` (the brand's 95%) and `PlatformFee` (the platform's 5%). The FR-30 dashboard reads the stored order columns and never recomputes them (ADR-0004).
- **Tests (`Rules/FeeCalculatorTests`):** ₱10.10 gives a ₱0.51 fee; shipping is absent from net earnings; the total is subtotal plus shipping; the margin at price 0 is null.

### ShippingZoneCalculator (FR-36, Shipping zones)

```csharp
public static class ShippingZoneCalculator
{
    public static ShippingZone ZoneFor(string brandRegion, string deliveryProvince);
    public static decimal FeeFor(string brandRegion, string deliveryProvince); // FeeFor(ZoneFor(...))
    public static decimal FeeFor(ShippingZone zone);
}
```

- **Hides:**
  - the province-to-region map and the region-to-island-group map, from the Appendix A fixed lists in `Rules/Regions` (built by the Phase 1 PSGC research);
  - the three zones;
  - the placeholder rates of ₱60, ₱90 and ₱130, which are constants in this one class only.
- **Errors:** an unknown province or region throws `ArgumentException`. The checkout dropdown and the derived `Brands.Region` make that a bug, not a user mistake.
- **Build order:** the full zone logic lands in change 1 (`setup-foundation`), because the seed generator writes seeded orders whose fees cover all three zones (NFR-11). Section 12 says they keep those fees even if FR-36 is dropped. Change 8 (FR-36) made `CheckoutQuote` call `FeeFor` too, so the seed and Checkout share one rule. Change 11 (`show-shipping-zone`) added `FeeFor(ShippingZone)`: Checkout works out each Order's zone once with `ZoneFor`, shows it, and charges that zone's fee, so the zone shown and the fee charged can't disagree. The seed keeps the two-argument `FeeFor`.
- **Tests (`Rules/ShippingZoneCalculatorTests`):**
  - the Section 5 example: a CAR brand delivered to Benguet pays ₱60, and an XI brand delivered to Benguet pays ₱130;
  - a CAR brand delivered to Laguna pays ₱90;
  - MIMAROPA counts as Luzon and NIR (Negros Occidental) as Visayas;
  - Metro Manila maps to NCR;
  - each zone has its fee: ₱60, ₱90 and ₱130;
  - an unknown province throws.

### BrandStatusRules (FR-05–09, FR-29, Brand verification states)

```csharp
public sealed record BrandProfile(string BrandName, string OwnerName, string Province, string Story,
                                  string? LogoPath, string DtiBnNo, string BirCorNo,
                                  string ProofImagePath, string OwnerIdImagePath);
public sealed record BrandSave(BrandStatus Status, bool IsSubmission);
public sealed record BrandStatusChange(BrandStatus Status, string? Reason);
public enum BrandDecision { Approve, Reject, Suspend, Reinstate }

public static class BrandStatusRules
{
    public static BrandSave Save(BrandStatus? current, BrandProfile? before, BrandProfile after);
    public static bool CanEditVerifiedFields(BrandStatus current);
    public static bool Allows(BrandStatus current, BrandDecision decision);
    public static bool RequiresReason(BrandDecision decision);
    public static BrandStatusChange Decide(BrandStatus current, BrandDecision decision, string? reason);

    // Added in change 2 (2026-11-30): the field diff behind Save and the re-verification dialog.
    public static IReadOnlyList<BrandField> ChangedFields(BrandProfile before, BrandProfile after);
    public static bool IsVerified(BrandField field);
    public static string DescribeChanges(IEnumerable<BrandField> fields);
}

public enum BrandField { BrandName, OwnerName, Province, Story, Logo, DtiBnNo, BirCorNo, ProofImage, OwnerIdImage }
```

- **Hides:** which fields are Verified fields, and what a Seller's save does to the Brand status:

  | Current status | What changed | New status | Submission? |
  | --- | --- | --- | --- |
  | (new brand) | anything | Pending | yes |
  | Pending | anything | Pending | yes |
  | Rejected | anything | Pending | yes (resubmission) |
  | Approved | a Verified field | Pending | yes (Re-verification) |
  | Approved | story or logo only | Approved | no |
  | Suspended | story or logo only | Suspended | no |
  | Suspended | a Verified field | throws (the form has these fields locked through `CanEditVerifiedFields`) | — |

  When `IsSubmission` is true, `BrandRepository` sets `SubmittedAt` to now and clears `StatusReason`.
- **Field comparison:** fields are compared after trimming. Image fields are compared by their stored relative path, so choosing any new image counts as a change.
- **Region:** not part of the profile. The repository derives it from the province (Section 9).
- **Field diff (change 2):** `ChangedFields` lists the changed fields in enum order, comparing trimmed text and image paths. `Save` uses it, so the Verified-field rule is written once, and `BrandService` uses it to skip the write when an Approved or Suspended brand has no changes. `IsVerified` is true for the seven Verified fields. `DescribeChanges` gives the re-verification dialog its lowercase list ("province and proof image"; "brand name, province and proof image").
- **`Decide`** returns the new status and the reason to store: null for Approve, the trimmed reason otherwise.
- **Admin decisions:** Approve takes Pending to Approved and clears the reason. Reject takes Pending to Rejected. Suspend takes Approved to Suspended. Reinstate takes Suspended to Approved. Reject, Suspend and Reinstate require a non-blank reason. `RequiresReason` lets the form show that error beside the field (US-02). `Decide` throws on a decision `Allows` refuses or on a missing reason.
- **Tests (`Rules/BrandStatusRulesTests`):**
  - every row of the save table;
  - a theory over the seven Verified fields;
  - story and logo edits keep Approved;
  - every status-and-decision pair checked against `Allows`;
  - a blank reason throws for the three decisions that require one;
  - `ChangedFields`, `IsVerified` and `DescribeChanges` (change 2).

### InputChecks and FieldLimits (NFR-06, change 2)

```csharp
public static class FieldLimits   // equal to the NVARCHAR sizes in schema.sql
{
    public const int FullName = 100, Email = 254, BrandName = 100, OwnerName = 100, Story = 2000,
                     DtiBnNo = 30, BirCorNo = 30, StatusReason = 500, PasswordMin = 8, PasswordMax = 128;
}

public static class InputChecks   // each check returns the message to show, or null when the value is fine
{
    // Every field message in the specs is a public const: EnterFullName, EnterBrandName, WrongLogin, …
    public static string? Text(string? value, int maxLength, string whenBlank);
    public static string? Email(string? value);
    public static string? Password(string? value);
    public static string? PasswordConfirm(string? password, string? confirm);
    public static string? Phone(string? value);
    public static string? NormalizePhone(string? value);   // "09XXXXXXXXX" or null
}
```

- **Hides:** every field check and its exact message, so forms only show what comes back. Text is trimmed before checking. The email must match `^[^@\s]+@[^@\s]+\.[^@\s]+$` and fit 254 characters. A phone loses its spaces and dashes, then must be `09` plus 9 digits or `+639` plus 9 digits, which is rewritten to `09…`.
- **Tests (`Rules/InputChecksTests`, `Rules/FieldLimitsTests`):** each message's exact spec text, each limit's edge, the phone forms, and every text limit against its `schema.sql` column.

### DisplayFormat (change 2)

- **Hides:** the Section 10 formats of `docs/ui-guidelines.md` in the invariant culture: `Money` ("₱1,250.00"), `MoneyOrDash`, `DateTimeText` ("2026-12-03 14:05"), `DateText` and `Rating` ("4.5 ★ (12 buyers)", "No reviews yet"). `Theme`'s format helpers call it, and forms call `Theme`.
- **Tests (`Rules/DisplayFormatTests`):** each format, including money under a `de-DE` culture.

### ProductRules, ProductChecks, ProductRatings and CatalogFilter (change 3)

```csharp
public static class ProductRules     // Section 5 "Product visibility" and "Origin tags"
{
    public static bool IsListed(BrandStatus brand, bool isHidden, bool isSuspended);
    public static CatalogState StateFor(BrandStatus brand, bool isHidden, bool isSuspended);
    public static string Label(CatalogState state);
    public static string? AddProductNote(BrandStatus? brand);
    public static bool IsPhilippines(string country);
    public static string OriginLine(OriginTag tag, string madeIn);   // OriginCardFormatter reuses it in change 4
    public static string Meaning(OriginTag tag);
}
public static class ProductChecks  { public static ProductCheck Check(ProductInput input); }
public static class ProductRatings // the Latest review per buyer (Section 5 "Reviews", FR-24)
{
    public static RatingSummary Summarize(IEnumerable<ReviewFact> reviewsOfOneProduct);
    public static IReadOnlyDictionary<int, RatingSummary> ByProduct(IEnumerable<ReviewFact> reviews);
    public static IReadOnlySet<int> EarlierReviewIds(IEnumerable<ReviewFact> reviewsOfOneProduct);
}
public sealed record CatalogFilter(string Search, string? Category, string? RegionCode,
                                   IReadOnlySet<OriginTag> OriginTags, decimal MinPrice, decimal MaxPrice);
```

- **Hides:** the catalog-state labels and `IsListed`, the pure mirror of `ProductRepository.ListedCondition`; every ProductEditForm field check with its message, and the Made-in rule (a province for PH-Made, a country that isn't the Philippines otherwise); the average over each buyer's Latest review, with the `ReviewId` tie-break, and the "Earlier review" set; the catalog filter defaults, the self-correcting price range and the escaped `LIKE` pattern.
- **Tests (`Rules/ProductRulesTests`, `ProductChecksTests`, `ProductRatingsTests`, `CatalogFilterTests`):** the 16-row catalog-state table, each Philippines spelling, each field message and limit, latest-per-buyer averages and ties, the range adjustment both ways and the wildcard escapes. `Data/ProductRepositoryTests` checks that `IsListed` and the SQL condition agree on all 16 combinations.

### OrderStatusRules (FR-19, FR-21, FR-22, Order rules)

```csharp
public enum OrderAction { Advance, Cancel, ConfirmReceived } // Advance: Seller. Cancel, ConfirmReceived: Buyer.
public sealed record OrderChange(OrderStatus Status, PaymentStatus Payment, bool RestoresStock);

public static class OrderStatusRules
{
    public static OrderChange Placed(PaymentMethod method);
    public static bool Allows(OrderStatus current, OrderAction action);
    public static bool IsFinal(OrderStatus status); // Completed or Cancelled (change 5 code review)
    public static OrderChange Apply(OrderStatus current, OrderAction action,
                                    PaymentMethod method, PaymentStatus payment);
}
```

- **Hides:**
  - the Section 5 transition table: one step forward at a time, never backwards;
  - payment: GCash and Card are Paid at Checkout, and COD becomes Paid at Delivered;
  - Cancel is allowed only from Placed, restores stock and never changes Payment status;
  - nothing moves out of Completed or Cancelled.

  `Apply` throws `InvalidOperationException` when `Allows` is false.
- **Callers:** `CheckoutService` (`Placed`), `OrderStatusService` (`Apply`), and the forms, which use `Allows` to enable `btnNextStatus`, `btnCancel` and `btnConfirmReceived`.
- **Tests (`Rules/OrderStatusRulesTests`):**
  - `Placed` gives Unpaid for COD and Paid for GCash and Card;
  - the Advance chain runs Placed → Packed → Shipped → Delivered;
  - COD becomes Paid at Delivered;
  - a Paid order that is cancelled stays Paid and restores stock;
  - every status-and-action pair checked against the table.

### OriginCardFormatter (FR-32, FR-34, US-06)

```csharp
public sealed record OriginCardFacts(string ProductCode, string BrandName, BrandStatus BrandStatus,
                                     OriginTag OriginTag, string MadeIn, string BrandRegion);

public static class OriginCardFormatter
{
    public static string Format(OriginCardFacts facts, DateOnly statusAsOf);
    public static string NotFound(string enteredCode);
}
```

- **Hides:**
  - the fixed six-line layout with "—" separators;
  - the status labels: Approved shows "Verified Filipino-Owned", Pending "Pending verification", and the others their own name;
  - the origin line: "PH-Made — Benguet" against "PH-Designed — Made in Vietnam";
  - the Origin tag display text (the ADR-0003 mapping);
  - an invariant `yyyy-MM-dd` date, and lines joined with `\n`;
  - the not-found message.
- **The date:** `statusAsOf` is today, on the product page and in the "Check a product code" dialog.
- **Code lookup:** the entered code is only trimmed. Lookup is case-insensitive through the database's default CI collation.
- **Display caveat:** a multiline `TextBox` needs `\r\n`, so show the card in a `Label` or replace the line breaks at display time.
- **Tests (`Rules/OriginCardFormatterTests`):** the exact Section 5 example string; the PH-Designed origin line; each non-Approved Brand line; `NotFound("TP-000999")`.

### CheckoutQuote (FR-17, FR-18, FR-36)

```csharp
public sealed record CartLine(int ProductId, string ProductName, int BrandId, string BrandName,
                              string BrandRegion, decimal UnitPrice, int Quantity, bool IsListed);
public sealed record OrderQuote(int BrandId, string BrandName, IReadOnlyList<CartLine> Lines,
                                decimal ItemSubtotal, OrderMoney? Money, ShippingZone? Zone);
                                // Money and Zone are null until a province is picked

public sealed record CheckoutQuote(IReadOnlyList<OrderQuote> Orders, IReadOnlyList<CartLine> Unavailable,
                                   decimal? CheckoutTotal, bool CanPlace)
{
    public static CheckoutQuote For(IReadOnlyList<CartLine> lines, string? deliveryProvince);
}
```

- **Hides:**
  - one Order per Brand, grouped by `BrandId` in the order each brand first appears;
  - Unlisted lines pulled out into `Unavailable` so the form can name them;
  - the Shipping zone per order (`ShippingZoneCalculator.ZoneFor` with the brand's region), the Shipping fee of that zone (`FeeFor(zone)`) and its money (`FeeCalculator`). CheckoutForm shows the zone beside the fee (change 11); it is never stored;
  - the Checkout total;
  - `CanPlace`: true only when a province is picked, nothing is Unavailable and the cart is not empty.

  It does not check stock. The cart already caps quantities (FR-17), and the guarded UPDATE in `CheckoutService` is the real check.
- **Why it exists:** CheckoutForm calls it on every `cboProvince.SelectedIndexChanged`, and `CheckoutService` calls the same method inside the transaction. The preview and the stored numbers come from one piece of code. A price that changes between the preview and Place Order is stored at the current price (Section 5, step 3). We accept that.
- **Where `IsListed` comes from:** the one SQL definition of a listed product, the constant `ProductRepository.ListedCondition` (`p.IsHidden = 0 AND p.IsSuspended = 0 AND b.Status = N'Approved'`, with Products aliased `p` and Brands `b`). The catalog, the brand page and the product page put it in their `WHERE`; the cart and checkout queries select it as `CASE WHEN {ListedCondition} THEN 1 ELSE 0 END AS IsListed`. Change 3 chose this shared condition over a view: a view would change `schema.sql`, and the cart and checkout still need the flag as a column.
- **Tests (`Rules/CheckoutQuoteTests`):**
  - two brands give two orders;
  - with no province, `CanPlace` is false and totals and zones are null;
  - an Unlisted line blocks and is named;
  - the Checkout total equals the sum of the Order totals;
  - the Benguet and Davao del Sur example delivered to Benguet gives Same region ₱60 and Different island group ₱130 (US-04 criterion 5), a Benguet brand delivered to Laguna is Same island group, and several items of one brand pay once.

## Data (transaction coordinators, integration tested)

### CheckoutService (FR-18, FR-19, NFR-07, Placing an order)

```csharp
public sealed class CheckoutService
{
    public CheckoutService(string connectionString);
    public PlaceOrderResult PlaceOrder(int buyerUserId, string shipAddress,
                                       string deliveryProvince, PaymentMethod method);
}

public abstract record PlaceOrderResult
{
    public sealed record Placed(IReadOnlyList<int> OrderIds) : PlaceOrderResult;
    public sealed record Blocked(IReadOnlyList<string> ProductNames) : PlaceOrderResult;
    public sealed record Short(string ProductName, int Left) : PlaceOrderResult;
}
```

- **Hides:** one connection and one `SqlTransaction`. Inside it, in order:
  1. Read the Buyer's cart inside the transaction (it never trusts the form's copy) and build `CheckoutQuote.For`. Return `Blocked` if anything is Unavailable.
  2. Run the guarded stock update for each line and check the rows affected. On a miss, read the stock left, roll back and return `Short`.
  3. For each brand, insert the Orders row (ShipProvince, Subtotal, ShippingFee, PlatformFee and Total from the quote, with Status and PaymentStatus from `OrderStatusRules.Placed`), its OrderItems (UnitPrice is the current price) and its first OrderStatusHistory row.
  4. Delete the CartItems.
  5. Commit.

  Any exception rolls back and is rethrown. An empty cart throws, because Checkout can't be opened with one. Repository methods take the open connection and transaction (ADR-0002).
- **Callers:** CheckoutForm's `btnPlaceOrder.Click`. The checkout flow in `docs/flows/` sets whether the simulated GCash or Card dialog comes before or after the call. Payment status is set here either way.
- **Tests (`Data/CheckoutServiceTests`):**
  - two brands give two orders, stock drops, the cart empties, and each order has one Placed history row;
  - GCash is Paid and COD is Unpaid;
  - a short item returns `Short` with the count left, and nothing changes in stock, orders or cart;
  - an Unlisted item returns `Blocked`, and nothing is saved;
  - the stored fees equal the quote's.

### OrderStatusService (FR-21, FR-22, FR-11 stock return)

```csharp
public sealed class OrderStatusService
{
    public OrderStatusService(string connectionString);
    public OrderChangeResult Change(int orderId, OrderAction action);
}

public abstract record OrderChangeResult
{
    public sealed record Changed(OrderStatus Status) : OrderChangeResult;
    public sealed record NotAllowed(OrderStatus Current) : OrderChangeResult;
}
```

- **Hides:** one transaction. It reads the order's status, payment method and Payment status, then asks `OrderStatusRules`. It then runs a guarded `UPDATE Orders ... WHERE OrderId = @id AND Status = @current`. If no row changes, someone moved the order first (for example, the Seller packed it while the Buyer clicked Cancel), and it returns `NotAllowed` with the fresh status. Otherwise it writes the history row with `ChangedAt`, and on Cancel adds each item's quantity back to stock.
- **Not checked here:** whether the caller may act on the order. Forms show a Buyer only their own orders and a Seller only their Brand's orders.
- **Callers:** MyOrdersForm (Cancel, Confirm received) and SellerMainForm (`btnNextStatus`).
- **Tests (`Data/OrderStatusServiceTests`):**
  - Cancel restores stock and adds a history row;
  - COD becomes Paid at Delivered;
  - Cancel after Packed returns `NotAllowed` and changes nothing;
  - a status changed underneath the call returns `NotAllowed`.

### AccountService (FR-01 to FR-03, change 2)

```csharp
public sealed class AccountService
{
    public AccountService(string connectionString);
    public User? LogIn(string email, string password);
    public SignUpResult SignUp(SignUpInput input, DateTime now);
}

public abstract record SignUpResult
{
    public sealed record Created(int UserId) : SignUpResult;
    public sealed record Invalid(IReadOnlyDictionary<SignUpField, string> Errors) : SignUpResult;
}
```

- **Hides:** the sign-up steps (every `InputChecks` check at once, then the duplicate email, the phone normalized, the password hashed, the insert) and login. An unknown email is checked against a dummy hash made once per run, so both login failures cost one PBKDF2 run. A role other than Buyer or Seller throws.
- **Tests (`Data/AccountServiceTests`):** a valid sign-up stores the normalized phone and a verifiable hash; invalid input returns every error at once; a duplicate email in other case; login ignores case and spaces; a wrong password and an unknown email both return null.

### ProductService (FR-06, FR-10, change 3)

```csharp
public sealed class ProductService
{
    public ProductService(string connectionString, ImageStore images);
    public ProductSaveResult Add(int brandId, ProductDraft draft, DateTime now);   // Added, BrandNotApproved
    public ProductSaveResult Edit(Product current, ProductDraft after);           // Saved, StockChanged
}
```

- **Hides:** copying a newly chosen product image with `ImageStore`, then one guarded write: the insert only while the Brand is Approved (FR-06), the update only while the stock is still what the form loaded, so a Seller's edit can't undo a sale. A refused or failed write deletes the copy. Hiding and unhiding need no service; `ProductsTab` calls `ProductRepository.SetHidden`.
- **Tests (`Data/ProductServiceTests`):** the image copy on add, a kept image on edit, `BrandNotApproved` and `StockChanged` leaving no file, and a failing write that deletes the copy.

### BrandService (FR-05 to FR-09, change 2)

```csharp
public sealed class BrandService
{
    public BrandService(string connectionString, ImageStore images);
    public BrandSaveResult Save(int sellerUserId, Brand? current, BrandProfile after, DateTime now);
    public BrandDecisionResult Decide(int brandId, BrandStatus expected, BrandDecision decision, string? reason, DateTime now);
}
```

- **Hides:** a Seller's save: `BrandStatusRules.Save`, skipping an unchanged Approved or Suspended brand, copying newly chosen images with `ImageStore`, then one guarded insert or update. A stale form returns `StatusChanged`, and every failure deletes the copies it made. The Admin's decision: `BrandStatusRules.Decide`, then an update guarded on the expected status. Change 8 reuses `Decide` for Reinstate; a suspension goes through `ReportService`.
- **Tests (`Data/BrandServiceTests`):** image copies and kept paths, the story-only edit, the no-change save, a stale status, a duplicate first submission, a failed write that leaves no files, and each decision.

## Build order

| Class | Change |
| --- | --- |
| `Regions`, `ShippingZoneCalculator` (full zones), `PasswordHasher`, `FeeCalculator.ForOrder`, `OrderStatusRules`, `ReviewQualityCheck` (the seed needs all six) | 1 `setup-foundation` |
| `BrandStatusRules` (all decisions and the field diff; Suspend and Reinstate get their UI in change 8), `InputChecks`, `FieldLimits`, `DisplayFormat`, `AccountService`, `BrandService` | 2 `add-accounts-and-verification` |
| `ProductRepository.ListedCondition` (the listed-product SQL definition), `ProductRules`, `ProductChecks`, `ProductRatings`, `CatalogFilter`, `ProductService` | 3 `add-products-and-catalog` |
| `OriginCardFormatter`, `OriginCardQr` (deleted by `remove-qr`), `ProductRepository.FindOriginCard`, `CartRules` with `CartLine`, `CartItemRepository` | 4 `add-qr-and-cart` |
| `CheckoutQuote` (a flat ₱60 until change 8), `CheckoutService` with `PlacedOrder`, `OrderStatusService`, `OrderRepository`, `OrderItemRepository`, `OrderStatusHistoryRepository`, the unique index `UQ_CartItems_Buyer_Product` | 5 `add-checkout-and-orders` |
| `ReviewRules` with `ReviewCell` and `BrandReview`, `ReviewRepository.Post`/`Reply`/`ListForBrand`, ReviewForm and ReviewsTab wiring | 6 `add-reviews` |
| `FeeCalculator.ForMargin`, `MarginChecks`, `SalesSummary` with `StatusTotals` and `StatusCount`, `OrderRepository.TotalsByStatus` | 7 `add-seller-tools` |
| `ReportRules` with `ReportDecision` and `ReportFacts`, `ReportRepository`, `ReportService`, `ProductRepository.Suspend`, the transaction overload of `BrandRepository.ApplyDecision`, `CatalogSorting` with `CatalogSort`, `CatalogItem` moved to the Rules, `CheckoutQuote` charging the zone fee | 8 `add-marketplace-extras` |

On 2026-11-29 the developer moved `FeeCalculator.ForOrder` and `OrderStatusRules` (from change 5) and `ReviewQualityCheck` (from change 6) into change 1. The seed generator needs them to write seeded orders and reviews (NFR-11) that follow the same rules as the app: money, Payment status, the status history and the Review quality check. Their interfaces are unchanged.

On 2026-11-30 the developer added `InputChecks`, `FieldLimits` and `DisplayFormat` to the Rules, the field diff (`BrandField`, `ChangedFields`, `IsVerified`, `DescribeChanges`) to `BrandStatusRules`, and `AccountService` and `BrandService` to the Data classes (change 2 design). They keep field checks, messages, display text and the multi-step account and brand operations out of the forms, so tests cover them. This ADR is amended rather than superseded, so it stays the one map of the logic outside the forms.

Also on 2026-11-30, change 3's design settled the listed-product definition as a shared SQL condition in `ProductRepository` rather than a view, and added `ProductRules`, `ProductChecks`, `ProductRatings` and `CatalogFilter` to the Rules and `ProductService` to the Data classes. The latest-review average stays in a pure class rather than a SQL `ROW_NUMBER()` query, so the card and the product page share one tested rule.

On 2026-12-01, change 4's design placed `OriginCardQr` in the Rules beside `OriginCardFormatter`. It isn't a Section 5 rule, but it holds the ADR-0007 encoding (UTF-8 with no byte-order mark and no ECI header, ECC level M, whole pixels per module) that the product page's QR (FR-32) and change 7's PNG save (FR-33) must share, and it references neither WinForms nor SQL, so a unit test pins its output to QRCoder's with those settings. `OriginCardFormatter` gained `StatusText`, the Brand line's status words. `ProductRepository.FindOriginCard` is the one Products read that deliberately skips `ListedCondition`, because a Hidden product, or one whose brand isn't Approved, still has a card showing the brand's real status (FR-34). `ProductPage` gained `BrandRegion`, so the product page builds its card from its own read with no second query.

Also on 2026-12-01, change 4 added `CartRules` to the Rules for the cart's add cap (`AddLimitFor`, `Addable`), the quantity check, each line's state (`Ok`, `Unavailable`, `OutOfStock`, `OverStock`), the items total and the note naming blocked lines. Its `Summarize` groups lines by brand in the order each brand first appears, as `CheckoutQuote` will. `CartLine` gained two fields for the cart, `CartItemId` (to edit and remove a line) and `Stock` (for the cap, the marks and the note); `CheckoutQuote` ignores both. `CartItemRepository` is the cart's repository: `Add` runs in one transaction that locks the product row and the Buyer's line and applies `CartRules.Addable` with the fresh stock, and `SetQuantity` is one UPDATE guarded on the stock and `ListedCondition`. There is no unique key on `CartItems (BuyerUserId, ProductId)`: it would change `schema.sql` and force both databases to be rebuilt, while the app writes cart rows only through `Add`, whose transaction already keeps one line per product.

Later on 2026-12-01, change 5 (`add-checkout-and-orders`) added the unique index `UQ_CartItems_Buyer_Product` on `CartItems (BuyerUserId, ProductId)`. This replaces the sentence above that says there is no unique key on `CartItems`. `Add`'s `HOLDLOCK` lookup and Checkout's locked cart read take key-range locks; with no index on the Buyer column they would lock ranges across the whole table, so one Buyer's Checkout would block every other Buyer's Add until it commits. With the index, the ranges cover only that Buyer's keys. Change 5 had to change `schema.sql` and rebuild both databases for the index anyway, so making it unique cost nothing more, and it turns "one line per product" from a habit of `Add` into a rule of the database. `Add` already keeps one line, so no app path hits the unique error; `SeedBuilder.CartItems` rejects a duplicate pair, so a CSV edit fails in the generator rather than in `sqlcmd`.

Change 5's design also settled `CheckoutService`'s details. `PlaceOrder` takes `DateTime now`, as `AccountService.SignUp` and `BrandService` do, so tests assert `PlacedAt` and the first history row's `ChangedAt` exactly. `Placed` carries a list of `PlacedOrder(OrderId, BrandName, OrderTotal, Payment)` and the Checkout total, in place of bare order ids, so "Orders placed" shows the stored amounts with no second read, even if a price changed after the preview. Three repositories join the Data classes, one per table (NFR-10): `OrderRepository` (`Insert`, and the `ListForBuyer` and `ListForBrand` lists with the `OrderListItem` read model, whose Seller-side query selects only the buyer's full name, never Email or Phone, NFR-05), `OrderItemRepository` (`Insert`, `ListForOrder` with `OrderLine`) and `OrderStatusHistoryRepository` (`Insert`, `ListForOrder` oldest first). Their transaction methods are static and take the coordinator's connection and transaction (ADR-0002), as do the new `ProductRepository.LockForCart`, `TakeStock`, `StockOf` and `ReturnStock` and `CartItemRepository.ListForBuyer` (locking) and `ClearForBuyer`. **Lock order:** `PlaceOrder` locks the cart's Products rows (`UPDLOCK, ROWLOCK`, in ProductId order) before it reads and locks the Buyer's CartItems rows (`UPDLOCK, HOLDLOCK`). `CartItemRepository.Add` locks the product, then the cart line. If Checkout read CartItems first, a concurrent `Add` for a product in the same cart could hold the product while waiting for the cart line, while Checkout held the cart line waiting for the product: a deadlock. With Products first everywhere, whichever transaction reaches a product first finishes first. A single join that locks both tables was rejected, because the query plan, not the code, would then decide which table is locked first. A stock of 0 at Place Order is reported as `Short(name, 0)`, which the form words as "<name> is out of stock. Remove it from your cart and try again."

Change 5 also settled `OrderStatusService`, superseding its sketch above. The call is `Change(orderId, OrderStatus expected, OrderAction action, DateTime now)`. `Advance` is relative, so without `expected` a Seller's double click on "Mark as Packed", or a click on a stale row, would succeed twice and move the order from Packed to Shipped; with it, the second call returns `NotAllowed(Packed)` and changes nothing, the same guard `BrandService.Decide` puts on its expected status. `now` lets the tests assert each history row's `ChangedAt` exactly, as with `PlaceOrder`. `Changed` carries the payment status as well, `Changed(Status, Payment)`, so the Seller's status line and the tests see a COD order turn Paid at Delivered without another read. Inside the transaction, `OrderRepository.ReadForChange` reads the row `WITH (UPDLOCK)` as `OrderForChange(Status, Method, Payment)` (an unknown id throws `InvalidOperationException`), and `OrderRepository.SetStatus` writes it, still guarded on the status it read. While the update lock is held that guard can't miss, so a miss throws `InvalidOperationException` instead of being reported as `NotAllowed`. The test above, "a status changed underneath the call returns `NotAllowed`", becomes "a stale `expected` returns `NotAllowed` and changes nothing". **Lock order:** the Orders row, then Products (Cancel's `ReturnStock`, which returns stock even to a Hidden product). Checkout never waits on an existing Orders row, so the two can't deadlock.

On 2026-12-02, change 6 (`add-reviews`) added `ReviewRules` to the Rules. It decides an order item's Review cell (`ReviewCell`: none before Completed, [Review], or "Reviewed"), whether cancelling the ReviewForm must ask "Discard this review?" (`HasEntries`), the blank-reply check (`CheckReply`), whether a review can still be replied to (`CanReply`), the "Only reviews without a reply" filter and the grid's first line of text. It also holds the StarRating control's value logic, `Click` (the chosen star again clears) and `Step` (the arrows clamp to 1 to 5 and never clear), so the keyboard and mouse rules are unit tested without WinForms. `BrandReview`, the Reviews tab's read model, lives in the Rules beside `ProductReview` and carries the buyer's full name only, never Email or Phone (NFR-05). `ReviewRepository` gained three methods. `Post(ReviewDraft, now)` runs `ReviewQualityCheck.Evaluate` and the `FieldLimits.ReviewText` length check again as a backstop just before the insert, then inserts with one guarded `INSERT ... SELECT` that takes the ProductId from the order item and succeeds only for the Buyer's own Completed order; `UQ_Reviews_OrderItemId` turns a second review of the same item into `AlreadyReviewed`. `Reply(reviewId, brandId, reply, now)` is one UPDATE guarded on `SellerReply IS NULL` and the Seller's own Brand; when it changes no row, one read after it tells `AlreadyReplied` apart from a request no screen can make. `ListForBrand` lists every review of the Brand's products, whatever their catalog state, newest first. `Post` and `Reply` both throw `InvalidOperationException` for a request no screen can make (a review that isn't for the Buyer's own Completed order, or a reply to a review that isn't the Brand's) and `ArgumentException` for input the forms never send; integration tests pin both guards. `OrderItemRepository.ListForOrder`'s `OrderLine` gained `OrderItemId`, `ProductId`, `ImagePath` and `Reviewed`, so My Orders draws the Review column and opens the ReviewForm from one query. `Reviews.Text` shrank to NVARCHAR(1000) and `SellerReply` to NVARCHAR(500), the US-05 flow's limits, keeping the rule that a form's limit equals its column size (`FieldLimits.ReviewText`, `FieldLimits.SellerReply`).

On 2026-12-02, change `remove-qr` deleted `OriginCardQr` and cut the origin card to six lines (ADR-0008). This replaces what the 2026-12-01 note says about `OriginCardQr`; the rest of that note still holds.

Also on 2026-12-02, change 7 (`add-seller-tools`) built `FeeCalculator.ForMargin` and `MarginResult` as sketched above, plus `MarginResult.IsLoss` (a Net profit below zero), so the form doesn't decide what a loss is. `ForOrder` and `ForMargin` share one private fee method, so the 5% rule and its rounding stay in one place. The change added `MarginChecks` to the Rules: `Check(price, productCost, packagingCost)` takes the MarginCalculator's three texts and returns each box's error and, once all three are filled in and valid, the `MarginResult`. It ignores "₱", commas and spaces, treats a blank box as waiting rather than wrong, and caps each amount at `ProductChecks.MaxPrice`. `DisplayFormat` gained `Percent`, and `Money` now puts the minus sign (U+2212) before the peso sign. For the Dashboard tab's sales (FR-30), `OrderRepository.TotalsByStatus(brandId)` returns one `StatusTotals` per Order status that has orders: the count and the sums of the stored Item subtotals, Platform fees and Shipping fees. It adds up stored columns and never recomputes a fee (ADR-0004), and it reads only Orders (NFR-05). `SalesSummary.From` in the Rules decides what counts: all six statuses with their counts, and every status except Cancelled in the amounts, paid or not.

Later on 2026-12-02, change 8 (`add-marketplace-extras`) added `ReportRules` to the Rules and `ReportRepository` to the Data classes for Rebrand reports. `ReportRules.CheckNote` is the Buyer's note check (FR-28). `ReportRepository.Send(reporterUserId, brandId, productId, note, now)` is one `INSERT ... SELECT` guarded by `NOT EXISTS` an Open report by the same Buyer on the same target, so a repeat returns `AlreadyOpen` and adds no row. It deliberately skips `ListedCondition`, so a Seller can't dodge a report by hiding the product. No Seller form gets a `ReportRepository` (NFR-05).

For the Admin's Reports tab (FR-29), change 8 gave `ReportRules` the decisions: `Allows`, `BlockedNote` (the note beside a disabled choice), `RequiresReason`, `ActionFor` and `CanReinstate`. They take `ReportFacts` (the report's status, the brand's status and whether the product is Admin-suspended) and leave the Brand verification states to `BrandStatusRules`. `ReportDecision` is separate from `AdminAction` because Dismiss has no database action (ADR-0003). `ReportRepository.ListAll` reads the tab's `ReportListItem` with the reporter's full name only. A third transaction coordinator, `ReportService`, joins `CheckoutService` and `OrderStatusService` in `Data`: `Resolve(reportId, decision, reason, now)` locks the report, then dismisses that one, or suspends the product (`ProductRepository.Suspend`) or the brand (a transaction overload of `BrandRepository.ApplyDecision`) and sets every Open report the suspension answers to Actioned. It returns `Resolved(Reports)`, or `Changed` when the report, product or brand is no longer what the Admin saw. Running `BrandService.Decide` and then a separate reports UPDATE was rejected: a fault between them would leave a Suspended brand with Open reports. Reinstating writes one table and no report, so it stays `BrandService.Decide`.

Change 8 also added `CatalogSorting` to the Rules for the catalog's sort (FR-15): `Choices` holds the four labels in order, and `Apply` sorts the newest-first list that `ProductRepository.Search` returns. LINQ's ordering is stable, so every tie stays newest first. "Highest rated" compares the average as `DisplayFormat.Rating` prints it, then the buyer count, so the order always agrees with the cards. An `ORDER BY` in SQL was rejected, because the rating sort would need the latest-review rule a second time. `CatalogItem` moved from `Data` to the Rules with its members unchanged, since no Rules class refers to `Data`.

Last, change 8 switched `CheckoutQuote` from the flat ₱60 to `ShippingZoneCalculator.FeeFor(BrandRegion, province)` (FR-36). Every line of an Order has the same brand, so the first line's region is the Order's. CheckoutForm and `CheckoutService` didn't change: they already show and store the quote's numbers. The flat-fee constant and its test are deleted, so the three zone rates are the only ones.

## Considered Options

- **Everything in Models, or a separate Services folder.** Models stays one class per table. The three coordinators are data code, so they sit with the repositories rather than in a folder of their own.
- **The form adds up checkout totals itself.** That would put the grouping and pricing in the form and again in `CheckoutService`, so a preview could disagree with what is stored.
- **Status changes in `OrderRepository`, or one `OrderService` for checkout and status changes.** The first bends one repository per table, since a cancel writes Products. The second joins two unrelated transactions under a name the glossary reserves for the Checkout event.
- **Zone rates only from change 8.** The seed generator in change 1 already needs them for NFR-11. Typing each seeded fee into the CSV would repeat the zone rule by hand.
- **Exceptions for expected checkout failures.** Every caller would have to know which exceptions are user outcomes and which are faults.
- **100,000 PBKDF2 iterations.** About 6× faster, but below current guidance. At 600,000 the seed generator spends about 10 s hashing, which we accept.
- **Counting spaces in the filler check.** That would be consistent with check 2, but 20 characters could then be mostly spaces between leftover words.

## Consequences

- The seed generator project references `TatakPinoy` to reuse `PasswordHasher`, `ShippingZoneCalculator`, `FeeCalculator` and `ReviewQualityCheck`. The seed then can't drift from the app's rules.
- Change 1 owns the `Users.PasswordHash VARBINARY(32)` and `Users.Salt VARBINARY(16)` column types.
- Every rule class has a unit test file named after it in `TatakPinoy.Tests/Rules/`, and each coordinator has an integration test file in `TatakPinoy.Tests/Data/`. Forms get no automated tests (ADR-0005).
