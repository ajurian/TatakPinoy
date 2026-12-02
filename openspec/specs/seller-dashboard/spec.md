# seller-dashboard Specification

## Purpose

Lets a Seller see how their own Brand is selling: its orders by status, Total sales, the Platform fee, Net earnings, and Shipping fees shown separately (FR-30, SRS Section 5 "Money").

## Requirements

### Requirement: The Dashboard tab shows the Brand's sales
The Seller's Dashboard tab SHALL show a "Sales" group for the Seller's own Brand, beside the margin calculator. It SHALL need 1 click from SellerMainForm (NFR-08). It SHALL show no buyer's name, address, email or phone (NFR-05).

#### Scenario: Open the Dashboard
- **WHEN** the Seller clicks the Dashboard tab
- **THEN** the Brand's sales show on the left and the margin calculator on the right

#### Scenario: Brand's orders only
- **GIVEN** two Brands each have orders
- **WHEN** one Brand's Seller opens the Dashboard tab
- **THEN** the counts and amounts come only from that Brand's orders

### Requirement: Orders are counted by status
The Sales group SHALL start with the line "Orders" and list under it the six Order statuses Placed, Packed, Shipped, Delivered, Completed and Cancelled, in that order, each with its number of orders. A status with no orders SHALL show 0.

#### Scenario: Seeded Habi Co.
- **GIVEN** a Brand with 1 Placed, 1 Delivered and 2 Completed orders
- **WHEN** its Seller opens the Dashboard tab
- **THEN** the list under "Orders" reads Placed 1, Packed 0, Shipped 0, Delivered 1, Completed 2, Cancelled 0

### Requirement: Total sales count every order except Cancelled
"Total sales" SHALL be the sum of the Item subtotals of every order except Cancelled, whether Paid or Unpaid. The help line "Every order except Cancelled, paid or not." SHALL show under the amounts.

#### Scenario: Unpaid COD order counts
- **GIVEN** a Brand has a Completed order with Item subtotal ₱840.00 and an Unpaid, Packed COD order with Item subtotal ₱560.00
- **WHEN** its Seller opens the Dashboard tab
- **THEN** Total sales shows ₱1,400.00

#### Scenario: Cancelled order left out
- **GIVEN** a Brand has a Completed order with Item subtotal ₱850.00 and a Cancelled, Paid order with Item subtotal ₱2,490.00
- **WHEN** its Seller opens the Dashboard tab
- **THEN** Total sales shows ₱850.00 and the Cancelled count is 1

### Requirement: Net earnings are sales minus the Platform fee
"Platform fee (5%)" SHALL be the sum of the Platform fees stored on the counted orders. "Net earnings" SHALL be Total sales minus that sum (Section 5 "Money"). The fee SHALL NOT be computed again from Total sales.

#### Scenario: Amounts of Habi Co.
- **GIVEN** a Brand's counted orders have Item subtotals ₱499.50, ₱890.00 and ₱3,290.00 in all, with stored Platform fees ₱24.98, ₱44.50 and ₱164.50
- **WHEN** its Seller opens the Dashboard tab
- **THEN** Total sales shows ₱4,679.50, Platform fee (5%) ₱233.98 and Net earnings ₱4,445.52

#### Scenario: Each order's rounding is kept
- **GIVEN** a Brand has two orders with Item subtotal ₱10.10 and stored Platform fee ₱0.51 each
- **WHEN** its Seller opens the Dashboard tab
- **THEN** Platform fee (5%) shows ₱1.02, not ₱1.01, and Net earnings ₱19.18

### Requirement: Shipping fees are shown separately
"Shipping fees" SHALL be the sum of the counted orders' Shipping fees, on its own line after Net earnings, with the help line "Passed on to the courier, not part of your earnings." It SHALL never be part of Total sales or Net earnings (Section 5 "Money").

#### Scenario: Shipping not earned
- **GIVEN** a Brand's one order has Item subtotal ₱1,000.00, Platform fee ₱50.00 and Shipping fee ₱130.00
- **WHEN** its Seller opens the Dashboard tab
- **THEN** Total sales shows ₱1,000.00, Net earnings ₱950.00 and Shipping fees ₱130.00

### Requirement: The figures reload each time the tab opens
Selecting the Dashboard tab SHALL read the Brand's figures again, so a status change made on the Orders tab, a new order or a cancellation shows.

#### Scenario: After advancing an order
- **GIVEN** the Dashboard showed Placed 1 and Packed 0
- **WHEN** the Seller marks that order as Packed on the Orders tab and opens the Dashboard tab again
- **THEN** it shows Placed 0 and Packed 1

#### Scenario: After a cancellation
- **GIVEN** the Dashboard counted a Placed order
- **WHEN** its Buyer cancels it and the Seller opens the Dashboard tab again
- **THEN** the Cancelled count is 1 higher and the order's amounts are gone from the four totals

### Requirement: A Seller with no orders sees zeros
When the Seller's Brand has no orders, or the Seller has no Brand yet, every count SHALL be 0 and every amount ₱0.00.

#### Scenario: New Seller
- **GIVEN** a Seller who hasn't submitted a brand
- **WHEN** they open the Dashboard tab
- **THEN** the six counts show 0 and the four amounts show ₱0.00

### Requirement: The Dashboard works for every Brand status
A Seller whose Brand is Pending, Rejected or Suspended SHALL still see its sales, because its existing orders carry on (Section 5 "Brand verification states").

#### Scenario: Suspended brand
- **GIVEN** a Suspended Brand with one Placed and one Completed order
- **WHEN** its Seller opens the Dashboard tab
- **THEN** both orders are counted and both are in Total sales

### Requirement: A failed load says so
If the sales can't be read, the tab SHALL show "Couldn't load your sales. Select the Dashboard tab again to retry." in red and keep the last figures, or "—" when none were read yet. The margin calculator SHALL keep working. A later successful load SHALL clear the message.

#### Scenario: Database unavailable
- **GIVEN** the database is unreachable and the Dashboard hasn't loaded yet
- **WHEN** the Seller opens the Dashboard tab
- **THEN** the message shows in red, the counts and amounts show "—", and the calculator still gives results

#### Scenario: Retry works
- **GIVEN** the failure message is showing and the database is back
- **WHEN** the Seller opens another tab and then the Dashboard tab again
- **THEN** the figures show and the message is gone
