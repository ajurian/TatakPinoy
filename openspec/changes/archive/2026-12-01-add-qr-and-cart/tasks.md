# Tasks

Rule classes and the repository are built test-first (`mattpocock-skills:tdd`): one failing test, then one passing change. Each task names the test class or seam it targets, and in each slice the forms come last, after the logic beneath them passes. Forms follow `docs/ui-guidelines.md`, and their text comes from the specs and from `docs/flows/US-06-check-a-products-origin.md`, `US-04-check-out.md` (E1 to P1) and `US-03-find-genuine-local-products.md` (S3, P2, X1). Forms take every message from `InputChecks` constants and every display format from `DisplayFormat`, through `Theme`.

## 1. Origin card slice: format, QR and code check (spec: origin-card)

- [x] 1.1 Add `QRCoder` 1.9.0 to `TatakPinoy/TatakPinoy.csproj`, the same version as the seed generator. Verify that `dotnet build TatakPinoy.slnx` passes and that `dotnet run --project TatakPinoy.SeedGenerator -- qr-test` still runs.
- [x] 1.2 Write `Tests/Rules/OriginCardFormatterTests` first:
  - `Format` gives the exact Section 5 example for TP-000123, Habi Co., Approved, PH-Made, Benguet, CAR and 2026-12-03, with the lines joined by `\n`;
  - the PH-Designed line "Origin: PH-Designed — Made in Vietnam" and the Disclosed Import line "Origin: Disclosed Import — Made in China";
  - the Brand line for Pending, Rejected and Suspended ("Brand: Habi Co. — Suspended");
  - the date under a `de-DE` and an `ar-SA` culture is still "2026-12-03";
  - `NotFound("TP-000999")` is "No product has the code TP-000999.".

  Then add `Rules/OriginCardFormatter` and `OriginCardFacts`, reusing `ProductRules.OriginLine` (design.md §1). Verify the tests pass.
- [x] 1.3 Write `Tests/Rules/OriginCardQrTests` first:
  - `Draw` returns bytes that start with the PNG signature;
  - `SidePixels` is at least the requested minimum, both for 240 and for 300;
  - the same text drawn twice gives the same bytes;
  - the bytes equal QRCoder's own output with ADR-0007's settings (ECC M, `forceUtf8: true`, `utf8BOM: false`, `eciMode: Default`) at the same pixels per module, which guards the settings against drift;
  - a card with a 100-character brand name and a 60-character Made in still draws.

  Then add `Rules/OriginCardQr` and `QrPng` (design.md §2). Verify the tests pass.
- [x] 1.4 Add the origin texts to a new `Rules/InputChecks.OriginCard.cs`: `EnterProductCode`, `CodeCheckFailed`, `QrUnavailable`, `QrCaption`, `CodeNotFoundHelp` and `OriginCardTodayNote`. Write their exact-text tests first in `Tests/Rules/InputChecksTests`, each matching the `origin-card` spec, and verify they pass.
- [x] 1.5 Extend `Tests/Data/ProductRepositoryTests` first:
  - `FindOriginCard` returns the facts for an exact code;
  - it ignores case ("tp-…") but not padding or the short form ("TP-123" returns null);
  - it finds a Hidden product, an Admin-suspended product and products of Pending, Rejected and Suspended brands, each with its real Brand status and region code;
  - an unknown code returns null;
  - `FindListed`'s `ProductPage` now carries `BrandRegion`.

  Then add `FindOriginCard` and the `BrandRegion` field (design.md §3, §4). Verify the tests pass.
- [x] 1.6 Build the QR panel on `Forms/ProductDetailForm` under the image (design.md §3, ui-guidelines Section 9.3, US06-S1):
  - `picQr` at 240 logical with `CenterImage`, drawn by `OriginCardQr.Draw(card, LogicalToDeviceUnits(240))` on every `ShowProduct`, with its AccessibleName;
  - "QR unavailable" when drawing throws;
  - the Product code in `Theme.CodeLarge`, and the caption;
  - [Show card text] / [Hide card text] toggling the `Theme.Mono` card label;
  - the bitmap disposed on product switch and on close.

  Verify by hand:
  - a seeded PH-Made and a PH-Designed product show the code and the right card text;
  - switching products from the brand page redraws the QR;
  - forcing a throw temporarily (not committed) shows "QR unavailable" while [Show card text] still works;
  - an Android phone's stock camera scans the on-screen QR and shows the seven lines with "—".
