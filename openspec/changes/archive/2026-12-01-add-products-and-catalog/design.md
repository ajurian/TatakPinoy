# Design

## Context

Changes 1 and 2 left these in place:

- the schema, with `Products` and `Reviews` as SRS Section 9 describes (computed `ProductCode`, `CHECK (Price > 0)`, `CHECK (Stock >= 0)`, the Origin tag CHECK), and 70 seeded products, 20 seeded reviews, Hidden and Admin-suspended products and brands in every status;
- the `Product` model and `OriginTag` with `OriginTagText`, `Categories`, `Regions` (with `Region(Code, Name, IslandGroup)`), `ImageStore` with an `ImageKind.Product` folder, and `ImageFiles.TryLoad`;
- the change 2 patterns: `Theme`, `BadgeLabel`, `InputChecks` constants for every message, `FieldLimits` checked against `schema.sql`, `DisplayFormat`, repositories with parameterized SQL, services that return result records, and one UserControl per SellerMainForm tab (`BrandTab`);
- `BrandRepository.FindBySeller`, which the Products tab reuses for the Brand status;
- placeholders: SellerMainForm's Products tab (`lblProductsSoon`) and BuyerMainForm's catalog (`lblCatalogSoon`).

ADR-0006 leaves one decision to this change: whether the listed-product rule is a view or a shared SQL fragment. The US-03 flow fixes the catalog screens and texts, and `docs/ui-guidelines.md` Sections 9.1 and 9.2 fix ProductCard and the catalog layout, including the card cache needed for NFR-03. ProductEditForm and the Products tab have no flow file. The `product-management` spec fixes their texts.

## Goals / Non-Goals

**Goals:**

- Each Section 5 rule this change touches lives in one tested place:
  - the listed-product rule, as one SQL condition, plus a pure mirror for the Seller's labels, with a test that the two agree;
  - the latest-review average, as a pure class;
  - the Made-in rules, as a pure class.
- Forms only read controls, call a rule class, repository or service, and show the result.
- A catalog refresh does one query and no image decoding, so it fits the 400 ms budget with 100 products.

**Non-Goals:**

- Cart, quantity and QR (change 4). ProductDetailForm leaves room for them, but has no placeholder controls.
- Deleting products (not in FR-10), product reinstatement by the Admin (not in the SRS), and paging the catalog.
- Deleting a replaced product image file. As with brand images, the old file stays in `Images/` unused.

## Decisions

### 1. The listed-product rule: one SQL condition in `ProductRepository`, not a view

```csharp
public sealed class ProductRepository(string connectionString)
{
    /// Use with Products aliased p and Brands aliased b.
    public const string ListedCondition = "p.IsHidden = 0 AND p.IsSuspended = 0 AND b.Status = N'Approved'";
}
```

- The catalog, the brand page and the product page put it in their `WHERE`. Changes 4 and 5 use it as `CASE WHEN {ListedCondition} THEN 1 ELSE 0 END AS IsListed` to build `CartLine.IsListed`. Every one of those queries already joins `Products p` to `Brands b`.
- **Pure mirror:** `ProductRules.IsListed(BrandStatus, bool isHidden, bool isSuspended)` gives the Seller's catalog-state labels without SQL. `ProductRepositoryTests` inserts one product for each of the 16 combinations of Brand status, Hidden and Admin-suspended. It checks that the catalog query returns exactly the ones `IsListed` accepts, so the two definitions can't drift.
- **Rejected: a `ListedProducts` view.** It is easy to show in SSMS, but it changes `schema.sql`, so `create-and-seed.sql` and the test fixture's database must both be rebuilt. The cart and checkout queries also need the flag as a column, not only as a filter, so they would still join `Brands` themselves. ADR-0006 already says `ProductRepository` owns the definition, and a constant is the smallest way to make that literal.

### 2. Ratings: a pure `ProductRatings` class, fed once per catalog load

