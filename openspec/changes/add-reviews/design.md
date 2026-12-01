# Design

## Context

Changes 1 to 5 left these in place:

- **The table.** `Reviews` has `UQ_Reviews_OrderItemId` and CHECKs for 1–5 on both ratings. `Text` is NVARCHAR(2000) and `SellerReply` NVARCHAR(1000), wider than the US-05 flow's 1,000 and 500 (the developer chose to shrink them, §8). The `Review` model mirrors the row. The seed holds 19 reviews, including an Earlier review and replies.
- **The rules.** `ReviewQualityCheck.Evaluate(int?, int?, string)` returns `ReviewQualityResult(Passed, Hint)` with the four Section 5 hints, tested in change 1. `ProductRatings` computes the Latest-review average and the Earlier-review set (change 3).
- **Read side.** `ReviewRepository` has `ListFacts` (catalog averages) and `ListForProduct` (product page, newest first, with `SellerReply`). ProductDetailForm already shows both ratings, "Earlier review" and "Reply from <brand name>", with no edit or delete.
- **Catalog ratings are cached.** `BuyerMainForm.LoadRatings()` reads `ListFacts` once per session. Its comment says change 6 calls it again after a review is posted. `ApplyFilters()` alone does not re-read ratings.
- **My Orders.** `MyOrdersForm` shows the selected Order's items from `OrderItemRepository.ListForOrder`, whose `OrderLine(ProductName, Quantity, UnitPrice)` has no ids. `StockReturned` tells `BuyerMainForm` to refresh. The Seller's `OrdersTab` uses the same `ListForOrder`.
- **SellerMainForm** hosts `BrandTab`, `ProductsTab` and `OrdersTab` as UserControls with `Initialize` and `Load…` methods. The Reviews tab is a placeholder (`lblReviewsSoon`). `BrandRepository.FindBySeller` returns the Seller's Brand or null.
- **Conventions.** Result records nest in an abstract record (`OrderChangeResult.Changed`, `.NotAllowed`). `SqlErrors.IsUniqueViolation` spots 2627 and 2601. `FieldLimitsTests` and `SeedColumnLengthTests` each require their limits to equal the NVARCHAR sizes in `schema.sql`. `Theme` has `ShowStatus`, `ShowFieldError`, `ShowDisabledReason`, `StyleGrid`, `TintCell` and the format helpers. Dialogs use `TaskDialog` (ui-guidelines 11.4).

The specs `review-posting`, `review-replies` and the `order-tracking` delta fix every text and outcome. The US-05 flow fixes the layouts. ui-guidelines Section 9.4 fixes StarRating.

## Goals / Non-Goals

**Goals:**

- Whether an item shows [Review], and every review and reply text, come from tested pure code, so the forms only show them.
- A review can reach the table only through one guarded INSERT that checks the Buyer, the Completed status and the item's own product, with the quality check run again just before it. A reply can reach it only through one UPDATE guarded on "no reply yet" and the Seller's own Brand.
- The catalog's cached ratings refresh after a post, so the card and the product page keep agreeing.

**Non-Goals:**

