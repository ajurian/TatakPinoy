# product-management Specification

## Purpose

Lets a Seller add, edit, hide and unhide their Brand's products, each with an honest Origin tag and the place it was made, and makes sure only an Approved Brand can add products (FR-06, FR-10, SRS Section 5 "Origin tags" and "Product visibility").

## Requirements

### Requirement: The Products tab lists the Brand's products
SellerMainForm's Products tab SHALL list every product of the Seller's Brand, newest first, with the columns Code, Name, Category, Price, Stock, Origin tag and Catalog. Price SHALL read like "₱1,250.00". A product with stock 0 SHALL show "Out of stock" in the Stock column (FR-11). The list SHALL reload when the tab is selected and after ProductEditForm closes.

#### Scenario: Seller sees their products
- **GIVEN** a Seller whose Approved Brand has 3 products
- **WHEN** they select the Products tab
- **THEN** the 3 products show newest first with their Product code, name, category, price, stock, Origin tag and catalog state, and no other Brand's product appears

#### Scenario: Out of stock row
- **GIVEN** one of the Brand's products has stock 0
- **WHEN** the Products tab loads
- **THEN** that row's Stock column reads "Out of stock"

#### Scenario: No products yet
- **GIVEN** an Approved Brand with no products
- **WHEN** the Seller selects the Products tab
- **THEN** the list area shows "You haven't added any products yet."

#### Scenario: Tab fails to load
- **GIVEN** the database can't be reached
- **WHEN** the Seller selects the Products tab
- **THEN** the status line shows "Couldn't load your products. Select the Products tab again to retry." in red

### Requirement: Each row states its catalog state
The Catalog column SHALL show "Suspended by admin" when the product is Admin-suspended. Otherwise it SHALL show "Hidden" when the Seller hid it, "Not in catalog" when the Brand is not Approved, and "In catalog" when none of these apply. "Suspended by admin" SHALL be red, "Hidden" and "Not in catalog" grey.

#### Scenario: Each state's label
- **WHEN** the Products tab shows these products
- **THEN** each row's Catalog column reads:

| Brand status | Hidden | Admin-suspended | Catalog column |
| --- | --- | --- | --- |
| Approved | no | no | In catalog |
| Approved | yes | no | Hidden |
| Approved | no | yes | Suspended by admin |
| Approved | yes | yes | Suspended by admin |
| Pending | no | no | Not in catalog |
| Suspended | yes | no | Hidden |

#### Scenario: Re-verification takes products out
- **GIVEN** an Approved Brand whose products all read "In catalog"
- **WHEN** the Seller changes a Verified field and the Brand goes back to Pending
- **THEN** every product that isn't Hidden or Admin-suspended reads "Not in catalog"

### Requirement: Only an Approved Brand can add products
[Add Product] SHALL be enabled exactly when the Seller's Brand is Approved. Otherwise it SHALL be disabled, with a note beside it that depends on the Brand status. Saving a new product SHALL also be refused unless the Brand is Approved at that moment (FR-06, Section 5).

#### Scenario: Pending brand can't add products (US-01 criterion 2)
- **GIVEN** the Seller's brand is Pending
- **WHEN** they open the Products tab
- **THEN** [Add Product] is disabled with the note "Waiting for verification"

#### Scenario: Note for each Brand status
- **WHEN** the Seller opens the Products tab
- **THEN** [Add Product] and its note follow the Brand status:

| Brand status | [Add Product] | Note |
| --- | --- | --- |
| No brand yet | disabled | Waiting for verification |
| Pending | disabled | Waiting for verification |
| Rejected | disabled | Brand rejected — see the Brand tab |
| Suspended | disabled | Brand suspended by admin — see the Brand tab |
| Approved | enabled | (none) |

#### Scenario: Approved brand can add products
- **GIVEN** the Seller's brand is Approved
- **WHEN** they open the Products tab
- **THEN** [Add Product] is enabled and shows no note

