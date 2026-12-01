# Tasks

`CheckoutQuote`, `CheckoutService` and `OrderStatusService` are built test-first (`mattpocock-skills:tdd`), one failing test and then one passing change at a time. So are the repositories beneath them. The services are integration-tested against `TatakPinoy_Test` in the "Database" collection, with a fresh Buyer, Seller, Brand and products per test (`ProductTestData`). Each task names the test class or seam it targets. In each slice the forms come last, after the logic beneath them passes.

Forms follow `docs/ui-guidelines.md`. Their text comes from the specs `checkout`, `order-tracking` and `shopping-cart` and from `docs/flows/US-04-check-out.md` (S4 to X1) and `US-05-leave-an-honest-review.md` (E1 to S2, P1). Every message comes from an `InputChecks` constant or method, and every format from `DisplayFormat` through `Theme`. Each group ends with `dotnet build TatakPinoy.slnx` and `dotnet test TatakPinoy.slnx` passing, then a commit on the branch.

## 1. One cart line per product (spec: database-schema)

- [x] 1.1 Extend `Tests/Data/SchemaTests` first:
  - a second CartItems row for the same Buyer and product fails;
  - the same product for another Buyer succeeds.

  Then add `CREATE UNIQUE INDEX UQ_CartItems_Buyer_Product ON CartItems (BuyerUserId, ProductId);` to `database/schema.sql` (design.md §3). Verify the tests pass. The fixture rebuilds `TatakPinoy_Test` from `schema.sql`.
- [x] 1.2 Extend `Tests/Seed/SeedValidationTests` first: a `cart_items.csv` with the same BuyerEmail and ProductKey twice is rejected, with a message naming both. Then add the check to `SeedBuilder.CartItems`. Verify the tests pass.
- [x] 1.3 Regenerate the script with `dotnet run --project TatakPinoy.SeedGenerator`. Check with `git diff database/` that `create-and-seed.sql` changes only by the index. Rebuild the demo database with `sqlcmd -S localhost -E -C -i database/create-and-seed.sql`, and verify it runs without errors and `sys.indexes` lists `UQ_CartItems_Buyer_Product`. Run `dotnet test` and verify `CartItemRepositoryTests` still pass, since `Add` already keeps one line.
- [x] 1.4 Add ADR-0006's dated 2026-12-01 follow-up: the unique index replaces the change-4 sentence "There is no unique key on `CartItems`…", and why (design.md §3). Update the comment on `CartItemRepository` that says there is no unique key. Verify with `git diff docs/adr/ TatakPinoy/Data/CartItemRepository.cs`.

## 2. Checkout quote (spec: checkout)

- [x] 2.1 Write `Tests/Rules/CheckoutQuoteTests` first (design.md §1):
  - two brands give two Orders, in the order each brand's first line appears, with lines kept in cart order. The grouping equals `CartRules.Summarize`'s for the same lines;
  - with no province (null, "" and "  "), `Money` and `CheckoutTotal` are null, `ItemSubtotal` is filled, and `CanPlace` is false;
  - with "Benguet", each Order's `Money` has ShippingFee ₱60.00 and OrderTotal = ItemSubtotal + 60. `CheckoutTotal` equals the sum of the Order totals (₱1,260.00 + ₱1,490.00 = ₱2,750.00), and `CanPlace` is true;
  - the Platform fee comes from `FeeCalculator` (₱599.50 → ₱29.98), and the Order total never includes it;
  - an Unlisted line goes into `Unavailable`, not into an Order, and `CanPlace` is false even with a province. Two Unlisted lines keep cart order;
  - an empty list gives no Orders, `CanPlace` false and no throw;
  - "Atlantis" throws `ArgumentException`;
  - `CartItemId` and `Stock` don't affect the result: a line with quantity above its stock is still quoted.

  Then add `Rules/CheckoutQuote` and `OrderQuote`. Verify the tests pass.
- [x] 2.2 Add `FieldLimits.ShipAddress = 200`, with its case in `Tests/Rules/FieldLimitsTests` against `Orders.ShipAddress NVARCHAR(200)`. Add the Checkout texts in a new `Rules/InputChecks.Checkout.cs` (design.md §12), with exact-text tests written first in `Tests/Rules/InputChecksTests`. Cover each `checkout` spec message, including:
  - "for 1 order." against "for 2 orders.";
  - "Your Checkout made 1 order:";
  - the COD "— Unpaid (pay the courier on delivery)" line;
  - `OnlyLeftAtCheckout(3, "Piña Barong")` against `OnlyLeftAtCheckout(0, "Coco Bowl")`;
  - `NoLongerAvailable` with two names.

  Verify the tests pass.

