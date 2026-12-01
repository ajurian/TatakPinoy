# Design

## Context

Changes 1 to 3 left these in place:

- the `CartItems` table (`CartItemId`, `BuyerUserId`, `ProductId`, `Quantity` with `CHECK (Quantity >= 1)`) and the `CartItem` model. Nine seeded cart rows for four Buyers, with no Buyer holding two rows for the same product. There is no unique key on (Buyer, product).
- `Products.ProductCode`, computed and persisted, and `Brands.Region`, which holds the region code ("CAR").
- `ProductRepository.ListedCondition`, the one SQL definition of a listed product, and its pure mirror `ProductRules.IsListed`. Change 3 said changes 4 and 5 select it as `CASE WHEN {ListedCondition} THEN 1 ELSE 0 END AS IsListed`.
- `ProductRules.OriginLine(tag, madeIn)`, which gives "PH-Made — Benguet" and "PH-Designed — Made in Vietnam". ADR-0006 says `OriginCardFormatter` reuses it.
- ProductDetailForm (1100 × 680), with the image at 360 × 270 at the top left and the facts to its right, inside the scrolling `pnlContent`. The `FindListed` → `ProductPage` read gives it the `CatalogItem` plus Description and Materials.
- `MainForm`'s header, a right-to-left `FlowLayoutPanel` holding [Log out] and the user's name, which are private. BuyerMainForm hosts the catalog.
- LoginForm, with the Enter-key pattern on `txtPassword` (`PreviewKeyDown` sets `IsInputKey`, and `KeyDown` suppresses the key).
- `Theme` (`Mono`, `CodeLarge`, `UnavailableRow`, `StyleGrid`, `ShowStatus`, `ShowDisabledReason`, `ShowFieldError`), `InputChecks` as a partial class of message constants, and `DisplayFormat`.
- `QRCoder` 1.9.0 in the seed generator only. ADR-0007 fixes the settings: ECC level M, `forceUtf8: true`, `utf8BOM: false`, `eciMode: Default`.
- ADR-0006's planned interfaces for `OriginCardFormatter` and `CartLine` (`CheckoutQuote` comes in change 5).

The US-06 flow fixes every origin-card screen and text. US-04 (E1 to P1) fixes the cart, and US-03 (S3, P2, X1) fixes Add to cart. `docs/ui-guidelines.md` Sections 7.1, 8, 9.3, 11 and 15 fix the header buttons, the cart grid, the QR panel, the disabled notes and status lines, and CartForm. The specs `origin-card` and `shopping-cart` fix the texts the flows leave open. The user decided two scope points for this change (2026-12-01): [Checkout] and its enable rule come in change 5, and so does [My Orders]. Change 4 adds neither.

## Goals / Non-Goals

**Goals:**

- Each Section 5 rule this change touches lives in one tested place:
  - the card format, as a pure formatter;
  - the QR encoding settings, in one class that change 7 reuses;
  - the cart's limits, line states, totals and blocked note, as a pure class;
  - the stock cap on add and on a quantity change, enforced again in SQL with fresh stock.
- Forms only read controls, call a rule class or repository, and show the result.
- The cart reads its lines in a shape change 5's `CheckoutQuote` and `CheckoutService` can take unchanged.

**Non-Goals:**

- [Checkout], CheckoutForm, `CheckoutQuote`, [My Orders] (change 5) and saving the QR as a PNG (FR-33, change 7).
- A product-status line on the card for Admin-suspended products. The SRS format stays fixed (US-06 open question).
- A unique key on `CartItems (BuyerUserId, ProductId)` (§6).
- Recovering from a duplicate cart row. None can be created through the app, and the seed has none.

## Decisions

### 1. `OriginCardFormatter`: the card as a pure function (ADR-0006)

```csharp
public sealed record OriginCardFacts(string ProductCode, string BrandName, BrandStatus BrandStatus,
                                     OriginTag OriginTag, string MadeIn, string BrandRegion);

public static class OriginCardFormatter
{
    public static string Format(OriginCardFacts facts, DateOnly statusAsOf);
    public static string NotFound(string enteredCode);    // "No product has the code TP-000999."
    public static string StatusText(BrandStatus status);  // "Verified Filipino-Owned", "Pending verification", …
}
```

