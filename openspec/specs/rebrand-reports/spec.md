# rebrand-reports Specification

## Purpose

Lets a Buyer report a suspected Rebrand violation, a false Origin tag or a brand that isn't Filipino-owned, with a note for the Admin (FR-28, SRS Section 5 "Rebrand violations").

## Requirements

### Requirement: The product page opens the report dialog
The product page SHALL have a secondary button [Report…] in its footer, left of [Close]. It SHALL open a dialog titled "Report a suspected rebrand", 2 clicks from BuyerMainForm (NFR-08). Opening or closing it SHALL leave the product page as it was.

#### Scenario: Open the dialog
- **GIVEN** the Buyer opened "Espadrille Flats" from the catalog
- **WHEN** they click [Report…]
- **THEN** "Report a suspected rebrand" opens over the product page, with focus on the first choice

#### Scenario: Cancel sends nothing
- **GIVEN** the Buyer has typed a note
- **WHEN** they click [Cancel], press Esc or close the window
- **THEN** no report is saved and the product page shows as before

### Requirement: The Buyer picks which claim is false
Under "What's false?" the dialog SHALL offer "The origin tag of <product name>", selected, and "<brand name> being Filipino-owned". These are the two Rebrand violations of Section 5. The first SHALL make a report on the product and its brand, and the second a report on the brand alone.

#### Scenario: Product report
- **GIVEN** the dialog is open for "Espadrille Flats" of Bakya Lab
- **WHEN** the Buyer keeps "The origin tag of Espadrille Flats", writes a note and clicks [Send report]
- **THEN** an Open report on Espadrille Flats and Bakya Lab is saved with the note, the Buyer and the current date and time

#### Scenario: Brand report
- **WHEN** the Buyer picks "Bakya Lab being Filipino-owned", writes a note and clicks [Send report]
- **THEN** an Open report on Bakya Lab with no product is saved

#### Scenario: Names with an ampersand
- **GIVEN** a product named "Salt & Shell Soap"
- **WHEN** the dialog opens for it
- **THEN** the choice reads "The origin tag of Salt & Shell Soap"

### Requirement: The dialog says what is not a violation
The dialog SHALL show the product's Origin line, for example "Tagged: PH-Made — Laguna", and the help text "An honestly tagged Disclosed Import is allowed. Report a tag only if it's false." It SHALL also show "Only the admin sees your report."

#### Scenario: Disclosed Import product
- **WHEN** the dialog opens for a Disclosed Import made in China
- **THEN** it shows "Tagged: Disclosed Import — Made in China" and the help text

### Requirement: A report needs a note
The note SHALL be required, trimmed before it is saved, and at most 1000 characters. When [Send report] is clicked with a blank or spaces-only note, "Tell the admin what you noticed." SHALL show beside the note, focus SHALL move to it and nothing SHALL be saved (NFR-06). The error SHALL clear as soon as the note changes.

#### Scenario: Blank note
- **WHEN** the note is only spaces and the Buyer clicks [Send report]
- **THEN** "Tell the admin what you noticed." shows beside the note, focus moves there, the choice is kept and nothing is saved

#### Scenario: Longest note
- **WHEN** the Buyer sends a note of exactly 1000 characters
- **THEN** it is saved whole, and the box accepts no 1001st character

### Requirement: A sent report is confirmed on the product page
After a report is saved, the dialog SHALL close and the product page's status line SHALL show "Report sent. The admin will check it." in green. The product SHALL stay in the catalog until the Admin acts.

#### Scenario: Report sent
- **WHEN** the Buyer sends a report on Espadrille Flats
- **THEN** the dialog closes, "Report sent. The admin will check it." shows under [Add to cart], and Espadrille Flats is still in the catalog

### Requirement: One Open report per Buyer and target
While a Buyer's report on a product is Open, they SHALL NOT be able to send another on that product. The same SHALL hold for their report on a brand. The dialog SHALL stay open with every entry kept and show "You already reported <name>. The admin hasn't decided yet." in red. After the report is resolved they SHALL be able to report again.

#### Scenario: Second report while the first is Open
- **GIVEN** the Buyer has an Open report on Espadrille Flats
- **WHEN** they send another with "The origin tag of Espadrille Flats"
- **THEN** "You already reported Espadrille Flats. The admin hasn't decided yet." shows, the dialog stays open with the note kept, and no second report is saved

#### Scenario: Another target
- **GIVEN** the Buyer has an Open report on Espadrille Flats
- **WHEN** they report Bakya Lab as not Filipino-owned, or another Bakya Lab product
- **THEN** that report is saved

#### Scenario: Another Buyer
- **GIVEN** one Buyer has an Open report on Espadrille Flats
- **WHEN** another Buyer reports it
- **THEN** that report is saved

#### Scenario: After the first is resolved
- **GIVEN** the Buyer's report on Espadrille Flats was Dismissed
- **WHEN** they report it again
- **THEN** a new Open report is saved

### Requirement: A product that left the catalog can still be reported
A report SHALL be saved even if the product or its brand left the catalog after the product page opened, so a Seller can't avoid a report by hiding the product.

#### Scenario: Hidden while the dialog is open
- **GIVEN** the Buyer has the dialog open for a product
- **AND** its Seller hides that product from another copy of the app
- **WHEN** the Buyer sends the report
- **THEN** it is saved as Open

### Requirement: A failed send keeps the Buyer's entries
If the report can't be saved, the dialog SHALL stay open with every entry kept and show "Couldn't send your report. Try again." in red. [Send report] SHALL be disabled while a send is running, so a double click sends one report.

#### Scenario: Database unreachable
- **GIVEN** the database can't be reached
- **WHEN** the Buyer clicks [Send report]
- **THEN** "Couldn't send your report. Try again." shows, and the choice and note are kept

#### Scenario: Double click
- **WHEN** the Buyer double-clicks [Send report]
- **THEN** exactly one report is saved

### Requirement: Sellers never see reports
No Seller screen SHALL show a report, its note or who sent it (NFR-05). A Seller SHALL see only the outcome: "Suspended by admin" on a product, or the brand's suspension and its reason.

#### Scenario: Seller of a reported product
- **GIVEN** Espadrille Flats has an Open report
- **WHEN** Bakya Lab's Seller opens every tab
- **THEN** nothing shows that a report exists
