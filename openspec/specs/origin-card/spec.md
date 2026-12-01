# origin-card Specification

## Purpose

Proves where a product came from: a plain-text origin card in the fixed SRS Section 5 format, carried in a QR that any phone camera can read without internet, and a "Check a product code" box on the login form that shows the current card to anyone (FR-32, FR-34, US-06).

## Requirements

### Requirement: The origin card has a fixed seven-line format
The origin card SHALL be plain text of exactly seven lines, joined by line breaks, in this order: "TATAK PINOY ORIGIN CARD", "Code: <Product code>", "Brand: <brand name> — <brand status text>", "Origin: <origin text>", "Brand region: <region code>", "Status as of: <yyyy-MM-dd>" and "Check this code in the Tatak Pinoy app for the current status." (Section 5).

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
  Check this code in the Tatak Pinoy app for the current status.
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

### Requirement: The product page shows a scannable QR of the card
The product page SHALL show, under the product image, a QR of at least 200 × 200 pixels holding the card with "Status as of" set to the day it is drawn. Under the QR it SHALL show the Product code in large monospace and the caption "Scan with any phone camera to see where this product was made." (FR-32).

#### Scenario: QR shows and scans (US-06 criterion 1)
- **GIVEN** a Buyer opens a product page
- **WHEN** they scan the QR with a phone's stock camera app
- **THEN** the phone shows the card with the brand, its verification status, "Status as of" with today's date, the origin tag with where it was made and the brand region, and the "—" characters show correctly

#### Scenario: Product code under the QR
- **WHEN** the Buyer opens the product page of TP-000123
- **THEN** "TP-000123" shows under the QR, and the QR's accessible name is "QR origin card for TP-000123"

### Requirement: The QR text reads correctly on phones
The QR SHALL encode the card as UTF-8 with no byte-order mark and no ECI header, at error correction level M, so a phone camera shows "—" and the line breaks without garbling (ADR-0007).

#### Scenario: Dash survives the scan
- **GIVEN** a product page's QR
- **WHEN** it is scanned with an Android phone's stock camera app
- **THEN** every "—" shows as a dash and the card shows as seven lines, with no stray characters before "TATAK PINOY ORIGIN CARD"

### Requirement: The card text can be read without a phone
The product page SHALL have a [Show card text] link that shows the exact card the QR holds, in monospace, and hides it again on a second click.

#### Scenario: Card text without a phone
- **GIVEN** a product page
- **WHEN** the Buyer clicks [Show card text]
- **THEN** the page shows the same seven lines the QR holds

### Requirement: A QR failure leaves the card text available
If the QR can't be drawn, the QR area SHALL show "QR unavailable" in place of the image, and [Show card text] SHALL still show the card.

#### Scenario: QR generation fails
- **GIVEN** drawing the QR fails
- **WHEN** the product page opens
- **THEN** the QR area shows "QR unavailable", the rest of the page shows normally, and [Show card text] still shows the card

### Requirement: Anyone can check a product code on the login form
The login form SHALL have a separate "Check a product code" group, usable without logging in. It SHALL hold the text "Got a Tatak Pinoy product? Enter the code printed under its QR.", a code box of at most 20 characters with the placeholder "TP-000123", and a [Check] button. Pressing Enter in the code box SHALL run the check (FR-34).

#### Scenario: Enter runs the check
- **GIVEN** the code box holds a product's code
- **WHEN** the user presses Enter in the code box
- **THEN** the check runs, as with [Check], and no login is attempted

### Requirement: A known code opens the card with today's status
Checking a code SHALL look it up after trimming spaces only, ignoring letter case. It SHALL find any product with that code, whether or not it is listed. It SHALL open the "Origin card" dialog with the card in monospace, "Status as of" today, and the note "This is the status today. A printed card shows the status on its 'Status as of' date." (FR-34).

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
When no product has the entered code, a dialog SHALL show "No product has the code <code>." with the code as entered after trimming, followed by "Check the code printed under the QR. It starts with TP- and has 6 digits." No other normalization SHALL be applied, so "TP-123" and "123" are not found. Closing the dialog SHALL return to the code box with its text selected.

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
The QR SHALL be on the product page, 1 click from the Buyer's catalog, and the "Origin card" dialog SHALL open with 1 click from the login form with no login (NFR-08).

#### Scenario: Click budget
- **WHEN** someone types a code on the login form and clicks [Check]
- **THEN** the "Origin card" dialog is open after 1 click
