# Tasks

The pure classes, `ReportRepository` and `ReportService` are built test-first (`mattpocock-skills:tdd`), one failing test and then one passing change at a time. Repository and service tests run against `TatakPinoy_Test` in the "Database" collection with fresh rows per test. Each task names the test class or seam it targets.

Forms follow `docs/ui-guidelines.md`. Their text comes from the specs. Messages come from `InputChecks`, and formats from `DisplayFormat` through `Theme`. Each group ends with `dotnet build TatakPinoy.slnx` and `dotnet test TatakPinoy.slnx` passing, then a commit on the branch. The groups are in the reverse of the SRS's drop order (Section 12), so if time runs out, group 4 goes first, then group 3, then groups 1 and 2 together.

## 1. Buyers report a suspected rebrand (spec: rebrand-reports, FR-28)

- [x] 1.1 Write the buyer's report texts as exact-text tests in `Tests/Rules/InputChecksTests` first, and add `Reports.Note` to `Tests/Rules/FieldLimitsTests`. Then add `Rules/InputChecks.Reports.cs` with every text of the `rebrand-reports` spec, and `FieldLimits.ReportNote = 1000`. Verify both test classes pass.
- [x] 1.2 Write the `CheckNote` tests in `Tests/Rules/ReportRulesTests` first (design.md §1): null, "" and "   " give "Tell the admin what you noticed."; 1000 characters after trimming pass; 1001 give "Use at most 1000 characters." Then add `Rules/ReportRules.cs` with `CheckNote`. Verify the tests pass.
- [x] 1.3 Write the `Send` tests in `Tests/Data/ReportRepositoryTests` first (design.md §2):
  - a product report stores the Buyer, brand, product, trimmed note, Open, no action and `now`; a brand report stores no product;
  - a second report by the same Buyer on the same product, or on the same brand, returns `AlreadyOpen` and adds no row;
  - the same Buyer can report the brand, and another product of it, while the first is Open; another Buyer can report the same product;
  - after a Dismissed or Actioned report the same Buyer can send again;
  - a Hidden product, and a product of a Suspended brand, can be reported;
  - a product of another brand throws `InvalidOperationException`, and a blank or 1001-character note throws `ArgumentException`.

  Then add `Data/ReportRepository.cs` with `Send`. Verify the tests pass.
- [x] 1.4 Build `Forms/ReportDialog` and add `btnReport` ("Report…") to `ProductDetailForm`'s footer, left of [Close] (design.md §5). Verify with `dotnet build TatakPinoy.slnx`, then by hand at 125% every `rebrand-reports` scenario a Buyer can reach, with each saved row checked through `sqlcmd`.
- [x] 1.5 Update the docs for FR-28:
  - `GLOSSARY.md` gains Report status (design.md §9);
  - ADR-0006 gets a note for change 8, and its build-order row gains `ReportRules` and `ReportRepository`;
  - ui-guidelines gains `ReportDialog` in Sections 6.3 and 12, and Section 15's ProductDetailForm row says where [Report…] is, which also leaves the list of proposed texts;
  - `docs/flows/README.md`'s click table gains "Report dialog", Product card → [Report…], 2 clicks; US-03 and US-06's out-of-scope lines name the specs.

  Verify with `git diff docs/ GLOSSARY.md` that every text matches the spec.

## 2. The Admin resolves reports (spec: report-resolution, FR-29)

- [x] 2.1 Write the decision tests in `Tests/Rules/ReportRulesTests` first (design.md §1):
  - `Allows` over every Report status, Brand status, decision, and product state (none, listed, Admin-suspended): nothing on a resolved report; Dismiss on every Open one; SuspendProduct only with a product that isn't suspended; SuspendBrand only on an Approved brand;
  - `BlockedNote` gives "Already suspended by admin" and "Only an Approved brand can be suspended", and null when allowed;
  - `RequiresReason` is true for SuspendBrand only; `ActionFor` gives null, SuspendProduct and SuspendBrand;
  - `CanReinstate` is true only for a resolved report of a Suspended brand.

  Then add the members. Verify the tests pass.
