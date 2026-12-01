# Tasks

`ReviewRules` and the three new `ReviewRepository` methods are built test-first (`mattpocock-skills:tdd`), one failing test and then one passing change at a time. The repository tests run against `TatakPinoy_Test` in the "Database" collection, with a fresh Buyer, Brand, products and Completed order per test (`ProductTestData`, `ReviewRepositoryTests.CompletedOrder`). Each task names the test class or seam it targets. In each slice the forms come last, after the logic beneath them passes.

Forms follow `docs/ui-guidelines.md`. Their text comes from the specs `review-posting`, `review-replies` and the `order-tracking` delta, and from `docs/flows/US-05-leave-an-honest-review.md` (S3 to X1, Part B). Every message comes from an `InputChecks` constant or method, or from `ReviewQualityCheck` for the four hints. Every format comes from `DisplayFormat` through `Theme`. Each group ends with `dotnet build TatakPinoy.slnx` and `dotnet test TatakPinoy.slnx` passing, then a commit on the branch.

## 1. Review text limits (spec: review-posting, review-replies)

- [x] 1.1 Add the cases `{ "Reviews.Text", FieldLimits.ReviewText }` and `{ "Reviews.SellerReply", FieldLimits.SellerReply }` to `Tests/Rules/FieldLimitsTests` first. Then add `FieldLimits.ReviewText = 1000` and `SellerReply = 500`, and change `database/schema.sql` to `Text NVARCHAR(1000)` and `SellerReply NVARCHAR(500)` (design.md §8). Run `dotnet test` and verify that `FieldLimitsTests` passes and `SeedColumnLengthTests` now fails on the two Reviews columns.
- [x] 1.2 Change `SeedBuilder.MaxLengths` to `["Reviews.Text"] = 1000, ["Reviews.SellerReply"] = 500`. Verify that `SeedColumnLengthTests` and `SeedValidationTests` pass.
- [x] 1.3 Regenerate the script with `dotnet run --project TatakPinoy.SeedGenerator`. Check with `git diff database/` that `create-and-seed.sql` changes only in the two Reviews column sizes. Rebuild the demo database with `sqlcmd -S localhost -E -C -i database/create-and-seed.sql`. Verify that it runs without errors and that `SELECT COUNT(*) FROM Reviews` still returns 19.

## 2. Review rules and texts (spec: review-posting, review-replies)

- [x] 2.1 Write `Tests/Rules/ReviewRulesTests` first (design.md §1):
  - `CellFor`: Completed and not reviewed gives `Review`; Completed and reviewed gives `Reviewed`; each of Placed, Packed, Shipped, Delivered and Cancelled gives `None`, whether reviewed or not;
  - `HasEntries`: false for (null, null, "") and (null, null, "   "); true with either rating or any non-blank text;
  - `CheckReply`: "", "   " and "\r\n" give "Write a reply before posting."; "Salamat po!" gives null;
  - `CanReply`: true for a null reply, false otherwise;
  - `Filter`: false keeps every review in order; true keeps only those with a null reply, in order; an all-replied list with true gives an empty list;
  - `FirstLine`: "Line one\r\nLine two" gives "Line one", "  Only line  " gives "Only line", and "" gives "";
  - `Click`: (null, 3) gives 3, (3, 3) gives null, (3, 5) gives 5;
  - `Step`: (null, +1) gives 1, (null, −1) gives 1, (5, +1) gives 5, (1, −1) gives 1, and (3, −1) gives 2;
  - `BrandReview` has no property containing "Email" or "Phone".

  Then add `Rules/ReviewRules.cs` with `ReviewCell` and `BrandReview`. Verify the tests pass.
- [x] 2.2 Add the review and reply texts in a new `Rules/InputChecks.Reviews.cs` (design.md §2), with exact-text tests written first in `Tests/Rules/InputChecksTests`. Cover every message in the `review-posting` and `review-replies` specs, including:
  - `ReviewTitle("Inabel Throw")` gives "Review Inabel Throw";
  - `ReviewFrom(1042, "Habi Co.")` gives "From order #1042 — Habi Co.";
  - `ReviewLength(17)` gives "17 characters (40 minimum)", `ReviewLength(1)` gives "1 character (40 minimum)", and `ReviewLength(0)` gives "0 characters (40 minimum)";
  - `ReplyFrom("Habi Co.")` gives "Reply from Habi Co.";
  - the constants "Ready to post.", "Review posted. It's on the product page now.", "You've already reviewed this item from this order.", "Couldn't post your review. Try again.", "Discard this review?", "Keep writing", "Discard", "No reviews yet.", "Reviews of your products show here.", "Every review has a reply.", "Already replied", "Reply posted.", "This review already has a reply.", "Couldn't post your reply. Try again." and "Couldn't load your reviews. Try again.".

  Verify the tests pass.

