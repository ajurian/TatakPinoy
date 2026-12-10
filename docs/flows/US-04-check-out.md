# US-04 · Check out

**Goal:** "Pay by COD or GCash and see my order."
**User & context:** A signed-in Buyer with items in the cart, possibly from several brands, on the demo laptop. Payments are simulated (Section 1).
**Entry points:** US04-E1 the Buyer clicks [Cart (n)] in the BuyerMainForm header.
**Success end state:** One Order per brand is saved with its stock taken, the cart is empty, and the Buyer sees the new orders in My Orders (US04-X1).
**Other end states:** The cart is empty, so the Buyer goes back to browsing (US04-C1). The Buyer leaves the cart or Checkout without placing an order, and the cart is kept. The order isn't placed because an item is Unavailable or short (US04-O3), so the Buyer is back in the cart. The Buyer cancels the payment dialog, and nothing is saved.
**Out of scope:** Order tracking, Cancel and Confirm received, covered in [US-05](US-05-leave-an-honest-review.md) and FR-21–22. The "Where your peso goes" panel (FR-20, Could), which was dropped. Real payments and refunds (Section 10).
**SRS:** FR-17, FR-18, FR-19, FR-36, NFR-07; Section 5 "Product visibility", "Order rules", "Money", "Shipping zones" and "Placing an order"; US-04; Section 8 CartForm, CheckoutForm; Appendix A province list.
**Assumptions:**
- COD is preselected, because a default here costs nothing and the radio buttons always show the choice.
- The street address is required, with at most 200 characters. It is not prefilled from earlier orders.
- The Card dialog asks for no card details. It is a simulated confirmation only, like GCash.
- US04-P2 charges each Order the fee of its Shipping zone (FR-36): ₱60, ₱90 or ₱130. The zone's name shows in the Order's Shipping caption, and is never stored.

## Flow diagram

```mermaid
flowchart TD
    US04E1(["US04-E1 · Clicks Cart"])
    US04D1{"US04-D1 · Cart empty?"}
    US04S1["US04-S1 · Cart: empty"]
    US04C1(("US04-C1 · Browse, US-03"))
    US04D3{"US04-D3 · Any line blocked?"}
    US04S2["US04-S2 · CartForm"]
    US04S4["US04-S4 · Cart: blocked lines,<br/>Checkout disabled"]
    US04D2{"US04-D2 · Quantity 1 to stock?"}
    US04S3["US04-S3 · Quantity refused"]
    US04P1[["US04-P1 · Save cart change"]]
    US04S5["US04-S5 · Checkout: no province,<br/>Place Order disabled"]
    US04P2[["US04-P2 · CheckoutQuote.For"]]
    US04S6["US04-S6 · Checkout: shipping<br/>and totals shown"]
    US04D4{"US04-D4 · Address entered?"}
    US04D5{"US04-D5 · Payment method?"}
    US04O1["US04-O1 · Simulated payment dialog"]:::overlay
    US04P3[["US04-P3 · CheckoutService.PlaceOrder"]]
    US04D6{"US04-D6 · Result?"}
    US04O2["US04-O2 · Orders placed"]:::overlay
    US04O3["US04-O3 · Order not placed"]:::overlay
    US04X1(["US04-X1 · My Orders shows<br/>the new orders"])

    US04E1 --> US04D1
    US04D1 -->|"Yes"| US04S1
    US04D1 -->|"No"| US04D3
    US04S1 -->|"Browse products"| US04C1
    US04D3 -->|"No"| US04S2
    US04D3 -->|"Yes"| US04S4
    US04S2 -->|"Edit a quantity"| US04D2
    US04S2 -->|"Remove"| US04P1
    US04S2 -->|"Continue shopping"| US04C1
    US04S4 -->|"Edit a quantity"| US04D2
    US04S4 -->|"Remove"| US04P1
    US04D2 -->|"Yes"| US04P1
    US04D2 -->|"No"| US04S3
    US04S3 -->|"Edit a quantity"| US04D2
    US04S3 -->|"Remove"| US04P1
    US04S3 -->|"Checkout"| US04S5
    US04P1 -.->|"Totals recalculate"| US04D1
    US04S2 -->|"Checkout"| US04S5
    US04S5 -->|"Pick a province"| US04P2
    US04S5 -->|"Back to cart"| US04D1
    US04P2 -.-> US04S6
    US04S6 -->|"Change province"| US04P2
    US04S6 -->|"Back to cart"| US04D1
    US04S6 -->|"Place Order"| US04D4
    US04D4 -->|"No: error beside address"| US04S6
    US04D4 -->|"Yes"| US04D5
    US04D5 -->|"COD"| US04P3
    US04D5 -->|"GCash or Card"| US04O1
    US04O1 -->|"Confirm payment"| US04P3
    US04O1 -->|"Cancel, nothing saved"| US04S6
    US04P3 --> US04D6
    US04D6 -->|"Placed"| US04O2
    US04D6 -->|"Blocked or Short"| US04O3
    US04O2 -->|"View my orders"| US04X1
    US04O3 -->|"Back to cart"| US04D1

    classDef terminal fill:#e6eef8,stroke:#35608f,color:#111
    classDef system fill:#f1f1f1,stroke:#777,color:#111
    classDef error fill:#fdecea,stroke:#b3261e,color:#111
    classDef overlay stroke-dasharray:5 4
    class US04E1,US04X1 terminal
    class US04P1,US04P2,US04P3,US04C1 system
    class US04S3,US04S4,US04O3 error
```

