# product-catalog Specification

## Purpose

Lets a Buyer find genuine local products: a catalog of listed products only, with live search, filters by category, Brand region, Origin tag and price, a product page and a brand story page, each showing the "Verified Filipino-Owned" badge (FR-08, FR-11, FR-12 to FR-14, FR-16, NFR-03, SRS Section 5 "Product visibility").

## Requirements

### Requirement: Only listed products reach Buyers
A product SHALL be listed exactly when it isn't Hidden, isn't Admin-suspended and its Brand is Approved (Section 5). The catalog, its search and filters, the brand story page and the product page SHALL show listed products only. Any other product is Unlisted and SHALL never appear there, even when searched for by its exact name.

#### Scenario: Unlisted products stay out
- **GIVEN** a product that is Hidden, one that is Admin-suspended, and one from a Suspended brand
- **WHEN** the Buyer searches for each one's exact name
- **THEN** none of them appears

#### Scenario: Brands that aren't Approved stay out
- **GIVEN** products of a Pending brand and of a Rejected brand, neither Hidden nor Admin-suspended
- **WHEN** the Buyer opens the catalog
- **THEN** none of those products appears

#### Scenario: Approval brings products in
- **GIVEN** a Pending brand with one product that isn't Hidden
- **WHEN** the Admin approves the brand and the Buyer opens the catalog
- **THEN** that product appears with the badge

#### Scenario: Out of stock is still listed
- **GIVEN** a listed product with stock 0
- **WHEN** the Buyer opens the catalog
- **THEN** that product appears, with "Out of stock" on its card (FR-11)

### Requirement: The catalog opens with every listed product
BuyerMainForm SHALL open on the catalog with every filter at its default and focus in the search box. It SHALL show every listed product, newest first, and above the grid the result count, "24 products" or "1 product".

#### Scenario: Buyer logs in
- **WHEN** a Buyer logs in
- **THEN** BuyerMainForm shows every listed product newest first, the count matches the number of cards, and the search box has focus with the placeholder "Search products or brands"

### Requirement: Product cards show the FR-12 facts
Each product card SHALL show the image, the name, the price ("₱1,250.00"), the brand name, the "✔ Verified Filipino-Owned" badge, the Origin tag, and the rating ("4.5 ★ (12 buyers)", or "No reviews yet" when the product has none). A card for a product with stock 0 SHALL also show "Out of stock". Clicking anywhere on a card, or pressing Enter or Space while it has focus, SHALL open the product page.

#### Scenario: Card contents
- **GIVEN** a listed PH-Made product priced 1250 from Habi Co. with Latest reviews from 12 buyers averaging 4.5
- **WHEN** the catalog shows it
- **THEN** its card shows the image, the name, "₱1,250.00", "Habi Co.", "✔ Verified Filipino-Owned", "PH-Made" and "4.5 ★ (12 buyers)"

#### Scenario: Product with no reviews
- **WHEN** the catalog shows a product with no reviews
- **THEN** its card shows "No reviews yet" where the rating would be

#### Scenario: Every card carries the badge (FR-08)
- **WHEN** the catalog shows any number of cards
- **THEN** every card shows "✔ Verified Filipino-Owned", because only Approved brands' products are listed

#### Scenario: Missing image file
- **GIVEN** a listed product whose image file is missing
- **WHEN** the catalog shows it
- **THEN** its card shows "Image file not found" in the image slot and the rest of the card as usual

### Requirement: Search matches product or brand names as the Buyer types
Search SHALL match products whose name or brand name contains the search text, ignoring case and after trimming spaces (FR-13). It SHALL re-run on every change to the text, with no Apply button. Characters such as "%", "_" and "[" SHALL match themselves.

#### Scenario: Search as you type (US-03 criterion 2)
- **GIVEN** the Buyer is on the catalog
- **WHEN** they type "habi" one letter at a time
- **THEN** the grid and the result count update after each keystroke, in under 1 second

#### Scenario: Brand name matches
- **WHEN** the Buyer types "Habi Co."
- **THEN** every listed product of Habi Co. shows, including ones whose names don't contain "Habi"

#### Scenario: Case and spaces ignored
- **WHEN** the Buyer types "  INABEL "
- **THEN** the same products show as for "inabel"

#### Scenario: Wildcard characters are literal
- **WHEN** the Buyer types "%"
- **THEN** only products whose name or brand name contains "%" show, and with none the empty state shows

