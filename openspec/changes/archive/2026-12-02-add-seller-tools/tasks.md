# Tasks

The pure classes and `OrderRepository.TotalsByStatus` are built test-first (`mattpocock-skills:tdd`), one failing test and then one passing change at a time. Repository tests run against `TatakPinoy_Test` in the "Database" collection with fresh rows per test. Each task names the test class or seam it targets.

Forms follow `docs/ui-guidelines.md`. Their text comes from the specs `margin-calculator` and `seller-dashboard`. Messages come from `InputChecks`, and formats from `DisplayFormat` through `Theme`. Each group ends with `dotnet build TatakPinoy.slnx` and `dotnet test TatakPinoy.slnx` passing, then a commit on the branch. Group 1 (FR-31) stands alone if FR-30 is dropped.

## 1. Margin calculator (spec: margin-calculator, FR-31)

- [x] 1.1 Write the `ForMargin` tests in `Tests/Rules/FeeCalculatorTests` first (design.md §1):
  - (1250, 600, 40) gives fee 62.50, Net profit 547.50 and margin 43.8;
  - (10.10, 0, 0) gives fee 0.51 and Net profit 9.59;
  - (100, 100, 20) gives −25 and −25; (100, 90, 5) gives 0 and 0;
  - (0, 10, 0) gives −10 and a null margin;
  - a negative price, product cost or packaging cost each throws `ArgumentOutOfRangeException`.

  Then add `MarginResult` and `FeeCalculator.ForMargin`, with the fee rounding shared with `ForOrder`. Remove the "arrives in change 7" line from the class comment. Verify that the new and existing `FeeCalculatorTests` pass.
- [x] 1.2 Write the format tests in `Tests/Rules/DisplayFormatTests` first (design.md §5): `Money(-25m)` gives "−₱25.00" and `Money(-1250m)` gives "−₱1,250.00", both with U+2212; `Money(0m)` gives "₱0.00"; `Percent` gives "43.8%" for 43.8, "18.5%" for 18.45, "−25.0%" for −25, "0.0%" for 0 and for −0.04, and "—" for null; and `Percent` ignores the current culture. Then change `Money` and add `Percent`. Verify that all `DisplayFormatTests` pass.
- [x] 1.3 Write the calculator's exact-text tests in `Tests/Rules/InputChecksTests` first (design.md §6): "Enter an amount like 1,250.00.", "Enter ₱100,000.00 or less.", "Loss at this price" and "Fill in all three amounts. Type 0 if there's no cost." Then add `Rules/InputChecks.Dashboard.cs`. Verify the tests pass.
- [x] 1.4 Write `Tests/Rules/MarginChecksTests` first (design.md §2):
  - "1250", "1,250", " 1250.00 " and "₱1,250.00" give the same `Result`; "10.500" is accepted;
  - null, "", "   " and "₱" give no error and a null `Result`, for each of the three boxes;
  - "0" as the packaging cost gives a `Result`;
  - "abc", "-50", "10.555", "1e3" and "." give the amount error on their own box only, with a null `Result`;
  - "100000" passes and "100000.01" gives the limit error, as does a 20-digit number;
  - two bad boxes give two errors;
  - the result is the same under the de-DE culture.

  Then add `Rules/MarginChecks.cs`. Verify the tests pass.
- [x] 1.5 Add `Theme.Percent` and `Theme.ShowLoss`. Build `Forms/MarginCalculator` with `txtPrice`, `txtCost`, `txtPackaging` and one `Recalculate()` (design.md §7), with an AccessibleName on each box. Build `Forms/DashboardTab` holding the "Margin calculator" group, and put it in `SellerMainForm` in place of `lblDashboardSoon`. Verify with `dotnet build TatakPinoy.slnx`, then by hand at 125% every `margin-calculator` scenario, including a Seller with no Brand, the tab switch and the log out.
- [x] 1.6 Update the docs for FR-31:
  - `GLOSSARY.md` gains Net profit and Margin % (design.md §9);
  - ADR-0006 gets a note for change 7 covering `ForMargin` and `MarginChecks`, and its build-order row gains `MarginChecks`;
  - ui-guidelines Section 3 gains `Percent` and `ShowLoss`. Section 10 gains the negative money and percent formats. Section 15's MarginCalculator row puts the results under the inputs, and "Loss at this price" leaves the list of proposed texts;
  - the click table in `docs/flows/README.md` gains "Dashboard tab, margin calculator", 1 click.

  Verify with `git diff docs/ GLOSSARY.md` that every text matches the spec.

