# order-status Specification

## Purpose

Defines which Order status changes are allowed, who makes each one, and what each does to the Payment status and stock (SRS Section 5, Order rules). The seed uses it now. The order forms and `OrderStatusService` use it from change 5.

## Requirements

### Requirement: A new order starts Placed with its payment set by method
A new order SHALL start as Placed. Orders paid by GCash or Card SHALL be Paid at Checkout, and COD orders SHALL start Unpaid.

#### Scenario: COD at checkout
- **WHEN** an order is placed with COD
- **THEN** its status is Placed and its Payment status is Unpaid

#### Scenario: GCash at checkout
- **WHEN** an order is placed with GCash
- **THEN** its status is Placed and its Payment status is Paid

#### Scenario: Card at checkout
- **WHEN** an order is placed with Card
- **THEN** its status is Placed and its Payment status is Paid

### Requirement: The Seller advances an order one step at a time
The Seller's advance SHALL move Placed to Packed, Packed to Shipped and Shipped to Delivered, one step at a time and never backwards. Delivered SHALL NOT be advanced by the Seller.

#### Scenario: Advance chain
- **WHEN** an order is advanced three times from Placed
- **THEN** it passes through Packed and Shipped and ends Delivered

#### Scenario: Seller cannot complete
- **WHEN** the Seller tries to advance a Delivered order
- **THEN** the change is not allowed

### Requirement: COD becomes Paid at Delivered
A COD order SHALL become Paid when it moves to Delivered. No other step SHALL change its Payment status.

#### Scenario: COD delivered
- **WHEN** a COD order moves from Shipped to Delivered
- **THEN** its Payment status becomes Paid

#### Scenario: COD shipped stays unpaid
- **WHEN** a COD order moves from Packed to Shipped
- **THEN** its Payment status stays Unpaid

### Requirement: The Buyer confirms receipt to complete
The Buyer's confirm received SHALL move a Delivered order to Completed, and SHALL be allowed only from Delivered.

#### Scenario: Confirm received
- **WHEN** the Buyer confirms receipt of a Delivered order
- **THEN** the order becomes Completed

#### Scenario: Confirm before delivery
- **WHEN** the Buyer tries to confirm receipt of a Shipped order
- **THEN** the change is not allowed

### Requirement: The Buyer can cancel only while Placed
The Buyer's cancel SHALL move a Placed order to Cancelled and restore its stock. Cancelling SHALL never change the Payment status, so a Paid order that is cancelled stays Paid.

#### Scenario: Cancel a Placed GCash order
- **WHEN** the Buyer cancels a Placed, Paid GCash order
- **THEN** it becomes Cancelled, its stock is restored and its Payment status stays Paid

#### Scenario: Cancel after packing
- **WHEN** the Buyer tries to cancel a Packed order
- **THEN** the change is not allowed

### Requirement: No other status changes are allowed
Any status change not listed in the Section 5 table SHALL be refused. Nothing SHALL move out of Completed or Cancelled.

#### Scenario: Every pair checked
- **WHEN** each of the six statuses is paired with each action (Seller advance, Buyer cancel, Buyer confirm received)
- **THEN** exactly these pairs are allowed: Placed–advance, Packed–advance, Shipped–advance, Placed–cancel, Delivered–confirm received

#### Scenario: Out of Completed
- **WHEN** any action is tried on a Completed or Cancelled order
- **THEN** the change is not allowed
