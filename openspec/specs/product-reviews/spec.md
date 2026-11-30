# product-reviews Specification

## Purpose

Shows each product's reviews to Buyers and computes its average Product rating from each buyer's Latest review only, so that every buyer counts once and older reviews stay visible but labeled (FR-16, FR-24, FR-27, SRS Section 5 "Reviews").

## Requirements

### Requirement: The average uses each buyer's Latest review only
A product's average SHALL be the mean of the Product rating of each buyer's Latest review of that product: the one with the latest posting time, whichever order it came from. The buyer count SHALL be the number of distinct buyers who reviewed it. Delivery ratings SHALL NOT count (FR-24, Section 5). When two of a buyer's reviews share a posting time, the one saved last SHALL count.

#### Scenario: One review per buyer
- **GIVEN** a product reviewed by two buyers with Product ratings 4 and 5
- **WHEN** its rating shows
- **THEN** it reads "4.5 ★ (2 buyers)"

#### Scenario: A buyer's newer review replaces their older one
- **GIVEN** buyer A reviewed a product with Product rating 2 from one order and later with 5 from a second order
- **AND** buyer B reviewed it with Product rating 4
- **WHEN** its rating shows
- **THEN** it reads "4.5 ★ (2 buyers)", counting A's 5 and B's 4 only

#### Scenario: Delivery rating ignored
- **GIVEN** a product's only review has Product rating 5 and Delivery rating 1
- **WHEN** its rating shows
- **THEN** it reads "5.0 ★ (1 buyer)"

#### Scenario: One decimal
- **GIVEN** three buyers' Latest reviews have Product ratings 4, 4 and 5
- **WHEN** the rating shows
- **THEN** it reads "4.3 ★ (3 buyers)"

#### Scenario: No reviews
- **WHEN** a product has no reviews
- **THEN** its rating reads "No reviews yet"

### Requirement: The card and the product page show the same average
The rating on a product's card and on its product page SHALL be computed by the same rule and SHALL always agree.

#### Scenario: Same text in both places
- **GIVEN** a product whose card reads "4.5 ★ (12 buyers)"
- **WHEN** the Buyer opens its product page
- **THEN** the page's average also reads "4.5 ★ (12 buyers)"

### Requirement: Reviews belong to one exact product
A product's average and review list SHALL include only reviews of that exact product, never reviews of other products, even from the same brand or with the same name (FR-27).

#### Scenario: No pooling
- **GIVEN** two products of the same brand, only the first of which has reviews
- **WHEN** the Buyer opens the second product's page
- **THEN** it shows "No reviews yet" and lists no reviews

### Requirement: The product page lists every review newest first
The product page SHALL list every review of the product, newest first, each with its Product rating, Delivery rating, text and posting date ("2026-12-03"). A review that is not its buyer's Latest review SHALL carry the label "Earlier review". A review with a Seller reply SHALL show the reply under it, labeled "Reply from <brand name>" (Section 5, US05-X1, US05-X2).

#### Scenario: Newest first with both ratings
- **GIVEN** a product with reviews posted on 2026-10-10 and 2026-10-13
- **WHEN** the Buyer opens its product page
- **THEN** the 2026-10-13 review is listed first, and each shows its Product rating, Delivery rating, text and date

#### Scenario: Earlier review labeled
- **GIVEN** buyer A reviewed the product from two orders
- **WHEN** the Buyer opens its product page
- **THEN** both of A's reviews are listed, the older one labeled "Earlier review" and the newer one not

#### Scenario: Seller reply under its review
- **GIVEN** a review that Habi Co. replied to with "Salamat, Ana! We're making the inner pocket deeper in the next batch."
- **WHEN** the Buyer opens the product page
- **THEN** that text shows under the review, labeled "Reply from Habi Co."

#### Scenario: No reviews on the page
- **WHEN** the Buyer opens a product with no reviews
- **THEN** the average reads "No reviews yet" and the list is empty

### Requirement: Reviews can't be changed from the product page
The product page SHALL offer no way to edit or delete a review or a reply, and SHALL NOT show a reviewer's email or phone number (FR-26, NFR-05).

#### Scenario: Read-only reviews
- **WHEN** any user views a product's reviews
- **THEN** no edit or delete control appears for any review or reply, and no email or phone number is shown