### Requirement: Filters combine in any way
The filter panel SHALL offer Category ("All categories", then the five Appendix A categories), "Brand from" ("Any region", then the 18 Appendix A regions in order, written "Name (Code)"), "Origin" (PH-Made, PH-Designed and Disclosed Import check boxes) and "Price" (minimum and maximum, ₱0 to ₱100,000; the arrows step by ₱100, and a typed amount applies when the Buyer presses Enter or leaves the box). Changing any filter SHALL re-run the catalog at once (FR-14).

#### Scenario: Filter lists
- **WHEN** the Buyer opens the catalog
- **THEN** Category lists "All categories", "Fashion", "Bags & Accessories", "Footwear", "Beauty", "Crafts & Home", and "Brand from" lists "Any region" then "National Capital Region (NCR)", "Cordillera Administrative Region (CAR)" and the other regions in Appendix A order

#### Scenario: PH-Made from CAR (US-03 criterion 1)
- **GIVEN** the Buyer is on the catalog
- **WHEN** they tick "PH-Made" and pick "Cordillera Administrative Region (CAR)" under "Brand from"
- **THEN** only PH-Made products from approved brands based in CAR show, and each card shows the "Verified Filipino-Owned" badge

#### Scenario: Brand from uses the Brand region
- **GIVEN** a PH-Made product made in "Ilocos Norte" by a brand based in Benguet
- **WHEN** the Buyer picks "Cordillera Administrative Region (CAR)" under "Brand from"
- **THEN** that product shows, and it doesn't show under "Ilocos Region (I)"

#### Scenario: Origin boxes combine with OR
- **WHEN** the Buyer ticks "PH-Designed" and "Disclosed Import"
- **THEN** products with either tag show, and no PH-Made product shows

#### Scenario: No Origin box ticked
- **WHEN** every Origin box is unticked
- **THEN** products with all three tags show

#### Scenario: Filter groups combine with AND
- **WHEN** the Buyer picks "Bags & Accessories", ticks "PH-Made" and types "tote"
- **THEN** only products meeting all three show

#### Scenario: Price range is inclusive
- **WHEN** the minimum is ₱800 and the maximum ₱1,300
- **THEN** products priced ₱800.00, ₱1,250.00 and ₱1,300.00 show, and ones priced ₱799.00 and ₱1,350.00 don't

### Requirement: The price range can never be invalid
The price range SHALL default to ₱0 to ₱100,000. When the minimum is raised above the maximum, the maximum SHALL move up to match it. When the maximum is lowered below the minimum, the minimum SHALL move down to match it.

#### Scenario: Minimum above maximum
- **GIVEN** the maximum is ₱1,000
- **WHEN** the Buyer sets the minimum to ₱1,500
- **THEN** the maximum becomes ₱1,500

#### Scenario: Maximum below minimum
- **GIVEN** the minimum is ₱1,500
- **WHEN** the Buyer sets the maximum to ₱500
- **THEN** the minimum becomes ₱500

### Requirement: An empty result says so and offers to clear the filters
When no listed product matches, the grid SHALL be replaced by the centred text "No products match these filters" with a [Clear filters] button under it. The filters SHALL keep their values. [Clear filters], in the empty state and in the filter panel, SHALL reset the search text and every filter to its default.

#### Scenario: No matches (US-03 criterion 3)
- **GIVEN** the Buyer has filters that no product meets (for example "Disclosed Import" and "Brand from" "Caraga (XIII)")
- **WHEN** the grid refreshes
- **THEN** it shows "No products match these filters" with [Clear filters], and clicking it brings the full catalog back

#### Scenario: Clear from the panel
- **GIVEN** the Buyer has typed a search and set every filter
- **WHEN** they click [Clear filters] in the filter panel
- **THEN** the search box is empty, Category reads "All categories", "Brand from" reads "Any region", no Origin box is ticked, the price range is ₱0 to ₱100,000, and every listed product shows

### Requirement: A failed refresh keeps the last results
If the catalog query fails, the grid SHALL keep its last results and the status line above it SHALL show "Couldn't refresh the catalog. Try again." in red. The next successful refresh SHALL clear that line.

