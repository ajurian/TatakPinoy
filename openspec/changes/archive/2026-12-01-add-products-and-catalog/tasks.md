# Tasks

Rule classes, repositories and the service are built test-first (`mattpocock-skills:tdd`): one failing test, then one passing change. Each task names the test class or seam it targets. In each slice the forms come last, after the logic beneath them passes. Forms follow `docs/ui-guidelines.md`. Their text comes from the specs and from `docs/flows/US-03-find-genuine-local-products.md` and `US-01-verify-my-brand.md` (US01-S4, X1). Forms take every message from `InputChecks` constants and every display format from `DisplayFormat`, through `Theme`.

## 1. Shared product rules and doc updates

- [x] 1.1 Extend `Tests/Rules/DisplayFormatTests` first:
  - `Stock(12)` is "12 in stock", `Stock(1)` is "1 in stock" and `Stock(0)` is "Out of stock";
  - `Count(24, "product", "products")` is "24 products" and `Count(1, ...)` is "1 product";
  - `RegionLabel` for CAR is "Cordillera Administrative Region (CAR)";
  - `BasedIn("Benguet", "CAR")` is "Based in Benguet, Cordillera Administrative Region (CAR)".

  Then add them to `Rules/DisplayFormat`, with pass-throughs in `Theme` (design.md §5). Verify the tests pass.
- [x] 1.2 Extend `Tests/Rules/FieldLimitsTests` first so that `ProductName`, `Description`, `Materials` and `MadeIn` are checked against the Products columns in `schema.sql`. Then add the four constants to `Rules/FieldLimits`. Verify the tests pass.
- [x] 1.3 Write `Tests/Rules/ProductRulesTests` first:
  - `IsListed` and `StateFor` over every Brand status × Hidden × Admin-suspended combination, matching the `product-management` catalog-state table;
  - `Label` for the four states;
  - `AddProductNote` for null, Pending, Rejected, Suspended and Approved (null);
  - `IsPhilippines` true for "philippines", "The Philippines", "Republic of the Philippines", "Pilipinas", "Filipinas", "PH", "P.H.", "PHL" and "RP", and false for "Vietnam", "China" and "Phuket";
  - `OriginLine` gives "PH-Made — Benguet" and "PH-Designed — Made in Vietnam";
  - `Meaning` gives the three Section 5 texts.

  Then add `Rules/ProductRules` and `CatalogState` (design.md §5). Verify the tests pass.
- [x] 1.4 Update the docs to match design.md §8:
  - ADR-0006: the new Rules and Data classes, the listed-product decision in place of "Change 3 decides…", the build-order row, and a dated 2026-11-30 note;
  - `docs/flows/README.md`: the ProductEditForm row in the NFR-08 table;
  - `docs/flows/US-03-find-genuine-local-products.md`: the build note records the shared-condition decision.

  Verify with `git diff docs/`.

## 2. Seller slice: add, edit, hide (spec: product-management)

- [x] 2.1 Write `Tests/Rules/ProductChecksTests` first, with every message asserted as an exact-text constant:
  - each blank or missing field's message in the spec table;
  - "Enter a price above ₱0.00." at price 0;
  - "Use at most N characters." one over each limit (100, 2000, 200, 60);
  - "Pick PH-Made for a product made in the Philippines." for "philippines" with PH-Designed;
  - the province must be one of `Regions.Provinces`;
  - for PH-Made the draft's `MadeIn` is the province and the country is ignored, and for the other tags it is the trimmed country and the province is ignored;
  - all failures come back at once, with no draft;
  - trimmed values in the draft.

  Then add `Rules/ProductChecks`, `ProductField`, `ProductInput`, `ProductDraft` and `ProductCheck`, and the product messages in `Rules/InputChecks.Products.cs`. That includes the stale-stock message method, "Your brand isn't approved right now, so the product wasn't added.", "The product couldn't be saved. Nothing was changed.", the hide, unhide and load messages, and "Suspended by admin — only the admin can change this.". Verify the tests pass.
