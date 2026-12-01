# order-tracking Specification

## Purpose

Lets the Buyer follow their orders and the Seller move them along after Checkout: the Buyer's My Orders with each order's status history, Cancel while Placed and Confirm received, and the Seller's Orders tab with its next-status button. Every change is saved with its date and time (FR-21, FR-22, FR-11, NFR-05, SRS Section 5 "Order rules").

## Requirements

### Requirement: My Orders opens from the Buyer header
The Buyer header SHALL hold [My Orders] between [Cart (n)] and [Log out]. It SHALL open the "My Orders" window with 1 click from the catalog (NFR-08). [Close], Esc and the close box SHALL close it and return to the catalog as it was.

#### Scenario: Open My Orders (US05-E1→S1)
- **GIVEN** the Buyer is on the catalog
- **WHEN** they click [My Orders]
- **THEN** the "My Orders" window opens

### Requirement: My Orders lists only the Buyer's own orders, newest first
My Orders SHALL list the Buyer's own Orders with the columns Order # ("#1042") · Brand · Placed (yyyy-MM-dd HH:mm) · Status · Payment · Order total, newest Checkout first and, within one Checkout, in Checkout order. The top row SHALL be selected on open.

#### Scenario: Newest first
- **GIVEN** the Buyer placed one Checkout yesterday and one of two brands today
- **WHEN** they open My Orders
- **THEN** today's two Orders are at the top in Checkout order, the first of them is selected, and yesterday's Order is below them

#### Scenario: Another Buyer's orders stay private
- **GIVEN** two Buyers each have orders
- **WHEN** one of them opens My Orders
- **THEN** only their own orders show

### Requirement: The selected order shows its details and status history
For the selected Order, My Orders SHALL show "Ship to" with the address and province; its Item subtotal, Shipping fee and Order total; its items (Product · Qty · Unit price, at the stored price · Review, as the `review-posting` capability sets it); and its status history (Status · Date and time, oldest first) (FR-21).

#### Scenario: History of a delivered order
- **GIVEN** an Order that went Placed, Packed, Shipped and Delivered
- **WHEN** the Buyer selects it
- **THEN** the history lists those four statuses with their dates and times, oldest first

#### Scenario: Items with their Review column
- **GIVEN** a Completed Order with two items, one already reviewed
- **WHEN** the Buyer selects it
- **THEN** the items grid lists both with Product, Qty and Unit price, one showing [Review] and the other "Reviewed"

### Requirement: An empty My Orders offers to browse
A Buyer with no orders SHALL see "You haven't placed any orders yet." with [Browse products], which closes My Orders and returns to the catalog.

#### Scenario: No orders (US05-S1 empty)
- **GIVEN** a Buyer who has never placed an order
- **WHEN** they open My Orders
- **THEN** "You haven't placed any orders yet." shows with [Browse products]

### Requirement: The order buttons follow the Order rules
For the selected Order, [Cancel order] SHALL be enabled only while it is Placed and [Confirm received] only while it is Delivered. Both SHALL be visible for Placed, Packed, Shipped and Delivered, and hidden for Completed and Cancelled. One note under them SHALL read: Placed "You can cancel until the brand packs it."; Packed or Shipped "Confirm received once it's Delivered."; Delivered "Got everything? Confirm to complete the order and review it."

#### Scenario: Placed order
- **WHEN** the Buyer selects a Placed order
- **THEN** [Cancel order] is enabled, [Confirm received] is disabled, and the note reads "You can cancel until the brand packs it."

#### Scenario: Shipped order
- **WHEN** the Buyer selects a Shipped order
- **THEN** both buttons are disabled and the note reads "Confirm received once it's Delivered."

#### Scenario: Delivered order
- **WHEN** the Buyer selects a Delivered order
- **THEN** [Confirm received] is enabled with "Got everything? Confirm to complete the order and review it."

#### Scenario: Cancelled order
- **WHEN** the Buyer selects a Cancelled order
- **THEN** neither button shows

### Requirement: Cancelling asks first, keeps the payment and returns the stock
[Cancel order] SHALL ask "Cancel order #<id> from <brand>?" with "The brand won't ship it, and its items go back on sale. This can't be undone.", adding "Refunds happen outside the app." for a Paid order, with [Keep order] as the default and [Cancel order]. Confirming SHALL make the Order Cancelled, keep its Payment status, return each item's quantity to stock and record "Cancelled" with the date and time (FR-21, FR-11).

#### Scenario: Cancel a Placed GCash order
- **GIVEN** a Placed, Paid GCash Order of 2 × a product with 5 in stock
- **WHEN** the Buyer clicks [Cancel order] and confirms
- **THEN** the Order shows Cancelled and Paid, the product's stock is 7, the history gains "Cancelled" with the date and time, and the status line reads "Order #<id> cancelled."

#### Scenario: Keep the order
- **GIVEN** the cancel question is showing
- **WHEN** the Buyer presses Enter
- **THEN** the order stays Placed and nothing changes

### Requirement: Confirm received completes a Delivered order
[Confirm received] SHALL make a Delivered Order Completed and record "Completed" with the date and time. The status line SHALL read "Order #<id> completed." (FR-22).

#### Scenario: Confirm received (US05-S2→P1)
- **GIVEN** the selected Order is Delivered
- **WHEN** the Buyer clicks [Confirm received]
- **THEN** its status becomes Completed, the history gains a "Completed" line, and both order buttons are hidden

