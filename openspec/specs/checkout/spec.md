# checkout Specification

## Purpose

Turns a Buyer's cart into orders in one step: the delivery address and province, the payment method, a quote per Order with its Shipping fee and the Checkout total, the simulated GCash and Card confirmation, and one all-or-nothing save that takes the stock, creates one Order per Brand and empties the cart (FR-18, FR-19, FR-11, NFR-07, SRS Section 5 "Placing an order", US-04).

## Requirements

### Requirement: Checkout opens from the cart with the delivery and payment fields
The Checkout window, titled "Checkout", SHALL open from the cart's [Checkout] with 2 clicks from the catalog (NFR-08). It SHALL show a "Deliver to" group with the street address and the delivery province, and a "Payment" group with COD, GCash and Card, COD preselected. The address SHALL start empty and have focus.

#### Scenario: Checkout opens (US04-S2→S5)
- **GIVEN** the Buyer's cart holds lines that are all available and within stock
- **WHEN** they click [Checkout]
- **THEN** the "Checkout" window shows the empty address with focus, the province dropdown on "Pick a province", and COD selected

### Requirement: The delivery province is picked from the fixed list
The delivery province SHALL be a dropdown that can't be typed into. Its first item SHALL be "Pick a province", followed by the 85 Appendix A provinces sorted A–Z, with type-to-jump. The help under it SHALL read "In a city? Pick its province: Baguio → Benguet, Davao City → Davao del Sur. Every Metro Manila city → Metro Manila."

#### Scenario: Province list
- **WHEN** the Buyer opens the province dropdown
- **THEN** it lists "Pick a province" first, then 85 provinces from A to Z, including "Metro Manila"

### Requirement: The payment note follows the choice
Under the payment choice a note SHALL read "Pay the courier when it arrives. The order stays Unpaid until it is Delivered." for COD, and "A simulated confirmation opens when you place the order. No real money moves." for GCash or Card. It SHALL change as soon as the choice changes.

#### Scenario: Switch to GCash
- **GIVEN** COD is selected
- **WHEN** the Buyer selects GCash
- **THEN** the note reads "A simulated confirmation opens when you place the order. No real money moves."

### Requirement: Checkout shows one Order per Brand
Checkout SHALL show one block per Brand in the cart, in the cart's brand order, headed "Order <i> of <n> — <brand name>". Each block SHALL list its items and show "Item subtotal", "Shipping" and "Order total". Under the blocks it SHALL show the "Checkout total", which SHALL stay in view above [Place Order] while the blocks scroll (FR-18).

#### Scenario: Two brands, two Orders
- **GIVEN** the cart holds 1 × ₱1,200.00 from Habi Co. and 1 × ₱1,430.00 from Luntian, added in that order
- **WHEN** Checkout opens
- **THEN** it shows "Order 1 of 2 — Habi Co." with "Item subtotal ₱1,200.00" and "Order 2 of 2 — Luntian" with "Item subtotal ₱1,430.00"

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

### Requirement: The street address is required
When [Place Order] is clicked with a blank or spaces-only address, "Enter the street address." SHALL show beside the address field, focus SHALL move to it, and nothing SHALL be saved and no dialog SHALL open (NFR-06). The address SHALL accept at most 200 characters, and SHALL be trimmed before it is saved.

#### Scenario: Missing address (US04-D4)
- **GIVEN** a province is picked but the address is blank
- **WHEN** the Buyer clicks [Place Order]
- **THEN** "Enter the street address." shows beside the field and no dialog opens

#### Scenario: Error clears on typing
- **GIVEN** "Enter the street address." is showing
- **WHEN** the Buyer types in the address
- **THEN** the error disappears

### Requirement: GCash and Card show a simulated confirmation first
For GCash or Card, [Place Order] SHALL first open a dialog titled "GCash payment (simulated)" or "Card payment (simulated)", reading "Pay <Checkout total> to Tatak Pinoy for <n> orders." ("for 1 order." for one) and "This is a demo. No real money moves.", with [Cancel] and [Confirm payment]. It SHALL ask for no account, card or PIN details. COD SHALL skip it (FR-19).

#### Scenario: GCash shows a simulated confirmation (US-04 criterion 2)
- **GIVEN** the Buyer is on Checkout with a province, an address and GCash picked
- **WHEN** they click [Place Order]
- **THEN** the "GCash payment (simulated)" dialog appears, and after [Confirm payment] every new Order shows Paid

#### Scenario: COD places straight away
- **GIVEN** COD is selected with a province and an address
- **WHEN** the Buyer clicks [Place Order]
- **THEN** no payment dialog appears and the orders are placed

### Requirement: Cancelling the payment saves nothing
[Cancel], Esc or closing the payment dialog SHALL save nothing and return to Checkout with the address, province and payment choice kept.

#### Scenario: Backing out of payment (US04-O1 Cancel)
- **GIVEN** the GCash dialog is open
- **WHEN** the Buyer clicks [Cancel]
- **THEN** they are back on Checkout with their address, province and payment choice kept, and no order exists

### Requirement: Placing the order saves everything or nothing
Placing the order SHALL, in one all-or-nothing step: take each item's quantity from its stock, create one Order per Brand with its ship address, province, payment method, money and first "Placed" history entry, create its order items, and empty the Buyer's cart. On any failure nothing SHALL be saved (NFR-07, Section 5 "Placing an order").

#### Scenario: Two brands become two orders (US-04 criterion 1)
- **GIVEN** the Buyer's cart holds items from 2 brands
- **WHEN** they enter an address, pick a province, keep COD and click [Place Order]
- **THEN** 2 Orders are created, each item's stock drops by its quantity, the cart is empty, and each Order has one "Placed" history entry with the date and time

