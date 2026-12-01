# Design

## Context

Changes 1 to 4 left these in place:

- **Tables and models.** `Orders`, `OrderItems` and `OrderStatusHistory`, with their CHECK constraints, plus the `Order`, `OrderItem` and `OrderStatusHistoryEntry` models and the enums `OrderStatus`, `PaymentMethod` and `PaymentStatus`, whose names equal the CHECK values (ADR-0003). No order repository exists yet. The seed holds orders in every status, each with its history rows (NFR-11).
- **Tested rules.** `FeeCalculator.ForOrder` (Item subtotal, Platform fee, Net earnings, Order total) and `OrderStatusRules` (`Placed`, `Allows`, `Apply`) are tested in change 1. `ShippingZoneCalculator.FlatFee` is ₱60, and `FeeFor` stays unused by the app until change 8.
- **The cart.** `CartLine(CartItemId, ProductId, ProductName, BrandId, BrandName, BrandRegion, UnitPrice, Quantity, Stock, IsListed)`, with the current price and `IsListed` from `ProductRepository.ListedCondition`. `CartRules.Summarize` groups lines by brand in order of each brand's first line, and its `BlockedNote` is non-null while a line is Unavailable, over stock or out of stock.
- **Cart locks.** `CartItemRepository.Add` locks the product row (`UPDLOCK`), then the Buyer's line (`UPDLOCK, HOLDLOCK`). `SetQuantity` is one guarded UPDATE, and `Remove` one DELETE. `CartItems` has no index besides its primary key, so `Add`'s `HOLDLOCK` takes key-range locks across the whole table.
- **CartForm.** Its footer holds [Remove] and [Continue shopping] (`CancelButton`), and it has no `AcceptButton`. The red blocked note sits under the totals in `flowUnder`. Quantity checks run in `dgvCart_CellValueChanged`, with deferred reloads. `ProcessDialogKey` stops Esc during an edit from reaching `CancelButton`. `CartChanged` drives `BuyerMainForm.RefreshCartCount`.
- **The header.** `MainForm.AddHeaderButton` inserts a button just left of [Log out]. It must be called before `InitializeComponent()`, so the form's autoscale sizes it, as `btnCart` is.
- **SellerMainForm.** It hosts `BrandTab` and `ProductsTab` as UserControls with `Initialize`/`Load…` methods. The Orders tab is a placeholder label (`lblOrdersSoon`).
- **Theme.** `StylePrimary`, `StyleSecondary`, `StyleGrid`, `ShowStatus`, `ShowFieldError` and `ShowDisabledReason`, the partial `InputChecks` message class, `FieldLimits` and `DisplayFormat`.
- **The test fixture.** It rebuilds `TatakPinoy_Test` from `schema.sql` on every run. The seed generator writes `create-and-seed.sql` from `schema.sql` plus the CSVs.

The US-04 flow fixes every Checkout screen and text, and US-05 fixes My Orders up to Confirm received. ADR-0006 fixes the shapes of `CheckoutQuote`, `CheckoutService` and `OrderStatusService`, and this design adds to them where noted. The specs `checkout`, `order-tracking` and `shopping-cart` fix the texts the flows leave open.

## Goals / Non-Goals

**Goals:**

- The preview and the stored numbers come from one pure `CheckoutQuote`, so they can't disagree.
- Placing an order is one transaction with a fixed lock order shared with the cart, so it neither deadlocks with `Add` nor leaves anything half-saved (NFR-07).
- Every status change goes through `OrderStatusRules` and one guarded write, so a stale screen can't apply a change twice or skip a step.
- Forms only read controls, call `CheckoutQuote`, a service or a repository, and show the result.

**Non-Goals:**

