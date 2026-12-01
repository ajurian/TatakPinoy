# US-05 · Leave an honest review

**Goal:** "Write a review that helps other buyers."
**User & context:**
- Part A: a signed-in Buyer whose order has arrived. They confirm receipt, then review each product they received.
- Part B: the brand's Seller, who may post one public reply.
**Entry points:** US05-E1 the Buyer clicks [My Orders] in the BuyerMainForm header (or lands there after Checkout, US04-X1). US05-E2 the Seller opens the Reviews tab.
**Success end state:** The review is posted on the product page and counts toward the product's average (US05-X1). The Seller's reply shows under it (US05-X2).
**Other end states:** The order isn't Completed yet, so there's no Review button (US05-S2). The Buyer cancels the review and nothing is saved. The review already exists.
**Out of scope:** Cancelling an order (FR-21) and the Seller advancing an order (FR-22, `btnNextStatus`). This flow only shows where those buttons are. Rebrand reports.
**SRS:** FR-21 (history), FR-22 (Confirm received), FR-23–27; Section 5 "Order rules", "Reviews", "Review quality check"; Appendix A filler phrases; US-05; Section 8 MyOrdersForm, ReviewForm, SellerMainForm.
**Assumptions:**
- Review text holds at most 1,000 characters and a reply at most 500.
- Both ratings start unrated (no stars chosen). Preselecting a rating would make check 1 meaningless.
- When every check passes, the hint label reads "Ready to post." in green.
- A Seller reply can't be edited once posted. FR-26 allows one reply, and the review itself never changes either.

## Part A — Buyer reviews a product

```mermaid
flowchart TD
    US05E1(["US05-E1 · Clicks My Orders"])
    US05S1["US05-S1 · MyOrdersForm"]
    US05D1{"US05-D1 · Selected order Completed?"}
    US05S2["US05-S2 · Items, no Review buttons"]
    US05P1[["US05-P1 · Confirm received"]]
    US05S3["US05-S3 · Items with Review buttons"]
    US05S4["US05-S4 · ReviewForm"]
    US05P2[["US05-P2 · ValidateReview"]]
    US05D2{"US05-D2 · Every check passes?"}
    US05S5["US05-S5 · Hint shown,<br/>Submit disabled"]
    US05S6["US05-S6 · Submit enabled"]
    US05P3[["US05-P3 · Save review"]]
    US05X1(["US05-X1 · Review on the product page"])

    US05E1 --> US05S1
    US05S1 -->|"Select an order"| US05D1
    US05D1 -->|"No"| US05S2
    US05D1 -->|"Yes"| US05S3
    US05S2 -->|"Confirm received, Delivered only"| US05P1
    US05S2 -->|"Select another order"| US05D1
    US05P1 -.->|"Now Completed"| US05S3
    US05S3 -->|"Review on an item"| US05S4
    US05S3 -->|"Select another order"| US05D1
    US05S4 -.->|"Load, rating or text change"| US05P2
    US05P2 --> US05D2
    US05D2 -->|"No"| US05S5
    US05D2 -->|"Yes"| US05S6
    US05S5 -->|"Edit text or rating"| US05P2
    US05S5 -->|"Cancel"| US05S3
    US05S6 -->|"Edit text or rating"| US05P2
    US05S6 -->|"Cancel"| US05S3
    US05S6 -->|"Submit"| US05P3
    US05P3 -.-> US05X1

    classDef terminal fill:#e6eef8,stroke:#35608f,color:#111
    classDef system fill:#f1f1f1,stroke:#777,color:#111
    classDef error fill:#fdecea,stroke:#b3261e,color:#111
    classDef overlay stroke-dasharray:5 4
    class US05E1,US05X1 terminal
    class US05P1,US05P2,US05P3 system
    class US05S5 error
```

## Part B — Seller replies

```mermaid
flowchart TD
    US05E2(["US05-E2 · Seller opens Reviews tab"])
    US05S7["US05-S7 · Reviews tab"]
    US05S8["US05-S8 · Reply box"]
    US05D3{"US05-D3 · Reply entered?"}
    US05P4[["US05-P4 · Save reply"]]
    US05X2(["US05-X2 · Reply shows under the review"])

    US05E2 --> US05S7
    US05S7 -->|"Select a review, Reply"| US05S8
    US05S8 -->|"Post reply"| US05D3
    US05S8 -->|"Cancel"| US05S7
    US05D3 -->|"No: error beside reply"| US05S8
    US05D3 -->|"Yes"| US05P4
    US05P4 -.-> US05X2

    classDef terminal fill:#e6eef8,stroke:#35608f,color:#111
    classDef system fill:#f1f1f1,stroke:#777,color:#111
    class US05E2,US05X2 terminal
    class US05P4 system
```

## Click budget (NFR-08)