- **Hides:**
  - the seven fixed lines joined with `\n`;
  - "Origin: " + `ProductRules.OriginLine`, so the product page's Origin line and the card can't drift;
  - the Brand-line status text;
  - `statusAsOf.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)`.
- `BrandRegion` is the code (`Brands.Region`), which is what the card shows ("Brand region: CAR").
- **Display:** the product page and `OriginCardDialog` show the text in a `Label` with `Theme.Mono`. A `Label` breaks lines on `\n`, so nothing is replaced (ADR-0006 display caveat). `UseMnemonic = false`, so a brand like "Santos & Sons" keeps its "&".
- **Rejected: a template string with placeholders.** The status text and the origin line each have branches, so a template would still need code. The pure method is the simplest thing that tests can pin to the exact Section 5 string.

### 2. `OriginCardQr`: the PNG with ADR-0007's settings, in `Rules`

```csharp
public sealed record QrPng(byte[] Png, int SidePixels);

public static class OriginCardQr
{
    public static QrPng Draw(string cardText, int minSidePixels);
}
```

- **Hides:** `QRCodeGenerator.CreateQrCode(text, ECCLevel.M, forceUtf8: true, utf8BOM: false, eciMode: EciMode.Default)` and `PngByteQRCode.GetGraphic(pixelsPerModule)`, black on white with QRCoder's 4-module quiet zone. It also hides the module arithmetic from ui-guidelines Section 9.3: pixels per module = ⌈`minSidePixels` ÷ (modules + 8)⌉, so the image is at least `minSidePixels` wide and every module is a whole number of pixels.
- **Why `Rules`:** it references neither WinForms nor SQL (QRCoder is a plain library), it holds a decision (ADR-0007) that change 7 must repeat exactly for FR-33, and it gets a unit test. ADR-0006's note records it as a Rules class that isn't a Section 5 rule.
- **The form's side:** ProductDetailForm calls `Draw(card, LogicalToDeviceUnits(240))`, turns the bytes into a `Bitmap` (copied out of the `MemoryStream`, so the stream can close), and shows it with `SizeMode = CenterImage`, never stretched. Any exception from `Draw` or the bitmap shows "QR unavailable" in the QR slot (spec: a QR failure leaves the card text available).
- **Package:** `QRCoder` 1.9.0 is added to `TatakPinoy.csproj`. The seed generator keeps its own reference at the same version.
- **Rejected: a WinForms `QRCode` renderer (`QRCoder`'s `QRCode.GetGraphic` returning a `Bitmap`).** It ties the class to `System.Drawing` and to WinForms-only rendering. PNG bytes serve both the picture box and change 7's file save.

### 3. The card on the product page comes from the page's own read

- `ProductPage` gains `string BrandRegion`. `FindListed` already joins `Brands b` and adds `b.Region` to its select.
- A listed product's brand is Approved by definition (`ListedCondition`), so the page builds `OriginCardFacts(item.ProductCode, item.BrandName, BrandStatus.Approved, item.OriginTag, item.MadeIn, page.BrandRegion)` with no second query. `statusAsOf` is `DateOnly.FromDateTime(DateTime.Today)` each time `ShowProduct` runs, so a card switched in from the brand page is redrawn.
- **QR panel layout** (ui-guidelines Section 9.3, US06-S1): under `pnlImage` in the left column, a top-down panel holds:
  - `picQr`, 240 × 240 logical, with AccessibleName "QR origin card for TP-000123";
  - `lblQrUnavailable`, which overlays `picQr` and is hidden unless the QR failed;
  - `lblCode` in `Theme.CodeLarge`;
  - the caption in `Theme.Small`, TextMuted;
  - `lnkShowCard`, which reads "Show card text" or "Hide card text";
  - `lblCardText` in `Theme.Mono`, hidden until the link is clicked.
  
  `pnlContent` already scrolls, so the taller left column needs no window change.

### 4. `ProductRepository.FindOriginCard`: the lookup without the listed filter

```csharp
public OriginCardFacts? FindOriginCard(string productCode);
```

- `SELECT p.ProductCode, b.BrandName, b.Status, p.OriginTag, p.MadeIn, b.Region FROM Products p JOIN Brands b ON b.BrandId = p.BrandId WHERE p.ProductCode = @code`, with **no** `ListedCondition` (US06-P2). `@code` is an `NVARCHAR` parameter. The database's default CI collation makes "tp-000123" match.
- LoginForm passes `txtCode.Text.Trim()`. Nothing else is normalized: "TP-123" and "123" are not found (ADR-0006). The blank check happens before the call, with `InputChecks.EnterProductCode` beside the box.
- It lives in `ProductRepository`, because it reads Products (one repository per table). Joining Brands for display follows `Search`'s precedent.

### 5. LoginForm's "Check a product code" group and `OriginCardDialog`

- **Group:** a `GroupBox` "Check a product code" under the login group. It holds the intro line, `txtCode` (`MaxLength = 20`, `PlaceholderText = "TP-000123"`), `btnCheckCode` ([Check], secondary style) and `lblCodeError` beside the box. Enter in `txtCode` uses the `txtPassword` pattern (`PreviewKeyDown` sets `IsInputKey`, `KeyDown` runs the check). `txtCode.TextChanged` clears the error. `ClearForm` on logout also clears the box.
- **Check:**
  1. Blank → `ShowFieldError(lblCodeError, txtCode, EnterProductCode)`.
  2. Otherwise call `FindOriginCard` under the wait cursor, with `btnCheckCode` disabled.
  3. A `SqlException` → `ShowFieldError(..., CodeCheckFailed)`.
  4. Found → `OriginCardDialog`.
  5. Not found → a `TaskDialog` with the caption "Origin card", the Heading `OriginCardFormatter.NotFound(code)`, the Text "Check the code printed under the QR. It starts with TP- and has 6 digits." and [Close]. Afterwards `txtCode.SelectAll()` and focus.
- **`OriginCardDialog`:** a small fixed dialog (`FormBorderStyle.FixedDialog`, centered on the parent). It has the title "Origin card" in `Theme.Title`, the card in a `Theme.Mono` label, the note "This is the status today. A printed card shows the status on its 'Status as of' date." in Small TextMuted, and [Close] as both `AcceptButton` and `CancelButton`. It takes the card text in its constructor and touches nothing on LoginForm.
- **Rejected: a `TaskDialog` for the found card.** A TaskDialog can't use a monospace font, and the card's alignment and the "0/O" distinction need `Theme.Mono` (ui-guidelines Section 5).

### 6. `CartItemRepository`: one class for `CartItems`, with the stock cap in SQL

```csharp
public sealed class CartItemRepository(string connectionString)
{
    public IReadOnlyList<CartLine> ListForBuyer(int buyerUserId);           // in CartItemId order
    public int QuantityOf(int buyerUserId, int productId);                 // 0 when no line
    public int CountFor(int buyerUserId);                                   // sum of quantities
    public CartAddResult Add(int buyerUserId, int productId, int quantity);
    public CartChangeResult SetQuantity(int buyerUserId, int cartItemId, int quantity);
    public bool Remove(int buyerUserId, int cartItemId);                    // false when already gone
}

public abstract record CartAddResult
{
    public sealed record Added(int Quantity, int InCart, int Stock) : CartAddResult;
    public sealed record NoneLeft(int InCart, int Stock) : CartAddResult;
    public sealed record Unlisted : CartAddResult;
}

public abstract record CartChangeResult
{
    public sealed record Saved : CartChangeResult;
    public sealed record Short(int Left) : CartChangeResult;
    public sealed record Unavailable : CartChangeResult;
    public sealed record Gone : CartChangeResult;
}
```

- **`ListForBuyer`** joins `CartItems c`, `Products p` and `Brands b`, `WHERE c.BuyerUserId = @buyer ORDER BY c.CartItemId`. It selects the current price, the current stock, `b.Region` and `CASE WHEN {ProductRepository.ListedCondition} THEN 1 ELSE 0 END AS IsListed`. Grouping by brand is `CartRules`' job (§7). No buyer's email or phone is involved.
- **`Add`** runs in one `SqlTransaction`:
  1. read the product's stock and listed flag;
  2. read this Buyer's line for the product `WITH (UPDLOCK, HOLDLOCK)`;
  3. compute `CartRules.Addable(requested, stock, inCart)`;
  4. return `Unlisted` or `NoneLeft` (no write), or update the line's quantity or insert a new one, then commit and return `Added`.
  
  The fresh stock comes back in the result, so the product page can refresh its stock line and cap without another query. One line per product is kept by this code, not by a constraint.
- **`SetQuantity`** is one guarded statement: `UPDATE c SET Quantity = @q FROM CartItems c JOIN Products p … JOIN Brands b … WHERE c.CartItemId = @id AND c.BuyerUserId = @buyer AND p.Stock >= @q AND {ListedCondition}`. If no row changes, it reads the line again to tell `Gone`, `Unavailable` or `Short(stock)`. The form has already checked against the stock it loaded, so this is the backstop the spec asks for ("the stock in the database at the moment of saving").
- **`Remove`** is `DELETE … WHERE CartItemId = @id AND BuyerUserId = @buyer`, so one Buyer can never touch another's cart.
- **Rejected: a unique constraint on `(BuyerUserId, ProductId)`.** It would make "one line per product" literal. But it changes `schema.sql`, so `create-and-seed.sql` must be regenerated and both databases rebuilt, as change 3 weighed for the view. The app writes cart rows only through `Add`, and its transaction already prevents duplicates on a single PC.
- **Rejected: a `CartService`.** `Add` writes one table and reads Products in the same transaction, which a repository may do (as `ProductRepository.Insert` checks Brands). The cap arithmetic stays in `CartRules`.

### 7. `CartRules` and `CartLine`: the cart's rules as pure functions

```csharp
// ADR-0006's CartLine, plus CartItemId and Stock for the cart (change 5's CheckoutQuote ignores both)
public sealed record CartLine(int CartItemId, int ProductId, string ProductName, int BrandId, string BrandName,
                              string BrandRegion, decimal UnitPrice, int Quantity, int Stock, bool IsListed);

public enum CartLineState { Ok, Unavailable, OutOfStock, OverStock }
public sealed record AddLimit(int Max, string? Note);   // Max 0 disables Add; Note only when the cart holds all the stock
public sealed record CartSummary(IReadOnlyList<CartLine> Lines, decimal ItemsTotal, int ItemCount, string? BlockedNote);

public static class CartRules
{
    public static AddLimit AddLimitFor(int stock, int inCart);
    public static int Addable(int requested, int stock, int inCart);         // min(requested, stock − inCart), ≥ 0
    public static string? CheckQuantity(int? quantity, int stock, string productName);
    public static CartLineState StateOf(CartLine line);
    public static decimal? LineTotal(CartLine line);                         // null when Unavailable
    public static string? StockMark(CartLine line);                          // "Only 3 left", "Out of stock" or null
    public static CartSummary Summarize(IReadOnlyList<CartLine> linesInAddedOrder);
}
```

- **States:** `Unavailable` when `!IsListed`, whatever the stock. Otherwise `OutOfStock` when the stock is 0, `OverStock` when the quantity is above the stock, and `Ok`.
- **`Summarize`:**
  - it orders lines by brand, in the order each brand's first line appears, keeping the added order within a brand. Change 5's `CheckoutQuote` groups the same way;
  - `ItemsTotal` is the sum of `LineTotal` over the non-Unavailable lines;
  - `ItemCount` is the sum of every line's quantity, for the header;
  - `BlockedNote` is the spec's sentences in their fixed order, joined by a space, or null.
- **Messages:** a new `InputChecks.Cart.cs` part of the partial `InputChecks` holds every cart text as a constant or a small method: `QuantityAtLeastOne`, `OnlyLeftOf(stock, name)`, `AddedToCart(qty, name)`, `AllInCart(stock)`, `AddToCartFailed`, `CartLoadFailed`, `CartUpdateFailed`, `CartEmpty`, `ShippingAtCheckout`, `RemoveUnavailable(names)`, `RemoveOutOfStock(names)` and `LowerQuantity(lines)`. The origin texts go in `InputChecks.OriginCard.cs`: `EnterProductCode`, `CodeCheckFailed`, `QrUnavailable`, `QrCaption`, `CodeNotFoundHelp` and `OriginCardTodayNote`. Tests assert each one against the spec's exact text, as change 3 did.
- **The over-stock check is `quantity > stock`.** `CheckQuantity` returns `QuantityAtLeastOne` for null or below 1, and `OnlyLeftOf` above the stock. At stock 0 that reads "Only 0 left of X.". The over-stock line's own mark and the note's "Remove items that are out of stock" are what the Buyer actually sees then, so this edge stays as it is.
- **Rejected: computing totals in the form from grid cells.** That puts the Unavailable-exclusion rule where no test reaches it. It also lets the display format leak into the arithmetic.

### 8. ProductDetailForm: Add to cart

- The constructor gains the Buyer (`User`), and the form gains a `CartItemRepository`. It raises `event EventHandler? CartChanged` after a successful add, and BuyerMainForm refreshes the count from it while the modal stays open (spec: count after adding).
- **On `ShowProduct`:** read `QuantityOf(buyer, productId)` with the page. A `SqlException` there is treated like the page's own load failure. Then apply `CartRules.AddLimitFor(stock, inCart)`:
  - `numQty.Maximum = Max(1, limit.Max)` and `numQty.Value = 1`;
  - `numQty` and `btnAddToCart` are enabled only when `Max > 0`;
  - `Theme.ShowDisabledReason(btnAddToCart, lblAddNote, limit.Note)`.
  
  At stock 0 the note is null, because the stock line already says "Out of stock" (ui-guidelines Section 11.2). `numQty.ValueChanged` needs no handler beyond the `Maximum` (FR-17's cap is the control's limit). `btnAddToCart` is `AcceptButton`.
- **`btnAddToCart.Click`:** disable it and call `Add` under the wait cursor, then:
  - `Added` → `ShowStatus(lblCartStatus, AddedToCart(result.Quantity, name), failed: false)`, the stock line from `result.Stock`, the limit re-applied with `result.InCart`, and `CartChanged`;
  - `NoneLeft` → stock line and limit re-applied, with no status line, since the disabled note now explains it;
  - `Unlisted` → the existing "This product is no longer in the catalog." dialog, then close with `Abort`, so the catalog refreshes;
  - `SqlException` → `ShowStatus(lblCartStatus, AddToCartFailed, failed: true)`.
  
  The status line clears when the product switches.
- **Layout:** `numQty`, `btnAddToCart`, `lblAddNote` and `lblCartStatus` sit in a row under the stock line in the facts column (ui-guidelines Section 11.3: "On ProductDetailForm the line sits directly under [Add to cart]").

### 9. The header button and CartForm

- **`MainForm.AddHeaderButton(Button)`** (protected) styles the button with `Theme.StyleHeaderButton` and inserts it directly left of [Log out]. Change 5's [My Orders], added after [Cart (n)], then lands between them, giving the ui-guidelines order Name · [Cart (n)] · [My Orders] · [Log out].
- **BuyerMainForm:**
  - `btnCart` reads "Cart (n)", with the AccessibleName "Cart, n items" (`DisplayFormat.Count` gives "1 item");
  - `RefreshCartCount()` runs on `Load`, on each `ProductDetailForm.CartChanged`, after the product page closes and after CartForm closes;
  - if the count read fails, the button keeps its last text, and the catalog's own status line stays the place for failures;
  - `btnCart.Click` opens `CartForm` modally.
- **CartForm** (960 × 600, sizable, title "Your cart", ui-guidelines Sections 8 and 15):
  - `dgvCart` uses `Theme.StyleGrid`, with the row header visible for the error icon. Columns: Product · Brand · Unit price · Quantity · Note · Line total. The Note column is a narrow read-only column for `StockMark` in Error red. It places the flow's "beside its quantity" mark in its own cell, because the Quantity cell has to stay a plain editable number. Money columns are right-aligned.
  - Rows are added by hand from `CartSummary.Lines`, with each `CartLine` in `Row.Tag`.
  - Unavailable rows get `UnavailableRow` fill, TextMuted, "Unavailable" in a read-only Quantity cell and "—" as the line total. Every other Quantity cell is editable.
  - Under the grid: the red error line (`lblQtyError`), "Items: ₱…", "Shipping: calculated at checkout", the red blocked note, and a status line for load or update failures.
  - Footer: [Remove] (secondary, disabled with no selection) and [Continue shopping] (`CancelButton`). There is no `AcceptButton` until change 5's [Checkout].
  - The empty state is a centered panel with "Your cart is empty." and [Browse products] (primary, closes the form). It shows in place of the grid and totals.
- **Edits:**
  - `dgvCart.CellValueChanged` on the Quantity column parses the committed text as `int?`. Below 1, blank or not a number is refused with `CartRules.CheckQuantity`'s message. Otherwise `SetQuantity` saves it, and a `Short(left)` is refused with `CheckQuantity(quantity, left, name)`, so the stock limit is the database's at the moment of saving. A refusal sets `Row.ErrorText`, shows the red line and reloads, which puts the stored value back. (`CancelEdit()` inside `CellValidating` doesn't work: the grid still commits the value it captured before the event.)
  - `SetQuantity`'s result: `Saved` reloads and keeps the row the Buyer clicked; `Short(left)` shows `OnlyLeftOf(left, name)` and reloads; `Unavailable` and `Gone` reload. Any edit clears the previous row error.
  - The reload runs through `BeginInvoke`. Rebinding rows inside a `DataGridView` cell event throws the reentrant `SetCurrentCellAddressCore` error.
- **Reload:** `ListForBuyer` → `CartRules.Summarize` → rebind. The selection is kept by `CartItemId`, and an empty cart switches to the empty state. A `SqlException` shows `CartLoadFailed` or `CartUpdateFailed` in red and keeps the last rows.

### 10. Docs this change updates

- **ADR-0006:**
  - a dated 2026-12-01 note: `CartLine` gains `CartItemId` and `Stock`; `CartRules` is added to the Rules for the cart's limits, states, totals and note; `OriginCardQr` sits in Rules as the ADR-0007 encoding; `CartItemRepository` is the cart's repository; `FindOriginCard` skips the listed filter;
  - the build-order row for change 4 lists `OriginCardFormatter`, `OriginCardQr`, `CartRules` and `CartItemRepository`.
- **The US-04 flow:**
  - a note that [Checkout] and the US04-S4 "Checkout is disabled" state land in change 5;
  - the Note column in US04-S2's sketch;
  - the third note sentence, "Remove items that are out of stock: …".
- **The US-06 flow:** a build note that `OriginCardQr.Draw` holds ADR-0007's settings.

## Risks / Trade-offs

- **[Risk] The iPhone scan is still untested (ADR-0007).** → The manual checklist scans the real product-page QR on an Android phone and, if one can be borrowed, an iPhone. The result goes into ADR-0007's table. ADR-0007 says what to switch to if the iPhone fails.
- **[Risk] A blurry or unscannable QR at 125% scaling.** → `Draw` uses whole pixels per module and the picture box never stretches (`CenterImage`). At 125% the minimum side is 300 px. The Section 5 card is QR version 11 (61 modules + 8 quiet), which gives 5 px per module and 345 px. The checklist scans from the screen at 125%.
- **[Risk] `DataGridView` reentrancy and editing quirks** (the edit committing on focus loss, Esc during an edit). → Checking and saving both live in `CellValueChanged`, and the rebind is deferred with `BeginInvoke`. The checklist covers typing then clicking [Remove], typing then pressing Esc, and typing then closing the window.
- **[Trade-off] No unique key on `CartItems`.** A row inserted by hand in SSMS could duplicate a product line. → `Add` updates the first matching row, and the cart would show two lines that can each be removed. It is acceptable for a single-PC demo, and the seed has no duplicates.
- **[Trade-off] The product page's card assumes Approved from the listed read.** If the brand is suspended a moment after the page loads, the on-screen QR still says Verified until the page reloads. → That is exactly the "Status as of" semantics: the card is dated, and the login-form check shows the current status.
- **[Trade-off] Prices in the cart are current prices.** A price change between adding and viewing shows the new price. → This is the Section 5 behavior ("UnitPrice = the current price" at Checkout), and the cart shows what Checkout will charge.

## Migration Plan

No schema change, so neither database needs rebuilding for this change. The `QRCoder` package restores on the next build. Rollback is reverting the branch.

## Open Questions

- The iPhone result for ADR-0007 (see Risks). It doesn't change this design unless the iPhone fails, and then only `OriginCardQr`'s settings change.
