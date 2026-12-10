## ADDED Requirements

### Requirement: Each Order names its Shipping zone
Once a province is picked, each Order's Shipping caption SHALL name its Shipping zone in the words of SRS Section 5: "Shipping (Same region)", "Shipping (Same island group)" or "Shipping (Different island group)", beside its Shipping fee (FR-36). The zone SHALL be shown at Checkout only and never stored; a placed Order keeps only its Shipping fee.

#### Scenario: Zone beside the fee
- **GIVEN** the cart holds items from a Benguet brand
- **WHEN** the Buyer picks Benguet
- **THEN** its Order's caption reads "Shipping (Same region)" beside ₱60.00

#### Scenario: Placed Order keeps only the fee
- **GIVEN** a cart with items from a Benguet brand
- **WHEN** the Buyer places it for delivery to Benguet and opens it in My Orders
- **THEN** My Orders shows "Shipping fee" ₱60.00 and no zone name

## MODIFIED Requirements

### Requirement: Place Order waits for a delivery province
Until a province is picked, every Order's "Shipping" and "Order total" and the "Checkout total" SHALL show "—" with "Pick a delivery province to see shipping and the total.", and [Place Order] SHALL be disabled with "Pick a delivery province first." beside it. Each Order's Shipping caption SHALL read "Shipping", with no zone name. Picking "Pick a province" again SHALL return to this state (Section 5, US-04 criterion 4).

#### Scenario: No province, no Place Order (US-04 criterion 4)
- **GIVEN** the Buyer has opened Checkout and hasn't picked a delivery province
- **THEN** [Place Order] is disabled with "Pick a delivery province first." beside it, each Order's caption reads "Shipping", and the shipping and totals show "—"

#### Scenario: Province reset
- **GIVEN** a province is picked and the totals show
- **WHEN** the Buyer picks "Pick a province" again
- **THEN** each Order's caption reads "Shipping" again, the shipping and totals show "—", and [Place Order] is disabled again

### Requirement: Shipping follows the Shipping zone of each Order
As soon as a province is picked, each Order SHALL show its own Shipping fee: ₱60 for Same region, ₱90 for Same island group and ₱130 for Different island group, comparing the Brand region with the delivery province's region (FR-36). Its "Order total" SHALL be Item subtotal + Shipping, the "Checkout total" the sum of the Order totals, and [Place Order] SHALL become enabled. The Platform fee SHALL never be added to what the Buyer pays (Section 5 "Money").

#### Scenario: Benguet and Davao del Sur brands (US-04 criterion 5)
- **GIVEN** the cart holds 1 × ₱1,200.00 from a Benguet brand and 1 × ₱1,430.00 from a Davao del Sur brand, added in that order
- **WHEN** the Buyer picks Benguet
- **THEN** the Orders show "Shipping (Same region) ₱60.00" and "Shipping (Different island group) ₱130.00", Order totals ₱1,260.00 and ₱1,560.00, the "Checkout total" is ₱2,820.00, and [Place Order] is enabled

#### Scenario: Same island group
- **GIVEN** the cart holds items from a Benguet brand
- **WHEN** the Buyer picks Laguna
- **THEN** its Order shows "Shipping (Same island group) ₱90.00"

#### Scenario: Several items of one brand
- **GIVEN** the cart holds three different items from one Davao del Sur brand
- **WHEN** the Buyer picks Benguet
- **THEN** its one Order shows "Shipping (Different island group) ₱130.00" once

### Requirement: Changing the province updates shipping at once
Picking another delivery province SHALL update every Order's Shipping zone name, Shipping fee and Order total and the Checkout total at once (FR-36, Section 8).

#### Scenario: From Benguet to Davao del Sur
- **GIVEN** the cart holds 1 × ₱1,200.00 from a Benguet brand and 1 × ₱1,430.00 from a Davao del Sur brand, and Benguet is picked
- **WHEN** the Buyer picks Davao del Sur
- **THEN** the first Order shows "Shipping (Different island group) ₱130.00", the second "Shipping (Same region) ₱60.00", and the "Checkout total" is ₱2,820.00

#### Scenario: To Metro Manila
- **GIVEN** the same cart
- **WHEN** the Buyer picks Metro Manila
- **THEN** the first Order shows "Shipping (Same island group) ₱90.00", the second "Shipping (Different island group) ₱130.00", and the "Checkout total" is ₱2,850.00
