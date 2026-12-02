# Design

## Context

What changes 1 to 6 and `remove-qr` left in place:

- **`FeeCalculator.ForOrder`** (change 1) holds the 5% fee and its rounding. ADR-0006 already fixes the signature of `ForMargin` and `MarginResult` and gives them to this change.
- **The Orders columns** `Subtotal`, `PlatformFee` and `ShippingFee` are computed at Checkout and stored. ADR-0004 says SQL never recomputes them, and ADR-0006 says the dashboard reads them.
- **`OrderRepository`** lists orders for a Buyer or a Brand. `OrderListItem` has no `PlatformFee`. `BrandRepository.FindBySeller` returns the Seller's Brand or null.
- **`SellerMainForm`** hosts one UserControl per tab with `Initialize(sellerUserId, config)` and a `Load…` method called on tab selection. The Dashboard tab holds only `lblDashboardSoon`.
- **`DisplayFormat.Money`** formats a negative amount as "₱-25.00", because no screen has shown one yet. There is no percent format.
- **ui-guidelines** Section 10 accepts "1250", "1,250", "₱1,250.00" and spaces in the calculator's text boxes, and shows Margin % with one decimal. Section 11.1 lets the calculator check on every keystroke. Section 15 proposes "Loss at this price".

The specs `margin-calculator` and `seller-dashboard` fix every text and outcome.

## Goals / Non-Goals

**Goals:**

- Parsing, errors, the margin, the totals and what counts toward them come from tested pure code. The two controls only show them.
- The calculator works with no database, so it survives a failed sales load and the loss of FR-30 if time runs out.

**Non-Goals:**

- Filling the calculator from a product, or opening it from ProductEditForm. FR-31 puts it on the seller dashboard.
- Storing product costs. The schema has no column for them.
- Charts, date ranges or per-product figures.

## Decisions

### 1. `FeeCalculator.ForMargin`, as ADR-0006 wrote it

```csharp
public sealed record MarginResult(decimal PlatformFee, decimal NetProfit, decimal? MarginPercent);

public static MarginResult ForMargin(decimal price, decimal productCost, decimal packagingCost);
```

- The fee rounding moves into one private method that `ForOrder` and `ForMargin` both call, so the 5% rule stays in one place.
- `MarginResult.IsLoss` is true when the Net profit is below zero (added after the code review, 2026-12-02).
- `MarginPercent` is not rounded here and is null at price 0. A negative amount throws `ArgumentOutOfRangeException`.

### 2. `MarginChecks`: text in, errors and result out

```csharp
public sealed record MarginCheck(string? PriceError, string? ProductCostError, string? PackagingCostError,
                                 MarginResult? Result);   // Result only when all three are filled in and valid

public static class MarginChecks
{
    public const decimal MaxAmount = ProductChecks.MaxPrice;   // ₱100,000
    public static MarginCheck Check(string? price, string? productCost, string? packagingCost);
}
```

- **Hides:** removing "₱", commas and whitespace, then `decimal.TryParse` with `NumberStyles.AllowDecimalPoint` and the invariant culture. That style refuses signs, exponents and letters, so "-50" fails the parse and needs no case of its own. After that come the 2-decimal check (`decimal.Round(value, 2) == value`, so "10.500" passes) and the limit.
- **Blank is not an error.** It gives a null error and a null `Result`, which is the "wait for all three" decision.
- **The limit** is the highest price a product can have. It also keeps a 20-digit entry from reaching the layout. Costs share it, so there is one message.
- **Why not parse in the control:** the input rules are most of what can go wrong here, and ADR-0005 gives forms no automated tests. `ProductChecks` is the precedent.
- **Alternative rejected: `NumericUpDown`.** SRS Section 8 names `txtPrice`, `txtCost` and `txtPackaging` with `TextChanged`, and a NumericUpDown can't be blank.

### 3. `SalesSummary`: what counts, in one pure class

```csharp
public sealed record StatusTotals(OrderStatus Status, int Orders, decimal ItemSubtotals,
                                  decimal PlatformFees, decimal ShippingFees);

public sealed record StatusCount(OrderStatus Status, int Orders);

public sealed record SalesSummary(IReadOnlyList<StatusCount> OrdersByStatus, decimal TotalSales,
                                  decimal PlatformFees, decimal NetEarnings, decimal ShippingFees)
{
    public static SalesSummary From(IEnumerable<StatusTotals> totals);
}
```

- `From` lists all six statuses in enum order, with 0 for a missing one, and sums every status except Cancelled. An empty input gives zeros, which covers both a Brand with no orders and a Seller with no Brand.
- Net earnings is the summed subtotals minus the summed stored fees. This equals the sum of each order's Net earnings, because subtraction needs no rounding.
- **Alternative rejected: `WHERE Status <> 'Cancelled'` and the totals in SQL.** The rule the developer chose would then be testable only against a database, and the status counts would need a second query.