| Screen | Path | Clicks |
| --- | --- | --- |
| MyOrdersForm (US05-S1) | BuyerMainForm → [My Orders] | 1 |
| An order's items and history (US05-S2, S3) | [My Orders] → order row | 2 |
| ReviewForm (US05-S4) | [My Orders] → order row → item's [Review] | 3 |
| Reviews tab (US05-S7) | SellerMainForm → Reviews tab | 1 |
| Reply box (US05-S8) | Reviews tab → review row → [Reply] | 3 |

## Steps — Part A

### US05-E1 · Clicks My Orders — Entry
- **Purpose:** Open MyOrdersForm from the header, or arrive from US04-X1 with the new orders selected.
- **Actions:** → US05-S1

### US05-S1 · MyOrdersForm — Screen
- **Purpose:** See every Order and its status history (FR-21).
- **Screen sketch:**
  1. Title "My Orders"
  2. `dgvOrders`: Order # · Brand · Placed (yyyy-MM-dd HH:mm) · Status · Payment · Order total, newest first. The newest row is selected on open.
  3. Detail for the selected order (`dgvOrders.SelectionChanged`):
     - "Ship to" with the address and province;
     - Item subtotal, Shipping fee and Order total;
     - status history (Status · Date and time, oldest first).
  4. Items grid: Product · Qty · Unit price · a Review column (see US05-S2 and US05-S3)
  5. Order buttons: [Cancel order] (Placed only, FR-21) and [Confirm received] (Delivered only). Each is enabled through `OrderStatusRules.Allows`.
- **Actions:** `Select an order` → US05-D1
- **States:** No orders: "You haven't placed any orders yet." with [Browse products] → US03-S1.

### US05-D1 · Selected order Completed? — Decision (system)
- **Checks:** The selected order's Status is `Completed`. Reviews open only then (FR-23).
- **Outcomes:** `No` → US05-S2 · `Yes` → US05-S3

### US05-S2 · Items, no Review buttons — Screen state of US05-S1
- **Purpose:** US-05 criterion 1: no Review button before the order is Completed.
- **Screen sketch:** The Review column is empty for every item (Placed, Packed, Shipped, Delivered or Cancelled). For a Delivered order, **[Confirm received]** is enabled, with the note "Got everything? Confirm to complete the order and review it."
- **Actions:** `Confirm received` (Delivered only) → US05-P1 · `Select another order` → US05-D1

### US05-P1 · Confirm received — System
- **Does:** `OrderStatusService.Change(orderId, ConfirmReceived)`. It runs a guarded UPDATE from Delivered to Completed and writes the history row (Section 5).
- **Feedback:** The row's Status changes to Completed, a new history line appears, and the Review buttons appear.
- **On failure:** If it returns `NotAllowed(current)`: "This order is now <current>." and the row refreshes.
- **Outcomes:** `Now Completed` → US05-S3

### US05-S3 · Items with Review buttons — Screen state of US05-S1
- **Screen sketch:** Each item row of the Completed order shows **[Review]** → US05-S4, or the grey label "Reviewed" if that order item already has its review (one per product per order, FR-23).
- **Actions:** `Review on an item` → US05-S4 · `Select another order` → US05-D1
- **Rules:** A Buyer who orders the same product again gets a new [Review] on the new order's item (Section 5).

### US05-S4 · ReviewForm — Screen
- **Purpose:** Rate the product and the delivery separately and say something useful (FR-24, FR-25).
- **Screen sketch:**
  1. Title "Review <product name>", with the product image and "From order #1042 — Habi Co."
  2. "Product rating" `ratingProduct`: 5 stars, unrated. Help: "How good is the product itself?"
  3. "Delivery rating" `ratingDelivery`: 5 stars, unrated. Help: "Delivery and packaging. This doesn't change the product's rating."
  4. `txtReview`: multi-line, 1,000 characters at most, with the placeholder "What's the fit, material or quality like?" A live count under it: "23 characters (40 minimum)".
  5. `lblHint`: the hint for the first failing check (US05-S5), or "Ready to post." (US05-S6)
  6. Note: "Reviews are public and can't be edited or deleted after posting."
  7. Footer: [Cancel] → US05-S3 · **[Submit]** → US05-P3 (enabled only in US05-S6)
- **Actions:** `Load, rating or text change` → US05-P2
- **Notes:** The stars can be used from the keyboard (arrow keys change the rating), and `lblHint` is announced when it changes.

### US05-P2 · ValidateReview — System
- **Does:** One `ValidateReview()` calls `ReviewQualityCheck.Evaluate(productRating, deliveryRating, txtReview.Text)`. It runs on `Load`, `txtReview.TextChanged` and both rating changes (Section 8). The four checks, in order, with the exact hints (Section 5):
  1. "Rate both the product and the delivery."
  2. "Write at least 40 characters (N more)." (N = 40 − trimmed length)
  3. "Avoid stretched words like 'gandaaaaa'."
  4. "Tell others about the fit, material or quality." (fewer than 20 letters or digits remain after the Appendix A filler phrases are removed)
