# origin-card Specification

## Purpose

Proves where a product came from: a plain-text origin card in the fixed SRS Section 5 format, shown on the product page, and a "Check a product code" box on the login form that shows the current card to anyone (FR-32, FR-34, US-06).

## Requirements

### Requirement: The origin card has a fixed six-line format
The origin card SHALL be plain text of exactly six lines, joined by line breaks, in this order: "TATAK PINOY ORIGIN CARD", "Code: <Product code>", "Brand: <brand name> — <brand status text>", "Origin: <origin text>", "Brand region: <region code>" and "Status as of: <yyyy-MM-dd>" (Section 5).

#### Scenario: The Section 5 example
- **GIVEN** product TP-000123 of the Approved brand "Habi Co." in region CAR, tagged PH-Made and made in Benguet
- **WHEN** its card is made with the date 2026-12-03
- **THEN** the card reads exactly:
  ```
  TATAK PINOY ORIGIN CARD
  Code: TP-000123
  Brand: Habi Co. — Verified Filipino-Owned
  Origin: PH-Made — Benguet
  Brand region: CAR
  Status as of: 2026-12-03
  ```

#### Scenario: The date ignores the PC's regional settings
- **GIVEN** the PC's date format is not year-month-day
- **WHEN** a card is made with the date 2026-12-03
- **THEN** its line reads "Status as of: 2026-12-03"

### Requirement: The origin line states where the product was made
For PH-Made the origin line SHALL read "Origin: PH-Made — <province>". For PH-Designed and Disclosed Import it SHALL read "Origin: <tag> — Made in <country>" (Section 5).

#### Scenario: PH-Designed
- **WHEN** the card is made for a PH-Designed product made in Vietnam
- **THEN** its origin line reads "Origin: PH-Designed — Made in Vietnam"

#### Scenario: Disclosed Import
- **WHEN** the card is made for a Disclosed Import product made in China
- **THEN** its origin line reads "Origin: Disclosed Import — Made in China"

### Requirement: The Brand line shows the brand's status
The Brand line SHALL show "Verified Filipino-Owned" when the brand is Approved, "Pending verification" when it is Pending, "Rejected" when it is Rejected and "Suspended" when it is Suspended (Section 5).

#### Scenario: Suspended brand
- **WHEN** the card is made for a product of the Suspended brand "Habi Co."
- **THEN** its Brand line reads "Brand: Habi Co. — Suspended"

#### Scenario: Pending brand
- **WHEN** the card is made for a product of a Pending brand
- **THEN** its Brand line ends with "— Pending verification"

#### Scenario: Rejected brand
- **WHEN** the card is made for a product of a Rejected brand
- **THEN** its Brand line ends with "— Rejected"

### Requirement: The product page shows the product code and its origin card
The product page SHALL show, under the product image, the Product code in large monospace and a [Show origin card] link. The link SHALL show the product's origin card in monospace, with "Status as of" today, and change to [Hide origin card], which hides the card again (FR-32).

#### Scenario: Origin card on the product page (US-06 criterion 1)
- **GIVEN** a Buyer is on a product page
- **WHEN** they click [Show origin card]
- **THEN** the page shows the six-line card with the brand, its verification status, the origin tag with where it was made, the brand region and "Status as of" with today's date

#### Scenario: Hide the card
- **GIVEN** the origin card shows on the product page
- **WHEN** the Buyer clicks [Hide origin card]
- **THEN** the card is hidden and the link reads [Show origin card]

#### Scenario: Product code under the image
- **WHEN** the Buyer opens the product page of TP-000123
- **THEN** "TP-000123" shows under the product image

### Requirement: Anyone can check a product code on the login form
The login form SHALL have a separate "Check a product code" group, usable without logging in. It SHALL hold the text "Got a Tatak Pinoy product? Enter the code shown on its product page.", a code box of at most 20 characters with the placeholder "TP-000123", and a [Check] button. Pressing Enter in the code box SHALL run the check (FR-34).

#### Scenario: Enter runs the check
- **GIVEN** the code box holds a product's code
- **WHEN** the user presses Enter in the code box
- **THEN** the check runs, as with [Check], and no login is attempted

### Requirement: A known code opens the card with today's status
Checking a code SHALL look it up after trimming spaces only, ignoring letter case. It SHALL find any product with that code, whether or not it is listed. It SHALL open the "Origin card" dialog with the card in monospace, "Status as of" today, and the note "This is the status today." (FR-34).

#### Scenario: Check a product code (US-06 criterion 2)
- **GIVEN** someone on the login form, not logged in
- **WHEN** they enter a product's code and click [Check]
- **THEN** the "Origin card" dialog shows that product's card with today's status and today's date

#### Scenario: Lower case and spaces
- **WHEN** someone checks " tp-000123 " and product TP-000123 exists
- **THEN** the dialog shows the card for TP-000123

#### Scenario: Unlisted product still has a card
- **GIVEN** a product that is Hidden, or whose brand is Pending after re-verification
- **WHEN** its code is checked
- **THEN** the dialog shows its card, with the brand's real status on the Brand line

#### Scenario: Suspended brand's card
- **GIVEN** a product whose brand is Suspended
- **WHEN** its code is checked
- **THEN** the Brand line reads "Brand: <name> — Suspended"

#### Scenario: Login fields untouched
- **GIVEN** the user typed an email before checking a code
- **WHEN** they close the "Origin card" dialog
- **THEN** the email is still there and no login happened

### Requirement: An unknown code says so
When no product has the entered code, a dialog SHALL show "No product has the code <code>." with the code as entered after trimming, followed by "Check the code on the product page. It starts with TP- and has 6 digits." No other normalization SHALL be applied, so "TP-123" and "123" are not found. Closing the dialog SHALL return to the code box with its text selected.

#### Scenario: Unknown code
- **GIVEN** no product has the code TP-000999
- **WHEN** someone checks "TP-000999"
- **THEN** the dialog says "No product has the code TP-000999.", and after closing it the code box still holds "TP-000999", all selected

#### Scenario: Short form not expanded
- **GIVEN** product TP-000123 exists
- **WHEN** someone checks "TP-123"
- **THEN** the dialog says "No product has the code TP-123."

### Requirement: An empty code box is refused beside the field
Checking with a blank or spaces-only code box SHALL show "Enter a product code, for example TP-000123." in red beside the box, open no dialog, and clear when the box's text changes (NFR-06).

#### Scenario: Empty box
- **GIVEN** the code box is empty
- **WHEN** someone clicks [Check]
- **THEN** "Enter a product code, for example TP-000123." shows beside the box and no dialog opens

### Requirement: A failed lookup says so beside the box
If the database can't be reached during a check, the login form SHALL show "Couldn't check the code. Try again." beside the code box and keep the entered code.

#### Scenario: Database unavailable
- **GIVEN** the database can't be reached
- **WHEN** someone checks a code
- **THEN** "Couldn't check the code. Try again." shows beside the box and the code stays in it

### Requirement: The card is reachable within the click budget
The Product code SHALL be on the product page, 1 click from the Buyer's catalog, and the card SHALL show there with 1 more click. The "Origin card" dialog SHALL open with 1 click from the login form with no login (NFR-08).

#### Scenario: Click budget
- **WHEN** someone types a code on the login form and clicks [Check]
- **THEN** the "Origin card" dialog is open after 1 click

#### Scenario: Click budget from the catalog
- **WHEN** a Buyer clicks a product card and then [Show origin card]
- **THEN** the origin card shows after 2 clicks