## 3. Posting a review (spec: review-posting)

- [x] 3.1 Write a test in `Tests/Data/OrderRepositoryTests` first, beside its existing `ListForOrder` assertion (design.md §6). For a Completed order with two items, one of them reviewed, `OrderItemRepository.ListForOrder` returns each line's `OrderItemId`, `ProductId`, `ProductName`, `ImagePath`, `Quantity`, `UnitPrice` and `Reviewed` (true for the reviewed one only), in insert order. Then extend `OrderLine` and its query. Update the existing `CheckoutServiceTests` and `OrderRepositoryTests` assertions that build `OrderLine`. Verify that the tests pass and that `OrdersTab` still compiles unchanged apart from the record's new fields.
- [x] 3.2 Extend `Tests/Data/ReviewRepositoryTests` with `Post` first (design.md §3):
  - a passing draft on the Buyer's own Completed order returns `Posted(id)`. The row has the item's ProductId, both ratings, the trimmed text, `CreatedAt` equal to the `now` passed in, and a null reply;
  - a second `Post` for the same OrderItemId returns `AlreadyReviewed`, and the row count is unchanged;
  - the same product from a second Completed order of the same Buyer posts. `ProductRatings.Summarize` over `ListFacts` then counts only the newer one, and `EarlierReviewIds` holds the older one;
  - for an item of a Delivered order, or of another Buyer's Completed order, it throws `InvalidOperationException` and nothing is inserted;
  - "mabilis dumating, maayos packaging, salamat rider!", a rating of 0, and 1,001 characters of real text each throw `ArgumentException` before any insert.

  Then add `ReviewDraft`, `PostReviewResult` and `ReviewRepository.Post`. Verify the tests pass.

## 4. ReviewForm and the Review column (spec: review-posting, order-tracking)

- [x] 4.1 Build `Forms/StarRating` (a UserControl drawn in code, design.md §7, ui-guidelines Section 9.4). It has `int? Value`, `ValueChanged`, hover preview, a focus cue, `IsInputKey` for the arrows, Home and End, and Delete and Backspace to clear. All value changes go through `ReviewRules.Click` and `Step`, and it sets `AccessibleRole.Slider` with "3 of 5 stars" or "Not rated". Verify by hand on ReviewForm in 4.2 at 125%:
  - the stars are crisp and 32 px logical;
  - Tab reaches each rating;
  - Right three times from unrated gives 3;
  - Delete clears it, and clicking the chosen star clears it;
  - Narrator reads "Product rating, 3 of 5 stars".
- [x] 4.2 Build `Forms/ReviewForm` (720 × 640, FixedDialog, design.md §7) per US05-S4:
  - the title, image and "From order …" line;
  - the two ratings with their help lines;
  - `txtReview` with its placeholder, `MaxLength` and live count;
  - `lblHint` and the permanence note;
  - [Cancel] [Submit] as `CancelButton` and `AcceptButton`.

  One `ValidateReview()` handles `Load`, `txtReview.TextChanged` and both `ValueChanged` events. The discard question lives in `FormClosing`. [Submit] calls `ReviewRepository.Post` and sets `Outcome`. Verify with `dotnet build TatakPinoy.slnx`. The form is checked by hand in 4.4.
- [x] 4.3 Add the "Review" button column to `MyOrdersForm`'s items grid, filled through `ReviewRules.CellFor` (design.md §6). `CellContentClick` on a button cell opens ReviewForm, then the form handles its `Outcome`: it refreshes the detail with the selection kept, shows the status line, and sets `ReviewPosted`. In `BuyerMainForm.ShowMyOrders`, call `LoadRatings()` and then `ApplyFilters()` when `ReviewPosted` is set. Verify with `dotnet build TatakPinoy.slnx`.
- [x] 4.4 Verify by hand, on the rebuilt demo database at 125%, every `review-posting` scenario and the `order-tracking` items scenario:
  - no [Review] on Placed, Packed, Shipped, Delivered or Cancelled orders. [Confirm received] then shows [Review] on each item;
  - "Reviewed" on a seeded reviewed item, and [Review] on the same product from a second order;
  - the form's title, image and "From order #… — …" line, with both ratings unrated, the count "0 characters (40 minimum)", and the hint "Rate both the product and the delivery.";
  - each hint in order: the US-05 filler text, 39 characters, "gandaaaaa", and then a passing text giving "Ready to post." in green with [Submit] enabled; then clearing a rating falls back to check 1;
  - 1,001 pasted characters are cut to 1,000;
  - Esc on a fresh form closes it at once. Esc with entries, then Enter, keeps writing. [Cancel], then [Discard], saves nothing;
  - posting: "Reviewed", the green line, the review first on the product page with "Earlier review" on that Buyer's older one, and the catalog card's new average after My Orders closes;
  - a product whose Brand is now Suspended can still be reviewed;
  - with SQL Server stopped, [Submit] shows "Couldn't post your review. Try again." and keeps the entries;
  - the item's [Review] is 3 clicks from the catalog (NFR-08).

