# Spec Delta

## ADDED Requirements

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