### Requirement: The Seller's Orders tab lists the Brand's orders
The Seller's Orders tab SHALL list the Orders of the Seller's own Brand with the columns Order # · Placed · Buyer · Status · Payment · Order total, newest first, with the top row selected. Beside the list it SHALL show the selected Order's buyer name, ship-to address and province, items, money and status history. It SHALL never show the buyer's email or phone (NFR-05).

#### Scenario: Brand's orders only
- **GIVEN** two Brands each have orders
- **WHEN** one Brand's Seller opens the Orders tab
- **THEN** only that Brand's orders show

#### Scenario: Buyer privacy
- **WHEN** the Seller selects an order
- **THEN** the buyer's name and address show, and their email and phone don't appear anywhere on the tab

### Requirement: A Seller with no orders sees an empty tab
When the Seller's Brand has no orders, or the Seller has no Brand yet, the Orders tab SHALL show "No orders yet." with "Orders for your products show here."

#### Scenario: New Seller
- **GIVEN** a Seller whose Brand has no orders
- **WHEN** they open the Orders tab
- **THEN** "No orders yet." shows

### Requirement: The Seller advances an order one step with a named button
The tab SHALL have one next-status button named for the next step: "Mark as Packed" for Placed, "Mark as Shipped" for Packed, "Mark as Delivered" for Shipped. Clicking it SHALL move the Order one step, record the new status with the date and time, and show "Order #<id> marked as <status>." Marking a COD Order Delivered SHALL make it Paid (FR-22).

#### Scenario: Advance chain
- **GIVEN** a Placed COD order
- **WHEN** the Seller clicks "Mark as Packed", then "Mark as Shipped", then "Mark as Delivered"
- **THEN** the order ends Delivered and Paid, and its history lists Placed, Packed, Shipped and Delivered with their dates and times

### Requirement: The next-status button explains when the Seller can't advance
At Delivered, Completed and Cancelled the button SHALL read "Next status", be disabled, and show beside it "Waiting for the buyer to confirm receipt.", "Order completed." or "Order cancelled." respectively (ui-guidelines Section 11.2).

#### Scenario: Delivered order
- **WHEN** the Seller selects a Delivered order
- **THEN** the button is disabled with "Waiting for the buyer to confirm receipt." beside it

#### Scenario: Cancelled order
- **WHEN** the Seller selects an order the Buyer cancelled
- **THEN** the button is disabled with "Order cancelled." beside it

### Requirement: Orders of a Suspended or re-verifying Brand carry on
A Seller whose Brand is Suspended or back to Pending SHALL still see and advance the Brand's existing Orders, and its Buyers SHALL still cancel them while Placed (Section 5 "Brand verification states").

#### Scenario: Suspended brand ships
- **GIVEN** a Brand with a Placed order is Suspended
- **WHEN** its Seller clicks "Mark as Packed"
- **THEN** the order becomes Packed

### Requirement: Orders for a Hidden or Admin-suspended product carry on
An Order holding a product that has since been Hidden by its Seller or Admin-suspended SHALL continue normally: the Seller SHALL still see and advance it, and the Buyer SHALL still see it and cancel it while Placed (Section 5 "Product visibility").

#### Scenario: Hidden product's order ships
- **GIVEN** a Placed order holds a product its Seller has since hidden
- **WHEN** the Seller clicks "Mark as Packed"
- **THEN** the order becomes Packed

#### Scenario: Admin-suspended product's order can be cancelled
- **GIVEN** a Placed order holds a product the Admin has since suspended
- **WHEN** the Buyer cancels it in My Orders
- **THEN** the order becomes Cancelled and the product's stock is restored

### Requirement: A change made on a stale screen is refused
If the Order's status in the database is no longer the one the screen showed (for example, the Seller packed it while the Buyer clicked Cancel), the change SHALL be refused with nothing saved, the status line SHALL say "This order is now <status>." in red, and the screen SHALL refresh.

#### Scenario: Cancel after the Seller packed it
- **GIVEN** My Orders shows an order as Placed, and its Seller has since marked it Packed
- **WHEN** the Buyer cancels it
- **THEN** "This order is now Packed." shows in red, the order stays Packed, its stock is unchanged, and the row refreshes

#### Scenario: Seller advances a cancelled order
- **GIVEN** the Orders tab shows an order as Placed, and its Buyer has since cancelled it
- **WHEN** the Seller clicks "Mark as Packed"
- **THEN** "This order is now Cancelled." shows in red and the order stays Cancelled

### Requirement: A failed order load or change says so
If orders can't be read, the window or tab SHALL say "Couldn't load your orders. Try again." in red. If a status change can't be saved, it SHALL say "Couldn't update the order. Try again." in red, and nothing SHALL be saved.

#### Scenario: Database unavailable on cancel
- **GIVEN** My Orders is open and the database becomes unreachable
- **WHEN** the Buyer confirms a cancel
- **THEN** "Couldn't update the order. Try again." shows in red and the order is unchanged

### Requirement: The catalog follows stock returned by a cancel
After My Orders closes, if an order was cancelled there, the catalog SHALL refresh so the returned stock shows, keeping its filters.

#### Scenario: Sold-out product back in stock
- **GIVEN** a product shows "Out of stock" because the Buyer's Placed order took its last 2
- **WHEN** the Buyer cancels that order and closes My Orders
- **THEN** the product's card no longer shows "Out of stock"