- [x] 1.7 Build the "Check a product code" group on `Forms/LoginForm` and `Forms/OriginCardDialog` (design.md §5, US06-S2 to O2):
  - the GroupBox with its intro line, `txtCode` (MaxLength 20, placeholder "TP-000123"), [Check] and the error label;
  - Enter in `txtCode` runs the check, and `TextChanged` clears the error;
  - a blank code shows the error beside the box;
  - a found code opens `OriginCardDialog` with today's card and the note;
  - an unknown code opens the TaskDialog with `NotFound` and the help line, then selects the code;
  - a SQL failure shows "Couldn't check the code. Try again.";
  - `ClearForm` clears the box.

  Verify by hand every `origin-card` scenario on LoginForm:
  - a listed product's code, in lower case with spaces;
  - a Hidden product, and products of a Suspended and a Pending brand;
  - "TP-000999" and "TP-123";
  - the empty box;
  - Enter in the box;
  - the email typed before the check is kept;
  - the database stopped (`net stop MSSQLSERVER` or a wrong connection string in a scratch copy of `appsettings.json`, not committed).
- [x] 1.8 Update the docs for this slice:
  - ADR-0006: a 2026-12-01 note on `OriginCardQr` in Rules, `FindOriginCard` skipping the listed filter and `ProductPage.BrandRegion`, plus the change 4 build-order row;
  - the US-06 flow's build notes, naming `OriginCardQr.Draw` as ADR-0007's settings.

  Verify with `git diff docs/`.

## 2. Cart rules and data (spec: shopping-cart)