#### Scenario: Database unreachable while filtering
- **GIVEN** the catalog shows 24 products
- **AND** the database becomes unreachable
- **WHEN** the Buyer ticks "PH-Made"
- **THEN** the 24 cards stay and "Couldn't refresh the catalog. Try again." shows

### Requirement: The catalog refreshes in under 1 second with 100 products
With 100 listed products, each search keystroke or filter change SHALL refresh the grid and count in under 1 second (NFR-03). A refresh SHALL NOT move focus out of the control being used.

#### Scenario: 100 products
- **GIVEN** 100 listed products
- **WHEN** the Buyer types in the search box or ticks a filter
- **THEN** the grid and count update in under 1 second, and the search box or check box keeps focus

### Requirement: The Buyer sorts the catalog
Above the grid the catalog SHALL offer "Sort by" with "Newest first", "Price: low to high", "Price: high to low" and "Highest rated", on "Newest first" when BuyerMainForm opens (FR-15). Picking one SHALL reorder the products that match the filters at once, with no Apply button, and change neither which products show nor the result count. Products that tie SHALL be newest first.

#### Scenario: Price low to high
- **GIVEN** three listed products priced ₱1,250.00, ₱299.00 and ₱850.00
- **WHEN** the Buyer picks "Price: low to high"
- **THEN** they show in the order ₱299.00, ₱850.00, ₱1,250.00

#### Scenario: Price high to low with a tie
- **GIVEN** products priced ₱850.00 (older), ₱850.00 (newer) and ₱1,250.00
- **WHEN** the Buyer picks "Price: high to low"
- **THEN** the ₱1,250.00 one is first, then the newer ₱850.00 one, then the older

#### Scenario: Back to newest
- **GIVEN** the catalog is sorted by price
- **WHEN** the Buyer picks "Newest first"
- **THEN** the products show newest first again

### Requirement: Highest rated follows the rating on the card
"Highest rated" SHALL order products by the average Product rating as the card shows it, with one decimal, highest first, then by the buyer count, larger first. Products with no reviews SHALL come last.

#### Scenario: Average, then buyers
- **GIVEN** cards showing "4.5 ★ (2 buyers)", "5.0 ★ (1 buyer)", "No reviews yet" and "4.5 ★ (12 buyers)"
- **WHEN** the Buyer picks "Highest rated"
- **THEN** they show in the order "5.0 ★ (1 buyer)", "4.5 ★ (12 buyers)", "4.5 ★ (2 buyers)", "No reviews yet"

#### Scenario: Same average on the card
- **GIVEN** averages of 4.54 from 2 buyers and 4.46 from 12 buyers, both shown as "4.5 ★"
- **WHEN** the Buyer picks "Highest rated"
- **THEN** the one with 12 buyers comes first

#### Scenario: After posting a review
- **GIVEN** the catalog is sorted by "Highest rated"
- **WHEN** the Buyer posts a review in My Orders that changes a product's average and closes My Orders
- **THEN** the catalog shows the new average and order

#### Scenario: Ratings can't be read
- **GIVEN** the ratings couldn't be read from the database
- **WHEN** the Buyer picks "Highest rated"
- **THEN** the cards stay as they were and "Couldn't refresh the catalog. Try again." shows in red

### Requirement: The sort stays until the Buyer changes it
The picked sort SHALL stay through every search, filter change, refresh, product page, cart and Checkout. [Clear filters] SHALL leave it alone. Logging in SHALL start on "Newest first".

#### Scenario: Filter while sorted
- **GIVEN** the catalog is sorted by "Price: low to high"
- **WHEN** the Buyer ticks "PH-Made"
- **THEN** only PH-Made products show, cheapest first

#### Scenario: Clear filters keeps the sort
- **GIVEN** the Buyer picked "Price: low to high" and a category
- **WHEN** they click [Clear filters]
- **THEN** every listed product shows, cheapest first, and "Sort by" still reads "Price: low to high"

### Requirement: Sorting is as fast as filtering
With 100 listed products, picking a sort SHALL reorder the grid in under 1 second (NFR-03). Focus SHALL stay in the "Sort by" box, and the grid SHALL scroll to its top when the order changed.

#### Scenario: 100 products
- **GIVEN** 100 listed products
- **WHEN** the Buyer picks each sort in turn
- **THEN** each reorder takes under 1 second and the box keeps focus

