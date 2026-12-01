# Proposal

## Why

Buyers can complete orders, and the product page already shows seeded reviews and each buyer's Latest-review average (change 3), but nobody can write a review or reply to one in the app. Trustworthy reviews are one of the SRS's Must pillars (Section 2: fake, padded and seller-pressured reviews), and US-05 is the last Must user story still unbuilt (SRS Section 11, Day 2).

## What Changes

- **A Review column in My Orders (FR-23, US05-D1, S2, S3).** The selected Order's items grid gains a Review column. For a Completed Order, each item shows [Review], or the grey label "Reviewed" once that order item has its review. For any other status the column is empty, so no Review button shows before Completed (US-05 criterion 1). A Buyer who orders the same product again gets a new [Review] on the new order's item.
- **ReviewForm (FR-24, FR-25, US05-S4 to S6).** The title is "Review <product name>", with the product image and "From order #1042 — Habi Co." It has two 5-star controls, "Product rating" and "Delivery rating", both starting unrated, each with its help line. The review box takes 1,000 characters at most, with a placeholder and a live count ("23 characters (40 minimum)"). One `ValidateReview()` runs `ReviewQualityCheck.Evaluate` on load and on every text or rating change. The hint label shows the first failing check's Section 5 hint in red, or "Ready to post." in green, and [Submit] is enabled only when every check passes (US-05 criterion 2). The note "Reviews are public and can't be edited or deleted after posting." sits above the footer. Cancelling with anything entered asks "Discard this review?", with [Keep writing] as the default.
- **Posting a review (FR-23, FR-24, FR-27, Section 5 "Reviews", US05-P3, X1).** The repository runs the quality check once more as a backstop. It then inserts the review for exactly that order item's product with one guarded INSERT, which succeeds only for the Buyer's own Completed order, and stores the trimmed text and the posting time. The unique OrderItemId keeps it to one review per product per order. On success, ReviewForm closes, the item shows "Reviewed", and My Orders says "Review posted. It's on the product page now." A clash says "You've already reviewed this item from this order." A fault says "Couldn't post your review. Try again." and keeps the form open with its entries. After My Orders closes, the catalog refreshes so the new average shows on the cards.
- **A StarRating control (ui-guidelines Section 9.4).** A shared UserControl with 32 px stars, hover preview and arrow-key use. Its value is `int?` and starts unrated. A `ValueChanged` event drives `ValidateReview()`.
- **The Seller's Reviews tab (FR-26, US05-E2, S7, S8, P4, X2).** It replaces the placeholder with a master-detail tab of every review of the Seller's own Brand's products, newest first: Date · Product · Buyer · Product rating · Delivery rating · Text (first line) · Reply ("—" or "Replied"). It has an "Only reviews without a reply" filter. Beside the list it shows the selected review in full and its reply, labeled "Reply from <brand name>". [Reply] is enabled only while the review has no reply. It opens a reply box that takes 500 characters at most, with the note "Replies are public and can't be changed after posting." A blank reply shows "Write a reply before posting." [Post reply] saves through one UPDATE guarded on `SellerReply IS NULL` and on the Seller's own Brand. A review that already has a reply shows "This review already has a reply." and the tab refreshes. The tab shows the buyer's name only, never their email or phone (NFR-05). It has no edit or delete control for a review or a reply (FR-26, US-05 criterion 3).
- **New logic and data classes:**
  - pure and unit tested: `ReviewRules`, which decides an order item's Review cell (none, [Review] or "Reviewed"), checks a reply, and filters to unanswered reviews; the review texts in a new `InputChecks.Reviews.cs`; and `FieldLimits.ReviewText = 1000` and `SellerReply = 500`;
  - integration tested against `TatakPinoy_Test`: `ReviewRepository.Post`, `ListForBrand` and `Reply`, and `OrderItemRepository.ListForOrder`, whose `OrderLine` gains the order item's id, its product's id and image, and whether it is reviewed.
- **Database:** `Reviews.Text` shrinks from NVARCHAR(2000) to NVARCHAR(1000), and `SellerReply` from NVARCHAR(1000) to NVARCHAR(500). This matches the US-05 flow's limits and keeps the rule that a form's limit equals its column size. The longest seeded text is 132 characters and the longest reply 84. `create-and-seed.sql` is regenerated and the demo database is rebuilt.