- [x] 2.1 Write `Tests/Rules/CartRulesTests` first:
  - `AddLimitFor`: (12, 0) → max 12 with no note; (12, 10) → max 2; (12, 12) → max 0 with "All 12 are already in your cart"; (0, 0) → max 0 with no note;
  - `Addable` caps at stock minus the cart quantity and never goes below 0;
  - `CheckQuantity`: null, 0 and −1 give "Quantity must be at least 1. Use Remove to take it out.", 4 against 3 in stock gives "Only 3 left of <name>.", and 3 against 3 passes;
  - `StateOf` for an Unlisted line (even with stock), stock 0, quantity above stock, and Ok;
  - `LineTotal` is null for an Unavailable line and otherwise the unit price times the quantity;
  - `StockMark` gives "Only 3 left", "Out of stock" or null;
  - `Summarize`:
    - orders brands by their first line, keeping the added order within a brand;
    - `ItemsTotal` leaves out Unavailable lines (2 × ₱1,200.00 + 1 × ₱80.00 = ₱2,480.00);
    - `ItemCount` sums every quantity;
    - `BlockedNote` gives each spec sentence alone and all three together in the fixed order, with names in cart order ("Remove unavailable items to check out: Inabel Throw, Abaca Tote."), and null when nothing is blocked.

  Then add `Rules/CartRules`, `CartLine` (ADR-0006's fields plus `CartItemId` and `Stock`), `CartLineState`, `AddLimit` and `CartSummary`, and the cart texts in a new `Rules/InputChecks.Cart.cs` with exact-text tests (design.md §7). Verify the tests pass.
- [x] 2.2 Write `Tests/Data/CartItemRepositoryTests` first, in the "Database" collection, with a fresh Buyer, Seller, Brand and products per test:
  - `Add` inserts a line;
  - adding the same product again raises that one line;
  - `Add` above the stock left stores only up to the stock and returns `Added` with the real quantity, the new cart total and the stock;
  - `Add` when the cart holds all the stock returns `NoneLeft` and writes nothing;
  - `Add` for a Hidden, an Admin-suspended or a non-Approved brand's product returns `Unlisted` and writes nothing;
  - `ListForBuyer` returns only that Buyer's lines in `CartItemId` order, with the current price, the current stock, the region code and `IsListed` matching `ProductRules.IsListed` for a listed, a Hidden and a Suspended-brand line;
  - `QuantityOf` and `CountFor`;
  - `SetQuantity`: `Saved` within stock; `Short` with the fresh stock when above it, changing nothing; `Unavailable` for an Unlisted line; `Gone` for a removed line or another Buyer's line;
  - `Remove` deletes the Buyer's own line, and returns false for another Buyer's line, leaving it.

  Then add `Data/CartItemRepository` with `CartAddResult` and `CartChangeResult` (design.md §6). Verify the tests pass.
- [x] 2.3 Update ADR-0006's 2026-12-01 note with `CartRules`, the two new `CartLine` fields, `CartItemRepository`, and why there is no unique key on CartItems. Verify with `git diff docs/adr/`.

## 3. Add to cart and the header count (spec: shopping-cart)

- [x] 3.1 Add `MainForm.AddHeaderButton(Button)`, which styles the button and inserts it left of [Log out] (design.md §9). On BuyerMainForm add `btnCart` ("Cart (n)", AccessibleName "Cart, n items") and `RefreshCartCount()` from `CartItemRepository.CountFor`, run on `Load`. Verify by hand: each seeded Buyer's count equals the sum of their `cart_items.csv` quantities, the button sits between the name and [Log out], and Narrator reads "Cart, 3 items".
- [x] 3.2 Add Add to cart to `Forms/ProductDetailForm` (design.md §8, US03-S3, P2):
  - the constructor takes the Buyer, and BuyerMainForm passes it;
  - `numQty`, [Add to cart] (`AcceptButton`), the disabled note and the status line sit under the stock line;
  - `AddLimitFor` is applied on every `ShowProduct`;
  - the click maps each `CartAddResult` and a `SqlException`;
  - `CartChanged` is raised after an add, and BuyerMainForm refreshes the count on it and after the page closes.

  Verify by hand every Add to cart scenario in `shopping-cart`:
  - add 2 of a product with 12 in stock;
  - add again, and the cart holds one line;
  - the cap after 10 in the cart;
  - "All 12 are already in your cart";
  - an Out of stock product;
  - the stock lowered in SSMS while the page is open;
  - the product hidden in SSMS while the page is open;
  - the header updating while the page stays open.

## 4. CartForm (spec: shopping-cart)

- [x] 4.1 Build `Forms/CartForm` (960 × 600, sizable, title "Your cart", design.md §9):
  - `dgvCart` with Product · Brand · Unit price · Quantity · Note · Line total, rows from `CartRules.Summarize`, Unavailable rows styled with read-only "Unavailable" and "—", and the Note column in red;
  - the quantity error line, "Items: …", "Shipping: calculated at checkout", the red blocked note and the status line;
  - [Remove] and [Continue shopping] (`CancelButton`);
  - the empty state with [Browse products];
  - `CellValidating` with `CheckQuantity` and `CancelEdit`, `CellValueChanged` with `SetQuantity`, and the deferred reload with the selection kept by `CartItemId`;
  - the load and update failure messages.

  Wire `btnCart.Click` in BuyerMainForm to open it and refresh the count afterwards. Verify by hand every `shopping-cart` cart scenario:
  - lines grouped by brand;
  - the totals;
  - a valid edit with live totals and header count;
  - 5 against 3 in stock (US-04 criterion 3);
  - the stock lowered in SSMS while the cart is open, then an edit;
  - 0, blank and "two";
  - [Remove], down to the empty state, and [Browse products];
  - a line whose brand is set to Suspended in SSMS, and a hidden product, showing "Unavailable";
  - an over-stock and a sold-out line with their marks;
  - the note's three sentences and the note clearing;
  - [Continue shopping] keeping the catalog's filters and scroll;
  - typing a quantity then clicking [Remove], pressing Esc, or closing the window.
- [x] 4.2 Update `docs/flows/US-04-check-out.md`:
  - a note that [Checkout] and the "Checkout disabled" part of US04-S4 land in change 5;
  - the Note column in US04-S2's sketch;
  - the "Remove items that are out of stock: …" sentence in US04-S4.

  Verify with `git diff docs/flows/`.

## 5. Manual checklist (US-06, US-04 criterion 3, US-03 Add to cart)

- [x] 5.1 Rebuild the demo database (`sqlcmd -S localhost -E -C -i database/create-and-seed.sql`), run `dotnet build TatakPinoy.slnx` and `dotnet test TatakPinoy.slnx`, then walk these in the app at 125% scaling, noting each step ID's result in this task:
  - **US-06** (`docs/flows/US-06-check-a-products-origin.md`):
    - US06-E1→P1→S1→M1→X1, criterion 1: scan the product page's QR from the screen with an Android phone's stock camera. The phone must show the brand, "Verified Filipino-Owned", "Status as of" today, the Origin tag with where it was made, the Brand region, and every "—" intact. If an iPhone can be borrowed, scan it too and record both results in ADR-0007's table;
    - US06-S2→O1→X2, criterion 2: the same code on LoginForm, not logged in, shows the same card with today's date;
    - US06-D2→O2 unknown code, US06-D1 empty box, US06-O1 Suspended brand's card, US06-S1 [Show card text];
    - the US06 edge cases: lower case, "TP-123", a Hidden product, a re-verification Pending brand.
  - **US-03** (`docs/flows/US-03-find-genuine-local-products.md`): US03-S3→P2→X1 Add to cart, and US03-S3 with the cart holding all the stock.
  - **US-04** (`docs/flows/US-04-check-out.md`):
    - US04-E1→D1→S1, the empty cart;
    - US04-S2, the totals and grouping;
    - US04-D2→S3, criterion 3: 5 against 3 in stock;
    - US04-D3→S4: an Unavailable line and an over-stock line with the note;
    - US04-P1: Remove and live totals.
  - **NFR-08 click budget:** the QR in 1 click (a card), CartForm in 1 ([Cart (n)]), and the Origin card dialog in 1 from LoginForm.
  - **NFR-09:** "Only N left" appears only in the cart, and nothing moves or pops up.
  - **UI at 125%:** every new window and the taller product page fit above the taskbar, nothing is clipped, and the QR is sharp, not stretched.

  Fix any failure before ticking. Rebuild the database afterwards so the demo data is clean.

  **Results (2026-12-01, 125% / 120 DPI, demo database rebuilt before each section and after the run).** An automated end-to-end script drove the real forms (clicks, Enter and Esc as real key messages, SQL changes in place of SSMS, dialogs read through UI Automation): 70 checks passed, 0 failed, no unhandled exceptions. The developer also walked part of the list by hand with no failures.
  - **US-06:** E1→P1→S1: the product-page QR, decoded both from the picture and from a screen capture at 125%, holds the exact seven-line card, UTF-8 with no byte-order mark and both "—" intact; 345 px, whole pixels per module, not stretched; code in CodeLarge; AccessibleName "QR origin card for TP-000003". S1 [Show card text] shows the same 7 unwrapped lines in view and hides them again. S2→O1→X2: " tp-000003 " opens the card with today's date. O1 for a Hidden product (TP-000015), a Suspended brand (TP-000066 "— Suspended") and a Pending brand (TP-000056 "— Pending verification"). D2→O2: "TP-000999" and "TP-3" give the not-found dialog with the help line, and the code is kept and selected. D1: empty box shows the error beside it, no dialog, cleared by typing. Enter in the box runs the check without a login attempt; a typed email is kept. Switching products from the brand page redraws the QR. PH-Designed card reads "Made in Vietnam".
  - **Not covered by the script:** the scan with a phone's stock camera. The QR decodes in a standard decoder, so the encoding is right, but ADR-0007's phone table (iPhone row) stays an open item.
  - **US-03:** S3→P2→X1: adding 2 of a 12-stock product shows the green line, the header goes to [Cart (5)] with the page open, the cap drops to 10; adding the rest disables [Add to cart] with "All 12 are already in your cart" and stores one line of 12. Stock 0: "Out of stock", both controls disabled. Stock lowered while open: adds only what is left ("Added 1 × …") and disables with "All 2 are already in your cart". Hidden while open: "This product is no longer in the catalog.", nothing added, page closes, product gone from the catalog.
  - **US-04:** E1→D1→S1 empty cart with only [Browse products]; Esc closes it. S2 grouping by brand, "Items:" without the Unavailable line, "Shipping: calculated at checkout". D2→S3 criterion 3: 5 against 3 in stock is refused with the cell restored, the row error icon and "Only 3 left of Sampaguita Body Mist."; 0, blank and "two" refused, nothing saved. D3→S4: Unavailable (brand suspended after adding), "Only 3 left" and "Out of stock" marks in red, the note's three sentences in order, clearing as lines are fixed. P1: valid edit and [Remove] update totals and the header live. Another Buyer sees only their own lines. [Continue shopping] keeps the catalog's filter, results and scroll.
  - **Editing quirks:** type then [Remove] removes the line; type then ✕ closes without error (edit discarded); type then Esc failed at first (the cart closed and saved the typed value). Fixed in `CartForm.ProcessDialogKey`, then passed.
  - **NFR-08:** product page, cart and Origin card dialog are each 1 click. **NFR-09:** "Only N left" appears only in the cart. **Fit at 125%:** every new window fits 1920 × 1020. **DB down** (failing connection): "Couldn't check the code.", "Couldn't add to your cart.", "Couldn't update your cart." and "Couldn't load your cart." each show in red, with entries kept. [Cart (n)]'s accessible name is "Cart, 3 items" (Narrator's source); the voice itself was not listened to.

## Workflow follow-up

- After group 5, `docs/workflow.md` steps 6 to 8 follow: UI review of the QR panel, the LoginForm group, `OriginCardDialog` and CartForm against `docs/ui-guidelines.md` Section 16, code review with `main` as the fixed point, and any manual-checklist fixes.
- Then archive with `/openspec-archive-change add-qr-and-cart`, tick change 4 in `docs/workflow.md`, and ask before merging into main.