## 2. Sales on the Dashboard (spec: seller-dashboard, FR-30)

- [x] 2.1 Write `Tests/Rules/SalesSummaryTests` first (design.md §3):
  - an empty input gives the six statuses in order, each 0, and four zero amounts;
  - Placed 1, Delivered 1 and Completed 2 with the Habi Co. amounts give ₱4,679.50, ₱233.98, ₱4,445.52 and shipping ₱310.00 (₱60 + ₱130 + ₱120);
  - a Cancelled row adds to its count and to none of the amounts;
  - every status except Cancelled counts (a theory over the other five);
  - shipping is in neither Total sales nor Net earnings.

  Then add `Rules/SalesSummary.cs` with `StatusTotals` and `StatusCount`. Verify the tests pass.
- [x] 2.2 Write the `TotalsByStatus` tests in `Tests/Data/OrderRepositoryTests` first (design.md §4):
  - a Brand's orders in three statuses give one row each, with the count and the three sums;
  - another Brand's orders are left out;
  - a Brand with no orders gives an empty list;
  - two orders of ₱10.10 with a stored fee of ₱0.51 sum to ₱1.02.

  Then add `OrderRepository.TotalsByStatus`. Verify the tests pass.
- [x] 2.3 Add the sales texts to `InputChecks.Dashboard.cs`, with exact-text tests first in `InputChecksTests`: "Every order except Cancelled, paid or not.", "Passed on to the courier, not part of your earnings." and "Couldn't load your sales. Select the Dashboard tab again to retry." Verify the tests pass.
- [x] 2.4 Add the "Sales" group, the status line, `Initialize` and `LoadSales()` to `DashboardTab` (design.md §7). Call `LoadSales()` from `SellerMainForm.tabControl_SelectedIndexChanged`. Verify with `dotnet build TatakPinoy.slnx`, then by hand at 125% every `seller-dashboard` scenario: Habi Co.'s figures against `sqlcmd`, the Suspended Lakbay Shades, a Seller with no Brand, an order advanced on the Orders tab, a Buyer's cancellation, and SQL Server stopped then started.
- [x] 2.5 Update the docs for FR-30:
  - `GLOSSARY.md` gains Total sales (design.md §9);
  - ADR-0006's note and build-order row gain `SalesSummary` and `TotalsByStatus`;
  - ui-guidelines Section 15's SellerMainForm row says the Dashboard has no primary button;
  - the click table's row in `docs/flows/README.md` covers the sales too.

  Verify with `git diff docs/ GLOSSARY.md` that every text matches the spec.

## 3. Manual checklist (FR-30, FR-31)

No Section 7 user story covers this tab, so the checklist walks the two FRs, the Section 5 rules and the Section 8 events.