- Reviews, and the Review column in My Orders (change 6).
- Zone shipping (change 8) and the "Where your peso goes" panel (change 9).
- Ownership checks inside `OrderStatusService` (ADR-0006: the forms only list a Buyer's own orders or a Seller's own Brand's).
- Fixing `Theme.SizeButton`'s scaling (§11).
- Refunds, real payments, and editing the address after Checkout (SRS Section 10).

## Decisions

### 1. `CheckoutQuote`: one pure quote for the preview and the save (ADR-0006)

```csharp
public sealed record OrderQuote(int BrandId, string BrandName, IReadOnlyList<CartLine> Lines,
                                decimal ItemSubtotal, OrderMoney? Money);   // Money null until a province is picked

public sealed record CheckoutQuote(IReadOnlyList<OrderQuote> Orders, IReadOnlyList<CartLine> Unavailable,
                                   decimal? CheckoutTotal, bool CanPlace)
{
    public static CheckoutQuote For(IReadOnlyList<CartLine> lines, string? deliveryProvince);
}
```

- **It takes change 4's `CartLine` unchanged** and ignores `CartItemId` and `Stock`. It does not check stock. The cart caps quantities, and `CheckoutService`'s guarded UPDATE is the real check (ADR-0006).
- **Grouping:**
  - the listed lines are grouped with `GroupBy(l => l.BrandId)` over the lines in the order given, which is the same call as `CartRules.Summarize`. So Order 1 of 2 is the brand whose line was added first, as in the cart;
  - Unlisted lines go into `Unavailable`, in cart order, and into no Order.
- **Money:**
  - `ItemSubtotal` is always filled, because US04-S5 shows it before a province is picked;
  - with a province, `Money = FeeCalculator.ForOrder(lines, ShippingZoneCalculator.FlatFee)` and `CheckoutTotal` is the sum of the Order totals;
  - with no province (null or blank), `Money` and `CheckoutTotal` are null.

  Change 8 replaces `FlatFee` with `FeeFor(order's BrandRegion, province)`, its one call site.
- **`CanPlace`** is true only when there is a province, nothing is Unavailable and there is at least one Order.
- **Errors:** a non-blank province that isn't one of `Regions.Provinces` throws `ArgumentException`. The dropdown makes that a bug, and change 8's `FeeFor` throws the same way. An empty `lines` list gives no Orders and `CanPlace` false, with no throw, so the form never has to special-case it.
- **Rejected: extending `CartSummary`.** The cart has no province or money beyond the items total. Folding Checkout into `CartRules` would give one class two rule sets that change for different reasons (FR-17 against FR-18 and FR-36).

### 2. `CheckoutService.PlaceOrder`: one transaction, Products locked before CartItems

```csharp
public sealed class CheckoutService(string connectionString)
{
    public PlaceOrderResult PlaceOrder(int buyerUserId, string shipAddress, string deliveryProvince,
                                       PaymentMethod method, DateTime now);
}

public sealed record PlacedOrder(int OrderId, string BrandName, decimal OrderTotal, PaymentStatus Payment);

public abstract record PlaceOrderResult
{
    public sealed record Placed(IReadOnlyList<PlacedOrder> Orders, decimal CheckoutTotal) : PlaceOrderResult;
    public sealed record Blocked(IReadOnlyList<string> ProductNames) : PlaceOrderResult;
    public sealed record Short(string ProductName, int Left) : PlaceOrderResult;
}
```

These are the steps, which are Section 5 "Placing an order" with the lock order made explicit:

0. **Backstop checks, before any SQL.** The address is trimmed, and a blank one or one over `FieldLimits.ShipAddress` throws `ArgumentException`. A province not in `Regions.Provinces` throws `ArgumentException` too. The form has already checked both beside the field.
1. **Open one connection and `BeginTransaction()`** (READ COMMITTED).
2. **Lock the cart's products first:** `ProductRepository.LockForCart(conn, tx, buyer)` runs `SELECT p.ProductId FROM Products p WITH (UPDLOCK, ROWLOCK) WHERE p.ProductId IN (SELECT ProductId FROM CartItems WHERE BuyerUserId = @buyer) ORDER BY p.ProductId`. The rows are locked in ProductId order, the order of the clustered key.
3. **Then lock and read the cart:** `CartItemRepository.ListForBuyer(conn, tx, buyer)` is `ListForBuyer`'s query with `CartItems c WITH (UPDLOCK, HOLDLOCK)`. The products are already ours, so the current price, stock and `IsListed` can't change until commit. An empty cart throws `InvalidOperationException` (ADR-0006: Checkout can't open with one).
4. **Quote:** `CheckoutQuote.For(lines, province)`. If `Unavailable` isn't empty, roll back and return `Blocked`, naming every Unavailable item in cart order (Section 5 step 1).
5. **Take the stock:** for each line of each Order, in quote order, `ProductRepository.TakeStock(conn, tx, productId, qty)` runs the SRS statement `UPDATE Products SET Stock = Stock - @qty WHERE ProductId = @id AND Stock >= @qty` and returns whether one row changed. On a miss, `StockOf(conn, tx, id)` reads what is left. Then roll back and return `Short(name, left)`, which also undoes the stock taken for earlier lines (Section 5 step 2).
6. **Insert per Order:**
   - `OrderRepository.Insert(conn, tx, order)` with `OUTPUT INSERTED.OrderId`. It stores ShipAddress, ShipProvince, PaymentMethod, the Status and PaymentStatus from `OrderStatusRules.Placed(method)`, Subtotal, ShippingFee, PlatformFee and Total from the quote's `OrderMoney`, and `PlacedAt = now`;
   - `OrderItemRepository.Insert` for each line, at the line's `UnitPrice`, which is the current price read in step 3;
   - `OrderStatusHistoryRepository.Insert(conn, tx, orderId, Placed, now)` (Section 5 step 3).
7. **Empty the cart:** `CartItemRepository.ClearForBuyer(conn, tx, buyer)`, a `DELETE … WHERE BuyerUserId = @buyer` (step 4).
8. **Commit, then return `Placed`,** with each Order's stored id, brand, Order total and Payment status, and the Checkout total (step 5).

Any exception rolls back and is rethrown (ADR-0006).

- **Why this lock order:** `Add` locks Products, then CartItems. If Checkout read CartItems first, a concurrent `Add` for a product in the same cart could hold the product while waiting for the cart line, and Checkout would hold the cart while waiting for the product. That is a cycle. With Products locked first everywhere, whichever transaction reaches a product first finishes first. The other cart writes can't form a cycle with Checkout either:
  - `SetQuantity` and `Remove` are single statements on one cart row;
  - `OrderStatusService`'s Cancel locks an existing Orders row, then Products, while Checkout only inserts new Orders rows and never waits on an existing one.
- **Why re-read inside the transaction:** the form's lines are only for the preview, and ADR-0006 says the service never trusts them. The price that is stored is the one read in step 3. `Placed` carries the stored totals, so "Orders placed" shows what was saved even if a price changed after the preview. Section 5 step 3 accepts that change.
- **`Short` when none is left:** `Left` can be 0. The form then shows "<name> is out of stock. Remove it from your cart and try again." in place of "Only 0 of <name> are left." (spec `checkout`). This is the one Checkout text not taken from the flow. It mirrors the cart's own out-of-stock sentence.
- **`now` is passed in,** as `AccountService.SignUp` and `BrandService` take it, so tests can assert `PlacedAt` and `ChangedAt` exactly.
- **Rejected: one join query that locks Products and CartItems together.** The plan decides which table it reads first, so the lock order would depend on the optimizer.
- **Rejected: checking stock from the step 3 read and skipping the guarded UPDATE.** The locks make that read reliable. But Section 5 names the guarded statement, ADR-0002 is built around it, and the panel will look for it.

### 3. A unique index on `CartItems (BuyerUserId, ProductId)`

```sql
CREATE UNIQUE INDEX UQ_CartItems_Buyer_Product ON CartItems (BuyerUserId, ProductId);
```

- **Why now:** `Add`'s `HOLDLOCK` lookup, and Checkout's step 3, take key-range locks. Without an index on the Buyer column, the scan locks every range in the table. Then one Buyer's Checkout would block every other Buyer's Add until it commits. With the index, the ranges cover only that Buyer's keys.
- **Why unique:** change 4 rejected a unique key only because it changed `schema.sql` and forced a rebuild. This change pays that cost for the index anyway, so making it unique costs nothing more. It also turns "one line per product" from a habit of `Add` into a rule of the database (spec `database-schema`). `Add` already keeps one line per product, so no app path hits the unique error. A row inserted by hand now fails loudly instead of showing a duplicate line.
- **Seed:** `cart_items.csv` holds no duplicate (Buyer, product) pair. `SeedBuilder.CartItems` gains a check that rejects one with a clear message, so a later CSV edit fails in the generator, not in `sqlcmd`.
- **Rebuild:**
  - edit `schema.sql`;
  - run `dotnet run --project TatakPinoy.SeedGenerator` to regenerate `create-and-seed.sql`;
  - run `sqlcmd -S localhost -E -C -i database/create-and-seed.sql`.

  The test database rebuilds itself on every run.
- ADR-0006's 2026-12-01 sentence "There is no unique key on `CartItems`…" gets a dated follow-up note rather than an edit.
- **Rejected: a plain, non-unique index.** It fixes the locking but leaves the duplicate-line edge that change 4 documented as a trade-off.

### 4. `OrderStatusService.Change`: guarded on the status the screen showed

```csharp
public sealed class OrderStatusService(string connectionString)
{
    public OrderChangeResult Change(int orderId, OrderStatus expected, OrderAction action, DateTime now);
}

public abstract record OrderChangeResult
{
    public sealed record Changed(OrderStatus Status, PaymentStatus Payment) : OrderChangeResult;
    public sealed record NotAllowed(OrderStatus Current) : OrderChangeResult;
}
```

In one transaction:

1. `OrderRepository.ReadForChange(conn, tx, orderId)` reads Status, PaymentMethod and PaymentStatus `WITH (UPDLOCK)`. An unknown id throws `InvalidOperationException`.
2. If the Status isn't `expected`, or `OrderStatusRules.Allows(current, action)` is false, roll back and return `NotAllowed(current)`.
3. `change = OrderStatusRules.Apply(current, action, method, payment)`.
4. `OrderRepository.SetStatus(conn, tx, orderId, from: current, change.Status, change.Payment)`, guarded with `WHERE OrderId = @id AND Status = @from`. The `UPDLOCK` makes a miss impossible, but a miss would still roll back and return `NotAllowed` with a fresh read.
5. `OrderStatusHistoryRepository.Insert(conn, tx, orderId, change.Status, now)`.
6. If `change.RestoresStock`, `ProductRepository.ReturnStock(conn, tx, orderId)` runs `UPDATE p SET Stock = p.Stock + oi.Quantity FROM Products p JOIN OrderItems oi ON oi.ProductId = p.ProductId WHERE oi.OrderId = @order`. Stock comes back even if the product is now Hidden or its brand Suspended. Stock is a count, and the listed flag decides visibility separately.
7. Commit, then return `Changed`.

- **Why `expected` (an addition to ADR-0006):** `Advance` is relative. Suppose the Seller double-clicks "Mark as Packed", or acts on a stale row. Without `expected`, the second call would succeed again and move Packed to Shipped. With it, the second call returns `NotAllowed(Packed)`. `BrandService.Decide` guards the same way. The ADR's "status changed underneath" test becomes "a stale expected status returns `NotAllowed` and changes nothing".
- **Payment in `Changed`** lets the Seller's status line and the test see COD turn Paid at Delivered without another read.
- **Lock order:** Orders row, then Products. Checkout never waits on an existing Orders row (§2), so the two can't form a cycle.

### 5. Repositories: one per table, with reads joined for display (ADR-0002, NFR-10)

```csharp
public sealed record OrderListItem(int OrderId, int BrandId, string BrandName, string BuyerName, DateTime PlacedAt,
                                   OrderStatus Status, PaymentMethod Method, PaymentStatus Payment,
                                   string ShipAddress, string ShipProvince,
                                   decimal Subtotal, decimal ShippingFee, decimal Total);
public sealed record OrderLine(string ProductName, int Quantity, decimal UnitPrice);
```

| Repository | New methods |
| --- | --- |
| `OrderRepository` | `Insert(conn, tx, Order) → int`; `ListForBuyer(buyerUserId)`; `ListForBrand(brandId)`; `ReadForChange(conn, tx, orderId)`; `SetStatus(conn, tx, orderId, from, to, payment) → bool` |
| `OrderItemRepository` | `Insert(conn, tx, orderId, productId, quantity, unitPrice)`; `ListForOrder(orderId) → OrderLine[]` (joins Products for the name) |
| `OrderStatusHistoryRepository` | `Insert(conn, tx, orderId, status, changedAt)`; `ListForOrder(orderId)`, ordered by `ChangedAt, HistoryId` |
| `ProductRepository` | `LockForCart`, `TakeStock → bool`, `StockOf`, `ReturnStock` (all `conn, tx`) |
| `CartItemRepository` | `ListForBuyer(conn, tx, buyer)` (locking overload, sharing the column list and mapper), `ClearForBuyer(conn, tx, buyer)` |

- **Read models:** the records live in the repository file, as `CatalogItem` does in `ProductRepository.cs`.
- **The two lists:**
  - `ListForBuyer` joins Brands for `BrandName` and returns `BuyerName` as "";
  - `ListForBrand` joins Users and selects **only `u.FullName`**. It never selects Email or Phone (NFR-05).
  - Both sort by `PlacedAt DESC, OrderId ASC`: newest Checkout first, and within one Checkout in Checkout order. That puts the new Orders at the top with "Order 1 of n" selected (US04-X1).
- **Status and payment strings** map with `Enum.Parse`, and are written with `ToString()` (ADR-0003).
- **Details on demand:** each list row carries the ship-to and money columns, so selecting a row costs two small reads (items, history), not three.
- **Rejected: one `OrderRepository` that also writes OrderItems and history.** It breaks one repository per table (NFR-10). The coordinators exist precisely to span tables (ADR-0002).

### 6. CartForm: [Checkout] in the footer

- **Footer, left to right:** [Remove] · [Continue shopping] · red blocked note · **[Checkout]**. It is built right-to-left, so [Checkout] is added first. `lblBlockedNote` moves from `flowUnder` into `flowFooter`, with `MaximumSize` width 400 logical, so it wraps. The footer gets `WrapContents = false`, so a long note grows the footer's height instead of pushing a button onto a new row.
- `btnCheckout` gets `Theme.StylePrimary` and becomes `AcceptButton`. `btnBrowse` stays the empty state's only primary, and the footer is hidden then.
- **Enabled** = loaded and `Lines.Count > 0` and `BlockedNote is null`. `Theme.ShowDisabledReason(btnCheckout, lblBlockedNote, note)` sets the note and its AccessibleDescription. Then the note's colour is set to Error (ui-guidelines 11.2: the cart's note is the one red disabled reason).
- **Click (US04-D1, D3 at the moment of Checkout):**
  1. `dgvCart.EndEdit()`, so a typed quantity is committed through the existing `CellValueChanged` path;
  2. `Reload()` synchronously;
  3. open `CheckoutForm` only if the fresh summary has lines, no `BlockedNote` and no `_quantityError`. Otherwise stay, with the fresh rows showing why.

  The deferred reload that `CellValueChanged` queued runs again afterwards, which is harmless.
- **Results from `CheckoutForm.ShowDialog`:**
  - `OK`: the orders were placed. CartForm stores `PlacedOrders`, raises `CartChanged` and closes with `OK`;
  - `Retry`: refused, "Back to cart". Reload;
  - `Cancel`: Back to cart, Esc or the close box. Reload.
- **Enter in the grid:** `DataGridView` handles Enter itself, both while editing (commit) and while focused (next row), so `AcceptButton` never fires from the grid. Esc keeps `ProcessDialogKey`'s edit-cancel. The checklist checks both (spec: Enter while editing a quantity).

### 7. CheckoutForm

- **Size and layout:** 1000 × 680, sizable, `StartPosition = CenterParent`, title "Checkout". A scrolling content panel holds, top to bottom:
  - the title;
  - GroupBox "Deliver to", in the three-column grid (ui-guidelines 7.2):
    - `txtAddress`: multi-line, 4 lines, `MaxLength = FieldLimits.ShipAddress`, `AcceptsReturn`, with its error label;
    - `cboProvince`: DropDownList, "Pick a province" then `Regions.Provinces` sorted A–Z with `StringComparer.InvariantCulture` (case-insensitive, like BrandProfileForm, so "Davao de Oro" comes before "Davao Occidental"), `DropDownHeight = 320`;
    - the province help line;
  - GroupBox "Payment": `rdoCod` (checked), `rdoGCash`, `rdoCard`, and `lblPaymentNote`;
  - the Orders area: one bordered panel per `OrderQuote`, built in code on load, because the count varies. Each panel has its heading, one row per line (name · "2 × ₱600.00" · line total), then "Item subtotal", "Shipping" and "Order total". The form keeps references to each panel's two money labels;
  - "Checkout total" in Heading, with the help line while no province is picked. It sits in a strip docked above the footer, outside the scrolling area, so the amount stays in view beside [Place Order] however many Orders there are (UI review).
- **Footer:** [Back to cart] (`CancelButton`, `DialogResult.Cancel`) · `lblPlaceOrderNote` · **[Place Order]** (primary, `AcceptButton`). `ActiveControl = txtAddress`. Enter inside the multi-line address types a new line (ui-guidelines 12).
- **Input:** it takes the Buyer, the config and the cart lines from CartForm's fresh `Reload` (US04-S5 Data: "the same load as US04-D1").
- **Events:**
  - `cboProvince.SelectedIndexChanged` runs `Requote()`. It calls `CheckoutQuote.For(_lines, index > 0 ? province : null)`, fills each panel's Shipping and Order total with `Theme.MoneyOrDash`, fills the Checkout total, sets `btnPlaceOrder.Enabled = quote.CanPlace`, and calls `ShowDisabledReason(btnPlaceOrder, lblPlaceOrderNote, CanPlace ? null : PickProvinceFirst)`. It also runs once on load.
  - `rdo*.CheckedChanged` swaps the payment note.
  - `txtAddress.TextChanged` clears the address error.
- **`btnPlaceOrder.Click`:**
  1. `InputChecks.Text(txtAddress.Text, FieldLimits.ShipAddress, EnterStreetAddress)`. On an error, `ShowFieldError` and focus the field, then stop.
  2. GCash or Card: the payment `TaskDialog` (§8). Anything but [Confirm payment] stops here, with the entries kept.
  3. Disable [Place Order] and set `UseWaitCursor`, then call `PlaceOrder(buyer, address, province, method, DateTime.Now)`.
  4. Map the result:
     - `Placed`: the "Orders placed" TaskDialog, then `PlacedOrders = result` and `DialogResult = OK`;
     - `Blocked` or `Short`: the "Your order wasn't placed" TaskDialog, then `DialogResult = Retry`;
     - `SqlException`: the error TaskDialog "Couldn't place your order. Nothing was saved. Try again." (plus "No payment was taken."). Then re-enable the button, and stay.
  5. Restore the cursor in `finally`.
- **Rejected: re-reading the cart when CheckoutForm opens.** CartForm has just reloaded it, and `PlaceOrder` re-reads it inside the transaction anyway, so a third read adds nothing.

### 8. Dialogs: `TaskDialog` throughout (ui-guidelines 11.4)

| Dialog | Caption / heading | Buttons (default in bold) | Icon |
| --- | --- | --- | --- |
| Payment | "GCash payment (simulated)" or "Card payment (simulated)" / "Pay ₱2,750.00 to Tatak Pinoy for 2 orders." + "This is a demo. No real money moves." | [Cancel] **[Confirm payment]** | none |
| Orders placed | "Orders placed" / "Your Checkout made 2 orders:", the order lines, "Checkout total …", "Each brand ships its own order. Track them in My Orders." | **[View my orders]** | none |
| Not placed | "Your order wasn't placed" / the Blocked or Short sentence (+ "No payment was taken.") | **[Back to cart]** | none |
| Place failed | "Checkout" / "Couldn't place your order. Nothing was saved. Try again." (+ "No payment was taken.") | **[Close]** | Error |
| Cancel order | "Cancel order" / "Cancel order #1042 from Habi Co.?" + "The brand won't ship it, and its items go back on sale. This can't be undone." (+ "Refunds happen outside the app.") | **[Keep order]** [Cancel order] | none |

- `AllowCancel = true` everywhere. Any result other than the primary counts as Cancel. "Orders placed" has only one outcome, so every way of closing it continues to My Orders.
- **[Confirm payment] is the default.** Confirming takes nothing away; nothing is saved until it is clicked. **[Keep order] is the default** on the cancel question, because cancelling takes the order away (ui-guidelines 11.4).
- **Payment before the call (flow US04-D5 → O1 → P3):** Cancel then truly saves nothing, and `PlaceOrder` can store Paid at insert. The rejected alternative was to place first and mark Paid after the dialog. That would need a second transaction, and it would leave Unpaid GCash orders if the dialog were cancelled.

### 9. MyOrdersForm

- **Size and layout:** 1200 × 680, sizable, title "My Orders", master-detail (ui-guidelines 7.1):
  - on the left (55%): `dgvOrders` with Order # · Brand · Placed · Status · Payment · Order total;
  - on the right:
    - "Ship to" with the address and province;
    - Item subtotal, Shipping fee and Order total;
    - `dgvItems` (Product · Qty · Unit price);
    - `dgvHistory` (Status · Date and time);
    - an actions row with [Cancel order] and [Confirm received], both secondary, since the form has no primary (ui-guidelines 15);
    - `lblOrderNote` under them.

  The status line sits under the title, and the footer holds [Close] (`CancelButton`). The empty state is "You haven't placed any orders yet." with [Browse products], which closes the form.
- **Constructor:** `MyOrdersForm(User buyer, AppConfig config, int? selectOrderId = null)`. On load it reads `ListForBuyer` and selects `selectOrderId`'s row, or the top row.
- **`dgvOrders.SelectionChanged`:**
  1. fill the detail from the row's `OrderListItem`;
  2. read the items and the history;
  3. set the buttons from `OrderStatusRules.Allows(status, Cancel / ConfirmReceived)`. They are visible unless the order is Completed or Cancelled;
  4. set the note from `InputChecks.BuyerOrderNote(status)`.
- **Actions:** each calls `OrderStatusService.Change(id, row.Status, action, DateTime.Now)` under the wait cursor, with the button disabled, then reloads the list and keeps the selection by `OrderId`:
  - `Changed`: a green status line ("Order #1042 cancelled." / "Order #1042 completed.");
  - `NotAllowed`: red "This order is now Packed.";
  - `SqlException`: red "Couldn't update the order. Try again.", without the reload: the change rolled back, so the row is still right, and a reload against a database that just failed would replace the message with "Couldn't load your orders. Try again." (code review).

  A Cancel that changed something sets `StockReturned = true`. BuyerMainForm reads it to refresh the catalog.

### 10. The Seller's `OrdersTab` and the Buyer header

- **`OrdersTab` (UserControl), modelled on `ProductsTab`:**
  - `Initialize(sellerUserId, config)` and `LoadOrders()`. SellerMainForm calls `LoadOrders` on `tabControl.SelectedIndexChanged` for `tabOrders`, and the placeholder label goes;
  - `LoadOrders` finds the Brand with `BrandRepository.FindBySeller`, then calls `OrderRepository.ListForBrand`. With no Brand or no orders, it shows the empty state, "No orders yet." with "Orders for your products show here.";
  - it is master-detail like MyOrdersForm, with the Buyer column and the buyer's name in the detail;
  - **one primary:** `btnNextStatus` with `lblNextNote` beside it. When `Allows(status, Advance)`, the text is `InputChecks.MarkAs(Apply(...).Status)` ("Mark as Packed"). Otherwise it reads "Next status", is disabled, and `ShowDisabledReason` shows `InputChecks.SellerWaitNote(status)`;
  - a click calls `Change(id, row.Status, Advance, DateTime.Now)`. `Changed` shows "Order #1042 marked as Packed.", and the other outcomes show as on MyOrdersForm.
- **The Buyer header (BuyerMainForm):**
  - `AddHeaderButton(btnCart)`, then `AddHeaderButton(btnMyOrders)`, both before `InitializeComponent()`. Each insert lands just left of [Log out], which gives Name · [Cart (n)] · [My Orders] · [Log out] (ui-guidelines 7.1), and the autoscale sizes [My Orders] like [Log out];
  - `btnMyOrders.Click` opens `MyOrdersForm`, and calls `ApplyFilters()` afterwards if `StockReturned`;
  - `btnCart.Click`: after CartForm closes, it calls `RefreshCartCount()` as now. If `PlacedOrders` is set, it also calls `ApplyFilters()` (the stock dropped, maybe to "Out of stock"), then opens `MyOrdersForm(selectOrderId: PlacedOrders.Orders[0].OrderId)` (US04-X1). The modal depth stays at 3: main form, then cart, then checkout, then dialog. My Orders opens only after those close.

### 11. Known UI debt: decided here

- **`Theme.SizeButton` stays as it is.** It sets `MinimumSize` and `Height` in raw pixels after `InitializeComponent`, so most buttons are about 34 px at 125% instead of 43. A correct fix has to scale by each container's `AutoScaleFactor` without double-scaling UserControls. It touches every form built so far, and it needs its own measurement pass. That is a bug-fix-day item (Day 3), not something to fold into the riskiest change. The new forms use the same helpers, so they at least match the existing ones. The header button is unaffected, because `AddHeaderButton` runs before `InitializeComponent`.
- **"Out of stock" on the product page turns TextMuted** (ui-guidelines 4.2): `lblStock.ForeColor = stock <= 0 ? Theme.TextMuted : Theme.Text`. It is one line, and this change is the first one in which the app itself can sell a product out.

### 12. Texts, limits and docs

- **`InputChecks.Checkout.cs`:** `ProvincePlaceholder` ("Pick a province"), `ProvinceHelp`, `CodNote`, `SimulatedPaymentNote`, `PickProvinceFirst`, `PickProvinceForTotals`, `EnterStreetAddress`, `OrderHeading(i, n, brand)`, `PaymentTitle(method)`, `PayFor(total, count)`, `DemoNoMoney`, `OrdersPlaced`, `CheckoutMade(count)`, `PlacedLine(id, brand, total, payment)`, `CheckoutTotalLine(total)`, `EachBrandShips`, `NotPlaced`, `NoLongerAvailable(names)`, `OnlyLeftAtCheckout(left, name)` (which switches to the out-of-stock sentence at 0), `NoPaymentTaken` and `PlaceOrderFailed`.
- **`InputChecks.Orders.cs`:** `NoOrdersYet`, `SellerNoOrders`, `SellerNoOrdersHelp`, `BuyerOrderNote(status)`, `MarkAs(status)`, `NextStatusIdle`, `SellerWaitNote(status)`, `OrderNowIs(status)`, `OrderCancelled(id)`, `OrderCompleted(id)`, `OrderMarked(id, status)`, `OrdersLoadFailed`, `OrderUpdateFailed`, and the cancel question's texts.
- Each gets an exact-text test against its spec. `FieldLimits.ShipAddress = 200` joins the schema-length test.
- **Docs:**
  - ADR-0006 gets a 2026-12-01 note on the `expected` and `now` parameters, the `Placed` record with `PlacedOrder`, `OrderChangeResult.Changed` carrying the payment, the three order repositories, the lock order, and the unique index superseding the "no unique key" note. It also gets the build-order row;
  - the US-04 flow gets build notes (the lock order, and the out-of-stock Short sentence), and so does US-05 (no Review column until change 6);
  - `docs/flows/README.md` gets the Seller Orders tab row (1 click);
  - ui-guidelines 11.2 turns the *proposed* order notes into final text.

## Risks / Trade-offs

- **[Risk] Deadlock or long blocking between Checkout and cart writes.** → There is one lock order (Products, then CartItems, §2), and the unique index keeps range locks to one Buyer (§3). The UI is modal per Buyer, so a Buyer can't race their own Checkout. A deadlock victim surfaces as a `SqlException`, rolls back, and shows "Couldn't place your order. Nothing was saved. Try again.", which is safe to retry.
- **[Risk] The rollback isn't proven.** → `CheckoutServiceTests` forces a fault at the last write. A test-only `AFTER DELETE` trigger on `CartItems` throws for the test's Buyer. The test then asserts that stock, Orders, OrderItems, history and CartItems for that Buyer are all unchanged (NFR-07). The trigger is created and dropped by the test, matching only its own Buyer, so other tests in the "Database" collection are unaffected. No production seam is needed.
- **[Risk] Short on a later line leaves earlier stock taken.** → Rollback undoes it. A test with a fine first line and a short second line asserts the first product's stock is unchanged.
- **[Risk] Rebuilding the demo database for the index wipes manual demo state.** → The demo database is disposable by design (NFR-02). The checklist rebuilds it before each section anyway.
- **[Trade-off] `OrderStatusService` doesn't check who is acting.** A form bug could let one Buyer cancel another's order. → ADR-0006 accepts this. Both forms list only the user's own orders, and the code review checks that the lists are scoped.
- **[Trade-off] The stored price can differ from the preview** if a Seller changes it while Checkout is open. → Section 5 step 3 and ADR-0006 accept it. "Orders placed" and My Orders show the stored amounts.
- **[Trade-off] `Short` reports only the first short line.** → The guarded update stops there. After [Back to cart], the reloaded cart marks every over-stock line (US04-S4).
- **[Trade-off] Unscaled buttons on the new forms (§11).** → They are consistent with the existing forms, and listed for the Day 3 fix.

## Migration Plan

1. Add `UQ_CartItems_Buyer_Product` to `database/schema.sql`, and the duplicate check to `SeedBuilder.CartItems`.
2. Regenerate `database/create-and-seed.sql` with `dotnet run --project TatakPinoy.SeedGenerator`, and check `git diff` shows only the index line plus any deterministic image churn.
3. Rebuild the demo database: `sqlcmd -S localhost -E -C -i database/create-and-seed.sql`. `TatakPinoy_Test` rebuilds itself on the next `dotnet test`.

Rollback is reverting the branch and rebuilding the demo database from main's script.