## Click budget (NFR-08)

| Screen | Path from BuyerMainForm | Clicks |
| --- | --- | --- |
| CartForm (US04-S1 to S4) | [Cart (n)] | 1 |
| CheckoutForm (US04-S5, S6) | [Cart (n)] → [Checkout] | 2 |
| Simulated payment dialog (US04-O1) | [Cart (n)] → [Checkout] → [Place Order] | 3 |
| My Orders with the new orders (US04-X1) | … → [Confirm payment] → [View my orders]. This is the end of the task, not a screen to reach. My Orders itself is 1 click from the header. | — |

## Steps

### US04-E1 · Clicks Cart — Entry
- **Purpose:** Open CartForm from the header's [Cart (n)] on BuyerMainForm. ProductDetailForm is modal (`docs/ui-guidelines.md` Section 6.3), so from a product page the Buyer closes it first.
- **Actions:** → US04-D1

### US04-D1 · Cart empty? — Decision (system)
- **Checks:** `CartItemRepository` loads the Buyer's CartItems joined with the product, the brand, the current stock and the listed-product flag (`IsListed`, ADR-0006). It runs on open and after every cart change.
- **Outcomes:** `Yes` → US04-S1 · `No` → US04-D3

### US04-S1 · Cart: empty — Screen
- **Screen sketch:**
  1. Title "Your cart"
  2. Empty state: "Your cart is empty."
  3. **[Browse products]** → US04-C1
- **Actions:** `Browse products` → US04-C1 (CartForm closes)

### US04-C1 · Browse (US-03) — Connector
- **Links to:** [US-03](US-03-find-genuine-local-products.md) US03-S1, the catalog with its filters as they were.

