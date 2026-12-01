# Proposal

## Why

Buyers can fill a cart, but nothing turns it into an order, and nobody can move an order along. Checkout and orders are the end of the demo path (US-04) and the start of the review path (US-05 needs Completed orders, change 6). The order transaction is also one of the two risky parts of the build. NFR-07 asks that stock, orders, items, the first status-history row and the emptied cart are saved together or not at all (SRS Section 11, Day 2).

## What Changes

- **[Checkout] on CartForm (US04-S2, S4).** It is the cart's primary button and `AcceptButton`. It is disabled while the cart is empty or any line is blocked. The red note that names the blocked lines moves beside it (ui-guidelines Section 11.2). Clicking it re-reads the cart before CheckoutForm opens, so a cart that changed since it was loaded never reaches Checkout.
- **CheckoutForm (FR-18, US04-S5, P2, S6, D4).** It has a "Deliver to" group: a street address (required, 200 characters at most) and a delivery province dropdown that starts on "Pick a province", followed by the 85 Appendix A entries A–Z. It has a "Payment" group: COD (preselected), GCash or Card, with a note that changes with the choice. Below them is one block per Order, "Order 1 of 2 — Habi Co.", in cart order, then the Checkout total. Shipping and the totals show "—", and [Place Order] stays disabled with "Pick a delivery province first.", until a province is picked. After that, every Order's Shipping fee is the flat ₱60, because zones come in change 8. A blank address shows "Enter the street address." beside the field.
- **Simulated payment (FR-19, US04-O1).** For GCash or Card, a dialog titled "GCash payment (simulated)" or "Card payment (simulated)" reads "Pay ₱2,750.00 to Tatak Pinoy for 2 orders." and "This is a demo. No real money moves." It has [Cancel] and [Confirm payment]. Cancel saves nothing and keeps the Checkout entries. COD skips the dialog.
- **Placing the order in one transaction (FR-18, FR-11, NFR-07, Section 5 "Placing an order").** `CheckoutService.PlaceOrder` re-reads the cart inside the transaction:
  - an Unlisted item returns Blocked and names the item;
  - each line's stock is taken by the guarded UPDATE, and a miss rolls back and returns Short with the count left;
  - it inserts one Order per Brand with ShipProvince, the Shipping fee, the money from `FeeCalculator.ForOrder` and the Payment status from `OrderStatusRules.Placed` (GCash and Card Paid, COD Unpaid), plus its OrderItems at the current price and its first "Placed" history row;
  - it deletes the cart and commits. Any fault rolls everything back.
- **Outcomes (US04-O2, O3, X1).** On success, an "Orders placed" dialog lists every Order with its brand, Order total and Payment status, then the Checkout total, then [View my orders]. CheckoutForm and CartForm close, the header shows [Cart (0)], and My Orders opens with the new orders selected. On Blocked or Short, "Your order wasn't placed" names the item (plus "No payment was taken." for GCash or Card), and the Buyer returns to the reloaded cart. On a fault, "Couldn't place your order. Nothing was saved. Try again." keeps the Buyer on Checkout with the entries kept.
- **[My Orders] and MyOrdersForm (FR-21, FR-22, US05-E1 to S2, P1).** The header becomes Name · [Cart (n)] · [My Orders] · [Log out]. MyOrdersForm lists the Buyer's own orders, newest first, with the newest selected. Each order shows its ship-to address, its money, its items and its status history with date and time. [Cancel order] works only while Placed: it asks first, and the order keeps its Payment status and returns its stock. [Confirm received] works only while Delivered and makes the order Completed. Both go through `OrderStatusRules.Allows`, and a note under them explains the current state. If someone else moved the order first, the form shows "This order is now <status>." and refreshes.
- **The Seller's Orders tab (FR-22).** It replaces the placeholder with a master-detail tab of the Brand's orders: the buyer's name and ship-to address only (NFR-05), items, money and status history. One next-status button names the next step ("Mark as Packed", "Mark as Shipped", "Mark as Delivered"). It is disabled with a reason at Delivered, Completed and Cancelled. A COD order becomes Paid at Delivered.
- **New logic and data classes:**
  - pure and unit tested: `CheckoutQuote`, which groups lines into one Order per Brand in the same order as `CartRules.Summarize`, pulls out the Unavailable lines, and computes each Order's money, the Checkout total and `CanPlace`, using the flat fee until change 8;
  - integration tested against `TatakPinoy_Test`: `CheckoutService` (including the rollback that leaves nothing saved), `OrderStatusService` (Advance, Cancel with the stock returned, Confirm received, and a stale or refused change), and the repositories `OrderRepository`, `OrderItemRepository` and `OrderStatusHistoryRepository`, plus the in-transaction methods added to `ProductRepository` and `CartItemRepository`.
- **Database:** a unique index on `CartItems (BuyerUserId, ProductId)`. It stops `CartItemRepository.Add` and Checkout from range-locking the whole table, and it makes the one-line-per-product rule literal. `create-and-seed.sql` is regenerated and both databases are rebuilt.
- **Small fix:** "Out of stock" on the product page's stock line turns TextMuted (ui-guidelines Section 4.2), because Checkout is the first thing that can drive a product's stock to 0 in the app.