#### Scenario: Brand leaves Approved while the form is open
- **GIVEN** the Seller opened [Add Product] while Approved
- **AND** the brand went back to Pending before they saved (for example, from a second copy of the app)
- **WHEN** they click [Save product]
- **THEN** no product is added, a dialog says "Your brand isn't approved right now, so the product wasn't added.", and the Products tab shows [Add Product] disabled with its note

### Requirement: Existing products stay editable whatever the Brand status
The Seller SHALL be able to open and save any of their Brand's products with [Edit product] or by double-clicking its row, whatever the Brand status and whether or not the product is Hidden or Admin-suspended. Saving SHALL NOT change the product's Hidden or Admin-suspended flags, so an edit never puts a product back in the catalog.

#### Scenario: Edit while Pending
- **GIVEN** a Pending Brand with an existing product
- **WHEN** the Seller edits that product's description and saves
- **THEN** the new description is stored and the row still reads "Not in catalog"

#### Scenario: Edit an Admin-suspended product
- **GIVEN** an Admin-suspended product
- **WHEN** the Seller edits its materials and saves
- **THEN** the new materials are stored and the row still reads "Suspended by admin"

### Requirement: The product form holds the FR-10 fields
ProductEditForm SHALL hold name, category, price, stock, description, materials, an image, and a required Origin tag with its Made in field (FR-10). Category SHALL be picked from the five Appendix A categories and the Origin tag from PH-Made, PH-Designed and Disclosed Import, in that order. The form SHALL be titled "Add a product" for a new product and "Edit product" otherwise, with the footer [Cancel] [Save product].

#### Scenario: Add form
- **WHEN** the Seller clicks [Add Product]
- **THEN** a form titled "Add a product" opens with every FR-10 field empty, the category list "Fashion", "Bags & Accessories", "Footwear", "Beauty", "Crafts & Home", and the Origin tag list "PH-Made", "PH-Designed", "Disclosed Import"

#### Scenario: Edit form is prefilled
- **WHEN** the Seller opens [Edit product] on an existing product
- **THEN** the form is titled "Edit product" and every field shows the stored value, including the image preview and the Made in place

### Requirement: The Origin tag decides which Made in field shows
Picking PH-Made SHALL show "Province where made", a dropdown of the 85 Appendix A entries A to Z. Picking PH-Designed or Disclosed Import SHALL show "Made in", a country text box. The field that doesn't apply SHALL be removed from the form. Under the Origin tag, the form SHALL show the picked tag's meaning from SRS Section 5.

#### Scenario: PH-Made shows the province
- **WHEN** the Seller picks "PH-Made"
- **THEN** "Province where made" shows with 85 entries A to Z, the country box is gone, and the help reads "Made in the Philippines, by the brand or by any local partner or workshop"

#### Scenario: PH-Designed shows the country
- **WHEN** the Seller picks "PH-Designed"
- **THEN** the "Made in" country box shows, the province dropdown is gone, and the help reads "Designed by the brand, made outside the Philippines by a partner manufacturer"

#### Scenario: Disclosed Import shows the country
- **WHEN** the Seller picks "Disclosed Import"
- **THEN** the "Made in" country box shows and the help reads "Not designed by the brand; bought finished from abroad and resold"

#### Scenario: Country kept between the two import tags
- **GIVEN** the Seller typed "Vietnam" with PH-Designed picked
- **WHEN** they switch to Disclosed Import
- **THEN** the "Made in" box still holds "Vietnam"

### Requirement: Product fields are checked before saving
On [Save product], the form SHALL trim every text field and check the fields below. Each failure SHALL show its message beside the field, keep every entry, move focus to the first failing field and save nothing (NFR-06). A text field over its limit SHALL show "Use at most N characters." with N its limit. Price SHALL accept ₱0.00 to ₱100,000.00 in steps of one centavo, and stock 0 to 10,000.

#### Scenario: Each field has its message and limit
- **WHEN** a field is blank, missing, zero or over its limit on Save
- **THEN** the matching message shows beside that field:

| Field | Message when blank, missing or zero | Most characters |
| --- | --- | --- |
| Name | "Enter the product name." | 100 |
| Category | "Pick a category." | — |
| Price | "Enter a price above ₱0.00." | — |
| Description | "Describe the product." | 2000 |
| Materials | "List the materials." | 200 |
| Image | "Choose a product image." | — |
| Origin tag | "Pick an origin tag." | — |
| Province where made (PH-Made) | "Pick the province where it's made." | — |
| Made in (PH-Designed, Disclosed Import) | "Enter the country where it's made." | 60 |

#### Scenario: Several fields blank
- **WHEN** Save is clicked with the name blank and no Origin tag picked
- **THEN** "Enter the product name." and "Pick an origin tag." both show, focus moves to the name, and nothing is saved

#### Scenario: Stock of zero is allowed
- **WHEN** the Seller saves a product with stock 0 and every other field valid
- **THEN** it saves, and its row reads "Out of stock"

### Requirement: Made in can never be the Philippines for PH-Designed or Disclosed Import
For PH-Designed and Disclosed Import, the "Made in" country SHALL be refused when it names the Philippines (SRS Section 5, Section 9). The check SHALL ignore case, spaces and punctuation and SHALL refuse "Philippines", "The Philippines", "Republic of the Philippines", "Pilipinas", "Filipinas", "PH", "PHL" and "RP". The message SHALL be "Pick PH-Made for a product made in the Philippines."

#### Scenario: Philippines refused
- **GIVEN** the Seller picked "PH-Designed"
- **WHEN** they type "philippines" as Made in and click [Save product]
- **THEN** "Pick PH-Made for a product made in the Philippines." shows beside the field and nothing is saved

#### Scenario: Other spellings refused
- **WHEN** Made in is "The Philippines", "Republic of the Philippines", "PH" or "Pilipinas" with Disclosed Import picked
- **THEN** each is refused with the same message

#### Scenario: Another country accepted
- **WHEN** Made in is " Vietnam " with PH-Designed picked
- **THEN** the product saves with Made in "Vietnam"

### Requirement: Made in stores the place the tag calls for
The saved product SHALL store its Made in place as the picked province for PH-Made and the trimmed country for PH-Designed and Disclosed Import (SRS Section 9). Only the field shown for the picked tag SHALL be saved.

#### Scenario: PH-Made stores the province
- **WHEN** the Seller saves a PH-Made product with "Benguet" picked
- **THEN** the stored Origin tag is "PH-Made" and Made in is "Benguet"

#### Scenario: Switching tags drops the old place
- **GIVEN** a PH-Made product made in "Benguet"
- **WHEN** the Seller switches it to "PH-Designed", types "Vietnam" and saves
- **THEN** the stored Origin tag is "PH-Designed" and Made in is "Vietnam"

### Requirement: Only readable PNG or JPG product images are accepted
[Browse…] SHALL offer PNG and JPG files only. A chosen file that can't be read as an image SHALL show "Choose a PNG or JPG image." beside the image field and leave the field unchanged. A readable file SHALL show as a preview.

#### Scenario: Unreadable file
- **WHEN** the Seller picks a file named "bag.png" that is not really an image
- **THEN** "Choose a PNG or JPG image." shows beside the image field and no preview appears

### Requirement: The product image is copied into the Images folder
On save, a newly chosen product image SHALL be copied into the app's Images folder (products) and the product SHALL store only its relative path (NFR-12). An image the Seller didn't change SHALL keep its stored path. If the save fails or is refused, the copy SHALL be deleted again.

#### Scenario: Image copied on save
- **WHEN** the Seller saves a new product with an image chosen from their Pictures folder
- **THEN** the product's image path is a relative path under the Images folder's products subfolder, and the file there is a copy of the chosen one

#### Scenario: Refused save leaves no file
- **WHEN** a save is refused because the brand is no longer Approved
- **THEN** no new file remains in the Images folder

