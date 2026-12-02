# report-resolution Specification

## Purpose

Lets the Admin work through Rebrand reports: dismiss one, suspend the product or the brand it is about, and reinstate a Suspended brand (FR-29, SRS Section 5 "Brand verification states" and "Product visibility").

## Requirements

### Requirement: The Reports tab lists every report
The Admin's Reports tab SHALL list every report, 1 click from AdminMainForm (NFR-08), with the columns Reported (yyyy-MM-dd HH:mm), About (the product name, or the brand name for a brand report), Brand and Status (Open, Dismissed or Actioned). Open reports SHALL come first, oldest first, then resolved ones, latest resolved first. The first row SHALL be selected when the tab first loads.

#### Scenario: Seeded reports
- **GIVEN** the freshly built demo database
- **WHEN** the Admin clicks the Reports tab
- **THEN** the Open report on Espadrille Flats is first and selected, and the Dismissed and Actioned ones follow, latest resolved first

#### Scenario: Two Open reports
- **GIVEN** Open reports sent on 2026-11-27 and 2026-12-01
- **WHEN** the tab loads
- **THEN** the one from 2026-11-27 comes first

#### Scenario: No reports
- **GIVEN** there are no reports
- **WHEN** the Admin opens the tab
- **THEN** it shows "No reports yet."

### Requirement: The detail shows what the report is about
For the selected report the tab SHALL show the brand name with its Brand status, the brand's latest reason when it has one, the claim ("The origin tag is false" or "The brand isn't Filipino-owned"), the note, the reporter's full name and the report's date and time. A product report SHALL also show the product name, Product code, Origin line and its catalog state. It SHALL never show the owner-ID image.

#### Scenario: Product report detail
- **WHEN** the Admin selects the seeded report on Espadrille Flats
- **THEN** the detail shows "Bakya Lab" with "✔ Verified Filipino-Owned", "The origin tag is false", the note, "Gina Torres", "Espadrille Flats", its Product code, "PH-Made — Laguna" and "In catalog"

#### Scenario: Brand report detail
- **WHEN** the Admin selects the seeded report on Sinag Skincare
- **THEN** the detail shows "Suspended", the suspension reason, "The brand isn't Filipino-owned" and the note, and no product

### Requirement: An Open report offers the decisions that apply
For an Open report the tab SHALL offer "Dismiss" (selected), "Suspend the product" and "Suspend the brand", then a reason box and the primary button [Resolve report]. "Suspend the product" SHALL be hidden for a brand report, and disabled with "Already suspended by admin" beside it when the product is Admin-suspended. "Suspend the brand" SHALL be disabled with "Only an Approved brand can be suspended" beside it when the brand isn't Approved.

#### Scenario: Product report on an Approved brand
- **WHEN** the Admin selects an Open report on a listed product
- **THEN** all three decisions are enabled and "Dismiss" is selected

#### Scenario: Brand report
- **WHEN** the Admin selects an Open brand report
- **THEN** only "Dismiss" and "Suspend the brand" show

#### Scenario: Brand back in verification
- **GIVEN** an Open report on a product whose brand is now Pending
- **WHEN** the Admin selects it
- **THEN** "Suspend the brand" is disabled with "Only an Approved brand can be suspended", and "Suspend the product" is enabled

#### Scenario: Another report selected
- **GIVEN** the Admin picked "Suspend the brand" and typed a reason
- **WHEN** they select another Open report
- **THEN** "Dismiss" is selected again and the reason box and its error are cleared

### Requirement: Dismissing closes one report
Resolving with "Dismiss" SHALL set that report to Dismissed with no action and its resolved time to now, and change nothing else. It SHALL need no reason and ask no question. The status line SHALL show "Report dismissed." Any text in the reason box SHALL be ignored.

#### Scenario: Dismiss
- **GIVEN** two Open reports on the same product
- **WHEN** the Admin dismisses one
- **THEN** it is Dismissed, the other stays Open, and the product and its brand are unchanged

