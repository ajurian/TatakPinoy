# margin-calculator Specification

## Purpose

Lets a Seller see what one product leaves them after the 5% Platform fee, its product cost and its packaging cost, updated live as they type (FR-31, SRS Section 5 "Money").

## Requirements

### Requirement: The margin calculator is on the Dashboard tab
The Seller's Dashboard tab SHALL show a "Margin calculator" group with the boxes "Price (₱)", "Product cost (₱)" and "Packaging cost (₱)", all empty at first, and under them the results "Platform fee (5%)", "Net profit" and "Margin". It SHALL need 1 click from SellerMainForm (NFR-08). Every Seller SHALL have it, whatever their Brand status and even with no Brand.

#### Scenario: Open the calculator
- **WHEN** a Seller clicks the Dashboard tab
- **THEN** the three boxes are empty and the three results show "—"

#### Scenario: Seller with no Brand
- **GIVEN** a Seller who hasn't submitted a brand
- **WHEN** they open the Dashboard tab and fill in the three amounts
- **THEN** the results show

### Requirement: The results update live
The results SHALL recompute on every change to any of the three boxes, with no button.

#### Scenario: Typing updates the results
- **GIVEN** the price is 1250, the product cost 600 and the packaging cost 40
- **WHEN** the Seller changes the packaging cost to 100
- **THEN** the Net profit changes from ₱547.50 to ₱487.50 without any other click

### Requirement: The fee is 5% of the price
The Platform fee SHALL be 5% of the price, rounded to 2 decimals with halves rounded away from zero, as it is for an order (Section 5 "Money").

#### Scenario: Plain case
- **WHEN** the price is 1250, the product cost 600 and the packaging cost 40
- **THEN** the Platform fee shows ₱62.50

#### Scenario: Half rounds up
- **WHEN** the price is 10.10 and both costs are 0
- **THEN** the Platform fee shows ₱0.51 and the Net profit ₱9.59

### Requirement: Net profit and Margin come from the price and costs
Net profit SHALL be the price minus the Platform fee, the product cost and the packaging cost. Shipping SHALL never be part of it. Margin SHALL be the Net profit as a percentage of the price, shown with one decimal.

#### Scenario: Profit
- **WHEN** the price is 1250, the product cost 600 and the packaging cost 40
- **THEN** the Net profit shows ₱547.50 and the Margin shows 43.8%

#### Scenario: Break-even
- **WHEN** the price is 100, the product cost 90 and the packaging cost 5
- **THEN** the Net profit shows ₱0.00, the Margin shows 0.0% and no loss message shows

#### Scenario: Price of 0
- **WHEN** the price is 0, the product cost 10 and the packaging cost 0
- **THEN** the Net profit shows −₱10.00 and the Margin shows "—"

### Requirement: A loss is said in words
When the Net profit is below zero, it SHALL show with a minus sign before the peso sign, in red, with "Loss at this price" in red under the results. The Margin SHALL show its minus sign too, unless it rounds to 0.0%.

#### Scenario: Loss
- **WHEN** the price is 100, the product cost 100 and the packaging cost 20
- **THEN** the Net profit shows −₱25.00 in red, the Margin shows −25.0%, and "Loss at this price" shows in red

#### Scenario: Loss too small for the Margin
- **WHEN** the price is 1000, the product cost 950.30 and the packaging cost 0
- **THEN** the Net profit shows −₱0.30 in red, "Loss at this price" shows, and the Margin shows 0.0%

#### Scenario: Loss fixed
- **GIVEN** "Loss at this price" is showing
- **WHEN** the Seller raises the price until the Net profit is ₱0.00 or more
- **THEN** the message disappears and the Net profit is no longer red

### Requirement: The results wait for all three amounts
While any box is blank or has an error, all three results SHALL show "—". A blank box SHALL show no error, and the help line "Fill in all three amounts. Type 0 if there's no cost." SHALL show under the boxes at all times.

#### Scenario: Packaging cost not typed yet
- **GIVEN** the price is 1250 and the product cost is 600
- **WHEN** the packaging cost is blank
- **THEN** the results show "—" and no error shows

#### Scenario: No packaging cost
- **GIVEN** the price is 1250 and the product cost is 600
- **WHEN** the Seller types 0 as the packaging cost
- **THEN** the Net profit shows ₱587.50 and the Margin 47.0%

### Requirement: Amounts can be typed the way people write them
The calculator SHALL ignore "₱", commas and spaces in an amount, and SHALL leave the typed text as it is. A box holding only those characters SHALL count as blank.

#### Scenario: Same amount, different ways
- **WHEN** the price is typed as "1250", "1,250", " 1250.00 " or "₱1,250.00"
- **THEN** each gives the same results

#### Scenario: Only the peso sign so far
- **WHEN** a box holds only "₱"
- **THEN** no error shows and the results show "—"

### Requirement: An amount that can't be used shows its error beside the box
On every change, a box whose text isn't a number from 0 up with at most 2 decimals (zeros at the end don't count) SHALL show "Enter an amount like 1,250.00." beside it, and one above ₱100,000.00 SHALL show "Enter ₱100,000.00 or less." The error SHALL clear as soon as the text is blank or valid (NFR-06).

#### Scenario: Not a number
- **WHEN** the Seller types "abc" as the product cost
- **THEN** "Enter an amount like 1,250.00." shows beside that box in red and the results show "—"

#### Scenario: Negative or too many decimals
- **WHEN** a box holds "-50" or "10.555"
- **THEN** "Enter an amount like 1,250.00." shows beside it

#### Scenario: Zeros at the end
- **WHEN** a box holds "10.500"
- **THEN** it counts as 10.50 and no error shows

#### Scenario: Above the limit
- **WHEN** a box holds "100000.01"
- **THEN** "Enter ₱100,000.00 or less." shows beside it

#### Scenario: Two errors at once
- **WHEN** the price is "abc" and the packaging cost is "-1"
- **THEN** both boxes show their own error

### Requirement: The calculator saves nothing and keeps its entries
The calculator SHALL never change a product, an order or any saved data. Its entries SHALL stay while the Seller moves between tabs and SHALL be gone after logging out.

#### Scenario: Tab switch
- **GIVEN** the three amounts are filled in
- **WHEN** the Seller opens the Orders tab and comes back
- **THEN** the amounts and results are still there

#### Scenario: Log out
- **GIVEN** the three amounts are filled in
- **WHEN** the Seller logs out and logs in again
- **THEN** the boxes are empty