- [x] 2.2 Write `Tests/Data/ProductRepositoryTests` (seller side) first, in the "Database" collection, with a fresh Seller and Brand per test:
  - `Insert` for an Approved Brand returns an id whose stored row holds every draft field, `IsHidden` and `IsSuspended` 0, the passed `CreatedAt` and a "TP-" Product code;
  - `Insert` for a Pending, Rejected or Suspended Brand returns null and adds no row;
  - `ListByBrand` returns only that Brand's products, newest first;
  - `Update` with the right expected stock writes every field and keeps `IsHidden`, `IsSuspended` and `CreatedAt`;
  - `Update` with a stale expected stock or another Brand's id returns false and changes nothing;
  - `StockOf` returns the current stock;
  - `SetHidden` sets and clears the flag, and returns false for an Admin-suspended product.

  Then add `Data/ProductRepository` with those methods and `ListedCondition` (design.md §1, §4). Verify the tests pass.
- [x] 2.3 Write `Tests/Data/ProductServiceTests` first, with an `ImageStore` on a temp folder and a temp source image:
  - `Add` copies the image into `Images/products`, stores the relative path and returns `Added`;
  - `Add` for a Pending Brand returns `BrandNotApproved` and leaves no new file;
  - `Edit` with an unchanged image keeps the stored path and copies nothing, and with a new image stores the new copy's path;
  - `Edit` after the stock changed in the database returns `StockChanged` with the current stock, changes nothing and leaves no new file;
  - a write that throws (a 101-character name past the form's check) rethrows, deletes the copy and leaves the row unchanged.

  Then add `Data/ProductService` (design.md §6). Verify the tests pass.
- [x] 2.4 Build `Forms/ProductsTab` (UserControl) and host it on SellerMainForm in place of `lblProductsSoon`:
  - it loads on open, on `tabControl.SelectedIndexChanged` to Products, and after ProductEditForm closes;
  - the grid has Code · Name · Category · Price · Stock · Origin tag · Catalog, with "Out of stock" at 0, "Suspended by admin" in Error and "Hidden" and "Not in catalog" in TextMuted;
  - [Add Product] is primary, with its note from `AddProductNote` set through `Theme.ShowDisabledReason`;
  - [Edit product] and a row double-click open the edit;
  - [Hide] or [Unhide] follows the selected row, and is disabled with its reason for an Admin-suspended row;
  - the empty text "You haven't added any products yet.", the status line, and the load-failure message.

  Verify by hand with the seeded Sellers: an Approved Brand with a Hidden and an Admin-suspended product, and a Pending, a Rejected and a Suspended Brand. Every label, note and button state must match the spec. Hide and unhide must update the row and the status line.
- [x] 2.5 Build `Forms/ProductEditForm` (960 × 680, AutoScroll):
  - a "Product" group and an "Origin" group in the three-column grid;
  - the category and Origin tag dropdowns;
  - the price `NumericUpDown` at 0–100,000 with 2 decimals and a thousands separator, and the stock at 0–10,000;
  - [Browse…] with a PNG and JPG filter and a preview, showing "Choose a PNG or JPG image." for a file that won't load;
  - `cboOriginTag.SelectedIndexChanged` shows the province row (85 entries A to Z) or the "Made in" row, hides the other, and shows `ProductRules.Meaning`;
  - the title "Add a product" or "Edit product", and the [Cancel] [Save product] footer with `AcceptButton` and `CancelButton`.

  `btnSave.Click` runs `ProductChecks.Check`, then `ProductService.Add` or `Edit` under the wait cursor, and maps each result as design.md §7 describes.

  Verify by hand every `product-management` scenario:
  - add a product, which shows "<name> added." and appears first with "In catalog";
  - each field error, with focus on the first;
  - the Philippines spellings refused;
  - the tag switches, with the country kept between the two import tags;
  - edit while Pending and edit an Admin-suspended product, with the flags unchanged;
  - the stale-stock message, after changing the stock in SSMS while the form is open, then saving again;
  - the brand-not-approved dialog, after setting the Brand to Pending in SSMS while the form is open.

  Check in SSMS that the new image has a relative path under `Images/products`.

## 3. Ratings and review data (spec: product-reviews)

- [x] 3.1 Write `Tests/Rules/ProductRatingsTests` first:
  - two buyers rating 4 and 5 give 4.5 and 2 buyers;
  - a buyer's newer review replaces their older one (2 then 5, plus another buyer's 4, gives 4.5 and 2 buyers);
  - the Delivery rating is ignored;
  - 4, 4 and 5 give 4.333… (shown as "4.3 ★ (3 buyers)" by `DisplayFormat.Rating`);
  - the same `CreatedAt` falls back to the higher `ReviewId`;
  - no reviews give a null average and 0 buyers;
  - `ByProduct` keeps products apart (no pooling);
  - `EarlierReviewIds` holds exactly the non-latest reviews.

  Then add `Rules/ProductRatings`, `ReviewFact` and `RatingSummary` (design.md §2). Verify the tests pass.