## 5. Replies and the Seller's Reviews tab (spec: review-replies)

- [x] 5.1 Extend `Tests/Data/ReviewRepositoryTests` with `ListForBrand` and `Reply` first (design.md §4, §5):
  - `ListForBrand` returns only the Brand's reviews, including a Hidden product's, newest first with the `ReviewId` tie-break. Each has the product name and the buyer's full name, and the reply when there is one;
  - `Reply` on an unanswered review of the Brand returns `Replied` and stores the trimmed text and `ReplyAt = now`. `ListForProduct` then shows the reply;
  - a second `Reply` returns `AlreadyReplied` and keeps the first text and time;
  - `Reply` with another Brand's id, and `Reply` for a ReviewId that doesn't exist, each throw `InvalidOperationException` and change nothing (design.md §4);
  - a blank reply ("   ") and one of 501 characters each throw `ArgumentException`, and nothing changes.

  Then add `ReplyResult`, `ListForBrand` and `Reply`. Verify the tests pass.
- [x] 5.2 Build `Forms/ReviewsTab` (UserControl with a Designer file, design.md §9). It has `chkUnanswered`, the seven-column grid, the detail, [Reply] with "Already replied", the reply panel (`txtReply`, its error label, the note, [Cancel] and [Post reply]), the empty states and the status line. The open reply panel disables the grid and `chkUnanswered`, and `LoadReviews()` returns at once while it is open. In `SellerMainForm`, replace `lblReviewsSoon` with it, call `Initialize` in the constructor, and call `LoadReviews()` on tab selection. Verify with `dotnet build TatakPinoy.slnx`.
- [x] 5.3 Verify by hand at 125% every `review-replies` scenario:
  - only the Brand's reviews, newest first, with the top row selected, and the Reviews tab 1 click away;
  - the buyer's name with no email or phone in any label, cell or accessible name;
  - the full review with "Reply from <brand name>";
  - the filter, including "Every review has a reply.";
  - "No reviews yet." for a Seller with no reviews and for one with no Brand;
  - [Reply] enabled only while unanswered, with "Already replied" otherwise;
  - the reply box: its note, the 500-character cut, [Cancel] saving nothing, and a blank reply giving "Write a reply before posting." beside the box;
  - while the reply box is open, clicking another row or the filter does nothing. Switching to the Orders tab and back keeps the box and its text. [Cancel] makes the list usable again;
  - a Suspended Brand's Seller can still reply;
  - posting gives "Reply posted.", the reply under the review here and on the product page, and [Reply] disabled;
  - a second copy of the app gives "This review already has a reply." and refreshes the tab;
  - with SQL Server stopped, a reply gives "Couldn't post your reply. Try again." with the text kept;
  - no edit or delete control anywhere for a review or reply;
  - the reply box is 3 clicks away (NFR-08).

## 6. Docs (ADR-0006, flow, ui-guidelines)

- [x] 6.1 Add ADR-0006's dated 2026-12-01 note for change 6 and update its build-order row (design.md §10). Remove *(proposed)* from "Already replied" in ui-guidelines Section 11.2. Add a change-6 build note to the US-05 flow covering the trimmed count, the arrow keys not clearing a rating, "Reply posted." and the empty-tab texts. Verify with `git diff docs/` that only these lines changed and that every text matches the specs.

## 7. Manual checklist (US-05)