- [x] 2.2 Write the Admin's texts as exact-text tests in `InputChecksTests` first, including "Habi Co. suspended.", "Habi Co. reinstated.", "Couldn't reinstate Habi Co. Try again.", "1 report resolved." and "2 reports resolved.". Then add them to `InputChecks.Reports.cs` and make `Decided` and `DecisionFailed` cover all four decisions (design.md §4). Verify that the existing Approve and Reject tests still pass.
- [x] 2.3 Write the `ListAll` tests in `ReportRepositoryTests` first (design.md §2): Open reports oldest first, then resolved ones latest resolved first; a product report carries its product's code, tag, Made in and flags; a brand report's product is null; the brand's status and reason come along; the reporter's full name is there. Filter each assertion to the test's own rows. Then add `ListAll`, `ReportListItem` and `ReportedProduct`. Verify the tests pass.
- [x] 2.4 Write `Tests/Data/ReportServiceTests` first (design.md §3):
  - Dismiss closes one report, with no action and `ResolvedAt = now`, and leaves the product, the brand and a second report on the same product alone;
  - SuspendProduct sets `IsSuspended`, keeps `IsHidden`, and closes only that product's Open reports, with `Resolved(2)`;
  - SuspendBrand stores Suspended, the trimmed reason and `ReviewedAt = now`, and closes the brand's and its products' Open reports but not another brand's; an earlier Dismissed report keeps its decision and time;
  - a resolved report, an already suspended product, and a Pending brand each return `Changed` and change nothing;
  - a fault after the brand update leaves the brand Approved and every report Open (force it with a trigger or constraint, as `CheckoutServiceTests` does);
  - SuspendProduct on a brand report, and SuspendBrand with a blank reason, throw and change nothing.

  Then add `Data/ReportService.cs`, the transaction methods of `ReportRepository`, `ProductRepository.Suspend` and the transaction overload of `BrandRepository.ApplyDecision`. Verify the tests pass.
- [x] 2.5 Add Suspended → Reinstate tests to `Tests/Data/BrandServiceTests`: `Applied(Approved)` with the trimmed reason and `ReviewedAt`; the brand's products are in `Search` again except an Admin-suspended one; an Approved brand returns `StatusChanged`. `BrandService.Decide` needs no new code, only its "Change 8 reuses this" comment. Verify the tests pass.
- [x] 2.6 Add the `demo-seed` requirement's test to `Tests/Seed/SeedCoverageTests`: each Suspended brand has an Actioned SuspendBrand report, each Admin-suspended product of an Approved brand an Actioned SuspendProduct one, and one Open report is on a product of an Approved brand. Verify it passes with the CSVs unchanged.
- [x] 2.7 Build `Forms/ReportsTab`, put it in `AdminMainForm` in place of `lblReportsSoon`, and call `LoadReports()` from `tabControl_SelectedIndexChanged` (design.md §6). Verify with `dotnet build TatakPinoy.slnx`, then by hand at 125% every `report-resolution` scenario, with the Seller's and the Buyer's side checked after each suspension and reinstatement.
- [x] 2.8 Update the docs for FR-29:
  - ADR-0006's note and build-order row gain `ReportService` and the new repository methods;
  - ui-guidelines gains "No reports yet." (7.4), the two disabled notes (11.2), the two suspension questions (11.4) and the Reports tab in Section 15's AdminMainForm row;
  - the click table gains "Reports tab, the selected report and its decisions" (1 click) and "[Reinstate …]" (2 clicks); US-01 and US-02's out-of-scope lines name the spec.

  Verify with `git diff docs/` that every text matches the spec.

## 3. The catalog sorts (spec: product-catalog, FR-15)

- [x] 3.1 Move `CatalogItem` to `Rules/CatalogItem.cs` with its members unchanged (design.md §7). Verify with `dotnet build TatakPinoy.slnx` and the existing `ProductRepositoryTests`.
- [x] 3.2 Write `Tests/Rules/CatalogSortingTests` first:
  - `Choices` gives the four labels in order, exactly as in the spec;
  - Newest returns the input order; both price sorts order by price, with ties newest first;
  - "Highest rated" gives 5.0 (1 buyer), 4.5 (12), 4.5 (2), then unrated; 4.46 from 12 buyers comes before 4.54 from 2; unrated products stay newest first among themselves;
  - every sort keeps the same products, and an empty list stays empty.

  Then add `Rules/CatalogSorting.cs`. Verify the tests pass.
