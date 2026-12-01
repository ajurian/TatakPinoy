# review-posting Specification

## Purpose

Lets a Buyer review each product they received from a Completed order, once per product per order, with a separate Product rating and Delivery rating and text that passes the live Review quality check (FR-23, FR-24, FR-25, FR-27, SRS Section 5 "Reviews", US-05).

## Requirements

### Requirement: Reviews open only for a Completed order
In My Orders, the selected Order's items grid SHALL have a Review column. For a Completed Order, each item SHALL show [Review], or the grey label "Reviewed" when that order item already has a Review. For a Placed, Packed, Shipped, Delivered or Cancelled Order, the column SHALL be empty for every item (FR-23, US05-D1).

#### Scenario: No Review before Completed (US-05 criterion 1)
- **GIVEN** the Buyer's order is Shipped
- **WHEN** they select it in My Orders
- **THEN** no item shows a [Review] button

#### Scenario: Every non-Completed status hides it
- **GIVEN** the Buyer has orders that are Placed, Packed, Delivered and Cancelled
- **WHEN** they select each one in turn
- **THEN** no item of any of them shows a [Review] button

#### Scenario: Confirm received opens reviews (US05-S2→P1→S3)
- **GIVEN** the selected order is Delivered
- **WHEN** the Buyer clicks [Confirm received]
- **THEN** its status becomes Completed, the history gains a "Completed" line, and each item shows [Review]

#### Scenario: Already reviewed from this order
- **GIVEN** a Completed order whose Inabel Throw item the Buyer has reviewed
- **WHEN** they select that order
- **THEN** that item shows "Reviewed" in grey instead of [Review]

### Requirement: One review per product per order
A Buyer SHALL be able to review a product once for each Completed order item of it. A Buyer who orders the same product again SHALL get a new [Review] on the new order's item, and a second review of the same order item SHALL be refused (FR-23, Section 5 "Reviews").

#### Scenario: Same product, second order
- **GIVEN** the Buyer reviewed the Inabel Throw from Completed order #1040
- **AND** a later order #1042 with the Inabel Throw is Completed
- **WHEN** they select order #1042
- **THEN** its Inabel Throw item shows [Review], and order #1040's shows "Reviewed"

#### Scenario: Second review of the same order item
- **GIVEN** an order item already has its Review
- **WHEN** another Review of that order item is posted
- **THEN** it is refused with "You've already reviewed this item from this order." and nothing is saved

### Requirement: [Review] opens the ReviewForm for that item
[Review] SHALL open the ReviewForm for that order item within 3 clicks of the catalog (NFR-08). It SHALL be titled "Review <product name>" and show the product image and "From order #<order no.> — <brand name>". It SHALL open even if the product has since become Unlisted.

#### Scenario: Open the form (US05-S3→S4)
- **GIVEN** order #1042 from Habi Co. is Completed and holds the Inabel Throw
- **WHEN** the Buyer clicks [Review] on that item
- **THEN** the "Review Inabel Throw" form opens with the product image and "From order #1042 — Habi Co."

#### Scenario: Product Unlisted since the order
- **GIVEN** a Completed order's product whose Brand is now Suspended
- **WHEN** the Buyer clicks [Review] on that item
- **THEN** the ReviewForm opens and the review can be posted

### Requirement: The ReviewForm takes two ratings and text
The form SHALL have a "Product rating" with the help "How good is the product itself?" and a "Delivery rating" with the help "Delivery and packaging. This doesn't change the product's rating.", each a choice of 1 to 5 stars that starts unrated. The review box SHALL accept at most 1,000 characters, show the placeholder "What's the fit, material or quality like?", and show a live count of the trimmed text under it: "23 characters (40 minimum)" (FR-24, US05-S4).

#### Scenario: Both ratings start unrated
- **WHEN** the ReviewForm opens
- **THEN** both ratings show no stars chosen

#### Scenario: Live count
- **WHEN** the Buyer has typed "Maganda ang tela." (17 characters)
- **THEN** the count reads "17 characters (40 minimum)"

#### Scenario: One character
- **WHEN** the Buyer has typed one letter
- **THEN** the count reads "1 character (40 minimum)"

#### Scenario: 1,000 characters at most
- **WHEN** the Buyer types or pastes text longer than 1,000 characters
- **THEN** the box keeps only the first 1,000

#### Scenario: Ratings from the keyboard
- **GIVEN** the Product rating has focus and is unrated
- **WHEN** the Buyer presses the Right arrow three times
- **THEN** the Product rating is 3 stars

#### Scenario: Clearing a rating
- **GIVEN** the Product rating is 4 stars
- **WHEN** the Buyer clicks the fourth star again, or presses Delete
- **THEN** the Product rating is unrated

### Requirement: The quality check runs live and gates Submit
The form SHALL run the Review quality check when it opens and whenever the text or either rating changes. While a check fails, the hint SHALL show the first failing check's hint from SRS Section 5 in red and [Submit] SHALL be disabled. When every check passes, the hint SHALL read "Ready to post." in green and [Submit] SHALL be enabled (FR-25, US05-P2 to S6).

#### Scenario: Ratings come first (US05-S4→S5)
- **GIVEN** the ReviewForm has just opened
- **THEN** the hint says "Rate both the product and the delivery." and [Submit] is disabled