- [x] 3.2 Write `Tests/Data/ReviewRepositoryTests` first, inserting a buyer, a Completed order with items and reviews per test:
  - `ListFacts` returns each review's five fields;
  - `ListForProduct` returns only that product's reviews, newest first, with both ratings, the text, the date and the Seller reply, and no email or phone column.

  Then add `Data/ReviewRepository` (design.md §4). Verify the tests pass.

## 4. Catalog slice: search and filters (spec: product-catalog)

- [x] 4.1 Write `Tests/Rules/CatalogFilterTests` first:
  - `Default` is an empty search, no category or region, no tags, and ₱0 to ₱100,000;
  - `AdjustRange` raises the maximum when the minimum passes it, lowers the minimum when the maximum drops below it, and leaves a valid range alone;
  - `LikePattern("  Habi ")` is "%Habi%", and `%`, `_` and `[` come back as `[%]`, `[_]` and `[[]`.

  Then add `Rules/CatalogFilter` (design.md §3). Verify the tests pass.
- [x] 4.2 Extend `Tests/Data/ProductRepositoryTests` first with `Search`:
  - the 16-combination agreement test: exactly the products `ProductRules.IsListed` accepts are returned;
  - an Out of stock listed product is returned;
  - each filter alone (category, region on the Brand region not the Made-in place, each Origin tag, the inclusive price bounds);
  - Origin tags combine with OR and filter groups with AND;
  - the search matches the product name or the brand name, ignoring case and spaces, and treats "%" literally;
  - newest first;
  - the timing test: 100 listed products, and 20 `Search` calls with varied filters, each under 1 second.

  Scope each assertion to the test's own brand names or unique search text, so rows from other tests don't interfere. Then add `Search`. Verify the tests pass.
- [x] 4.3 Build `Forms/ProductCard` (ui-guidelines Section 9.1):
  - 280 × 400, with the image thumbnail at 248 × 186 loaded once, the name, price, brand, badge, Origin tag, `Theme.Rating` and "Out of stock";
  - "Image file not found" for a missing file;
  - `Bind(CatalogItem, RatingSummary)`, re-binding only when the row changed;
  - `Click` forwarded from every child, Enter and Space, the 2 px Primary focus and hover edge, and the AccessibleName and AccessibleRole.

  Verify with the next task.
- [x] 4.4 Build the catalog on `BuyerMainForm`, replacing `lblCatalogSoon` (ui-guidelines Section 9.2, US03-S1 and S2):
  - the filter panel with "All categories", "Any region" and the `RegionLabel` entries, the three Origin boxes, the price range and [Clear filters];
  - `txtSearch` focused on load with its placeholder, the result count, the status line, the card `FlowLayoutPanel` and the empty state with [Clear filters] as primary;
  - every Section 8 event calls `ApplyFilters()`, with the card cache, `AdjustRange` under `_adjusting`, [Clear filters] under `_resetting`, and the Debug `Stopwatch` line;
  - ratings from `ReviewRepository.ListFacts` and `ProductRatings.ByProduct`, loaded once on `Load`;
  - the refresh failure keeps the cards and shows "Couldn't refresh the catalog. Try again.".

  Verify by hand:
  - US-03 criteria 1, 2 and 3;
  - the unlisted products (seeded Hidden, Admin-suspended, and Pending, Rejected and Suspended brands) never appear in any search;
  - the price range adjusting itself, and [Clear filters] from both places;
  - focus staying in the search box while typing;
  - a seeded product's card rating matching its seeded reviews.

## 5. Product page and brand page (specs: product-catalog, product-reviews)

- [x] 5.1 Extend `Tests/Data/ProductRepositoryTests` and `BrandRepositoryTests` first:
  - `FindListed` returns the product with its Description, Materials and brand facts, and null for an Unlisted product;
  - `ListListedByBrand` returns only that brand's listed products, newest first;
  - `BrandRepository.FindById` returns the brand, or null for an unknown id.

  Then add the three methods and `ProductPage` (design.md §4). Verify the tests pass.