- [x] 3.3 Add "Sort by" and `cboSort` to `BuyerMainForm`, sort in `ApplyFilters()`, and keep the last cards with the red line when "Highest rated" has no ratings. Verify with `dotnet build TatakPinoy.slnx`, then by hand at 100% and 125% every sort scenario, including [Clear filters], a posted review, the 1280 × 720 minimum size, and the Debug `Stopwatch` line under 400 ms with 100 products.
- [x] 3.4 Update the docs for FR-15: ADR-0006's note and build-order row gain `CatalogSorting` and the `CatalogItem` move; ui-guidelines Section 9.2 gains the sort box; US-03's out-of-scope line and its "Until FR-15 is built" assumption say what is built. Verify with `git diff docs/`.

## 4. Zone shipping at Checkout (specs: checkout, shipping-zones, FR-36)

- [x] 4.1 Give `CheckoutQuoteTests.Line` a region parameter and write the zone tests first (design.md §8):
  - a ₱1,200.00 CAR order and a ₱1,430.00 XI order to Benguet give ₱60.00 and ₱130.00, totals ₱1,260.00 and ₱1,560.00, and a Checkout total of ₱2,820.00; to Davao del Sur ₱130.00 and ₱60.00; to Metro Manila ₱90.00 and ₱130.00 and ₱2,850.00;
  - a CAR order to Laguna gives ₱90.00; three lines of one brand pay once.

  These replace the flat-shipping test. Then switch `CheckoutQuote.Quote` to `FeeFor` and delete `FlatFee`, its test and the comments that wait for change 8. Verify `CheckoutQuoteTests` and `ShippingZoneCalculatorTests` pass.
- [x] 4.2 Add to `Tests/Data/CheckoutServiceTests`: a Benguet and a Davao del Sur brand delivered to Benguet store ₱60 and ₱130, `Placed` returns those totals, and changing the brand's province afterwards leaves the stored fee. Verify the tests pass with no change to `CheckoutService`.
- [x] 4.3 Verify by hand at 125% that CheckoutForm updates each Order and the Checkout total on every province change, blanks them on "Pick a province", and that the payment dialog, "Orders placed", My Orders and the Seller's Orders tab show the same fees.
- [x] 4.4 Update the docs for FR-36: ADR-0006's `ShippingZoneCalculator` and `CheckoutQuote` sections and its note lose `FlatFee`; US-04's assumption, US04-P2, its build note and the two zone scenarios say what is built; the Purpose of `openspec/specs/shipping-zones/spec.md` says that the seed and Checkout both use it. Verify with `git diff docs/ openspec/specs/` and that `grep -rn FlatFee TatakPinoy TatakPinoy.Tests --include=*.cs` finds nothing.

## 5. Manual checklist (US-04 criterion 5, FR-28, FR-29, FR-15, FR-36)

Only FR-36 has a Section 7 acceptance criterion. The rest walks the FRs, the Section 5 rules and the Section 8 events.