- Any edit or delete of a review or reply, for any role (FR-26).
- A rating summary on the Reviews tab (FR-30's dashboard, change 7).
- Rebrand reports from the product page (change 8).
- Paging the Reviews tab. A demo Brand has at most a few dozen reviews.

## Decisions

### 1. `ReviewRules`: the pure decisions around a review (ADR-0006)

```csharp
public enum ReviewCell { None, Review, Reviewed }

public sealed record BrandReview(int ReviewId, string ProductName, string BuyerName, int ProductRating,
                                 int DeliveryRating, string Text, string? SellerReply, DateTime CreatedAt);

public static class ReviewRules
{
    public static ReviewCell CellFor(OrderStatus status, bool reviewed);   // None unless Completed
    public static bool HasEntries(int? productRating, int? deliveryRating, string text); // asks "Discard this review?"
    public static string? CheckReply(string reply);                       // "Write a reply before posting." or null
    public static bool CanReply(BrandReview review);                      // SellerReply is null
    public static IReadOnlyList<BrandReview> Filter(IEnumerable<BrandReview> reviews, bool onlyUnanswered);
    public static string FirstLine(string text);                          // up to the first line break, trimmed
    public static int? Click(int? current, int star);                     // the same star again clears
    public static int? Step(int? current, int delta);                     // arrows: null + 1 = 1, clamped to 1–5
}
```

- **Why one class:** each method is one line or a few lines. They share the review vocabulary, and one test file covers them. Splitting them up would add more files than it adds clarity.
- **`BrandReview` lives in Rules**, as `ProductReview` does (change 3), so `Filter` and `CanReply` take it without Rules referencing Data. It has no Email or Phone property (NFR-05). A test asserts that, as the `ProductReview` test does.
- **`CellFor`** is the single source for US-05 criterion 1. The form maps `None` to an empty plain cell, `Review` to a button cell and `Reviewed` to a grey text cell.
- **`Click` and `Step`** hold StarRating's value logic, so the keyboard and mouse behaviour in the spec is unit tested without WinForms. Delete, Backspace and the click-again clear go through them. Left from 1 stays at 1, so a stray arrow key never silently un-rates. Only Delete, Backspace or clicking the chosen star clears a rating.
- **Alternatives:** putting `CellFor` into `OrderStatusRules` was rejected. That class owns status transitions, while "is this item reviewable" is a review rule that also needs `reviewed`.

### 2. The texts: `InputChecks.Reviews.cs`

Every message in the two new specs is a constant or a small method in a new partial file, as change 5 did for orders. The methods are:

- `ReviewTitle(name)` gives "Review Inabel Throw";
- `ReviewFrom(orderId, brand)` gives "From order #1042 — Habi Co.";
- `ReviewLength(trimmedLength)` gives "23 characters (40 minimum)", or "1 character (40 minimum)" for 1;
- `ReplyFrom(brand)` gives "Reply from Habi Co.".

The constants are the two help lines, the placeholder, "Ready to post.", the permanence notes, the discard question and its two buttons, the posted, clash and failure lines, the two empty-tab lines, "Every review has a reply.", "Already replied", "Reply posted." and the reply errors. The quality hints stay in `ReviewQualityCheck`, their one owner. Exact-text tests go in `InputChecksTests`.

The count uses the **trimmed** length, so "17 characters" and check 2's "(23 more)" always add up to 40. The flow's "23 characters" example doesn't settle which length it means.

### 3. Posting: one guarded INSERT in `ReviewRepository.Post`

```csharp
public sealed record ReviewDraft(int OrderItemId, int BuyerUserId, int ProductRating, int DeliveryRating, string Text);

public abstract record PostReviewResult
{
    public sealed record Posted(int ReviewId) : PostReviewResult;
    public sealed record AlreadyReviewed : PostReviewResult;
}

public PostReviewResult Post(ReviewDraft draft, DateTime now);
```

```sql
INSERT INTO Reviews (OrderItemId, ProductId, BuyerUserId, ProductRating, DeliveryRating, Text, CreatedAt)
OUTPUT INSERTED.ReviewId
SELECT oi.OrderItemId, oi.ProductId, o.BuyerUserId, @productRating, @deliveryRating, @text, @now
FROM OrderItems oi JOIN Orders o ON o.OrderId = oi.OrderId
WHERE oi.OrderItemId = @item AND o.BuyerUserId = @buyer AND o.Status = N'Completed'
```

- **The product comes from the order item, not the caller**, so a review can only ever be of the exact product bought (FR-27).
- **Backstops, before any SQL:**
  - `ReviewQualityCheck.Evaluate` on the trimmed text must pass. ADR-0006 already names this second run "just before the insert";
  - the trimmed text must be at most `FieldLimits.ReviewText`.

  Failing either throws `ArgumentException`. The form never sends such a draft, so reaching this is a bug (ADR-0006 conventions).
- **Outcomes:**
  - a unique violation on `UQ_Reviews_OrderItemId` returns `AlreadyReviewed`;
  - zero rows (not the Buyer's, not Completed, or no such item) throws `InvalidOperationException`. My Orders lists only the Buyer's own orders, and Completed is final, so this is unreachable from the UI. A result case nobody can trigger would be dead UI code;
  - any other `SqlException` propagates, and the form shows "Couldn't post your review. Try again.".
- **`now` is passed in**, as in `CheckoutService` and `OrderStatusService`, so tests assert `CreatedAt` exactly.
- **Alternative rejected: a `ReviewService` coordinator.** The post is one statement on one table, with no transaction. ADR-0006 puts coordinators where several tables meet. A pure-rule call inside a repository already has a precedent in `CheckoutService`'s use of `CheckoutQuote`, so the backstop stays in `Post`.
- **Alternative rejected: pre-checking with a SELECT.** It would be check-then-act. The unique key and the guarded INSERT are atomic.

### 4. Replying: one guarded UPDATE in `ReviewRepository.Reply`

```csharp
public enum ReplyResult { Replied, AlreadyReplied }

public ReplyResult Reply(int reviewId, int brandId, string reply, DateTime now);
```

```sql
UPDATE r SET SellerReply = @reply, ReplyAt = @now
FROM Reviews r JOIN Products p ON p.ProductId = r.ProductId
WHERE r.ReviewId = @id AND p.BrandId = @brand AND r.SellerReply IS NULL
```

- **The backstop:** a reply that is blank after trimming, or longer than `FieldLimits.SellerReply`, throws `ArgumentException`. The trimmed text is stored.
- **Zero rows is told apart by one extra read.** When the UPDATE changes no rows, `Reply` runs `SELECT r.SellerReply FROM Reviews r JOIN Products p ON p.ProductId = r.ProductId WHERE r.ReviewId = @id AND p.BrandId = @brand`:
  - a row with a non-null reply returns `AlreadyReplied`;
  - no row (a review of another Brand, or no such review) throws `InvalidOperationException`, as `Post` does for its guard (§3). The tab only lists the Seller's own Brand's reviews, so this can't come from the UI, and a test pins it with nothing changed.

  The read runs after the UPDATE, not before it, so the UPDATE stays the one atomic guard. A reply that lands between the two statements still reads as `AlreadyReplied`, which is the truth.
- **`brandId`, not `sellerUserId`:** the tab already holds the Brand from `FindBySeller`, and `ListForBrand` takes the same id.

### 5. Listing a Brand's reviews: `ReviewRepository.ListForBrand(brandId)`

It joins `Reviews`, `Products` (for the name and Brand) and `Users`, selecting only `FullName`. It orders by `CreatedAt DESC, ReviewId DESC`, the same tie-break as `ListForProduct`. Every product of the Brand is included, whatever its catalog state, because a Hidden product's reviews still need answers. The "only without a reply" filter runs in memory (`ReviewRules.Filter`) on the loaded list. Ticking the box re-filters without a query.

### 6. My Orders: the Review column

- **`OrderLine` grows to** `(OrderItemId, ProductId, ProductName, ImagePath, Quantity, UnitPrice, Reviewed)`. `ListForOrder` adds `p.ImagePath` and `CASE WHEN EXISTS (SELECT 1 FROM Reviews r WHERE r.OrderItemId = oi.OrderItemId) THEN 1 ELSE 0 END`. `OrdersTab` keeps using only the first fields. One query serves both screens, so there is no second repository method.
- **The grid** gains a "Review" `DataGridViewButtonColumn`. Per row, `ReviewRules.CellFor(order.Status, line.Reviewed)` decides:
  - `Review` keeps the button cell with the text "Review";
  - `Reviewed` swaps in a `DataGridViewTextBoxCell` with "Reviewed" in TextMuted;
  - `None` swaps in an empty text cell.

  `CellContentClick` reacts only to a button cell. Space activates it from the keyboard (ui-guidelines Section 8).
- **After ReviewForm closes**, My Orders reads `form.Outcome`:
  - `Posted` sets `ReviewPosted = true`, refreshes the detail and shows the green line;
  - `AlreadyReviewed` refreshes the detail and shows the red line;
  - `Cancelled` does nothing.

  The selected order stays selected, because the reload goes through `ShowDetail(Selected)` and not `LoadOrders`.
- **`BuyerMainForm.ShowMyOrders`** calls `LoadRatings()` and then `ApplyFilters()` when `ReviewPosted` is set, and `ApplyFilters()` alone when only `StockReturned` is. This is the "change 6 calls this again" hook its comment names.

### 7. ReviewForm and StarRating

- **ReviewForm(User buyer, AppConfig config, OrderListItem order, OrderLine line)** is a `FixedDialog` of 720 × 640 (ui-guidelines Section 6.3). It shows the product image through the existing `ImageFiles` helper. Its controls are two `StarRating`s, `txtReview` (full width, height 144, `MaxLength = FieldLimits.ReviewText`, `PlaceholderText`), `lblCount`, `lblHint`, the note, a red `lblStatus`, and [Cancel] [Submit] in that order. `AcceptButton` is [Submit] and `CancelButton` is [Cancel].
- **`ValidateReview()`** is the one handler for `Load`, `txtReview.TextChanged` and both `ValueChanged` events, as SRS Section 8 names it. It:
  - sets `lblCount` from the trimmed length;
  - calls `ReviewQualityCheck.Evaluate` and sets `lblHint` to the hint in Error or "Ready to post." in Success;
  - sets `btnSubmit.Enabled = result.Passed`;
  - announces the hint with `RaiseAutomationNotification` only when the text changed, so typing inside one state doesn't repeat it.
- **The discard question lives in `FormClosing`**, so [Cancel], Esc and the close box share one path. It asks only when `DialogResult` isn't OK, `Outcome` is still `Cancelled` and `ReviewRules.HasEntries(...)` is true. The `TaskDialog` has [Keep writing] as the default and [Discard], and anything but [Discard] sets `e.Cancel`.
- **[Submit]** disables itself, sets `UseWaitCursor` and calls `Post` with the trimmed text and `DateTime.Now`. Then:
  - `Posted` sets `Outcome = Posted` and closes with OK;
  - `AlreadyReviewed` sets `Outcome = AlreadyReviewed` and closes without asking;
  - a `SqlException` shows the red line and re-runs `ValidateReview()`, which re-enables [Submit].
- **StarRating** (`Forms/StarRating.cs`, a UserControl drawn in code with no Designer file) follows ui-guidelines Section 9.4:
  - sizes: 32 px stars with 4 px gaps through `LogicalToDeviceUnits`;
  - drawing: hover preview, a focus rectangle, Star fill and a ControlEdge outline;
  - accessibility: `AccessibleRole.Slider`, and an AccessibleDescription that reads "3 of 5 stars" or "Not rated";
  - keys: `IsInputKey` claims the arrows, Home and End. The arrows, Home, End, Delete, Backspace and the mouse all go through `ReviewRules.Click` and `Step`;
  - `ValueChanged` fires only on a real change.

  The read-only 16 px variant isn't needed. The product page already shows ratings as text ("Product rating 4 ★"), and this change leaves it as it is.

### 8. Shrinking the two Reviews columns

`schema.sql` changes `Text` to NVARCHAR(1000) and `SellerReply` to NVARCHAR(500), the US-05 flow's limits. This keeps the project rule that a form limit equals its column size (`FieldLimitsTests`). `FieldLimits.ReviewText = 1000` and `SellerReply = 500` join those tests. `SeedBuilder.MaxLengths` follows, and `SeedColumnLengthTests` fails until it does. The longest seeded text (132 characters) and reply (84) fit. `create-and-seed.sql` is regenerated, its diff is checked to be only those two columns, and the demo database is rebuilt. Widening the form limits to the columns instead was the alternative. The developer chose to shrink the columns (2026-12-01).

### 9. ReviewsTab

`Forms/ReviewsTab` is a UserControl with a Designer file, shaped like `OrdersTab`. It has a two-column `TableLayoutPanel` (55/45, ui-guidelines Section 7.1).

- **Left:** `chkUnanswered`, then `dgvReviews` with the seven spec columns. Ratings read "4 ★". Text is `ReviewRules.FirstLine` with an ellipsis cell style. Reply reads "—" or "Replied".
- **Right:** the detail labels, the reply under them (`ReplyFrom`), then [Reply] (primary) with the `ShowDisabledReason` label "Already replied". Under that is the reply panel: `txtReply` (`MaxLength = FieldLimits.SellerReply`, height 96), its error label, the note, and [Cancel] [Post reply]. The panel is hidden until [Reply] is clicked. While it is open, [Post reply] is the tab's primary and [Reply] is hidden.
- **`Initialize(sellerUserId, config)`** and **`LoadReviews()`** are called by `SellerMainForm` on tab selection, like `OrdersTab`. `LoadReviews` finds the Brand, and with no Brand shows the empty state. Otherwise it calls `ListForBrand`, applies the filter, and re-selects the previously selected `ReviewId` or the top row. **While the reply box is open, `LoadReviews()` returns at once without reading**, so switching to another Seller tab and back keeps the box, its text and the review it belongs to.
- **The reply box locks the list.** Opening it disables `dgvReviews` and `chkUnanswered`. [Cancel] or [Post reply] closes it and enables them again. So the box always belongs to the selected review, and typed text is never thrown away by a stray click. This holds for every Brand status: [Reply] has no status check, matching how orders of a Suspended or re-verifying Brand carry on.
- **[Post reply]** shows the `CheckReply` error beside the box when there is one. Otherwise it calls `Reply`:
  - `Replied` hides the panel, reloads and shows "Reply posted.";
  - `AlreadyReplied` hides the panel, reloads and shows "This review already has a reply." in red;
  - a `SqlException` keeps the panel and its text and shows "Couldn't post your reply. Try again.".
- **Logging out or closing SellerMainForm** with the reply box open drops the text without asking, as closing any other form in the app does. The flow gives the reply box no discard question.

### 10. ADR-0006 and docs

ADR-0006 gets a dated 2026-12-01 note covering:

- `ReviewRules` with `ReviewCell` and `BrandReview`;
- `ReviewRepository.Post` with its backstop and guarded INSERT, `Reply` and `ListForBrand`;
- the richer `OrderLine`;
- StarRating's value logic in `ReviewRules`;
- the column shrink.

The note also records that `Post` and `Reply` both throw `InvalidOperationException` for a request no screen can make: a review that isn't for the Buyer's own Completed order, or a reply to a review that isn't the Brand's.

Its build-order row for change 6 becomes "`ReviewRules`, `ReviewRepository.Post`/`Reply`/`ListForBrand`, ReviewForm and ReviewsTab wiring". ui-guidelines Section 11.2's "Already replied *(proposed)*" loses its *proposed* mark. The US-05 flow gets a change-6 build note: the trimmed count, the arrow keys not clearing a rating, and the "Reply posted." and empty-tab texts.

### 11. Decisions confirmed by the developer (2026-12-01)

The developer went through this design with `mattpocock-skills:grilling` and settled:

| # | Decision | Where |
| --- | --- | --- |
| Q1 | The quality and length backstop and the guarded INSERT stay in `ReviewRepository.Post`. No `ReviewService` | §3 |
| Q2 | `Post` and `Reply` both throw `InvalidOperationException` for a request no screen can make. `AlreadyReplied` means only that the review really has a reply | §3, §4 |
| Q3 | The open reply box disables the list and the filter. It replaces closing the box when another row is selected | §9 |
| Q4 | Replies work for every Brand status | §9 |
| Q5 | `LoadReviews()` doesn't reload while the reply box is open, so a tab switch keeps it | §9 |
| Q6 | The live count uses the trimmed length | §2 |
| Q7 | The arrow keys never clear a rating | §1 |
| Q8 | `Click` and `Step` stay in `ReviewRules` | §1 |

## Risks / Trade-offs

- [Shrinking a column fails on a database that already holds longer text] → Both databases are rebuilt from scripts, the test database on every run. The seed's longest values fit, and the seed generator rejects longer ones before writing the script.
- [The cached catalog ratings go stale when another Buyer posts] → This is accepted, as in change 3's design §2. Only the Buyer's own post triggers a refresh, and the product page always reads fresh.
- [`InvalidOperationException` from `Post` or `Reply` would crash the form if a guard ever failed] → Neither can be reached from the UI (§3, §4). Integration tests pin both guards, so a regression shows up as a failing test, not in the demo.
- [The locked list hides the way out of the reply box] → [Cancel] sits beside [Post reply], and Esc isn't taken by the tab. The manual check walks a Seller who tries to click another row with the box open.
- [The arrow keys can't clear a rating, so the US05-P2 "rating cleared" edge needs Delete or a click] → The spec names both ways. The manual checklist walks the click.
- [Two copies of the app posting the same review or reply] → The unique key and the `SellerReply IS NULL` guard make the second one a clean, worded refusal, not a fault.

## Migration Plan

1. Change `schema.sql`, regenerate `create-and-seed.sql` with `dotnet run --project TatakPinoy.SeedGenerator`, and rebuild the demo database with `sqlcmd -S localhost -E -C -i database/create-and-seed.sql`.
2. The test fixture rebuilds `TatakPinoy_Test` from `schema.sql` by itself.

Rollback is reverting the branch and rebuilding from the old script. No data outside the seed exists.