### Requirement: A saved product gets its Product code and appears in the list
A new product SHALL be stored with the current time as its creation time. The database SHALL give it its Product code ("TP-" and the ID padded to six digits). After a save, the form SHALL close and the Products tab SHALL reload with the status line "<name> added." for a new product or "<name> saved." for an edit.

#### Scenario: Add a product
- **GIVEN** an Approved Brand
- **WHEN** the Seller fills every field for "Inabel Throw" and clicks [Save product]
- **THEN** the form closes, "Inabel Throw added." shows in the status line, and the product is first in the list with a code like "TP-000071" and "In catalog"

#### Scenario: Save fails
- **GIVEN** the database fails during the save
- **WHEN** the Seller clicks [Save product]
- **THEN** a dialog says "The product couldn't be saved. Nothing was changed.", the form stays open with every entry kept, and no image copy remains

### Requirement: A stock edit can't undo a sale made meanwhile
Saving an edited product SHALL write only if its stock is still what the form loaded. If the stock changed in the meantime (an order was placed or cancelled), nothing SHALL be saved. The stock field SHALL then show the current stock, with "The stock changed to N while you were editing. Check it and save again." beside it.

#### Scenario: Stock changed underneath
- **GIVEN** the Seller opened a product with stock 12
- **AND** an order took 2 before they saved
- **WHEN** they change the price and click [Save product]
- **THEN** nothing is saved, the stock field shows 10, and "The stock changed to 10 while you were editing. Check it and save again." shows beside it

#### Scenario: Save after the warning
- **GIVEN** the stale-stock message is showing with the current stock 10
- **WHEN** the Seller clicks [Save product] again
- **THEN** the product saves with stock 10 and the new price

### Requirement: The Seller hides and unhides products
For the selected product, the Products tab SHALL offer [Hide] when it is visible and [Unhide] when it is Hidden. Hiding SHALL take it out of the catalog and show "<name> is hidden. Buyers can't see it now." Unhiding SHALL show "<name> is no longer hidden." Only the Seller SHALL change the Hidden flag (Section 5).

#### Scenario: Hide a product
- **GIVEN** a product reading "In catalog"
- **WHEN** the Seller selects it and clicks [Hide]
- **THEN** its row reads "Hidden", the status line shows "<name> is hidden. Buyers can't see it now.", and it no longer appears in the Buyer catalog

#### Scenario: Unhide a product
- **GIVEN** a Hidden product of an Approved Brand
- **WHEN** the Seller clicks [Unhide]
- **THEN** its row reads "In catalog", the status line shows "<name> is no longer hidden.", and Buyers can find it again

#### Scenario: Unhide while the Brand is Pending
- **GIVEN** a Hidden product of a Pending Brand
- **WHEN** the Seller clicks [Unhide]
- **THEN** its row reads "Not in catalog", and it stays out of the Buyer catalog until the Brand is approved

#### Scenario: Hide fails
- **GIVEN** the database fails
- **WHEN** the Seller clicks [Hide]
- **THEN** the status line shows "Couldn't change <name>. Try again." in red and the row is unchanged

### Requirement: The Seller can't change an Admin-suspended product's visibility
When the selected product is Admin-suspended, [Hide] or [Unhide] SHALL be disabled, with the note "Suspended by admin — only the admin can change this." beside it (Section 5, Section 8).

#### Scenario: Suspended product locked
- **GIVEN** a product the Admin suspended
- **WHEN** the Seller selects it on the Products tab
- **THEN** its row reads "Suspended by admin" in red, and [Hide] is disabled with "Suspended by admin — only the admin can change this."

### Requirement: ProductEditForm is two clicks from SellerMainForm
The Products tab SHALL be one click from SellerMainForm and ProductEditForm two clicks: the Products tab, then [Add Product] or [Edit product] (NFR-08).

#### Scenario: Click budget
- **GIVEN** an Approved Seller on SellerMainForm's Brand tab
- **WHEN** they click the Products tab and then [Add Product]
- **THEN** ProductEditForm is open after 2 clicks