**Covers:** FR-18, FR-19, FR-21 and FR-22, NFR-07, and FR-11's stock drop at Checkout and stock return on cancel. From Section 5 it covers "Placing an order", "Order rules" (applied and recorded with date and time) and "Money" (stored per order). It also covers NFR-04 (parameterized SQL), NFR-05 (the Seller sees only the buyer's name and address), NFR-06, NFR-08 and NFR-09 on the new screens. From US-04 it covers criteria 1, 2 and 4, plus 3's cart side, which change 4 already covers. US-04 criterion 5 is FR-36 and comes in change 8. Flows: `docs/flows/US-04-check-out.md` US04-S4 (the Checkout-disabled part) and US04-S5 to X1, `docs/flows/US-05-leave-an-honest-review.md` US05-E1 to S2 and P1, the Orders tab of `docs/flows/US-01-verify-my-brand.md`, and the header in `docs/flows/US-03-find-genuine-local-products.md`.

**Left for later:**

- Reviews: the [Review] column and ReviewForm (FR-23 to FR-27), in change 6 `add-reviews`. My Orders has no Review column until then. US-05 criterion 1 ("no Review button before Completed") holds trivially here and is checked again in change 6.
- The "Where your peso goes" panel (FR-20, Could): change 9.
- The seller dashboard's orders by status and earnings (FR-30, Should): change 7.
- Zone shipping (FR-36, Should): change 8 switches `CheckoutQuote` from `FlatFee` to `ShippingZoneCalculator.FeeFor`, and with it US-04 criterion 5.
- Prefilling the address from an earlier order. The US-04 open question defaults to no prefill in v1.
- `Theme.SizeButton` scaling buttons to about 34 px instead of 43 at 125%. This change leaves that known UI debt alone (design.md §11).
- ADR-0007's iPhone scan: unchanged and outside this change.

## Capabilities

### New Capabilities

- `checkout`: turning a cart into orders. CheckoutForm's address, province and payment choice, the per-Order quote with the flat Shipping fee and the Checkout total, the simulated GCash and Card confirmation, the one-transaction Place Order with its Blocked, Short and fault outcomes, and the "Orders placed" ending (FR-18, FR-19, FR-11 stock drop, NFR-07, Section 5 "Placing an order", US-04 criteria 1, 2 and 4).
- `order-tracking`: following and moving orders after Checkout. The Buyer's [My Orders] and MyOrdersForm with status history, Cancel while Placed (stock returned, payment unchanged) and Confirm received. The Seller's Orders tab with the next-status button. Every change is saved with its date and time and guarded against a stale screen (FR-21, FR-22, FR-11 stock return, NFR-05, Section 5 "Order rules").

### Modified Capabilities

- `shopping-cart`: the cart gains [Checkout] with its disabled state, and the blocked note moves beside it. The header requirement now names [My Orders] and the button order, refreshes the count after Checkout, and says "Cart, 1 item" for one item, matching the code, where the spec had "Cart, n items".
- `database-schema`: the uniqueness requirement adds one cart line per product per Buyer (`CartItems (BuyerUserId, ProductId)`).

`order-status` and `order-money` keep their requirements. This change applies them and adds no new rule to them.

## Impact

- **New code in `TatakPinoy`:**
  - in `Rules/`: `CheckoutQuote` with `OrderQuote`, and the checkout and order texts in new `InputChecks.Checkout.cs` and `InputChecks.Orders.cs`;
  - in `Data/`: `CheckoutService` with `PlaceOrderResult`, `OrderStatusService` with `OrderChangeResult`, `OrderRepository`, `OrderItemRepository` and `OrderStatusHistoryRepository`;
  - in `Forms/`: `CheckoutForm`, `MyOrdersForm` and `OrdersTab`.
- **Changed:**
  - `CartForm` gains [Checkout] and moves its note;
  - `BuyerMainForm` gains [My Orders], opens My Orders after Checkout and refreshes the catalog when stock may have changed;
  - `SellerMainForm` hosts `OrdersTab`;
  - `ProductRepository` gains the in-transaction stock lock, take and return;
  - `CartItemRepository` gains the in-transaction cart read and clear;
  - `ProductDetailForm`'s "Out of stock" turns TextMuted;
  - `FieldLimits` gains `ShipAddress = 200`.
- **Database:** `database/schema.sql` gains `UQ_CartItems_Buyer_Product`. `database/create-and-seed.sql` is regenerated with the seed generator, and the demo database is rebuilt. The test database rebuilds itself from `schema.sql` on every run.
- **Tests:**
  - unit tests: `Tests/Rules/CheckoutQuoteTests`, with exact-text cases added to `InputChecksTests` and `FieldLimitsTests`;
  - integration tests: `Tests/Data/CheckoutServiceTests`, `OrderStatusServiceTests` and `OrderRepositoryTests`, with `SchemaTests` and `CartItemRepositoryTests` extended for the unique index.
- **Docs:**
  - ADR-0006 gets a dated note on what this change adds to its interfaces: the `expected` status and `now` parameters, the richer `Placed` result, and the three order repositories. It also records that the unique index replaces the earlier "no unique key" note, and adds the build-order row;
  - the US-04 and US-05 flows get build notes;
  - `docs/flows/README.md` gets the Seller Orders tab's click budget;
  - the ui-guidelines texts marked *proposed* that this change fixes become final.