### Requirement: Suspending a product takes it out of the catalog
Resolving with "Suspend the product" SHALL first ask "Suspend <product name>?" with "Buyers won't see it any more. This can't be undone in the app. Existing orders continue.", [Cancel] (the default) and [Suspend product]. Confirming SHALL mark the product Admin-suspended and leave its Hidden flag alone (Section 5 "Product visibility"). It SHALL need no reason.

#### Scenario: Suspend a product
- **GIVEN** an Open report on Espadrille Flats
- **WHEN** the Admin picks "Suspend the product", clicks [Resolve report] and then [Suspend product]
- **THEN** Espadrille Flats is gone from the catalog, its Seller's Products tab reads "Suspended by admin" with [Hide] disabled, Bakya Lab is still Approved, and the report is Actioned

#### Scenario: In a Buyer's cart
- **GIVEN** a Buyer's cart holds Espadrille Flats
- **WHEN** the Admin suspends it
- **THEN** the cart line shows "Unavailable" and [Checkout] is disabled

#### Scenario: Existing order
- **GIVEN** a Placed order holds Espadrille Flats
- **WHEN** the Admin suspends it
- **THEN** the Seller can still advance the order and the Buyer can still cancel it

#### Scenario: Back out
- **GIVEN** the question is open
- **WHEN** the Admin presses Enter or Esc, or clicks [Cancel]
- **THEN** nothing changes and the decision stays picked

### Requirement: Suspending a brand needs a reason
Resolving with "Suspend the brand" SHALL require a reason of at most 500 characters that isn't blank after trimming, labeled "Reason (required to suspend the brand; the seller sees it)". A blank reason SHALL show "Enter a reason for suspending this brand." beside the box, move focus there and change nothing (NFR-06).

#### Scenario: Blank reason
- **WHEN** the Admin picks "Suspend the brand", leaves only spaces in the reason and clicks [Resolve report]
- **THEN** "Enter a reason for suspending this brand." shows, focus moves to the box, no question opens and nothing changes

### Requirement: Suspending a brand takes it off the marketplace
With a reason, the Admin SHALL be asked "Suspend <brand name>?" with "Its products leave the catalog and its badge disappears. Existing orders continue. You can reinstate it later.", [Cancel] (the default) and [Suspend brand]. Confirming SHALL set the Approved Brand to Suspended, store the trimmed reason and set `ReviewedAt` to now (Section 5).

#### Scenario: Suspend a brand
- **GIVEN** an Open report on a Bakya Lab product
- **WHEN** the Admin picks "Suspend the brand", types "Espadrilles are imported" and confirms with [Suspend brand]
- **THEN** every Bakya Lab product is gone from the catalog, and its Seller can still log in and sees "Suspended" and "Reason from the admin: Espadrilles are imported"

#### Scenario: Carts and orders
- **GIVEN** a cart and a Placed order each hold a Bakya Lab product
- **WHEN** the Admin suspends Bakya Lab
- **THEN** the cart line shows "Unavailable" and blocks Checkout, the Seller can still advance the order and the Buyer can still cancel it

#### Scenario: Origin card
- **GIVEN** Bakya Lab was just Suspended
- **WHEN** anyone checks one of its product codes on the login form
- **THEN** the card's Brand line reads "Brand: Bakya Lab — Suspended"

### Requirement: A suspension resolves every Open report it answers
Suspending a product SHALL set every Open report on that product to Actioned with SuspendProduct. Suspending a brand SHALL set every Open report on the brand and on any of its products to Actioned with SuspendBrand. Each SHALL get the same resolved time. The suspension and the reports SHALL be saved together or not at all. The status line SHALL read "<name> suspended. 2 reports resolved.", or "1 report resolved."

#### Scenario: Product suspension
- **GIVEN** two Open reports on Espadrille Flats, one on another Bakya Lab product and one on Bakya Lab itself
- **WHEN** the Admin suspends Espadrille Flats
- **THEN** its two reports are Actioned with SuspendProduct, the other two stay Open, and the line reads "Espadrille Flats suspended. 2 reports resolved."

#### Scenario: Brand suspension
- **GIVEN** the same four Open reports and one on another brand
- **WHEN** the Admin suspends Bakya Lab
- **THEN** the four are Actioned with SuspendBrand and the other brand's stays Open