## 3. Placing the order (spec: checkout)

- [x] 3.1 Write `Tests/Data/OrderRepositoryTests` first for the in-transaction writes and the lists:
  - `OrderRepository.Insert` returns the new id and stores every column;
  - `OrderItemRepository.Insert` and `ListForOrder` give the product name, quantity and stored unit price;
  - `OrderStatusHistoryRepository.Insert` and `ListForOrder` sort oldest first;
  - `ListForBuyer` returns only that Buyer's orders, sorted `PlacedAt DESC, OrderId ASC`, with the brand name;
  - `ListForBrand` returns only that Brand's orders with the buyer's full name, and its SQL selects no Email or Phone. Assert on the record, which has no such field.

  Then add `Data/OrderRepository` (with `OrderListItem`), `OrderItemRepository` (with `OrderLine`) and `OrderStatusHistoryRepository` (design.md §5). Verify the tests pass.
- [x] 3.2 Extend `Tests/Data/ProductRepositoryTests` and `CartItemRepositoryTests` first:
  - `TakeStock` lowers the stock and returns true when enough remains, and returns false and changes nothing when not;
  - `StockOf` reads the stock;
  - `ReturnStock(orderId)` adds each item's quantity back, including for a Hidden product;
  - `CartItemRepository.ListForBuyer(conn, tx, buyer)` returns the same lines as the plain overload;
  - `ClearForBuyer` deletes only that Buyer's lines.

  Then add `ProductRepository.LockForCart`, `TakeStock`, `StockOf` and `ReturnStock`, and the two `CartItemRepository` methods, all taking `SqlConnection` and `SqlTransaction` (design.md §2, §5). Verify the tests pass.
- [x] 3.3 Write `Tests/Data/CheckoutServiceTests` first (design.md §2):
  - two brands give two Orders in cart order. Each item's stock drops by its quantity, the cart is empty, and each Order has exactly one "Placed" history row at `now` and `PlacedAt = now`;
  - COD is stored Unpaid, and GCash and Card are stored Paid;
  - the stored Subtotal, ShippingFee (60), PlatformFee and Total equal `CheckoutQuote.For`'s for the same lines. `Placed` returns those Order totals, the brand names, the Payment status and the Checkout total;
  - an order item stores the product's current price after a price change made since the line was added;
  - a Hidden item, and an item whose brand is Suspended, return `Blocked` naming both in cart order. Nothing changes in stock, Orders or cart;
  - a cart of 5 against stock 3 returns `Short(name, 3)`, and nothing changes;
  - a fine first line and a short second line return `Short`, and the first product's stock is unchanged;
  - stock 0 returns `Short(name, 0)`;
  - **rollback (NFR-07):** the test creates an `AFTER DELETE` trigger on `CartItems` that throws when the deleted rows belong to its Buyer, and drops it in `finally`. `PlaceOrder` then throws `SqlException`, and stock, Orders, OrderItems, OrderStatusHistory and CartItems for that Buyer are all exactly as before;
  - an empty cart throws `InvalidOperationException`;
  - a blank address, a 201-character address and an unknown province throw `ArgumentException` before any write;
  - the address is stored trimmed.

  Then add `Data/CheckoutService`, `PlaceOrderResult` and `PlacedOrder`. Take the locks in the design's order: Products, then CartItems. Verify the tests pass.
- [x] 3.4 Update ADR-0006's 2026-12-01 note with what this slice adds:
  - `PlaceOrder`'s `now` parameter;
  - `Placed` carrying `PlacedOrder` and the Checkout total;
  - the three order repositories;
  - the lock order, Products then CartItems, with the reason;
  - the build-order row for change 5.

  Add a build note to `docs/flows/US-04-check-out.md` (US04-P3: the lock order and the out-of-stock Short sentence). Verify with `git diff docs/`.

## 4. Checkout screens (spec: checkout, shopping-cart)