- [x] 3.1 Rebuild the demo database, run `dotnet build TatakPinoy.slnx` and `dotnet test TatakPinoy.slnx`, then walk these at 125% and note each result in this task. A harness in the session scratchpad may drive the real forms, as in changes 4 to 6:
  - **FR-31 and Section 8:** each of the three `TextChanged` events recomputes the fee, Net profit and Margin, through a profit, break-even, a loss, a price of 0, a blank box and each error;
  - **FR-30:** the six counts and four amounts of Habi Co. (Placed 1, Delivered 1, Completed 2, ₱4,679.50, ₱233.98, ₱4,445.52, ₱310.00), and Bakya Lab, whose Cancelled Paid order is left out;
  - **Section 5 "Money":** ₱10.10 gives a ₱0.51 fee, and shipping is in no earnings figure;
  - **FR-30 after a change:** an order placed by a Buyer, advanced by the Seller and cancelled by a Buyer each show after the Dashboard tab is opened again;
  - **NFR-05:** no buyer data anywhere on the tab;
  - **NFR-06:** each error sits beside its box, and no message box appears;
  - **NFR-08:** the Dashboard is 1 click away. **NFR-09:** nothing moves or pops up;
  - **UI:** maximized, and at the 1280 × 720 minimum size, at 100% and 125%, with nothing clipped. Tab order runs price, product cost, packaging cost.

  **Results (2026-12-02):** the demo database was rebuilt, then the build had 0 warnings and `dotnet test` passed 907 of 907. A scratchpad harness drove the real LoginForm, SellerMainForm, BuyerMainForm and MyOrdersForm with typed characters and tab clicks. It passed 142 of 142 checks at 125% (DPI 120, working area 1920 × 1020) and 142 of 142 at 100%, with no unhandled exceptions. The database was rebuilt before each run and after them. Fixed along the way: the Net profit was a slightly different black from the other two results.
  - **FR-31 and Section 8:** pass, for Habi Co.'s Seller and for a Seller with no Brand. Each box's `TextChanged` recomputed the results through a profit, break-even, a loss, a price of 0, a blank box, a lone "₱" and each error. Entries survived the Orders tab and were gone after logging out.
  - **FR-30:** pass. Habi Co. showed the six counts and four amounts above, and they matched a separate `SELECT`. Bakya Lab showed Cancelled 1, with ₱2,100.00, ₱105.00, ₱1,995.00 and ₱150.00, so its Cancelled Paid order is in no amount. The Suspended Lakbay Shades showed Placed 1, Completed 1 and ₱1,540.00. The no-Brand, Pending and Rejected Sellers showed zeros.
  - **Section 5 "Money":** pass. ₱10.10 gave a ₱0.51 fee in the calculator. Two orders of ₱10.10 gave ₱20.20, ₱1.02 and ₱19.18 on the tab, with the ₱120.00 shipping on its own line only.
  - **FR-30 after a change:** pass. A new order, [Mark as Packed] on the Orders tab and the Buyer's [Cancel order] in My Orders each showed when the tab was next opened. The order was placed through `CartItemRepository` and `CheckoutService`, not by clicking through CheckoutForm.
  - **Failed load (2.4):** pass, but the SQL Server service itself wasn't stopped, because the session had no administrator rights. Instead the demo database was set OFFLINE and then ONLINE, and the tab was pointed at a server that doesn't answer. Both showed the red message. The figures stayed "—" before a first load and kept their last values after one, the calculator kept working, and the next load cleared the message.
  - **NFR-05:** pass. No Buyer's name, email, phone or address in any text, accessible name or description on the tab.
  - **NFR-06, NFR-08, NFR-09:** pass. Each error sits beside its box with no message box, the Dashboard is 1 click away, and nothing moves or pops up.
  - **UI:** pass. Nothing was clipped, maximized or at the minimum size, with all three errors or the widest loss (−₱200,000.00) showing, and neither size needed a scroll bar. At 125% WinForms scales the 1280 × 720 minimum to 1918 × 1018 pixels, so the window can't get smaller than that. The 100% run was the harness in DPI-unaware mode (96 DPI) on the same display. Tab order is price, product cost, packaging cost.
  - **After the UI review (2026-12-02):** "Orders" was added above the six counts (spec updated), the captions of read-only values became TextMuted, and two 20 px gaps became 16. The harness, now on its own database, passed 144 of 144 checks at 125% and at 100%, and `dotnet test` passed 907 of 907.
  - **After the code review (2026-12-02):** `MarginResult.IsLoss` was added test-first, the count labels are matched by Order status, and the margin-calculator spec now says what a loss too small for the Margin and zeros at the end do, as the developer decided. The checklist was walked again on the final code: 152 of 152 harness checks at 125% and at 100%, and `dotnet test` 911 of 911.

## Workflow follow-up

- After group 3, `docs/workflow.md` steps 6 to 8 follow: the UI review of the Dashboard tab against `docs/ui-guidelines.md` Section 16, the code review with `main` as the fixed point, and any fixes from the manual checklist.
- Then archive with `/openspec-archive-change add-seller-tools`, tick change 7 in `docs/workflow.md`, and ask before merging into main.