#### Scenario: Filler-only review is refused (US-05 criterion 2)
- **GIVEN** both ratings are chosen
- **WHEN** the Buyer types only "mabilis dumating, maayos packaging, salamat rider!" (50 characters)
- **THEN** [Submit] stays disabled and the hint says "Tell others about the fit, material or quality."

#### Scenario: Too short
- **GIVEN** both ratings are chosen
- **WHEN** the trimmed text is 39 characters
- **THEN** the hint says "Write at least 40 characters (1 more)." and [Submit] is disabled

#### Scenario: Stretched word
- **GIVEN** both ratings are chosen
- **WHEN** the text is "sobrang gandaaaaa ng tela at maayos ang tahi ng damit"
- **THEN** the hint says "Avoid stretched words like 'gandaaaaa'." and [Submit] is disabled

#### Scenario: Every check passes
- **GIVEN** both ratings are chosen
- **WHEN** the text is "Maganda ang tela, makapal at hindi kumukupas pagkalaba."
- **THEN** the hint reads "Ready to post." in green and [Submit] is enabled

#### Scenario: A rating cleared after passing
- **GIVEN** the hint reads "Ready to post."
- **WHEN** the Buyer clears the Delivery rating
- **THEN** the hint says "Rate both the product and the delivery." and [Submit] is disabled

### Requirement: The form says a review is permanent
The form SHALL show the note "Reviews are public and can't be edited or deleted after posting." above its footer, and SHALL offer no way to edit or delete a review once posted (Section 5 "Reviews", FR-26).

#### Scenario: Permanence note
- **WHEN** the ReviewForm opens
- **THEN** "Reviews are public and can't be edited or deleted after posting." shows above [Cancel] and [Submit]

### Requirement: Cancelling with entries asks first
[Cancel], Esc or the close box SHALL close the form at once when no rating is chosen and the text is blank. Otherwise it SHALL ask "Discard this review?" with [Keep writing] as the default and [Discard]. [Discard] SHALL close the form and save nothing; anything else SHALL keep the form open with its entries.

#### Scenario: Keep writing
- **GIVEN** the Buyer chose a Product rating
- **WHEN** they press Esc and then Enter
- **THEN** the form stays open with the rating kept

#### Scenario: Discard
- **GIVEN** the Buyer typed text
- **WHEN** they click [Cancel] and then [Discard]
- **THEN** the form closes, no review is saved and the item still shows [Review]

#### Scenario: Nothing entered
- **WHEN** the Buyer clicks [Cancel] on a fresh form
- **THEN** it closes without asking

### Requirement: Posting saves the review exactly once
[Submit] SHALL run the quality check again and save the review only if it passes. The review SHALL be saved only for an order item of the Buyer's own Completed order, for that item's product, with both ratings, the trimmed text and the posting date and time. A posted review SHALL never change (Section 5 "Reviews", US05-P3).

#### Scenario: Post an honest review (US05-S6→P3→X1)
- **GIVEN** both ratings are chosen and the text is "Maganda ang tela, makapal at hindi kumukupas pagkalaba."
- **WHEN** the Buyer clicks [Submit]
- **THEN** the form closes, the item shows "Reviewed", My Orders shows "Review posted. It's on the product page now." in green, and the review appears first on the product page and counts toward its average

#### Scenario: Text saved trimmed
- **WHEN** the Buyer posts text with spaces before and after it
- **THEN** the saved text has no leading or trailing spaces

#### Scenario: Not the Buyer's Completed order
- **WHEN** a review is posted for an order item of an order that isn't Completed, or of another Buyer's order
- **THEN** nothing is saved

#### Scenario: Padded text never saved
- **WHEN** a review whose text fails the Review quality check reaches the save
- **THEN** nothing is saved

### Requirement: A newer review replaces the older one in the average
After a Buyer posts a review of a product they reviewed before, the product page SHALL label the older review "Earlier review" and the average SHALL count only the newer one for that Buyer (FR-24, Section 5 "Reviews").

#### Scenario: Earlier review (US05-X1)
- **GIVEN** the Buyer reviewed this product with Product rating 2 from an earlier order
- **WHEN** they post a new review with Product rating 5 from a later order
- **THEN** the older one shows "Earlier review", and the average counts only the 5 for this Buyer

### Requirement: Post failures say so
If the order item already has a review, the form SHALL close, My Orders SHALL show "You've already reviewed this item from this order." in red and the item SHALL show "Reviewed". If the review can't be saved for another reason, the form SHALL stay open with its ratings and text and show "Couldn't post your review. Try again." in red.

#### Scenario: Reviewed from another copy of the app
- **GIVEN** the Buyer has the same item's ReviewForm open in two copies of the app and posts from the first
- **WHEN** they click [Submit] in the second
- **THEN** it closes, "You've already reviewed this item from this order." shows in red, and the item shows "Reviewed"

#### Scenario: Database unavailable
- **GIVEN** the ReviewForm is ready to post and the database becomes unreachable
- **WHEN** the Buyer clicks [Submit]
- **THEN** "Couldn't post your review. Try again." shows in red and the ratings and text are kept

### Requirement: The catalog follows a posted review
After My Orders closes, if a review was posted there, the catalog SHALL refresh so the product's card shows its new average, keeping its filters.

#### Scenario: First review of a product
- **GIVEN** a product whose card reads "No reviews yet"
- **WHEN** the Buyer posts a review with Product rating 5 and closes My Orders
- **THEN** the card reads "5.0 ★ (1 buyer)"