#### Scenario: Earlier decisions kept
- **GIVEN** a Dismissed report on Espadrille Flats
- **WHEN** the Admin suspends Espadrille Flats
- **THEN** that report stays Dismissed with its own resolved time

#### Scenario: A fault saves nothing
- **GIVEN** the save fails after the brand was set to Suspended and before the reports were updated
- **WHEN** the Admin suspends the brand
- **THEN** the brand is still Approved and every report is still Open

### Requirement: A resolved report shows its outcome
A resolved report SHALL show no decisions. It SHALL show "Dismissed <yyyy-MM-dd HH:mm>", "Product suspended <yyyy-MM-dd HH:mm>" or "Brand suspended <yyyy-MM-dd HH:mm>" with its resolved time. After a decision the list SHALL reload with the same report selected.

#### Scenario: After a dismissal
- **WHEN** the Admin dismisses a report
- **THEN** that report stays selected, its row reads "Dismissed" and the detail shows "Dismissed" with the current date and time

### Requirement: The Admin reinstates a Suspended brand with a reason
A resolved report whose brand is Suspended SHALL offer "Reason (required to reinstate)" and the primary button [Reinstate <brand name>]. A reason of at most 500 characters SHALL be required. Reinstating SHALL set the Brand to Approved, store the trimmed reason, set `ReviewedAt` to now and show "<brand name> reinstated." It SHALL change no report (Section 5).

#### Scenario: Reinstate a brand
- **GIVEN** the Admin selects the Actioned report on Lakbay Shades
- **WHEN** they type "Listing corrected" and click [Reinstate Lakbay Shades]
- **THEN** "Lakbay Shades reinstated." shows, its Seller's Brand tab shows "✔ Verified Filipino-Owned", its products are back in the catalog unless they are Hidden or Admin-suspended, and the report is still Actioned

#### Scenario: Blank reason
- **WHEN** the Admin clicks [Reinstate Lakbay Shades] with a blank reason
- **THEN** "Enter a reason for reinstating this brand." shows beside the box, focus moves there and the brand stays Suspended

#### Scenario: Suspended product stays suspended
- **GIVEN** a Suspended brand with one Admin-suspended product
- **WHEN** the Admin reinstates the brand
- **THEN** that product still reads "Suspended by admin" and stays out of the catalog

#### Scenario: Brand isn't Suspended
- **WHEN** the Admin selects a resolved report whose brand is Approved, Pending or Rejected
- **THEN** no reinstate button shows

### Requirement: A decision applies only to what the Admin saw
Resolving SHALL change nothing if the report is no longer Open, the product is already Admin-suspended or the brand is no longer Approved. It SHALL then show "This report or its brand has changed. The list has been refreshed." and reload. Reinstating a brand that is no longer Suspended SHALL change nothing, show "This brand is no longer Suspended. The list has been refreshed." and reload.

#### Scenario: Brand re-verified underneath
- **GIVEN** the Admin selected an Open report on an Approved brand
- **AND** its Seller sent the brand back to Pending meanwhile
- **WHEN** the Admin confirms "Suspend the brand"
- **THEN** that message shows, the brand is still Pending, the report is still Open and the list reloads

#### Scenario: Resolved in another copy of the app
- **GIVEN** the report was dismissed in another copy of the app
- **WHEN** the Admin resolves it
- **THEN** that message shows and its earlier decision is kept

### Requirement: A database failure on the Reports tab keeps the Admin's place
If the list can't be read, the tab SHALL keep its last rows and show "Couldn't load the reports. Select the Reports tab again to retry." in red. If a decision can't be saved, nothing SHALL change, the report SHALL stay selected with the decision and reason kept, and the status line SHALL say "Couldn't resolve the report. Try again." or "Couldn't reinstate <brand name>. Try again." in red.

#### Scenario: Database unreachable on resolve
- **GIVEN** an Open report is selected with a reason typed and the database stops responding
- **WHEN** the Admin confirms "Suspend the brand"
- **THEN** "Couldn't resolve the report. Try again." shows in red and the reason is kept

#### Scenario: Database unreachable on load
- **GIVEN** the database stops responding
- **WHEN** the Admin selects the Reports tab
- **THEN** the load message shows in red and any rows already there stay