- [x] 7.1 Rebuild the demo database, run `dotnet build TatakPinoy.slnx` and `dotnet test TatakPinoy.slnx`, then walk these at 125% scaling, noting each step ID's result in this task. An end-to-end harness in the session scratchpad may drive the real forms, as changes 4 and 5 did:
  - **US-05 criterion 1:** a Buyer's Shipped (and Placed, Packed, Delivered, Cancelled) order shows no [Review] button (US05-D1, S2);
  - **US-05 criterion 2:** with both ratings chosen, "mabilis dumating, maayos packaging, salamat rider!" leaves [Submit] disabled with "Tell others about the fit, material or quality." (US05-P2, S5);
  - **US-05 criterion 3:** after a review is posted, the Seller sees [Reply] but no edit or delete option, and after replying the reply shows under the review and [Reply] is disabled (US05-S7 to X2);
  - **Flow steps:** US05-S2→P1→S3, S4→S5 (ratings first), S6→P3→X1, X1 (Earlier review), D3 (blank reply), and every row of the flow's edge-case table;
  - **Section 5 "Reviews":** one review per product per order, a second order of the same product reviewable again, and posted reviews unchanged with no edit or delete anywhere. The average counts only each Buyer's Latest review, and the card and the product page agree after a post;
  - **Section 5 "Review quality check":** the four checks in order, each hint verbatim, and re-running on every text and rating change;
  - **NFR-05:** no buyer email or phone on the Reviews tab;
  - **NFR-08:** [Review] in 3 clicks, the Reviews tab in 1, the reply box in 3;
  - **NFR-09:** the only dialog is "Discard this review?";
  - **UI at 125%:** ReviewForm and the maximized Seller form fit the working area with nothing clipped, and long review text wraps in the detail.

  **Results (2026-12-02):** the demo database was rebuilt, then the build had 0 warnings and `dotnet test` passed 860 of 860. A scratchpad harness at 125% (DPI 120, working area 1920 × 1020) drove the real forms with posted key and mouse messages, and answered the TaskDialog through UI Automation. It passed 124 of 124 checks for ReviewForm, StarRating and My Orders, and 65 of 65 for the Reviews tab, with no unhandled exceptions. The database was rebuilt before each run and after them. Fixed along the way: the Reviews grid's two rating headers were clipped, so their columns were widened and the header row no longer wraps.
  - **US-05 criterion 1:** pass. Placed #25, Packed #23, Shipped #19, Delivered #17 and Cancelled #30 show no [Review]. [Confirm received] on #17 made it Completed, added "Completed" to the history and showed [Review] (US05-D1, S2, P1, S3).
  - **US-05 criterion 2:** pass. With both ratings, the filler text kept [Submit] disabled with "Tell others about the fit, material or quality." (US05-P2, S5).
  - **US-05 criterion 3:** pass. The Seller saw [Reply] and no edit or delete control. After posting, the reply showed under the review here and on the product page as "Reply from Habi Co.", and [Reply] was disabled with "Already replied" (US05-S7 to X2).
  - **Flow steps:** pass. S4→S5 opened on "Rate both the product and the delivery." with [Submit] disabled. S6→P3→X1 posted the trimmed text, showed "Reviewed" and the green line, and the review appeared on the product page. X1 labeled the Buyer's older review "Earlier review". D3 showed "Write a reply before posting." beside the box. Edge cases: a Suspended Brand's product could be reviewed, 39 characters and "gandaaaaa" gave checks 2 and 3, clearing a rating fell back to check 1, Esc then Enter kept writing, [Discard] saved nothing, the clash gave "You've already reviewed this item from this order.", and a second reply gave "This review already has a reply." with the tab refreshed.
  - **Section 5 "Reviews":** pass. A second review of one item was refused, a second order of the same product was reviewable, and nothing offers edit or delete. The average counted only each Buyer's Latest review, and after a post the card and the product page both read "5.0 ★ (1 buyer)".
  - **Section 5 "Review quality check":** pass. The four hints, verbatim and in order, re-ran on every text and rating change.
  - **NFR-05:** pass. No buyer email or phone in any label, cell, accessible name or description on the Reviews tab.
  - **NFR-08:** pass. [Review] is 3 clicks from the catalog, the Reviews tab 1 click, the reply box 3.
  - **NFR-09:** pass. "Discard this review?" was the only dialog; posting and the clash close without asking.
  - **UI at 125%:** pass. ReviewForm (944 × 913 px) fits the working area, the maximized Seller form fits, and a 670-character review wraps inside the detail.

## Workflow follow-up

- After group 7, `docs/workflow.md` steps 6 to 8 follow:
  - UI review of ReviewForm, StarRating, MyOrdersForm's Review column and the Reviews tab against `docs/ui-guidelines.md` Section 16;
  - code review with `main` as the fixed point;
  - any fixes from the manual checklist.
- Then archive with `/openspec-archive-change add-reviews`, tick change 6 in `docs/workflow.md`, and ask before merging into main.