- [x] 4.1 Add [Checkout] to `Forms/CartForm` (design.md §6):
  - the footer is [Remove] · [Continue shopping] · `lblBlockedNote` (moved from `flowUnder`, max width 400 logical, red) · [Checkout], with `WrapContents = false`;
  - `btnCheckout` is primary and `AcceptButton`;
  - it is enabled only when loaded, not empty and with no `BlockedNote`;
  - the click runs `EndEdit`, then a synchronous `Reload`, and opens `CheckoutForm` only if the fresh cart is still clean;
  - `OK` stores `PlacedOrders`, raises `CartChanged` and closes. `Retry` and `Cancel` reload.

  Keep `ProcessDialogKey` and the `CellValueChanged` checks as they are. Verify by building. The behaviour is checked in 4.3.
- [x] 4.2 Build `Forms/CheckoutForm` (1000 × 680, sizable, title "Checkout", design.md §7 and §8):
  - the "Deliver to" group (`txtAddress` with its error label, `cboProvince` with "Pick a province" then the 85 provinces A–Z, and the help line);
  - the "Payment" group with COD preselected and the note;
  - one Order panel per `OrderQuote`, and the Checkout total with its help line;
  - the footer [Back to cart] · `lblPlaceOrderNote` · [Place Order];
  - `Requote()` on load and on `cboProvince.SelectedIndexChanged`;
  - the address check beside the field;
  - the GCash and Card payment `TaskDialog`;
  - the busy state around `PlaceOrder`;
  - the "Orders placed", "Your order wasn't placed" and failure `TaskDialog`s;
  - `ActiveControl = txtAddress`.

  Verify by building. The behaviour is checked in 4.3.
- [x] 4.3 Verify by hand, on the rebuilt demo database at 125%, every `checkout` and `shopping-cart` scenario that doesn't need My Orders:
  - [Checkout] disabled with the note beside it for an Unavailable line and an over-stock line, enabled after [Remove] or lowering the quantity;
  - a product hidden in SQL after the cart opened, then [Checkout], which stays in the cart;
  - Enter while typing a quantity commits without opening Checkout;
  - Checkout opens with focus in the address, COD selected and "—" totals, and [Place Order] disabled with "Pick a delivery province first.";
  - picking a province gives ₱60.00 per Order and the right totals, and resetting it disables [Place Order] again;
  - the payment note switches;
  - the blank-address error and its clearing;
  - GCash [Cancel] and Esc keep the entries, and no order exists;
  - Card [Confirm payment] places the orders as Paid;
  - COD places two brands' orders: the stock drops, the cart empties and [Cart (0)] shows;
  - a stock lowered to 3 in SQL while Checkout is open gives "Only 3 of … are left." and [Back to cart] shows "Only 3 left";
  - a brand Suspended in SQL while Checkout is open gives the Blocked dialog;
  - a database stopped at [Place Order] keeps the entries, with nothing saved;
  - [Back to cart] keeps the cart.

  For each, check the Orders, OrderItems, OrderStatusHistory and CartItems rows in SQL. Fix any failure before ticking.

## 5. Order status changes (spec: order-tracking)

- [x] 5.1 Extend `Tests/Data/OrderRepositoryTests` first:
  - `ReadForChange` returns Status, PaymentMethod and PaymentStatus;
  - `SetStatus` changes the row only while it is still at `from`, and returns false otherwise.

  Then add both methods (design.md §4, §5). Verify the tests pass.
- [x] 5.2 Write `Tests/Data/OrderStatusServiceTests` first (design.md §4):
  - three Advances take a COD order Placed → Packed → Shipped → Delivered, with Payment Paid at Delivered and one history row per step at its `now`;
  - Cancel on a Placed, Paid GCash order returns `Changed(Cancelled, Paid)`, adds each item's quantity back to stock (including a Hidden product's) and writes a "Cancelled" row;
  - Confirm received on a Delivered order gives Completed;
  - Cancel on a Packed order returns `NotAllowed(Packed)` and changes nothing: status, payment, stock and history;
  - a stale `expected` (Placed passed when the order is Packed) returns `NotAllowed(Packed)` with Advance and changes nothing, which covers the double click;
  - any action on Completed or Cancelled returns `NotAllowed`;
  - an unknown order id throws `InvalidOperationException`.

  Then add `Data/OrderStatusService` and `OrderChangeResult`. Verify the tests pass.
