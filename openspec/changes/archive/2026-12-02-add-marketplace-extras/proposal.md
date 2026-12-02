# Proposal

## Why

The top complaint in the research is "local" brands caught reselling rebranded imports (SRS Section 2, 11 threads). Verification catches a false claim only before a brand sells. After that, a Buyer who spots one has nowhere to say so, and the Admin has no screen to suspend or reinstate anything. This change adds that, plus catalog sorting and zone shipping at Checkout, which are the last Should items (SRS Section 11, Day 3).

## What Changes

- **Buyers report a suspected rebrand (FR-28).** [Report…] on the product page opens a dialog. The Buyer picks what's false, the product's origin tag or the brand being Filipino-owned, and writes a note. The first makes a product report and the second a brand report.
- **The Admin resolves reports (FR-29).** The Reports tab on AdminMainForm lists every report, Open ones first. For an Open report the Admin dismisses it, suspends the product, or suspends the brand with a reason. A suspension asks first.
- **The Admin reinstates a Suspended brand (FR-29).** A resolved report whose brand is Suspended offers [Reinstate <brand name>], with a reason.
- **The catalog sorts (FR-15).** "Newest first", "Price: low to high", "Price: high to low" and "Highest rated".
- **Checkout charges by Shipping zone (FR-36).** Each Order's Shipping fee is ₱60, ₱90 or ₱130 by the Brand region and the delivery province, and updates as the province changes. The flat ₱60 goes away.

**Covers:** FR-28, FR-29, FR-15 and FR-36 (all Should), and US-04 criterion 5. From Section 5 it covers "Rebrand violations", the suspend and reinstate rules of "Brand verification states", `IsSuspended` in "Product visibility", "Money" (shipping) and "Shipping zones (FR-36)". From Section 8 it covers `btnReport.Click`, `btnResolveReport.Click`, `btnReinstate.Click` and `cboProvince.SelectedIndexChanged`. It also covers NFR-03 to NFR-06, NFR-08 and NFR-09 on the new screens. Only FR-36 has a user story (`docs/flows/US-04-check-out.md`, US04-P2 and S6). For the rest, the specs' scenarios are the manual checklist.

**Decided by the developer (2026-12-02), where the SRS is silent:**

- One [Report…] button on the product page, with the two choices above. The brand story page has none.
- The Reports tab is one list of all reports. [Reinstate] appears on a resolved report whose brand is Suspended.
- Suspending a product resolves every Open report on it. Suspending a brand resolves every Open report on the brand and its products. All of them become Actioned.
- A product suspension can't be undone in the app, as in the SRS. Reinstatement is for brands only, and it doesn't clear its products' "Suspended by admin".
- A Buyer can't report the same product or brand again while their report on it is Open.
- "Highest rated" follows the average on the card, then the buyer count, then newest. Products with no reviews come last. [Clear filters] leaves the sort alone.

**Left for later:**

- The fee breakdown at checkout (FR-20, Could) and the Admin's platform summary (FR-35, Could): change 9. The Summary tab keeps its placeholder.
- Lifting a product's suspension, notifying the reporter or the Seller, and photos on reports: not in the SRS.
- Sorting on the brand story page: FR-15 is a Catalog requirement, and that page stays newest first.

If time runs out, FR-36 is dropped first, then FR-15, then FR-28 and FR-29 together (SRS Section 12). So reports are built first and shipping last, and each group stands alone.

## Capabilities

### New Capabilities

- `rebrand-reports`: a Buyer reporting a suspected Rebrand violation. Where it starts, the two kinds of report, the note, repeat reports, and the sent and failed states (FR-28).
- `report-resolution`: the Admin working through reports. The Reports tab's list and detail, Dismiss, suspending a product or a brand, what is resolved together, reinstating a brand, and the out-of-date and failure states (FR-29).

### Modified Capabilities

- `product-catalog`: gains the sort choices, their order and what keeps or resets them (FR-15).
- `checkout`: the flat ₱60 requirement is replaced by zone shipping, and the stored-money requirement gains the zone fee (FR-36).
- `shipping-zones`: the flat fee leaves the fixed rates.
- `demo-seed`: every seeded Suspended Brand has the report that suspended it, so the Admin can reach [Reinstate] for it.

`brand-verification` doesn't change: it already fixes the suspend and reinstate transitions and what a Suspended Seller sees. `product-management` already fixes "Suspended by admin", and `shopping-cart` already fixes "Unavailable" lines.

## Impact

- **New code in `TatakPinoy`:**
  - in `Rules/`: `ReportRules` with `ReportDecision`, `CatalogSorting` with `CatalogSort`, and the texts in `InputChecks.Reports.cs`;
  - in `Data/`: `ReportRepository` and the coordinator `ReportService`;
  - in `Forms/`: `ReportDialog` and the `ReportsTab` UserControl.
- **Changed:**
  - `CheckoutQuote` calls `ShippingZoneCalculator.FeeFor`, and `FlatFee` is deleted;
  - `BrandRepository` and `ProductRepository` gain methods that join the resolve transaction;
  - `CatalogItem` moves from `Data/` to `Rules/`;
  - `InputChecks.Decided` and `DecisionFailed` cover suspend and reinstate, and `FieldLimits` gains `ReportNote`;
  - `ProductDetailForm`, `BuyerMainForm` and `AdminMainForm` gain their controls.
- **Database:** no change to the schema, the seed CSVs or the demo database. `Reports` already has every column.
- **Tests:** unit tests for the pure classes, integration tests for `ReportRepository`, `ReportService` and the zone fees that `CheckoutService` stores, and one seed coverage test.
- **Docs:** `GLOSSARY.md` (Report status), ADR-0006, `docs/ui-guidelines.md`, the click table in `docs/flows/README.md`, and the notes in US-03 and US-04 that wait for this change.
