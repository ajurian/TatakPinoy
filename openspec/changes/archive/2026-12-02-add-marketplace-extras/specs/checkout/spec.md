# Spec Delta

## REMOVED Requirements

### Requirement: Shipping is a flat ₱60 per Order until zone shipping is built
**Reason**: FR-36 is built, so each Order's Shipping fee follows its Shipping zone (Section 5 "Shipping zones").
**Migration**: "Shipping follows the Shipping zone of each Order" below replaces it. Orders already placed keep their stored Shipping fee.

## ADDED Requirements

### Requirement: Shipping follows the Shipping zone of each Order
As soon as a province is picked, each Order SHALL show its own Shipping fee: ₱60 for Same region, ₱90 for Same island group and ₱130 for Different island group, comparing the Brand region with the delivery province's region (FR-36). Its "Order total" SHALL be Item subtotal + Shipping, the "Checkout total" the sum of the Order totals, and [Place Order] SHALL become enabled. The Platform fee SHALL never be added to what the Buyer pays (Section 5 "Money").

#### Scenario: Benguet and Davao del Sur brands (US-04 criterion 5)
- **GIVEN** the cart holds 1 × ₱1,200.00 from a Benguet brand and 1 × ₱1,430.00 from a Davao del Sur brand, added in that order
- **WHEN** the Buyer picks Benguet
- **THEN** the Orders show "Shipping ₱60.00" and "Shipping ₱130.00", Order totals ₱1,260.00 and ₱1,560.00, the "Checkout total" is ₱2,820.00, and [Place Order] is enabled

#### Scenario: Same island group
- **GIVEN** the cart holds items from a Benguet brand
- **WHEN** the Buyer picks Laguna
- **THEN** its Order shows "Shipping ₱90.00"

#### Scenario: Several items of one brand
- **GIVEN** the cart holds three different items from one Davao del Sur brand
- **WHEN** the Buyer picks Benguet
- **THEN** its one Order shows "Shipping ₱130.00" once

### Requirement: Changing the province updates shipping at once
Picking another delivery province SHALL update every Order's Shipping fee and Order total and the Checkout total at once (FR-36, Section 8).

#### Scenario: From Benguet to Davao del Sur
- **GIVEN** the cart holds 1 × ₱1,200.00 from a Benguet brand and 1 × ₱1,430.00 from a Davao del Sur brand, and Benguet is picked
- **WHEN** the Buyer picks Davao del Sur
- **THEN** the first Order shows "Shipping ₱130.00", the second "Shipping ₱60.00", and the "Checkout total" is ₱2,820.00

#### Scenario: To Metro Manila
- **GIVEN** the same cart
- **WHEN** the Buyer picks Metro Manila
- **THEN** the first Order shows "Shipping ₱90.00", the second "Shipping ₱130.00", and the "Checkout total" is ₱2,850.00

### Requirement: A placed Order keeps its Shipping fee
The Shipping fee SHALL be worked out once at Checkout and stored with the Order. Later changes to the rates or to the brand's province SHALL never change it (Section 5 "Shipping zones").

#### Scenario: Stored per Order
- **GIVEN** a cart with items from a Benguet brand and a Davao del Sur brand
- **WHEN** the Buyer places it for delivery to Benguet
- **THEN** the first Order stores Shipping fee ₱60.00 and the second ₱130.00, and "Orders placed" and My Orders show those totals

#### Scenario: Brand moves later
- **GIVEN** an Order from a Benguet brand stored Shipping fee ₱60.00
- **WHEN** the brand's province becomes Davao del Sur
- **THEN** that Order still shows ₱60.00

## MODIFIED Requirements

### Requirement: Orders store the price, money and payment at Checkout
Each order item SHALL store the product's current price at Checkout. Each Order SHALL store its Item subtotal, Shipping fee, Platform fee (5%, rounded half away from zero) and Order total. GCash and Card Orders SHALL be stored Paid, and COD Orders Unpaid (FR-19, Section 5 "Money" and "Order rules").

#### Scenario: Stored money
- **GIVEN** a cart of 2 × ₱250.00 and 1 × ₱99.50 from one Benguet brand
- **WHEN** the Buyer places it with COD for delivery to Benguet
- **THEN** the Order stores Item subtotal ₱599.50, Shipping fee ₱60.00, Platform fee ₱29.98, Order total ₱659.50 and Payment status Unpaid

#### Scenario: Price changed after adding
- **GIVEN** a product was added to the cart at ₱1,200.00 and its Seller has since changed the price to ₱1,250.00
- **WHEN** the Buyer places the order
- **THEN** the order item stores ₱1,250.00