- **Feedback:** Instant (pure code).
- **Outcomes:** → US05-D2

### US05-D2 · Every check passes? — Decision (system)
- **Checks:** `ReviewQualityResult.Passed`.
- **Outcomes:** `No` → US05-S5 · `Yes` → US05-S6

### US05-S5 · Hint shown, Submit disabled — Screen state of US05-S4
- **Screen sketch:** `lblHint` in red shows only the first failing check's hint. [Submit] is disabled (FR-25).
- **Actions:** `Edit text or rating` → US05-P2 · `Cancel` → US05-S3

### US05-S6 · Submit enabled — Screen state of US05-S4
- **Screen sketch:** `lblHint` reads "Ready to post." in green. [Submit] is enabled.
- **Actions:** `Edit text or rating` → US05-P2 (it can fall back to US05-S5) · `Submit` → US05-P3 · `Cancel` → US05-S3

### US05-P3 · Save review — System
- **Does:** It runs `ReviewQualityCheck.Evaluate` once more as a backstop (ADR-0006). Then `ReviewRepository` inserts the review with the OrderItemId, ProductId, BuyerUserId, both ratings, the trimmed text and `CreatedAt` = now. The unique OrderItemId enforces one review per product per order (Section 9).
- **Feedback:** ReviewForm closes. The item's Review column changes to "Reviewed", and a status line on MyOrdersForm says "Review posted. It's on the product page now."
- **On failure:** A unique-key clash shows "You've already reviewed this item from this order." and returns to US05-S3. A SQL fault shows "Couldn't post your review. Try again." and keeps the form open with the text and ratings.
- **Outcomes:** → US05-X1

### US05-X1 · Review on the product page — End (success)
- ProductDetailForm (US03-S3) lists the review first (newest first), with both ratings, the text and the date.
- The product's average uses only the Product rating of each buyer's Latest review, so it covers each buyer once ("4.5 ★ (12 buyers)").
- If this Buyer had reviewed the product before, that older review now shows "Earlier review" and leaves the average (Section 5).

## Steps — Part B

### US05-E2 · Seller opens Reviews tab — Entry
- **Purpose:** `tabControl.SelectedIndexChanged` loads the reviews of the Seller's Brand's products.
- **Actions:** → US05-S7

### US05-S7 · Reviews tab — Screen
- **Purpose:** Read the brand's reviews and answer them (FR-26).
- **Screen sketch:**
  1. Header and the SellerMainForm tabs, with **Reviews** selected
  2. ☐ "Only reviews without a reply"
  3. Grid: Date · Product · Buyer name · Product rating · Delivery rating · Text (first line) · Reply ("—" or "Replied"), newest first
  4. The selected review in full, and its reply if there is one
  5. **[Reply]** (`btnReply`), enabled only when the review has no reply → US05-S8
- **Actions:** `Select a review, Reply` → US05-S8
- **Rules:** The tab has no Edit or Delete control for a review, and none exists anywhere in the app (FR-26, US-05 criterion 3). The Buyer's name is shown, but not their email or phone (NFR-05).

### US05-S8 · Reply box — Screen state of US05-S7
- **Screen sketch:** Under the selected review:
  1. `txtReply`: multi-line, 500 characters at most
  2. Note: "Replies are public and can't be changed after posting."
  3. [Cancel] → US05-S7 · **[Post reply]** → US05-D3
- **Actions:** `Post reply` → US05-D3 · `Cancel` → US05-S7

### US05-D3 · Reply entered? — Decision (system)
- **Checks:** The trimmed `txtReply` is not blank.
- **Outcomes:** `Yes` → US05-P4 · `No` → US05-S8, with "Write a reply before posting." beside the box

### US05-P4 · Save reply — System
- **Does:** `ReviewRepository` sets `SellerReply` and `ReplyAt` = now, guarded on `SellerReply IS NULL`.
- **On failure:** If 0 rows changed: "This review already has a reply." and the tab refreshes.
- **Outcomes:** → US05-X2

### US05-X2 · Reply shows under the review — End (success)
- The reply shows under the review on the Reviews tab and on ProductDetailForm, labeled "Reply from <brand name>". [Reply] is disabled for that review from now on.

## Edge cases & error paths