### US04-D3 · Any line blocked? — Decision (system)
- **Checks:** A line is blocked when it is **Unavailable** (`IsListed` false: Hidden, Admin-suspended, or its brand isn't Approved) or when its quantity is now above the stock left (including Out of stock).
- **Outcomes:** `No` → US04-S2 · `Yes` → US04-S4

### US04-S2 · CartForm — Screen
- **Purpose:** Check what's in the cart and change quantities before Checkout (FR-17).
- **Screen sketch:**
  1. Title "Your cart"
  2. `dgvCart` grouped by brand. The columns are Product · Brand · Unit price · Quantity (editable) · Note · Line total. The narrow read-only Note column holds a line's "Only 3 left" or "Out of stock" mark (US04-S4), so the Quantity cell stays a plain editable number.
  3. [Remove] (`btnRemove`, acts on the selected row) → US04-P1
  4. Totals: "Items: ₱2,480.00" and "Shipping: calculated at checkout" (Section 5)
  5. Footer: [Continue shopping] → US04-C1 · **[Checkout]** (primary) → US04-S5
- **Actions:** `Edit a quantity` (cell edit) → US04-D2 · `Remove` → US04-P1 · `Checkout` → US04-S5 · `Continue shopping` → US04-C1
- **Rules:** `dgvCart.CellValueChanged` recalculates the line and the item totals live (FR-17).

### US04-S4 · Cart: blocked lines, Checkout disabled — Screen state of US04-S2
- **Purpose:** Show which items stop Checkout and how to fix it (Section 5 "Product visibility", Placing an order step 1).
- **Screen sketch:** US04-S2, plus:
  1. Each Unavailable row is greyed with "Unavailable" in the Quantity cell. Each row over stock shows "Only 3 left" in red beside its quantity (or "Out of stock").
  2. [Checkout] is disabled, and a red note beside it names the items: "Remove unavailable items to check out: Inabel Throw, Abaca Tote." For a sold-out line it reads "Remove items that are out of stock: Coco Bowl." For stock, it reads "Lower the quantity of: Piña Barong (only 3 left)." With several kinds, the sentences follow in that order.
- **Actions:** `Edit a quantity` → US04-D2 · `Remove` → US04-P1
- **Rules:** An Unavailable line can't have its quantity edited, only removed. Orders already placed for that product are unaffected (Section 5).

### US04-D2 · Quantity 1 to stock? — Decision (system)
- **Checks:** The new cell value is a whole number from 1 to the product's current stock.
- **Outcomes:** `Yes` → US04-P1 · `No` → US04-S3

### US04-S3 · Quantity refused — Screen state of US04-S2
- **Purpose:** Refuse a quantity above stock and show the stock left (US-04 criterion 3).
- **Screen sketch:** The cell goes back to its previous value. The row shows the error icon, and a red line under the grid says "Only 3 left of Piña Barong." For 0 or blank it says "Quantity must be at least 1. Use Remove to take it out." Nothing is saved.
- **Actions:** `Edit a quantity` → US04-D2 · `Remove` → US04-P1 · `Checkout` → US04-S5

### US04-P1 · Save cart change — System
- **Does:** `CartItemRepository` updates the quantity or deletes the row.
- **Feedback:** The totals and the header [Cart (n)] update at once.
- **Outcomes:** → US04-D1, which re-checks for an empty cart and for blocked lines

### US04-S5 · Checkout: no province, Place Order disabled — Screen
- **Purpose:** Collect the delivery details and the payment method (FR-18).
- **Screen sketch:**
  1. Title "Checkout"
  2. Group "Deliver to":
     - Street address (`txtAddress`, multi-line, 200 characters at most);
     - Delivery province (`cboProvince`, DropDownList). Its first item is "Pick a province", then the 85 Appendix A entries A–Z, with type-to-jump;
     - help under it: "In a city? Pick its province: Baguio → Benguet, Davao City → Davao del Sur. Every Metro Manila city → Metro Manila."
  3. Group "Payment": ◉ COD ○ GCash ○ Card. A note under it changes with the choice (`rdoCod` / `rdoGCash.CheckedChanged`):
     - COD: "Pay the courier when it arrives. The order stays Unpaid until it is Delivered."
     - GCash or Card: "A simulated confirmation opens when you place the order. No real money moves."
  4. Orders, one group per brand in cart order, for example "Order 1 of 2 — Habi Co.":
     - item lines;
     - "Item subtotal ₱1,200.00";
     - "Shipping —";
     - "Order total —".
  5. "Checkout total —", with "Pick a delivery province to see shipping and the total."
  6. Footer: [Back to cart] → US04-D1 · **[Place Order]** (disabled), with the note "Pick a delivery province first." beside it
- **Actions:** `Pick a province` → US04-P2 · `Back to cart` (or closing the window) → US04-D1, with nothing saved
- **Rules:** The province is never typed (Section 9). Place Order stays disabled until a province is picked (Section 5, US-04 criterion 4).
- **Data:** The cart lines come from the same load as US04-D1. The address, province and payment method survive Back to cart only for as long as CheckoutForm stays open.

### US04-P2 · CheckoutQuote.For — System
- **Does:** `CheckoutQuote.For(lines, province)` groups the lines into one Order per brand. For each Order it works out the Shipping zone once (`ShippingZoneCalculator.ZoneFor(brandRegion, province)`) and that zone's Shipping fee (`FeeFor(zone)`), then the Item subtotal and the Order total through `FeeCalculator.ForOrder`, then the Checkout total and `CanPlace`.
- **Trigger:** `cboProvince.SelectedIndexChanged` (Section 8).
- **Feedback:** Instant (pure code, no SQL).
- **Outcomes:** → US04-S6

### US04-S6 · Checkout: shipping and totals shown — Screen state of US04-S5
- **Screen sketch:** US04-S5 with:
  1. each Order's Shipping caption naming its zone, as in "Shipping (Same region) ₱60.00", and "Order total ₱1,260.00";
  2. "Checkout total ₱2,750.00";
  3. **[Place Order]** enabled, with its note gone.
- **Actions:** `Change province` → US04-P2 · `Place Order` → US04-D4 · `Back to cart` → US04-D1
- **Rules:** `btnPlaceOrder.Enabled = quote.CanPlace`. Picking "Pick a province" again disables it, blanks the totals and puts back the plain "Shipping" caption.

### US04-D4 · Address entered? — Decision (system)
- **Checks:** The trimmed `txtAddress` is not blank.
- **Outcomes:** `Yes` → US04-D5 · `No` → US04-S6, with "Enter the street address." beside the field and focus on it (NFR-06)

### US04-D5 · Payment method? — Decision (system)
- **Checks:** Which radio button is checked.
- **Outcomes:** `COD` → US04-P3 · `GCash or Card` → US04-O1

### US04-O1 · Simulated payment dialog — Overlay (dialog)
- **Purpose:** Act out the payment before anything is saved (FR-19, US-04 criterion 2).
- **Screen sketch:**
  1. Title "GCash payment (simulated)" or "Card payment (simulated)"
  2. "Pay ₱2,750.00 to Tatak Pinoy for 2 orders."
  3. "This is a demo. No real money moves."
  4. [Cancel] → US04-S6 · **[Confirm payment]** → US04-P3
- **Rules:** No account, card or PIN fields. Cancel or Esc saves nothing and keeps every Checkout entry.

### US04-P3 · CheckoutService.PlaceOrder — System
- **Does:** It runs one `SqlTransaction` (NFR-07, Section 5 "Placing an order"):
  1. it re-reads the cart and builds `CheckoutQuote.For`, returning `Blocked` if anything is Unavailable;
  2. it runs the guarded stock UPDATE for each line, returning `Short` and rolling back on a miss;
  3. it inserts one Orders row per brand, with `ShipProvince`, the fees from the quote, and Status and PaymentStatus from `OrderStatusRules.Placed(method)` (GCash and Card Paid, COD Unpaid), its OrderItems at the current price, and its first OrderStatusHistory row (Placed);
  4. it deletes the CartItems;
  5. it commits.
- **Feedback:** [Place Order] is disabled and the cursor shows busy as soon as the call starts, so a double click can't place twice.
- **On failure:** A SQL fault rolls back. A message box says "Couldn't place your order. Nothing was saved. Try again." (plus "No payment was taken." for GCash or Card) and the Buyer returns to US04-S6 with their entries kept.
- **Outcomes:** → US04-D6

### US04-D6 · Result? — Decision (system)
- **Checks:** The `PlaceOrderResult` type.
- **Outcomes:** `Placed` → US04-O2 · `Blocked or Short` → US04-O3

### US04-O2 · Orders placed — Overlay (dialog)
- **Purpose:** Confirm the Checkout and say what happens next.
- **Screen sketch:**
  1. Title "Orders placed"
  2. "Your Checkout made 2 orders:"
     - "Order #1042 — Habi Co. — ₱1,260.00 — Paid"
     - "Order #1043 — Luntian — ₱1,490.00 — Paid"
     - for COD: "— Unpaid (pay the courier on delivery)"
  3. "Checkout total ₱2,750.00"
  4. "Each brand ships its own order. Track them in My Orders."
  5. **[View my orders]** → US04-X1
- **Rules:** Closing the dialog any other way also goes to US04-X1, because the orders are already saved.

### US04-O3 · Order not placed — Overlay (dialog)
- **Screen sketch:**
  1. Title "Your order wasn't placed"
  2. For `Blocked`: "These items are no longer available: Inabel Throw. Remove them from your cart and try again." For `Short`: "Only 3 of Piña Barong are left. Change the quantity and try again."
  3. For GCash or Card: "No payment was taken."
  4. **[Back to cart]** → US04-D1
- **Rules:** Nothing was saved (rollback). CheckoutForm closes. The cart reload then shows the line as blocked (US04-S4).

### US04-X1 · My Orders shows the new orders — End (success)
- CheckoutForm and CartForm close. MyOrdersForm opens with the new orders at the top and the first one selected. Its history shows "Placed" with the date and time, and its Payment status shows Paid (GCash or Card) or Unpaid (COD). The header shows [Cart (0)].
- Next: tracking, Cancel while Placed and Confirm received, in [US-05](US-05-leave-an-honest-review.md) US05-S1.

## Edge cases & error paths

| ID / situation | What happens | Goes to |
| --- | --- | --- |
| US04-D2 · Quantity typed above stock | Refused: the cell goes back and "Only N left of <name>." shows | US04-S3 |
| US04-D2 · Quantity 0, blank or not a number | Refused: "Quantity must be at least 1. Use Remove to take it out." | US04-S3 |
| US04-P1 · The last item is removed | The cart is empty | US04-S1 |
| US04-D3 · The brand was Suspended or sent to Re-verification after the item was added | The line shows "Unavailable" and Checkout is disabled, with the item named | US04-S4 |
| US04-D3 · Stock dropped below the cart quantity since it was added | The line shows "Only N left" and Checkout is disabled until it is lowered | US04-S4 |
| US04-S5 · The Buyer closes CheckoutForm | Nothing saved. The cart is unchanged. | US04-D1 |
| US04-S6 · The province is reset to "Pick a province" | Totals blank again and Place Order is disabled | US04-S5 |
| US04-O1 · Cancel or Esc in the payment dialog | Nothing saved. Checkout entries kept. | US04-S6 |
| US04-P3 · Double click on Place Order | The button is disabled on the first click. One Checkout only. | US04-D6 |
| US04-P3 · An item became Unlisted while Checkout was open | `Blocked`: the item is named and nothing is saved | US04-O3 |
| US04-P3 · Stock ran short while Checkout was open | `Short`: the item and the count left are named, with a rollback | US04-O3 |
| US04-P3 · A price changed between the preview and Place Order | Stored at the current price (Section 5 step 3, accepted in ADR-0006). My Orders shows the stored price. | US04-X1 |
| US04-P3 · SQL fault | Rollback. "Couldn't place your order. Nothing was saved. Try again." | US04-S6 |

## Acceptance scenarios

- **US04-E1→X1 · Two brands become two orders (US-04 criterion 1)**
  Given the Buyer's cart holds items from 2 brands
  When they enter an address, pick a province, keep COD and click [Place Order]
  Then the confirmation lists 2 orders, each item's stock drops by its quantity, [Cart (0)] shows, and My Orders lists both orders as Placed and Unpaid
- **US04-D5→O1→X1 · GCash shows a simulated confirmation (US-04 criterion 2)**
  Given the Buyer is on US04-S6 with GCash picked
  When they click [Place Order]
  Then the "GCash payment (simulated)" dialog appears, and after [Confirm payment] every new order shows Paid
- **US04-D2→S3 · Quantity above stock (US-04 criterion 3)**
  Given a cart line for a product with 3 in stock
  When the Buyer types 5 in its quantity
  Then the cell goes back to its previous value and "Only 3 left of <name>." shows
- **US04-S5 · No province, no Place Order (US-04 criterion 4)**
  Given the Buyer has opened Checkout and hasn't picked a delivery province
  Then [Place Order] is disabled with "Pick a delivery province first.", each Order's caption reads "Shipping", and the shipping and totals show "—"
- **US04-P2→S6 · Zone shipping (US-04 criterion 5, FR-36)**
  Given the cart has items from a Benguet brand and a Davao del Sur brand
  When the Buyer picks Benguet as the delivery province
  Then shipping shows "Shipping (Same region) ₱60.00" for the first order and "Shipping (Different island group) ₱130.00" for the second, and the Checkout total updates
- **US04-P2→S6 · Another province updates shipping at once (FR-36)**
  Given the same cart with Benguet picked
  When the Buyer picks Metro Manila
  Then shipping shows "Shipping (Same island group) ₱90.00" for the first order and "Shipping (Different island group) ₱130.00" for the second, and the Checkout total updates
- **US04-D3→S4 · Unavailable item blocks Checkout**
  Given the cart holds an item whose brand has since been Suspended
  When the Buyer opens the cart
  Then that line shows "Unavailable", [Checkout] is disabled, and the note names the item; after [Remove], Checkout is enabled
- **US04-O1 Cancel · Backing out of payment**
  Given the GCash dialog is open
  When the Buyer clicks [Cancel]
  Then they are back on Checkout with their address, province and payment choice kept, and no order exists
- **US04-D6→O3 · Short at Place Order**
  Given stock fell to 3 while the cart holds 5
  When the Buyer places the order
  Then "Only 3 of <name> are left." shows, nothing is saved, and the cart shows that line as "Only 3 left"
- **US04-D4 · Missing address**
  Given a province is picked but the address is blank
  When the Buyer clicks [Place Order]
  Then "Enter the street address." shows beside the field and no dialog opens
- **US04-D1→S1 · Empty cart**
  Given the Buyer's cart is empty
  When they open it
  Then "Your cart is empty." shows with [Browse products]

## State model

Each Order created here then moves through these states. Names match the `OrderStatus` enum and the CHECK constraint (ADR-0003).

```mermaid
stateDiagram-v2
    [*] --> Placed: Checkout succeeds
    Placed --> Packed: Seller
    Packed --> Shipped: Seller
    Shipped --> Delivered: Seller, COD becomes Paid
    Delivered --> Completed: Buyer confirms received
    Placed --> Cancelled: Buyer, stock restored
    Completed --> [*]
    Cancelled --> [*]
```

Payment status: GCash and Card are Paid at Checkout, and COD becomes Paid at Delivered. Cancelling never changes it.

## Build notes

- US04-D1/D3: `CartItemRepository` with the listed-product definition and the current stock. `CartRules` gives each line's state, the items total and the note.
- Change 4 (`add-qr-and-cart`) builds US04-E1 to US04-P1 without [Checkout]: the red note sits under the totals, and nothing is disabled yet. [Checkout], its disabled state in US04-S4 and US04-S5 onward land in change 5 (`add-checkout-and-orders`).
- US04-P2: `CheckoutQuote.For` (`FeeCalculator.ForOrder`, `ShippingZoneCalculator.ZoneFor` and `FeeFor(zone)`); the caption text from `InputChecks.ShippingCaption`.
- US04-P3: `CheckoutService.PlaceOrder`, which calls `OrderStatusRules.Placed`.
- US04-P3 lock order (change 5): `PlaceOrder` locks the cart's Products rows first, then reads the Buyer's CartItems with `UPDLOCK, HOLDLOCK`, the same order as `CartItemRepository.Add`, so Checkout and a concurrent Add can't deadlock. The unique index on `CartItems (BuyerUserId, ProductId)` keeps those range locks to the one Buyer (ADR-0006, 2026-12-01 change 5 note).
- US04-O3 (change 5): when the stock left is 0, `Short` reads "<name> is out of stock. Remove it from your cart and try again." in place of "Only 0 of <name> are left." It mirrors the cart's own out-of-stock sentence.
- The province dropdown and `ShippingZoneCalculator` read the same `Regions` list (85 entries, `docs/research/psgc-province-to-region.md`). The dropdown sorts it A–Z for display; the research table's region order is only for the code.

## Open questions

- Prefilling the address and province from the Buyer's last order would save typing on repeat Checkouts. The default is not to prefill in v1, so the "no province" path stays the first thing every Checkout shows.
