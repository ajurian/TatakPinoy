# order-money Specification

## Purpose

Works out one order's money from its items and Shipping fee: Item subtotal, Platform fee, Net earnings and Order total (SRS Section 5, Money). The seed uses it now and checkout reuses it in change 5.

## Requirements

### Requirement: Item subtotal is the sum of price times quantity
The Item subtotal SHALL be the sum of each item's unit price times its quantity, with shipping excluded.

#### Scenario: Two lines
- **WHEN** an order has 2 × ₱250.00 and 1 × ₱99.50
- **THEN** the Item subtotal is ₱599.50

### Requirement: Platform fee is 5% rounded half away from zero
The Platform fee SHALL be 5% of the Item subtotal, rounded to 2 decimals with halves rounded away from zero (C# `MidpointRounding.AwayFromZero`, matching SQL `ROUND`).

#### Scenario: Half rounds up
- **WHEN** the Item subtotal is ₱10.10
- **THEN** the Platform fee is ₱0.51, not ₱0.50

#### Scenario: Plain case
- **WHEN** the Item subtotal is ₱599.50
- **THEN** the Platform fee is ₱29.98

### Requirement: Net earnings exclude shipping
Net earnings SHALL be the Item subtotal minus the Platform fee. The Shipping fee SHALL never be part of it.

#### Scenario: Shipping not earned
- **WHEN** the Item subtotal is ₱1,000.00 and the Shipping fee is ₱130
- **THEN** the Net earnings are ₱950.00

### Requirement: Order total adds shipping but never the fee
The Order total SHALL be the Item subtotal plus the Shipping fee. The Platform fee SHALL never be added to what the Buyer pays.

#### Scenario: Buyer pays subtotal and shipping
- **WHEN** the Item subtotal is ₱1,000.00 and the Shipping fee is ₱130
- **THEN** the Order total is ₱1,130.00

### Requirement: Impossible amounts are refused
A negative unit price, a negative Shipping fee, a quantity below 1 or an order with no items SHALL be refused as a bug, not computed.

#### Scenario: Zero quantity
- **WHEN** an item has quantity 0
- **THEN** the calculation fails

#### Scenario: Negative shipping
- **WHEN** the Shipping fee is −₱60
- **THEN** the calculation fails