| ID / situation | What happens | Goes to |
| --- | --- | --- |
| US05-S1 · The Buyer has no orders | "You haven't placed any orders yet." with [Browse products] | US03-S1 |
| US05-S2 · Order is Cancelled | No Review buttons and no Confirm received, ever | US05-S2 |
| US05-P1 · The order isn't Delivered any more | `NotAllowed`: "This order is now <status>." and the row refreshes | US05-D1 |
| US05-S3 · Item already reviewed from this order | "Reviewed" label instead of [Review] | US05-S3 |
| US05-S4 · Product later Unlisted (brand Suspended) | The review can still be written: it belongs to a Completed order. It shows when the product is listed again. | US05-S4 |
| US05-P2 · The text is "sobrang gandaaaaa ng tela at maayos ang tahi ng damit" | Fails check 3: "Avoid stretched words like 'gandaaaaa'." | US05-S5 |
| US05-P2 · Text of 39 characters after trimming | "Write at least 40 characters (1 more)." | US05-S5 |
| US05-P2 · Text passes but a rating is cleared | Back to check 1: "Rate both the product and the delivery." | US05-S5 |
| US05-P2 · "maayos ang tahi" or "quality seller" in the text | Not removed by the filler check (whole phrases only, word boundaries) | US05-D2 |
| US05-S5 / S6 · Cancel with text or ratings entered | "Discard this review?" [Keep writing] (default) / [Discard]. Discard saves nothing. | US05-S3 |
| US05-P3 · Unique OrderItemId clash | "You've already reviewed this item from this order." | US05-S3 |
| US05-P4 · Review already has a reply | "This review already has a reply." | US05-S7 |

## Acceptance scenarios

- **US05-D1→S2 · No Review before Completed (US-05 criterion 1)**
  Given the Buyer's order is Shipped (or Placed, Packed, Delivered or Cancelled)
  When they select it in My Orders
  Then no item shows a [Review] button
- **US05-S2→P1→S3 · Confirm received opens reviews**
  Given the selected order is Delivered
  When the Buyer clicks [Confirm received]
  Then its status becomes Completed, the history gains a "Completed" line, and each item shows [Review]
- **US05-P2→S5 · Filler-only review is refused (US-05 criterion 2)**
  Given both ratings are chosen
  When the Buyer types only "mabilis dumating, maayos packaging, salamat rider!" (50 characters)
  Then [Submit] stays disabled and the hint says "Tell others about the fit, material or quality."
- **US05-S4→S5 · Ratings come first**
  Given the ReviewForm has just opened
  Then the hint says "Rate both the product and the delivery." and [Submit] is disabled
- **US05-S6→P3→X1 · Post an honest review**
  Given both ratings are chosen and the text is "Maganda ang tela, makapal at hindi kumukupas pagkalaba."
  When the Buyer clicks [Submit]
  Then the item shows "Reviewed", and the review appears first on the product page and counts toward its average
- **US05-X1 · Earlier review**
  Given the Buyer reviewed this product from an earlier order
  When they post a new review from a later order
  Then the older one shows "Earlier review", and the average counts only the new one for this Buyer
- **US05-S7→P4→X2 · Seller replies, cannot edit or delete (US-05 criterion 3)**
  Given a posted review on the Seller's product
  When the Seller opens the Reviews tab
  Then the review has [Reply] but no edit or delete option, and after posting a reply it shows under the review and [Reply] is disabled
- **US05-D3 · Blank reply**
  Given the reply box is open and empty
  When the Seller clicks [Post reply]
  Then "Write a reply before posting." shows beside the box

## Build notes

- US05-D1, S2, P1: `OrderStatusRules.Allows` (buttons) and `OrderStatusService.Change(ConfirmReceived)`.
- US05-P2, P3: `ReviewQualityCheck.Evaluate`. US05-P3, P4: `ReviewRepository`.
- US05-X1: the average query shared with the catalog (US03-P1).
- US05-D1, S2, P1 (change 5, `add-checkout-and-orders`): `MyOrdersForm` builds US05-E1 to US05-P1. `Change` takes the status the row showed as `expected`, so a stale row returns `NotAllowed` and the status line reads "This order is now <status>.". The items grid has no Review column, and US05-S3 to US05-X1 and Part B don't exist yet: change 6 adds the per-row [Review] for Completed orders, ReviewForm and the Seller's Reviews tab.
- US05-S3 to X1 and Part B (change 6, `add-reviews`): `ReviewRules.CellFor` decides the Review column. ReviewForm's live count uses the **trimmed** length ("17 characters (40 minimum)"), so it and check 2's "(N more)" always add up to 40. On StarRating the arrow keys step within 1 to 5 and **never clear** a rating; Delete, Backspace, 0 or clicking the chosen star does. A posted reply shows "Reply posted." on the tab's status line. The Reviews tab's empty states read "No reviews yet." with "Reviews of your products show here." (no reviews, or no Brand yet) and "Every review has a reply." (the filter leaves nothing). The review box is labeled "Your review". While the reply box is open the list and the filter are locked, and a tab switch keeps the box and its text.

## Open questions

- None left open.