- [x] 5.1 Rebuild the demo database, run `dotnet build TatakPinoy.slnx` and `dotnet test TatakPinoy.slnx`, then walk these at 125% and note each result in this task. A harness in the session scratchpad may drive the real forms on its own database, as in change 7:
  - **US-04 criterion 5 (US04-P2 → S6):** Habi Co. (Benguet) and Kalinaw Botanicals (Davao del Sur) items delivered to Benguet show ₱60.00 and ₱130.00 and the total updates; then the other four US-04 criteria still pass (2 orders, GCash Paid, quantity above stock refused, no province);
  - **FR-28, `btnReport.Click`:** a product report, a brand report, a blank note, a repeat report, Cancel;
  - **FR-29, `btnResolveReport.Click` and `btnReinstate.Click`:** dismiss, suspend a product, suspend a brand, a blank reason for each, [Cancel] as the default, and a reinstatement. After each, check the catalog, a cart line, an existing order, the Seller's tabs and the origin card;
  - **Section 5:** an Admin-suspended product stays suspended through a reinstatement; every Open report on the target is resolved; a Seller can't unhide the suspended product;
  - **FR-15:** each sort, with filters, [Clear filters], a posted review and 100 products (NFR-03);
  - **NFR-05:** no Seller screen shows a report or a reporter, and the Reports tab shows no email, phone or owner-ID image;
  - **NFR-06, NFR-08, NFR-09:** errors beside the field, the click budgets, and no pop-up the user didn't ask for;
  - **Failures:** the demo database set OFFLINE for the send, the list, the resolve and the reinstate;
  - **UI:** maximized and at 1280 × 720, at 100% and 125%, with nothing clipped, and the tab order of the three changed forms, `ReportDialog` and the Reports tab.

  **Results (2026-12-02):** the demo database was rebuilt, then the build had 0 warnings and `dotnet test` passed 984 of 984. A scratchpad harness drove the real forms on its own database `TatakPinoy_Harness`, rebuilt from the seed script before each walk. It passed 183 of 183 checks at 125% (DPI 120) and 183 of 183 at 100%, with no unhandled exceptions: 48 for the report dialog, 90 for the Reports tab, 28 for the sort and 17 for Checkout. The 100% run was the harness in DPI-unaware mode (96 DPI) on the same display. TaskDialogs were read and answered through UI Automation and posted keys.
  - **US-04 criterion 5:** pass. Benguet gives ₱60.00 and ₱130.00 and ₱2,820.00, Davao del Sur ₱130.00 and ₱60.00, Metro Manila ₱90.00 and ₱130.00 and ₱2,850.00. "Pick a province" blanks them. The payment dialog, "Orders placed", My Orders and both Sellers' Orders tabs show the stored fees. The other four criteria pass.
  - **FR-28:** pass, with each saved row read back. Enter in the note is a new line, the box takes no 1001st character, and a double click saves one report.
  - **FR-29:** pass. Enter and Esc back out of the product question, and Enter out of the brand question. After each decision the catalog, a cart line, the Seller's tabs, the origin card and an existing order (Seller advances, Buyer cancels) were right.
  - **Section 5:** pass. The Admin-suspended product stayed out of the catalog through the reinstatement, with the Seller's [Hide] disabled.
  - **FR-15 and NFR-03:** pass. With 100 products each sort took 94 to 149 ms on the Debug `Stopwatch` line.
  - **NFR-05, NFR-06, NFR-08, NFR-09:** pass. No Seller tab mentions a report, and the Reports tab has no image, email or phone.
  - **Failures:** pass for the send, the list, the resolve, the reinstate and the sort, on the harness database set OFFLINE rather than the demo one.
  - **UI:** pass. Nothing was clipped, maximized or at the minimum sizes. At 125% WinForms scales the 1280 × 720 minimum to 1918 × 1018 pixels.
  - **Fixed along the way:** long names in ReportDialog's choices were cut instead of wrapping; a long note gave the Reports tab a horizontal scroll bar at 1280 × 720; sorting 100 products took up to 532 ms, so the same cards are now moved instead of re-added; after a sort, Tab followed the old card order.
  - **After the UI review (2026-12-02):** the Reports tab's saves disable their button and show the wait cursor, PageUp and PageDown scroll its details, and the brand's latest reason sits under its status. ReportDialog shows the origin line above the choices. The report and Reports tab walks passed again, 48 of 48 and 92 of 92, at 125% and at 100%.
  - **After the code review (2026-12-02):** the status names in `ReportRepository` come from `ReportStatus`, `BlockedNote` follows `Allows`, `ReportService` takes the action from `ActionFor`, and the Products and Reports tabs share one catalog-state color. Tests now force a fault after a product suspension too, and check that a reinstatement changes no report. The whole checklist was walked again on the final code: 185 of 185 harness checks at 125% and at 100%, and `dotnet test` 986 of 986. Nothing failed.

## Workflow follow-up

- After group 5, `docs/workflow.md` steps 6 to 8 follow: the UI review of `ReportDialog`, the Reports tab, the sort box and Checkout against `docs/ui-guidelines.md` Section 16, the code review with `main` as the fixed point, and any fixes from the manual checklist.
- Then archive with `/openspec-archive-change add-marketplace-extras`, tick change 8 in `docs/workflow.md`, and ask before merging into main.