- [x] 5.3 Add the order texts in a new `Rules/InputChecks.Orders.cs` (design.md §12), with exact-text tests written first in `Tests/Rules/InputChecksTests`:
  - `BuyerOrderNote` for each of the six statuses, null for Completed and Cancelled;
  - `MarkAs(Packed/Shipped/Delivered)`;
  - `SellerWaitNote` for Delivered, Completed and Cancelled;
  - `OrderNowIs(Packed)` → "This order is now Packed.";
  - the cancel question with and without "Refunds happen outside the app.";
  - every other `order-tracking` message.

  Verify the tests pass. Update ADR-0006's note with `Change`'s `expected` and `now` parameters and `Changed` carrying the payment. Verify with `git diff docs/adr/`.

## 6. My Orders (spec: order-tracking, shopping-cart)

- [x] 6.1 Add `btnMyOrders` ("My Orders") to BuyerMainForm with `AddHeaderButton`, called after `btnCart` and before `InitializeComponent()` (design.md §10). Verify by hand at 125%:
  - the header reads Name · [Cart (n)] · [My Orders] · [Log out];
  - [My Orders] is the same height as [Log out];
  - the cart button's accessible name is "Cart, 1 item" for one item.
- [x] 6.2 Build `Forms/MyOrdersForm` (1200 × 680, sizable, title "My Orders", design.md §9):
  - `dgvOrders` with Order # · Brand · Placed · Status · Payment · Order total, the given order or the top row selected;
  - the detail with "Ship to", the money, `dgvItems` and `dgvHistory` (oldest first);
  - [Cancel order] and [Confirm received], set by `OrderStatusRules.Allows`, hidden for Completed and Cancelled, with `lblOrderNote`;
  - the cancel question with [Keep order] as the default;
  - `OrderStatusService.Change` with `row.Status` as `expected`, mapping `Changed`, `NotAllowed` and `SqlException` to the status line, then a reload that keeps the selection;
  - `StockReturned`;
  - the empty state with [Browse products];
  - [Close] as `CancelButton`.

  Wire `btnMyOrders.Click` to open it, calling `ApplyFilters()` afterwards when `StockReturned`. Wire `btnCart.Click` so that, after CartForm closes with `PlacedOrders`, it refreshes the count, calls `ApplyFilters()` and opens `MyOrdersForm` on the first new order (US04-X1). Verify by building.
- [x] 6.3 Verify by hand at 125% every `order-tracking` Buyer scenario and the Checkout landing:
  - after a COD Checkout of two brands, [View my orders] (and closing "Orders placed" with Esc) lands on My Orders. The two new orders are at the top as Placed and Unpaid, the first is selected, its history shows "Placed" with the date and time, and the header reads [Cart (0)];
  - a product sold out by Checkout shows "Out of stock" on its card;
  - another Buyer sees only their own orders;
  - each seeded status shows the right buttons and note;
  - Cancel asks, Enter keeps the order, and confirming cancels it: it stays Paid for GCash, the stock comes back and the history gains "Cancelled";
  - the catalog refreshes after My Orders closes;
  - Confirm received on a Delivered order makes it Completed and hides the buttons;
  - a Placed order marked Packed in SQL, then Cancel, shows "This order is now Packed.";
  - the empty state for a new Buyer;
  - the database stopped on Cancel.

  Update `docs/flows/US-05-leave-an-honest-review.md`'s build notes (no Review column until change 6). Verify with `git diff docs/flows/`.

## 7. The Seller's Orders tab (spec: order-tracking)

- [x] 7.1 Build `Forms/OrdersTab` (UserControl, design.md §10):
  - `Initialize(sellerUserId, config)` and `LoadOrders()`;
  - master-detail with Order # · Placed · Buyer · Status · Payment · Order total, and the detail with the buyer's name, ship-to, items, money and history;
  - `btnNextStatus` (primary) named "Mark as …", or "Next status" disabled with `SellerWaitNote` beside it;
  - `Change(id, row.Status, Advance, DateTime.Now)`, with the status line and a reload that keeps the selection;
  - the empty state "No orders yet.".

  Host it in SellerMainForm's `tabOrders` in place of `lblOrdersSoon`, loading on `SelectedIndexChanged`. Verify by building.