- [x] 5.2 Build `Forms/ProductDetailForm` (1100 × 680, US03-S3 without the change 4 parts):
  - the title is the product name;
  - the image at 360 × 270, then the name, price, category, `lnkBrand` with the badge, "Origin: " plus `OriginLine`, the materials, the description and `Theme.Stock`;
  - the average from `ProductRatings.Summarize`, then the review blocks newest first from `ReviewRepository.ListForProduct`, with "Earlier review" from `EarlierReviewIds` and an indented "Reply from <brand name>";
  - [Close] as `CancelButton`;
  - when `FindListed` returns null, "This product is no longer in the catalog." and closing with `Abort`, after which BuyerMainForm refreshes.

  Wire the card click in BuyerMainForm. Verify by hand:
  - a PH-Made and a PH-Designed seeded product's Origin lines;
  - an Out of stock product;
  - a seeded product with a reply;
  - closing returns to the same filters and scroll position;
  - a product hidden in SSMS after the catalog loaded shows the message and drops from the grid.
- [x] 5.3 Build `Forms/BrandStoryForm` (1100 × 680, US03-S4):
  - the title is the brand name;
  - the logo at 96, the name with the badge, `Theme.BasedIn`, the story wrapped at 640, and ProductCards from `ListListedByBrand`, or "This brand has no products in the catalog right now.";
  - a card click sets `SelectedProductId` and closes with `OK`, and [Close] closes with `Cancel`.

  In ProductDetailForm, `lnkBrand.LinkClicked` re-checks the brand with `FindById`. It shows "This brand is no longer in the catalog." when the brand isn't Approved, and otherwise opens the page and reloads itself when an id comes back.

  Verify by hand:
  - US03-S1→S3→S4, criterion-style: the story, region and badge, and only listed products;
  - a card on the brand page switches the product page to that product, two windows deep;
  - [Close] returns to the same product;
  - the brand set to Suspended in SSMS while the product page is open shows the dialog.

## 6. Manual checklist (US-01 criterion 2, US-03 and products)