### Requirement: The product page shows the product's facts
Clicking a card SHALL open the product page, titled with the product name. It SHALL show the image, name, price, category, the brand name as a link with the badge, the Origin line ("Origin: PH-Made — Benguet" or "Origin: PH-Designed — Made in Vietnam"), the materials, the description, and the stock line ("12 in stock", "1 in stock" or "Out of stock") (FR-16, FR-11).

#### Scenario: PH-Made product page
- **GIVEN** a listed PH-Made product made in Benguet with 12 in stock
- **WHEN** the Buyer clicks its card
- **THEN** the product page opens with its name as the title and shows "Origin: PH-Made — Benguet", "12 in stock", the brand link with "✔ Verified Filipino-Owned", and its materials and description

#### Scenario: PH-Designed product page
- **WHEN** the Buyer opens a PH-Designed product made in Vietnam
- **THEN** the page shows "Origin: PH-Designed — Made in Vietnam"

#### Scenario: Out of stock product page
- **GIVEN** a listed product with stock 0
- **WHEN** the Buyer opens it
- **THEN** the stock line reads "Out of stock"

#### Scenario: Close keeps the catalog as it was
- **GIVEN** the Buyer filtered the catalog and scrolled down before opening a card
- **WHEN** they close the product page
- **THEN** the catalog shows the same filters, results and scroll position

### Requirement: A product that left the catalog doesn't open
If the product is no longer listed when the Buyer opens its card, the page SHALL NOT open. A dialog SHALL say "This product is no longer in the catalog.", and the catalog SHALL refresh.

#### Scenario: Hidden after the catalog loaded
- **GIVEN** the catalog shows a product
- **AND** its Seller hides it from another copy of the app
- **WHEN** the Buyer clicks its card
- **THEN** "This product is no longer in the catalog." shows, and after closing it the product is gone from the grid

### Requirement: The brand story page shows the brand and its listed products
The brand link on the product page SHALL open the brand story page, titled with the brand name. It SHALL show the logo, the brand name with the badge, "Based in <province>, <region name> (<code>)", the story, and every listed product of the brand as cards, newest first. A brand with none SHALL show "This brand has no products in the catalog right now." (FR-16).

#### Scenario: Brand story (US03-S1→S3→S4)
- **GIVEN** the Buyer opens a product's detail
- **WHEN** they click the brand link
- **THEN** the brand story page shows the brand's story, "Based in Benguet, Cordillera Administrative Region (CAR)", the badge, and every listed product of that brand, and none of its Hidden or Admin-suspended ones

#### Scenario: Brand with no listed products
- **GIVEN** an Approved brand whose only products are all Hidden (reached from a product page opened before they were hidden)
- **WHEN** the brand story page loads
- **THEN** it shows "This brand has no products in the catalog right now."

#### Scenario: Brand left the catalog after the product page opened
- **GIVEN** the Buyer is on a product page
- **AND** the brand was suspended or sent back to Pending since the page opened
- **WHEN** they click the brand link
- **THEN** the brand page doesn't open, and a dialog says "This brand is no longer in the catalog."

### Requirement: A card on the brand page opens that product on the same product page
Clicking a card on the brand story page SHALL close the brand page and show that product on the product page that opened it. Closing the brand page SHALL return to the product page unchanged. The Buyer SHALL never be more than two windows deep from BuyerMainForm here.

#### Scenario: Card on the brand page
- **GIVEN** the Buyer opened product A, then its brand page
- **WHEN** they click product B's card on the brand page
- **THEN** the brand page closes and the product page now shows product B

#### Scenario: Close the brand page
- **WHEN** the Buyer closes the brand page
- **THEN** the product page still shows the product it showed before

### Requirement: The product and brand pages are within the click budget
The product page SHALL open with 1 click from BuyerMainForm (a card) and the brand story page with 2 (a card, then the brand link) (NFR-08).

#### Scenario: Click budget
- **WHEN** the Buyer clicks a card and then the brand link
- **THEN** the brand story page is open after 2 clicks

### Requirement: The catalog stays calm
The catalog, product page and brand page SHALL show no autoplay media, animation, pop-up, promo or urgency wording. Stock SHALL be stated as a fact ("12 in stock", "Out of stock") (NFR-09).

#### Scenario: Browsing
- **WHEN** the Buyer browses, filters and opens products without acting further
- **THEN** nothing on screen moves, blinks or pops up, and no "Only N left" text appears