**Covers:** FR-23, FR-24, FR-25, FR-26 and FR-27, and all three US-05 acceptance criteria. From Section 5 it covers "Reviews" (one review per product per order, a review never changes, the Latest review counts) and "Review quality check" (live, in order, Submit gated). From Section 8 it covers the ReviewForm events, `MyOrdersForm.btnReview` and `SellerMainForm.btnReply`. It also covers NFR-04 (parameterized SQL), NFR-05 (the Seller sees only the buyer's name), and NFR-06, NFR-08 and NFR-09 on the new screens. Flows: `docs/flows/US-05-leave-an-honest-review.md` US05-S3 to X1 and all of Part B. US05-S1, S2 and P1 were built in change 5 and gain only the Review column here.

**Left for later:**

- Rebrand reports from the product page (`btnReport`, FR-28 and FR-29, Should): change 8.
- The seller dashboard (FR-30, Should): change 7. The Reviews tab shows no rating summary of its own.
- Admin moderation of reviews: none, by design. No one edits or deletes a review in the app (FR-26), and the Admin can't post reviews (SRS Section 3).
- Editing a Seller reply: none. FR-26 allows one reply, and the flow fixes it as unchangeable once posted.

## Capabilities

### New Capabilities

- `review-posting`: a Buyer writing a Review. The Review column on a Completed Order's items, ReviewForm with its two StarRating controls, live count, live hint and gated [Submit], the discard question, the guarded one-per-order-item insert with its backstop check, its success, clash and fault outcomes, and the catalog refresh after a post (FR-23, FR-24, FR-25, FR-27, Section 5 "Reviews" and "Review quality check", US-05 criteria 1 and 2).
- `review-replies`: a Seller reading their Brand's reviews and posting one public reply to each. The Reviews tab with its filter, detail and empty states, the reply box with its blank check, the guarded one-reply UPDATE, and the absence of any edit or delete control (FR-26, NFR-05, US-05 criterion 3).

### Modified Capabilities

- `order-tracking`: the requirement "The selected order shows its details and status history" lists the items grid as Product · Qty · Unit price · Review, and points to `review-posting` for the Review column.

`product-reviews` and `review-quality-check` keep their requirements. The product page already lists reviews, labels Earlier reviews, shows replies and offers no edit or delete. This change applies those rules to reviews and replies posted in the app and adds no rule to them. `database-schema` has no requirement on column sizes, so the size change sits in the `review-posting` and `review-replies` limits.

## Impact

- **New code in `TatakPinoy`:**
  - in `Rules/`: `ReviewRules` with `ReviewCell`, and the review and reply texts in `InputChecks.Reviews.cs`;
  - in `Data/`: `PostReviewResult`, `ReplyResult`, the `ReviewDraft` input and the `BrandReview` read model beside `ReviewRepository`;
  - in `Forms/`: `ReviewForm`, `ReviewsTab` and the `StarRating` UserControl.
- **Changed:**
  - `ReviewRepository` gains `Post`, `ListForBrand` and `Reply`;
  - `OrderItemRepository.ListForOrder` and `OrderLine` gain `OrderItemId`, `ProductId`, `ImagePath` and `Reviewed`;
  - `MyOrdersForm` gains the Review column, opens ReviewForm and exposes `ReviewPosted`;
  - `BuyerMainForm` refreshes the catalog when a review was posted;
  - `SellerMainForm` hosts `ReviewsTab` in place of `lblReviewsSoon`;
  - `FieldLimits` gains `ReviewText` and `SellerReply`, and the seed generator's length limits follow the schema.
- **Database:** `database/schema.sql` shrinks the two Reviews columns. `database/create-and-seed.sql` is regenerated and the demo database is rebuilt. The test database rebuilds itself from `schema.sql` on every run.
- **Tests:**
  - unit tests: `Tests/Rules/ReviewRulesTests`, with exact-text cases added to `InputChecksTests` and `FieldLimitsTests`;
  - integration tests: `Tests/Data/ReviewRepositoryTests` gains Post, ListForBrand and Reply, and `Tests/Data/OrderRepositoryTests` covers the richer `OrderLine`. `SeedColumnLengthTests` keeps the seed limits in step with the schema.
- **Docs:**
  - ADR-0006 gets a dated note: `ReviewRules`, the guarded insert and reply, the `StarRating` control and the build-order row;
  - the US-05 flow gets build notes;
  - the ui-guidelines texts marked *proposed* that this change fixes become final.