#### Scenario: A fault saves nothing
- **GIVEN** the save fails after the stock was taken and before it finished
- **WHEN** the Buyer places the order
- **THEN** the stock, the orders, the order items, the history and the cart are all exactly as before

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

### Requirement: Unavailable items block the order and are named
If any item is Unlisted when the order is placed, nothing SHALL be saved and a dialog titled "Your order wasn't placed" SHALL read "These items are no longer available: <names>. Remove them from your cart and try again." (Section 5 "Placing an order" step 1).

#### Scenario: Item became Unlisted while Checkout was open
- **GIVEN** Checkout is open and the brand of one item has since been Suspended
- **WHEN** the Buyer places the order
- **THEN** "These items are no longer available: <name>. Remove them from your cart and try again." shows, nothing is saved, and the cart shows that line as "Unavailable"

### Requirement: A short item stops the order with the count left
If an item's stock is below its cart quantity when the order is placed, nothing SHALL be saved, including stock taken for earlier items, and "Your order wasn't placed" SHALL read "Only <left> of <name> are left. Change the quantity and try again." When none is left it SHALL read "<name> is out of stock. Remove it from your cart and try again." (Section 5 step 2).

#### Scenario: Short at Place Order (US04-D6→O3)
- **GIVEN** stock fell to 3 while the cart holds 5
- **WHEN** the Buyer places the order
- **THEN** "Only 3 of <name> are left. Change the quantity and try again." shows, nothing is saved, and the cart shows that line as "Only 3 left"

#### Scenario: Second item short
- **GIVEN** a cart whose first item has enough stock and whose second item is short
- **WHEN** the Buyer places the order
- **THEN** the first item's stock is unchanged and no order exists

#### Scenario: Sold out at Place Order
- **GIVEN** an item's stock fell to 0 while it is in the cart
- **WHEN** the Buyer places the order
- **THEN** "<name> is out of stock. Remove it from your cart and try again." shows and nothing is saved

### Requirement: A refused order returns to the cart
After "Your order wasn't placed", which SHALL add "No payment was taken." for GCash or Card and offer [Back to cart], Checkout SHALL close and the cart SHALL reload, showing the blocking line as Unavailable or over stock.

#### Scenario: Back to cart after a refusal
- **GIVEN** "Your order wasn't placed" is showing for a GCash Checkout
- **THEN** it includes "No payment was taken."
- **WHEN** the Buyer clicks [Back to cart]
- **THEN** Checkout closes and the cart shows the blocking line with [Checkout] disabled

### Requirement: A failed save keeps the Buyer on Checkout
If the order can't be saved for a reason other than Blocked or Short, an error dialog SHALL say "Couldn't place your order. Nothing was saved. Try again." (adding "No payment was taken." for GCash or Card), and the Buyer SHALL stay on Checkout with every entry kept.

#### Scenario: Database unavailable at Place Order
- **GIVEN** the database can't be reached
- **WHEN** the Buyer places the order with COD
- **THEN** "Couldn't place your order. Nothing was saved. Try again." shows, Checkout stays open with the address, province and payment kept, and the cart is unchanged

### Requirement: One click places one Checkout
From the moment [Place Order] or [Confirm payment] starts the save until it finishes, [Place Order] SHALL be disabled and the cursor SHALL show busy, so a double click can't place a second Checkout.

#### Scenario: Double click
- **WHEN** the Buyer double-clicks [Place Order] with COD
- **THEN** exactly one set of Orders is created

### Requirement: Orders placed confirms each Order and leads to My Orders
On success, a dialog titled "Orders placed" SHALL read "Your Checkout made <n> orders:" ("1 order:" for one), one line per Order ("Order #1042 — Habi Co. — ₱1,260.00 — Paid", or "— Unpaid (pay the courier on delivery)" for COD), "Checkout total <amount>", and "Each brand ships its own order. Track them in My Orders.", with [View my orders]. Its amounts SHALL be the stored ones.

#### Scenario: COD confirmation
- **GIVEN** a COD Checkout of two brands has just been placed
- **THEN** "Orders placed" lists both Orders, each ending "— Unpaid (pay the courier on delivery)", then the Checkout total

#### Scenario: GCash confirmation
- **GIVEN** a GCash Checkout of one brand has just been placed
- **THEN** "Orders placed" reads "Your Checkout made 1 order:" and the Order line ends "— Paid"

### Requirement: After Orders placed the Buyer lands on My Orders
However "Orders placed" is closed, Checkout and the cart SHALL close, the header SHALL read [Cart (0)], the catalog SHALL show the new stock, and My Orders SHALL open with the new Orders at the top and the first of them selected, showing "Placed" in its history with the date and time.

#### Scenario: Landing on My Orders (US04-X1)
- **GIVEN** a COD Checkout of two brands has just been placed
- **WHEN** the Buyer clicks [View my orders]
- **THEN** My Orders shows both new Orders at the top as Placed and Unpaid with the first selected, and the header reads [Cart (0)]

#### Scenario: Product sold out by Checkout
- **GIVEN** the Buyer's cart holds all 2 of a product's stock
- **WHEN** they place the order and return to the catalog
- **THEN** that product's card shows "Out of stock"

### Requirement: Leaving Checkout keeps the cart
[Back to cart], Esc and the close box SHALL close Checkout without saving anything. The cart SHALL reload as it is stored.

#### Scenario: Back to cart (US04-S5)
- **GIVEN** the Buyer has typed an address and picked a province
- **WHEN** they click [Back to cart]
- **THEN** no order exists and the cart shows the same lines