- [x] 7.2 Verify by hand at 125% every `order-tracking` Seller scenario:
  - only the Seller's own Brand's orders show, with the buyer's name and address and no email or phone;
  - "Mark as Packed", "Mark as Shipped" and "Mark as Delivered" walk a COD order to Delivered and Paid, with history rows;
  - the disabled button and its note at Delivered, Completed and Cancelled;
  - a Suspended brand's Seller still advances a Placed order;
  - an order cancelled by the Buyer in another session (or in SQL) gives "This order is now Cancelled." on "Mark as Packed";
  - a Seller with no orders sees "No orders yet.".

  Add the Seller Orders tab row (1 click) to the click-budget table in `docs/flows/README.md`. Make the order notes final in ui-guidelines Section 11.2, removing *proposed*. Verify with `git diff docs/`.
- [x] 7.3 Make "Out of stock" on ProductDetailForm's stock line TextMuted (design.md §11). Verify by hand that a sold-out product's page shows it in TextMuted and an in-stock one in Text.

## 8. Manual checklist (US-04, US-05 E1 to P1, the Seller's orders)

- [x] 8.1 Rebuild the demo database, run `dotnet build TatakPinoy.slnx` and `dotnet test TatakPinoy.slnx`, then walk these at 125% scaling, noting each step ID's result in this task. An end-to-end harness in the session scratchpad may drive the real forms, as change 4's did:
  - reflection for private controls;
  - `PostMessage` for Enter and Esc;
  - UI Automation for `TaskDialog` text and accessible names;
  - SQL in place of SSMS;
  - the demo database rebuilt before each section and after the run.

  The list:
  - **US-04** (`docs/flows/US-04-check-out.md`):
    - criterion 1, US04-E1→X1: two brands give two orders, the stock drops, [Cart (0)] shows, and My Orders lists both as Placed and Unpaid;
    - criterion 2, US04-D5→O1→X1: GCash shows the simulated confirmation, then Paid;
    - criterion 3, US04-D2→S3: 5 against 3 in stock is still refused in the cart;
    - criterion 4, US04-S5: no province, no Place Order;
    - the flat-shipping scenario (₱60.00 per Order);
    - US04-D3→S4: Unavailable blocks Checkout;
    - US04-O1: Cancel saves nothing;
    - US04-D6→O3: Short at Place Order;
    - US04-D4: missing address;
    - US04-D1→S1: empty cart;
    - the double click on [Place Order];
    - a SQL fault at Place Order.
  - **US-05** (`docs/flows/US-05-leave-an-honest-review.md`):
    - US05-E1→S1, with the newest order selected;
    - US05-D1→S2: no Review button on any order, since there is no Review column before change 6;
    - US05-S2→P1→S3: Confirm received makes the order Completed;
    - US05-P1 `NotAllowed`;
    - the empty state.
  - **Seller (FR-22):** the next-status chain with COD Paid at Delivered, the disabled reasons, NFR-05 privacy, and a Suspended brand still fulfilling.
  - **Section 5 rules:**
    - every status change has a history row with its date and time;
    - Cancel keeps Paid and returns stock;
    - nothing moves out of Completed or Cancelled;
    - stored fees: Platform fee 5% rounded half away from zero, never in the Order total.
  - **NFR-07:** confirm in SQL that a refused or failed Place Order left no Orders, OrderItems or history rows and no stock change.
  - **NFR-08 click budget:** Checkout in 2 clicks, the payment dialog in 3, My Orders in 1, and the Seller Orders tab in 1.
  - **NFR-09:** no pop-up besides the flow's dialogs, and "Only N left" only in the cart and the Short dialog.
  - **UI at 125%:** CheckoutForm, MyOrdersForm and the Orders tab fit above the taskbar with nothing clipped, the Orders area scrolls, and the cart footer's long note wraps without pushing [Checkout] off its row.

  Fix any failure before ticking (`mattpocock-skills:diagnosing-bugs`). Rebuild the database afterwards, so the demo data is clean.

  **Results (2026-12-01):** the demo database was rebuilt, then the build had 0 warnings and `dotnet test` passed 785 of 785. One scratchpad harness run at 125% (DPI 120, working area 1920 × 1020) drove the real forms and passed 109 of 109 checks, with no unhandled exceptions. The database was rebuilt before each section and after the run. No app fixes were needed: the run's only failures were the harness's own reads (a card's stock is shown by `lblStock.Visible`, and a cart only sees a SQL change after it reloads).
  - **US-04:**
    - criterion 1, E1→X1: pass. Two brands made two orders, the stock dropped, [Cart (0)] showed, and My Orders listed both on top as Placed and Unpaid with the first selected.
    - criterion 2, D5→O1→X1: pass. GCash showed "Pay ₱1,469.50 to Tatak Pinoy for 2 orders.", and both orders were then Paid. Card was Paid too.
    - criterion 3, D2→S3: pass. 5 against 3 was refused with "Only 3 left of Cacao Body Scrub.", and the database was unchanged.
    - criterion 4, S5: pass. Totals showed "—", and [Place Order] was disabled with "Pick a delivery province first.".
    - flat shipping: pass. Every Order got ₱60.00.
    - D3→S4: pass. Unavailable and over-stock lines disabled [Checkout] with the red note. A product hidden after the cart opened kept the Buyer in the cart.
    - O1: pass. [Cancel] and Esc saved nothing and kept every entry.
    - D6→O3: pass. "Only 3 of … are left." led to [Back to cart] and "Only 3 left". At 0 the dialog read "… is out of stock. …". A Suspended brand gave the Blocked dialog with "No payment was taken.".
    - D4: pass. The error showed and cleared as the Buyer typed.
    - D1→S1: pass. The empty state showed with no [Checkout].
    - double click on [Place Order]: pass. Real mouse messages placed one Checkout: two Orders and two history rows.
    - SQL fault: pass. The failure dialog showed and every entry was kept.
  - **US-05:**
    - E1→S1: pass. My Orders opened in 1 click with the newest order selected, and Esc closed it.
    - D1→S2: pass. The items grid has no Review column.
    - S2→P1→S3: pass. Order 17 became Completed with a "Completed" history row, and the buttons were hidden.
    - P1 `NotAllowed`: pass. "This order is now Completed." showed in red, and no history row was added.
    - empty state: pass. A new Buyer saw "You haven't placed any orders yet.", and [Browse products] closed the window.
  - **Seller:** pass.
    - Mark as Packed, then Shipped, then Delivered took COD order 27 to Delivered and Paid.
    - That worked even though its brand, Lakbay Shades, is Suspended.
    - "Next status" was disabled with the right note at Delivered, Completed and Cancelled.
    - Only the brand's own orders showed. They had the buyer's name and address, and no Buyer email or phone appeared in any label, grid cell or accessible name.
    - A stale click gave "This order is now Cancelled.".
    - A Seller with no orders, and one with no brand, saw "No orders yet.".
  - **Section 5:** pass.
    - Every change wrote a history row with its date and time.
    - Cancel kept Paid and returned the stock, including the last unit.
    - Completed and Cancelled hide or disable every action. `OrderStatusServiceTests` covers all six actions out of a final state.
    - Fees: ₱99.50 stored Platform fee ₱4.98 and Order total ₱159.50, with the fee not in the total.
  - **NFR-07:** pass. Short, Blocked, Short at 0 and the SQL fault each left the Orders, OrderItems and history counts and the total stock unchanged.
  - **NFR-08:** pass. Checkout is 2 clicks ([Cart (n)], [Checkout]), the payment dialog is 3, My Orders is 1, and the Seller Orders tab is 1 (it loads with the top row selected).
  - **NFR-09:** pass.
    - The only dialogs seen were the payment dialogs, "Orders placed", "Your order wasn't placed", the "Checkout" failure and "Cancel order".
    - "Only N left" comes only from `CartRules.StockMark` (the cart) and `OnlyLeftAtCheckout` (the Short dialog).
  - **UI at 125%:** pass.
    - CheckoutForm (1304 × 967), MyOrdersForm (1561 × 967) and the maximized Seller form fit the working area with nothing clipped.
    - The Checkout orders area scrolls (1041 px of content in 841).
    - The cart's long note wraps to 4 lines, and [Checkout] stays on its row.

## Workflow follow-up

- After group 8, `docs/workflow.md` steps 6 to 8 follow:
  - UI review of CartForm's footer, CheckoutForm, the dialogs, MyOrdersForm and the Orders tab against `docs/ui-guidelines.md` Section 16;
  - code review with `main` as the fixed point;
  - any fixes from the manual checklist.
- Then archive with `/openspec-archive-change add-checkout-and-orders`, tick change 5 in `docs/workflow.md`, and ask before merging into main.