```csharp
public sealed record ReviewFact(int ReviewId, int ProductId, int BuyerUserId, int ProductRating, DateTime CreatedAt);
public sealed record RatingSummary(decimal? Average, int Buyers);   // Average is null when Buyers is 0

public static class ProductRatings
{
    public static RatingSummary Summarize(IEnumerable<ReviewFact> reviewsOfOneProduct);
    public static IReadOnlyDictionary<int, RatingSummary> ByProduct(IEnumerable<ReviewFact> reviews);
    public static IReadOnlySet<int> EarlierReviewIds(IEnumerable<ReviewFact> reviewsOfOneProduct);
}
```

- **Hides:** the Section 5 rule. Per buyer, the Latest review is the one with the greatest `(CreatedAt, ReviewId)`; the `ReviewId` tie-break is the "saved last" rule in the spec. The average is the decimal mean of those Product ratings, not rounded here (`DisplayFormat.Rating` shows one decimal). Buyers is the count of Latest reviews. `EarlierReviewIds` is every other review.
- **Catalog:** BuyerMainForm loads `ReviewRepository.ListFacts()` (every review's five fields, about 20 seeded rows and a few hundred at most) once on `Load`, keeps `ByProduct` in a dictionary, and passes each card its summary. Reviews don't change while a Buyer browses. Change 6 reloads the dictionary when MyOrdersForm closes after a review is posted. The per-keystroke query therefore needs no rating join. Sorting by rating (FR-15, change 8) can sort on the dictionary.
- **Product page:** `ReviewRepository.ListForProduct(productId)` returns the full reviews. The page calls `Summarize` and `EarlierReviewIds` on them, so the card and the page use the same code and always agree (spec: same average in both places).
- **Rejected: computing the average in SQL** (a `ROW_NUMBER()` CTE in the catalog query). It is fast, but it puts a Section 5 rule where only integration tests reach it, and the product page would need either a second SQL copy or the same CTE again for "Earlier review". `CLAUDE.md` and ADR-0005 want rules in pure classes.

### 3. `CatalogFilter`: filter values, defaults and the price range as a pure record

```csharp
public sealed record CatalogFilter(string Search, string? Category, string? RegionCode,
                                   IReadOnlySet<OriginTag> OriginTags, decimal MinPrice, decimal MaxPrice)
{
    public const decimal PriceCeiling = 100_000m;
    public static CatalogFilter Default { get; }                    // "", null, null, {}, 0, 100,000
    public static (decimal Min, decimal Max) AdjustRange(decimal min, decimal max, bool minChanged);
    public static string LikePattern(string search);               // trimmed, [ % _ escaped, wrapped in %
}
```

- `AdjustRange` is the "can never be invalid" rule: when the minimum changed and is above the maximum, the maximum rises to it, and the other way round. The form applies the result under an `_adjusting` flag, so the second `ValueChanged` doesn't loop.
- `LikePattern` escapes with `[`: `%` becomes `[%]`, `_` becomes `[_]` and `[` becomes `[[]`. The repository uses `LIKE @pattern` with no `ESCAPE` clause. An empty search skips the `LIKE` entirely.
- An empty `OriginTags` set means all three tags. A null category or region means any.

### 4. `ProductRepository`: the catalog query and the Seller's writes (ADR-0002)

```csharp
public sealed record CatalogItem(int ProductId, string ProductCode, string Name, string Category, decimal Price,
                                 int Stock, string ImagePath, OriginTag OriginTag, string MadeIn,
                                 int BrandId, string BrandName, DateTime CreatedAt);

public IReadOnlyList<CatalogItem> Search(CatalogFilter filter);          // listed only, newest first
public IReadOnlyList<CatalogItem> ListListedByBrand(int brandId);        // listed only, newest first
public ProductPage? FindListed(int productId);                          // product facts, or null
public IReadOnlyList<Product> ListByBrand(int brandId);                 // Seller: every product, newest first
public int? Insert(int brandId, ProductDraft draft, DateTime now);      // null when the Brand isn't Approved
public bool Update(int productId, int brandId, int expectedStock, ProductDraft draft);
public int? StockOf(int productId);
public bool SetHidden(int productId, int brandId, bool hidden);         // false when Admin-suspended
```

- **`Search`:** one `SELECT ... FROM Products p JOIN Brands b ON b.BrandId = p.BrandId WHERE {ListedCondition}` plus each filter as `(@x IS NULL OR ...)`. The origin tags go in as three `BIT` parameters, with `(@anyTag = 1 OR (@phMade = 1 AND p.OriginTag = N'PH-Made') OR ...)`. The search is `(p.Name LIKE @pattern OR b.BrandName LIKE @pattern)`. Results come `ORDER BY p.CreatedAt DESC, p.ProductId DESC`. The database's CI collation makes the match ignore case. With about 100 rows no index or `OPTION (RECOMPILE)` is needed. The timing test (§9) guards that.
- **`FindListed`** returns a `ProductPage` record: the `CatalogItem` plus Description and Materials. The brand page opens from the Brand that `lnkBrand.LinkClicked` reads with `BrandRepository.FindById` for its status re-check (§7), so the product page carries no brand facts it doesn't show (code review, 2026-12-01).
- **`Insert`** is `INSERT INTO Products (...) OUTPUT INSERTED.ProductId SELECT @name, ... WHERE EXISTS (SELECT 1 FROM Brands WHERE BrandId = @brand AND Status = N'Approved')`. No row means the Brand isn't Approved, and it returns null. `IsHidden` and `IsSuspended` take their defaults (0).
- **`Update`** writes every `ProductDraft` field `WHERE ProductId = @id AND BrandId = @brand AND Stock = @expectedStock`. It never touches `IsHidden`, `IsSuspended` or `CreatedAt`, so an edit can't relist a product. False means the stock moved, and the service reads `StockOf`.
- **`SetHidden`** is guarded with `AND IsSuspended = 0`. On false, the tab just reloads, and the row then shows "Suspended by admin" with the button locked. Admin suspension only arrives in change 8, so this is a backstop.
- Enums are written through `OriginTagText.ToText` and read through `OriginTagText.Parse` (ADR-0003).

`ReviewRepository(string connectionString)`:

- `IReadOnlyList<ReviewFact> ListFacts()`.
- `IReadOnlyList<ProductReview> ListForProduct(int productId)`: `ReviewId`, `BuyerUserId`, `ProductRating`, `DeliveryRating`, `Text`, `SellerReply`, `CreatedAt`, newest first (`CreatedAt DESC, ReviewId DESC`). No email or phone is selected (NFR-05).

`BrandRepository` gains `Brand? FindById(int brandId)` for the brand page's re-check.

### 5. `ProductChecks` and `ProductRules`: the form's checks and the product display rules

```csharp
public enum ProductField { Name, Category, Price, Description, Materials, Image, OriginTag, Province, Country }
public sealed record ProductInput(string? Name, string? Category, decimal Price, int Stock, string? Description,
                                  string? Materials, string? ImagePath, OriginTag? OriginTag,
                                  string? Province, string? Country);
public sealed record ProductDraft(string Name, string Category, decimal Price, int Stock, string Description,
                                  string Materials, string ImagePath, OriginTag OriginTag, string MadeIn);
public sealed record ProductCheck(IReadOnlyDictionary<ProductField, string> Errors, ProductDraft? Draft);

public static class ProductChecks
{
    public static ProductCheck Check(ProductInput input);   // every failure at once; Draft only when none
}

public enum CatalogState { InCatalog, Hidden, NotInCatalog, SuspendedByAdmin }

public static class ProductRules
{
    public static bool IsListed(BrandStatus brand, bool isHidden, bool isSuspended);
    public static CatalogState StateFor(BrandStatus brand, bool isHidden, bool isSuspended);
    public static string Label(CatalogState state);           // "In catalog", "Hidden", ...
    public static string? AddProductNote(BrandStatus? brand); // null exactly when Approved
    public static bool IsPhilippines(string country);
    public static string OriginLine(OriginTag tag, string madeIn); // "PH-Made — Benguet", "PH-Designed — Made in Vietnam"
    public static string Meaning(OriginTag tag);              // the Section 5 "Meaning" text
}
```

- **Messages:** every new message in the `product-management` and `product-catalog` specs becomes a named constant in a new `InputChecks.Products.cs` part of the partial `InputChecks` class, as change 2 did. `ProductChecks` returns those constants, and tests assert each against the spec's exact text. That covers the field messages, "Pick PH-Made for a product made in the Philippines.", the stale-stock message (a method, since it holds N), the save, hide and load messages, and "This product is no longer in the catalog.".
- **Made in:** for PH-Made, `Draft.MadeIn` is the picked province, which must be in `Regions.Provinces`. For the other two tags it is the trimmed country. Only the field for the picked tag is read, so a stale province can't leak into a PH-Designed product.
- **`IsPhilippines`:** lowercase the text and drop everything that isn't a letter. Then compare against `philippines`, `thephilippines`, `republicofthephilippines`, `pilipinas`, `filipinas`, `ph`, `phl` and `rp`.
- **Price and stock:** `ProductInput` carries the `NumericUpDown` values. The controls already hold price to 0–100,000 with 2 decimals and stock to 0–10,000, so the only check left is "price above 0". `ProductChecks` still rejects values outside those ranges as a backstop for a bug. ₱100,000 matches the catalog filter's ceiling (`CatalogFilter.PriceCeiling`), so no product can fall outside the default price range.
- **`OriginLine`** is shared with change 4's `OriginCardFormatter`, which builds its "Origin:" line from it. The product page shows `"Origin: " + OriginLine(...)`.
- **`FieldLimits`** gains `ProductName = 100`, `Description = 2000`, `Materials = 200` and `MadeIn = 60`. `FieldLimitsTests` checks them against the Products columns.
- **`DisplayFormat`** gains `Stock(int)` ("12 in stock", "1 in stock", "Out of stock"), `Count(int, string singular, string plural)` ("24 products", "1 product"), `RegionLabel(Region)` ("Cordillera Administrative Region (CAR)") and `BasedIn(province, regionCode)` ("Based in Benguet, Cordillera Administrative Region (CAR)"). `Theme` gets matching pass-throughs.

### 6. `ProductService`: saving with the image, guarded (ADR-0006)

```csharp
public abstract record ProductSaveResult
{
    public sealed record Added(int ProductId) : ProductSaveResult;
    public sealed record Saved : ProductSaveResult;
    public sealed record BrandNotApproved : ProductSaveResult;
    public sealed record StockChanged(int CurrentStock) : ProductSaveResult;
}

public sealed class ProductService(string connectionString, ImageStore images)
{
    public ProductSaveResult Add(int brandId, ProductDraft draft, DateTime now);
    public ProductSaveResult Edit(Product current, ProductDraft after);
}
```

- **`Add`:** copy the chosen image with `ImageStore.Save(path, ImageKind.Product)` and swap in the relative path, then call `Insert`. On null, delete the copy and return `BrandNotApproved`.
- **`Edit`:** the image is new exactly when `after.ImagePath != current.ImagePath`. A new image is copied, an unchanged one keeps its stored path. Then call `Update(current.ProductId, current.BrandId, current.Stock, ...)`. On false, delete the copy and return `StockChanged(StockOf(...))`.
- Any exception deletes the copy and rethrows. The write is one statement, so the row is untouched.
- **Hide and unhide** need no service. `ProductsTab` calls `SetHidden` directly, because there is nothing to coordinate.
- **Why the stock guard:** Checkout's guarded `Stock = Stock - @qty` (change 5) can run between the Seller opening and saving the form. Without the guard, the Seller's old number would silently put the sold units back. The guard costs one `WHERE` term. Only the stock is compared. A concurrent edit of other fields from a second copy of the app is last-write-wins, which is harmless for one Seller.

### 7. Forms: names, events and navigation

Control and event names follow SRS Section 8, which doubles as the Event-Driven Programming demo script.

- **BuyerMainForm (US03-S1, S2):**
  - Built to ui-guidelines Section 9.2: a filter panel (`cboCategory`, `cboRegion`, `chkPhMade`, `chkPhDesigned`, `chkImport`, `numMinPrice`, `numMaxPrice`, [Clear filters]), `txtSearch`, the result count, the status line, and a `FlowLayoutPanel` of cards with the empty-state panel over it.
  - Every filter event calls one `ApplyFilters()`. It builds a `CatalogFilter`, calls `Search`, then shows cached cards in the returned order (`SuspendLayout`, `Controls.Clear()` without disposing, `AddRange`, `ResumeLayout`). In Debug builds it writes its `Stopwatch` time to `Debug.WriteLine`.
  - [Clear filters] sets every control under a `_resetting` flag, then calls `ApplyFilters()` once.
  - A card's `Click` opens `ProductDetailForm` modally. When it returns `DialogResult.Abort` (the product left the catalog), the catalog refreshes.
- **ProductCard (UserControl, ui-guidelines Section 9.1):**
  - `Bind(CatalogItem, RatingSummary)` sets the texts. The image is loaded once as a 232 × 174 thumbnail (the card became 264 wide in the UI review, so 4 fit per row at 125%), and again only when `ImagePath` changes.
  - Cards are cached in a `Dictionary<int, ProductCard>`. A refresh re-binds a cached card only when its row differs, so a Seller's price edit shows up on the next refresh.
  - Children forward `Click`. Enter and Space open the product, and focus draws a 2 px Primary edge. AccessibleName and AccessibleRole follow Section 9.1.
  - BrandStoryForm reuses the control.
- **ProductDetailForm (US03-S3), 1100 × 680:**
  - Its constructor takes the product id. `Load` calls `FindListed`. On null it shows "This product is no longer in the catalog." and closes with `Abort`.
  - The left column has the image at 360 × 270. Change 4 adds the QR panel under it.
  - The right column has the facts, `lnkBrand` with the badge, the Origin line and the stock line.
  - Below them, the average and a list of review blocks. Each block shows "Product rating 4 ★ · Delivery rating 5 ★", the date, "Earlier review" when it applies, the text wrapped at 640, and an indented "Reply from <brand name>" with the reply.
  - `CancelButton` is [Close].
  - `lnkBrand.LinkClicked` re-checks the brand with `BrandRepository.FindById`. If it isn't Approved, it shows "This brand is no longer in the catalog.". Otherwise it opens `BrandStoryForm` modally. If that returns a `SelectedProductId`, the page reloads itself with that product.
- **BrandStoryForm (US03-S4), 1100 × 680:**
  - It shows the logo at 96, the name with the badge, `BasedIn`, the story wrapped at 640, and `ListListedByBrand` as cards, or the empty text.
  - A card click sets `SelectedProductId` and closes with `OK`. [Close] closes with `Cancel`.
  - **Why it returns an id rather than opening another product page:** opening one would stack windows without limit (product → brand → product → …). Handing the id back keeps the depth at BuyerMainForm → product page → brand page, which matches the flow's "S4 → S3" and ui-guidelines Section 13's modal depth.
- **ProductsTab (UserControl on SellerMainForm, US01-S4 and X1):**
  - It loads the Brand with `FindBySeller` and the products with `ListByBrand` when SellerMainForm opens, when the tab is selected and after ProductEditForm closes.
  - It shows the grid, a toolbar with [Add Product] (primary) and its note from `AddProductNote` through `Theme.ShowDisabledReason`, [Edit product], and [Hide] or [Unhide] by the selected row, plus its own status line.
  - When the selected row is Admin-suspended, the hide button is disabled with its reason. A row double-click opens the edit.
  - SellerMainForm removes `lblProductsSoon` and hosts the tab, the way it hosts `BrandTab`.
- **ProductEditForm, 960 × 680, AutoScroll content:**
  - It has a "Product" group (name, category, price, stock, description, materials, image with [Browse…] and its preview) and an "Origin" group (`cboOriginTag`, the help text from `ProductRules.Meaning`, and the province dropdown or the country box).
  - It uses the three-column grid and the [Cancel] [Save product] footer.
  - `cboOriginTag.SelectedIndexChanged` shows one of the two place rows and hides the other row entirely (`Visible = false` on both its label and its field, so the `TableLayoutPanel` closes the gap).
  - `btnSave.Click` calls `ProductChecks.Check`. On errors it shows them beside the fields with focus on the first. Otherwise it calls `ProductService.Add` or `Edit` under the wait cursor, then maps the result:
    - `Added` and `Saved` close with `OK`, and the tab shows "<name> added." or "<name> saved.";
    - `BrandNotApproved` shows the dialog and closes;
    - `StockChanged` sets the stock control, shows the message beside it, keeps the form open, and adopts the new stock as the expected stock for the next save;
    - an exception shows the save-failed dialog and stays open.

### 8. ADR-0006 and the docs are amended

- **ADR-0006:**
  - the Rules section gains `ProductRules`, `ProductChecks`, `ProductRatings` and `CatalogFilter`;
  - the Data section gains `ProductService`;
  - the CheckoutQuote note "Change 3 decides whether it is a view or a shared WHERE fragment" is replaced by the decision in §1;
  - the build-order row for change 3 is updated, with a dated 2026-11-30 note.
- **`docs/flows/README.md`:** the NFR-08 table gains "Seller · ProductEditForm · Products tab → [Add Product] or [Edit product] · 2".
- **`docs/flows/US-03-find-genuine-local-products.md`:** the build note "change 3 picks between a view and a shared WHERE fragment" now records the choice.

### 9. Tests

- **Unit tests** (`Tests/Rules/`):
  - `ProductRulesTests`: the catalog-state table, every `AddProductNote`, the `IsPhilippines` spellings, `OriginLine` and `Meaning`;
  - `ProductChecksTests`: each message, each limit, the country refusal, Made in by tag, and every error returned at once;
  - `ProductRatingsTests`: latest per buyer, the tie-break, Delivery rating ignored, `EarlierReviewIds`, and no reviews;
  - `CatalogFilterTests`: the defaults, `AdjustRange` both ways, and the `LikePattern` escapes;
  - `DisplayFormatTests` and `FieldLimitsTests` extended.
- **Integration tests** (`Tests/Data/`, "Database" collection, fresh brands and products per test):
  - `ProductRepositoryTests`: the 16-combination listed check against `ProductRules.IsListed`; each filter and their combinations; the search on name, brand, case, spaces and wildcards; newest-first order; the guarded `Insert`, `Update` and `SetHidden`; and a timing test. The timing test inserts 100 listed products and checks that 20 consecutive `Search` calls with different filters each take under 1 second. That is a generous bound, because the real budget (400 ms, with the cards) is checked by hand with the Debug `Stopwatch`.
  - `ReviewRepositoryTests`: `ListFacts` and `ListForProduct`, newest first, with the reply.
  - `ProductServiceTests`: the image copy on add, a kept image on edit, `BrandNotApproved` leaving no file, `StockChanged` with the current stock, and a failing write that deletes the copy.

## Risks / Trade-offs

- [Ratings are loaded once per BuyerMainForm session, so a review posted from another copy of the app doesn't show on cards until the next login] → acceptable for a single-PC demo. Change 6 reloads after the Buyer's own review. The product page always reads fresh reviews.
- [The listed condition is a string spliced into SQL text] → it is a compile-time constant with no user input, so NFR-04 still holds: every value is a parameter. The agreement test catches a typo.
- [A stale card can sit in the grid after its product was hidden elsewhere] → clicking it shows "This product is no longer in the catalog." and refreshes. The next filter change drops it anyway.
- [`Search` uses catch-all `(@x IS NULL OR ...)` predicates, which can pick a poor plan on large tables] → the catalog holds about 100 rows by design (NFR-03, NFR-11), and the timing test would catch a regression.
- [The seed has 70 products, below NFR-03's 100] → the timing test inserts 100 into `TatakPinoy_Test`. For the manual check, task 6.1 adds 30 temporary products to the demo database with a script and removes them by rebuilding from the seed.
- [Hiding the place row instead of disabling it changes the form's height as the tag changes] → the content panel scrolls (`AutoScroll`), and the Origin group is last, so nothing below it jumps.

## Migration Plan

No schema change. The demo database and `TatakPinoy_Test` keep their structure, and the seeded products, Hidden and Admin-suspended flags and reviews show as soon as this change lands. Rebuild the demo database from `create-and-seed.sql` after the manual checklist, to drop test products.
