# Proposal

## Why

Sellers complain about total platform deductions of about 20–25% that they can't see coming (SRS Section 2). Tatak Pinoy charges a flat 5%, but nothing in the app shows a Seller what that leaves them: the Dashboard tab still reads "Coming in a later update." Every Must is built, so the first Should group (SRS Section 11, Day 3) can start.

## What Changes

- **A margin calculator on the Dashboard tab (FR-31, Section 8 MarginCalculator).** The Seller types a price, a product cost and a packaging cost. The Platform fee, Net profit and Margin % recompute on every keystroke. The results show "—" until all three amounts are filled in and valid. A negative profit shows "−₱25.00" and "Loss at this price" in red. "1250", "1,250" and "₱1,250.00" all work, and anything else shows an error beside its field. Nothing is saved.
- **The Brand's sales on the Dashboard tab (FR-30).** It shows the number of orders in each of the six Order statuses, Total sales, the Platform fee, Net earnings, and Shipping fees on their own line. The figures are sums of the amounts stored on the orders. Opening the tab reloads them.
- **The placeholder goes.** The tab shows the sales on the left and the calculator on the right, both 1 click from SellerMainForm.

**Covers:** FR-30 and FR-31 (both Should). From Section 5 "Money" it covers the 5% fee with halves rounded away from zero, net earnings without shipping, and shipping shown separately. From Section 8 it covers the MarginCalculator events and `tabControl.SelectedIndexChanged` for the Dashboard tab. It also covers NFR-04, NFR-05, NFR-06, NFR-08 and NFR-09 on the new screen. No Section 7 user story or `docs/flows/` file covers this tab, so the specs' scenarios are its manual checklist.

**Decided by the developer (2026-12-02), where the SRS is silent:**

- Total sales, the Platform fee, Net earnings and Shipping fees count every order except Cancelled, paid or not.
- The calculator waits for all three amounts. A Seller with no packaging cost types 0.
- Sales and calculator sit side by side. Inside the calculator, the results go under the inputs, which replaces the left and right split in ui-guidelines Section 15.

**Left for later:**

- The fee breakdown at checkout (FR-20, Could) and the Admin's platform summary (FR-35, Could): change 9.
- FR-28, FR-29, FR-15 and FR-36 (Should): change 8.
- Date ranges, charts, per-product sales and exports: not in the SRS.

If time runs out, FR-30 is dropped before FR-31 (SRS Section 12), so the calculator is built first and works without the sales figures.

## Capabilities

### New Capabilities

- `margin-calculator`: a Seller checking what one product leaves them. The three amounts and how they may be typed, the live Platform fee, Net profit and Margin %, the loss state and the errors beside the fields (FR-31).
- `seller-dashboard`: a Seller seeing how their Brand is selling. Orders by status, Total sales, Platform fee, Net earnings and Shipping fees, what counts toward them, and the tab's load, zero and failure states (FR-30).

### Modified Capabilities

None. `order-money` already fixes the fee, its rounding and Net earnings for an order, and those requirements don't change.

## Impact

- **New code in `TatakPinoy`:**
  - in `Rules/`: `FeeCalculator.ForMargin` with `MarginResult` (ADR-0006), `MarginChecks`, `SalesSummary` with `StatusTotals`, and the texts in `InputChecks.Dashboard.cs`;
  - in `Forms/`: the `MarginCalculator` and `DashboardTab` UserControls.
- **Changed:**
  - `OrderRepository` gains `TotalsByStatus`;
  - `DisplayFormat` gains `Percent`, and `Money` puts the minus sign before the peso sign;
  - `Theme` gains `Percent` and a helper for the loss color;
  - `SellerMainForm` hosts `DashboardTab` in place of `lblDashboardSoon`.
- **Database:** no change to the schema, the seed or the demo database.
- **Tests:** unit tests for the four pure classes, and integration tests for `TotalsByStatus` in `OrderRepositoryTests`.
- **Docs:** `GLOSSARY.md` (Total sales, Net profit, Margin %), ADR-0006, `docs/ui-guidelines.md` Sections 10 and 15, and the click table in `docs/flows/README.md`.