- [x] 6.1 Rebuild the demo database (`sqlcmd -S localhost -E -C -i database/create-and-seed.sql`), run `dotnet build TatakPinoy.slnx` and `dotnet test TatakPinoy.slnx`, then walk these in the app at 125% scaling, noting each step ID's result in this task:
  - **US-01:**
    - US01-S3→S4, criterion 2: a seeded Pending Seller sees [Add Product] disabled with "Waiting for verification";
    - US01-S4 with a Rejected and a Suspended Seller;
    - US01-S6→X1: an Approved Seller has [Add Product] enabled.
  - **Products** (`product-management`):
    - add a product as an Approved Seller and find it in the Buyer catalog (log out, log in as a Buyer);
    - hide it, and it disappears from the catalog; unhide it, and it returns;
    - an Admin-suspended seeded product is locked.
  - **US-03** (`docs/flows/US-03-find-genuine-local-products.md`):
    - US03-S1→P1→S1, criterion 1;
    - US03-S1→P1, criterion 2;
    - US03-D1→S2, criterion 3;
    - US03-P1, unlisted products stay out;
    - US03-S1→S3→S4, brand story;
    - US03-S3, Out of stock;
    - the US03 edge cases: a trimmed search, the minimum above the maximum, every Origin box unticked, and a brand with no listed products.

    US03-S3→P2→X1 (Add to cart) is checked in change 4.
  - **Reviews on the product page** (`product-reviews`): newest first, "Earlier review", "Reply from <brand name>", and the card average equal to the page average.
  - **NFR-03:** add 30 temporary listed products to the demo database with a throwaway SQL script (not committed), so 100 are listed. Type and tick filters while watching the Debug `Stopwatch` output: each refresh must take under 1 second, with 400 ms the target.
  - **NFR-08 click budget:** the product page in 1 click, the brand page in 2, and ProductEditForm in 2.
  - **NFR-09:** nothing moves or pops up while browsing.
  - **UI at 125%:** every new window fits above the taskbar and nothing is clipped.

  Fix any failure before ticking. Rebuild the database afterwards so the demo data is clean.

  **Automated walk, 2026-11-30 (100% scaling, 1920 × 1080).** Database rebuilt, build passed with no warnings, 609 tests passed. A scratch harness (not committed) drove the real forms against the demo database. It set control values, called the forms' own event handlers, ran the modal forms inside their own message loops and closed TaskDialogs as Esc would. Images went through ProductEditForm's own `UseImage` path rather than the file dialog. 219 checks passed, none failed:
  - **US-01:** S3→S4 criterion 2 (Pending: [Add Product] disabled, "Waiting for verification"), S4 for Rejected and Suspended with their notes, S6→X1 (Approved: enabled, no note). Every seeded row's Catalog label and color matched the spec table.
  - **Products:** an Approved Seller added "Walk Inabel Throw" ("… added.", first row, TP- code, "In catalog", path under `Images/products/`) and a Buyer found it with the badge. Hide took it out of the catalog and Unhide brought it back, with both status lines. The Admin-suspended row read "Suspended by admin" in red, with [Hide] disabled and its note. Every field error with focus on the name, the five Philippines spellings refused, the unreadable "bag.png", the tag switch keeping the country, the edit while Pending and of the Admin-suspended product (flags kept), the stale stock (10 shown with the message, then saved), and the brand going Pending while the add form was open (dialog, nothing added, no file left, note shown).
  - **US-03:** S1→P1→S1 criterion 1 (only PH-Made from CAR brands, each card with the badge), S1→P1 criterion 2 ("habi" a letter at a time, count equal to cards, focus kept), D1→S2 criterion 3 (Disclosed Import + Caraga, then [Clear filters]), P1 unlisted products (Hidden, Admin-suspended, Suspended, Pending and Rejected brands never found by exact name), S1→S3→S4 (story, "Based in Benguet, Cordillera Administrative Region (CAR)", badge, listed cards only, a card switching the product page with one product page open, [Close] returning to it, the brand suspended meanwhile showing the dialog), S3 Out of stock, the trimmed search, the range adjusting both ways, every Origin box unticked, a brand with no listed products, a missing image file, and a failed refresh keeping the cards with the red line.
  - **Reviews:** newest first with both ratings and the date, "Earlier review" on the older of a buyer's two reviews, "Reply from Habi Co.", no edit or delete control, and the card average equal to the page average.
  - **NFR-03:** 47 temporary products made 100 listed. Sixteen refreshes (typing, ticking, picking, the price and clearing) took 2 to 352 ms each, under the 400 ms target. The database was rebuilt from the seed afterwards.
  - **NFR-08:** the product page is 1 click (a card), the brand page 2 (card, brand link), ProductEditForm 2 (Products tab, [Add Product] or [Edit product]).
  - **NFR-09:** no timer, animation or pop-up in the new forms. Stock reads "12 in stock" or "Out of stock".
  - **Screens:** the Products tab (Approved, Pending, Admin-suspended row selected), ProductEditForm (every error, the Origin group, prefilled), the catalog (maximized, 1280 × 720 with 3 cards per row, empty state), the product page (reviews, Out of stock) and the brand page were drawn and checked. Nothing was clipped.

  **At 125%, 2026-11-30 (DPI 120, 1920 × 1080, working area 1920 × 1020).** The user set the display to 125%. The whole walk above ran again on a rebuilt database: 233 checks passed. Two failed, both on the card width (next list). Three more checks then passed:
  - **Window fit:** every new window fits the working area. The Products tab was checked at its 1280 × 720 minimum (1250 × 607). ProductEditForm is 1252 × 967, ProductDetailForm and BrandStoryForm 1432 × 967. The catalog was checked maximized and at its minimum size.
  - **Clipping:** the renders of every screen and state were checked again. Nothing was clipped.
  - **Real input:** [Browse…] through the real Open-file dialog, with the path typed and Enter pressed, accepted a PNG with its preview and refused the fake "bag.png" with "Choose a PNG or JPG image.", leaving the field unchanged. Real Enter and Space keystrokes on a focused card opened the product page.

  **Finding for the UI review (step 6), not a 6.1 failure:** the maximized catalog shows 3 cards per row at 125%, not the 4 that ui-guidelines Section 9.1 expects. Font autoscaling makes widths about 1.29× rather than 1.25×, so the card is 360 px wide (288 logical, not 280). Four cards with their margins need 1520 px, and the grid has 1452. At an exact 1.25× the guideline's numbers leave only 3 px spare.

  The database was rebuilt from the seed afterwards.

## Workflow follow-up

- After group 6, `docs/workflow.md` steps 6 to 8 follow: UI review of the new forms against `docs/ui-guidelines.md` Section 16, code review with `main` as the fixed point, and any manual-checklist fixes.
- Then archive with `/openspec-archive-change add-products-and-catalog`, tick change 3 in `docs/workflow.md`, and ask before merging into main.