### 4. `OrderRepository.TotalsByStatus(int brandId)`

```sql
SELECT Status, COUNT(*), SUM(Subtotal), SUM(PlatformFee), SUM(ShippingFee)
FROM Orders WHERE BrandId = @brand GROUP BY Status
```

- It returns `IReadOnlyList<StatusTotals>` with one row per status that has orders. One query gives the tab one consistent picture.
- Adding up stored columns isn't the recomputing ADR-0004 forbids. `PlatformFee` is never derived from `SUM(Subtotal)`, and the two-orders-of-₱10.10 test pins that.
- It reads only Orders, so no buyer data can reach the tab (NFR-05).
- **Alternative rejected: reuse `ListForBrand` and add up in C#.** It loads every order with buyer names and addresses the tab must not show, and lacks `PlatformFee`.

### 5. Display: negatives and percent

- `DisplayFormat.Money` puts U+2212 before the peso sign for an amount below 0 ("−₱25.00") and formats the absolute value. Positive output is unchanged.
- `DisplayFormat.Percent(decimal? percent)` gives "43.8%", "−25.0%", or "—" for null. It rounds to one decimal away from zero first and takes the sign from the rounded value, so −0.04 reads "0.0%" and never "−0.0%".
- `Theme.Percent` forwards to it. `Theme.ShowLoss(Label, bool)` switches a label between Text and Error, as `ShowMuted` does for TextMuted, and leaves colors alone under High Contrast.

### 6. Texts: `InputChecks.Dashboard.cs`

A new partial file holds the two amount errors, "Loss at this price", the three help lines and the load failure, with exact-text tests in `InputChecksTests`. Field captions stay in the Designer files, as on the other tabs.

### 7. The controls

- **`Forms/MarginCalculator`** (UserControl with a Designer file) is the SRS's panel. It has `txtPrice`, `txtCost` and `txtPackaging` (120 wide, right-aligned, `MaxLength` 20), each with its error label in the third column (ui-guidelines Section 7.2).
  - Under the boxes come the help line, then the three results, right-aligned in Heading, then "Loss at this price".
  - All three `TextChanged` events run one `Recalculate()`. It calls `MarginChecks.Check`, sets the three errors through `Theme.ShowFieldError`, and shows the results or "—".
  - It takes no configuration and no database.
- **`Forms/DashboardTab`** (UserControl with a Designer file) has the status line on top, then a `TableLayoutPanel` with two percentage columns (40/60). The left one holds the "Sales" GroupBox and the right one the "Margin calculator" GroupBox with the panel.
  - The calculator gets the wider column because its error column needs 280.
  - The Sales group is labels in a two-column table: "Orders" in BodyBold over the six statuses with counts (added after the UI review, 2026-12-02), then the four amounts. It is never empty, so it needs no empty state.
  - The tab has `AutoScroll`, for the 1280 × 720 minimum size at 125%.
  - `Initialize(sellerUserId, config)` and `LoadSales()` follow `OrdersTab`. `LoadSales` catches `SqlException`, shows the failure and leaves the labels as they are. They start as "—".
- **`SellerMainForm`** replaces `lblDashboardSoon` with `dashboardTab`, calls `Initialize` in its constructor and `LoadSales()` on tab selection.
- **No primary button.** The tab has no action, so no button is filled blue.
- **Entries survive a tab switch** because the control lives as long as SellerMainForm. Logging out closes the form and clears them, with no code for either.

### 8. Results under the inputs

The developer picked the side-by-side tab with the calculator's results under its inputs (2026-12-02). ui-guidelines Section 15 has them on the right of the inputs. With the Sales group on the left there isn't room for inputs, a 280-wide error column and results in one row at 1280 wide. The guideline's row is updated, and its other points stay: right-aligned, in Heading, red for a loss.

### 9. Words

`GLOSSARY.md` gains **Total sales**, **Net profit** and **Margin %**. Net earnings is per order and excludes the Seller's costs. Net profit is per item and subtracts them. The glossary already lists "Profit" as a word to avoid for Net earnings, so the two entries point at each other.

## Risks / Trade-offs

- [Total sales includes COD orders not yet paid, so it can be more than the money received] → The help line "Every order except Cancelled, paid or not." says so on the screen, and the counts by status show how many are still in transit.
- [Ignoring every comma accepts "1,2,5,0" as 1250] → It follows the guideline's tolerance, and the result is visible at once.
- [Changing `DisplayFormat.Money` touches every screen] → Only negative amounts change, no screen shows one today, and the existing exact-text tests stay.
- [The tab is wider than 1280 at 125%] → The manual check covers the minimum size at 125% as well as maximized.
- [Time runs out after the calculator] → Group 1 ships FR-31 alone, with the tab holding only the calculator. Group 2 adds the Sales group.
