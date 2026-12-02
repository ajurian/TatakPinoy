# Design

## Context

What changes 1 to 7 and `remove-qr` left in place:

- **`Reports`** has every column this change needs (SRS Section 9), with `Note NVARCHAR(1000)`. The models `Report`, `ReportStatus` and `AdminAction` exist. No repository does. The seed holds 5 reports: 1 Open, 1 Dismissed and 3 Actioned, and both Suspended brands have theirs.
- **`BrandStatusRules.Decide`** already handles Suspend and Reinstate, and `BrandService.Decide` already runs any decision guarded on the expected status. Only Approve and Reject have UI. `InputChecks.Decided` and `DecisionFailed` word every decision except Approve as a rejection.
- **What a suspension does elsewhere is built:** `ProductRepository.ListedCondition`, "Unavailable" cart lines, the Seller's Brand and Products tabs and the origin card all read the status and the flags. Nothing writes `IsSuspended`.
- **`ProductRepository.Search`** returns newest first. The averages aren't in SQL: `ProductRatings` works them out, and `BuyerMainForm` caches them for the session (ADR-0006).
- **`CheckoutQuote.Quote`** is the one place that charges `ShippingZoneCalculator.FlatFee`. `CartLine` already carries `BrandRegion`, and `CheckoutForm.Requote()` already runs on `cboProvince.SelectedIndexChanged`.
- **`AdminMainForm`** hosts one UserControl per tab, and its Reports tab holds only `lblReportsSoon`.

The specs fix every text and outcome.

## Goals / Non-Goals

**Goals:**

- Which decisions a report allows, the sort order and the fees come from tested pure code. The forms only show them.
- A suspension and the reports it resolves are saved in one transaction.
- Each of the three groups works without the ones after it, in the SRS's drop order.

**Non-Goals:**

- Schema changes, or an index on `Reports`. It holds tens of rows.
- Showing the proof or owner-ID images on the Reports tab. They stay on Pending brands.
- Showing the Seller a reinstatement's reason. The Brand tab's Approved view is fixed by `brand-verification`. The Admin sees the stored reason in the report detail.

## Decisions

### 1. `ReportRules`: what each report allows

```csharp
public enum ReportDecision { Dismiss, SuspendProduct, SuspendBrand }

/// The state a decision depends on. ProductSuspended is null for a brand report.
public sealed record ReportFacts(ReportStatus Status, BrandStatus Brand, bool? ProductSuspended);

public static class ReportRules
{
    public static bool Allows(ReportFacts report, ReportDecision decision);
    public static string? BlockedNote(ReportFacts report, ReportDecision decision); // beside a disabled choice
    public static bool RequiresReason(ReportDecision decision);                     // SuspendBrand only
    public static bool CanReinstate(ReportFacts report);                            // resolved, and the brand is Suspended
    public static AdminAction? ActionFor(ReportDecision decision);                  // null for Dismiss
    public static string? CheckNote(string? note);                                  // blank or too long
}
```

- Suspending a brand defers to `BrandStatusRules.Allows` and `RequiresReason`, so Section 5's rule stays in one class.
- `ReportDecision` is separate from `AdminAction`, because Dismiss has no database action (ADR-0003 ties `AdminAction` to its CHECK).
- **Alternative rejected: the form decides from the row.** The combinations are most of what can go wrong here, and forms have no automated tests (ADR-0005).

### 2. `ReportRepository`: the table's SQL

```csharp
public sealed record ReportListItem(int ReportId, ReportStatus Status, AdminAction? Action, string Note,
    DateTime CreatedAt, DateTime? ResolvedAt, string ReporterName,
    int BrandId, string BrandName, BrandStatus BrandStatus, string? BrandReason, ReportedProduct? Product);
public sealed record ReportedProduct(int ProductId, string Code, string Name, OriginTag Tag, string MadeIn,
    bool IsHidden, bool IsSuspended);

public enum SendReportResult { Sent, AlreadyOpen }

public SendReportResult Send(int reporterUserId, int brandId, int? productId, string note, DateTime now);
public IReadOnlyList<ReportListItem> ListAll();
// static, inside ReportService's transaction: ReadForResolve (UPDLOCK), Dismiss, ResolveForProduct, ResolveForBrand
```

- **`Send`** is one `INSERT ... SELECT` with `NOT EXISTS` an Open report by the same Buyer on the same target. The same target is the same `ProductId`, or the same `BrandId` with no product. When no row is inserted, one read tells `AlreadyOpen` apart from a product that isn't the brand's, which throws `InvalidOperationException` as in `ReviewRepository.Reply`. A blank or too long note throws `ArgumentException` as a backstop.
- **`Send` has no `ListedCondition`**, so a Seller can't dodge a report by hiding the product while the dialog is open.
- **`ListAll`** joins Brands and Users, and left-joins Products. It selects the reporter's `FullName` only, never Email or Phone. The order is `CASE WHEN Status = 'Open' THEN 0 ELSE 1 END`, then Open ones by `CreatedAt`, then resolved ones by `ResolvedAt DESC`, then `ReportId`.
- No Seller form gets a `ReportRepository` (NFR-05).

### 3. `ReportService.Resolve`: one transaction

```csharp
public abstract record ResolveResult
{
    public sealed record Resolved(int Reports) : ResolveResult; // how many reports this decision closed
    public sealed record Changed : ResolveResult;               // no longer what the Admin saw; nothing was saved
}

public sealed class ReportService(string connectionString)
{
    public ResolveResult Resolve(int reportId, ReportDecision decision, string? reason, DateTime now);
}
```

1. `ReportRepository.ReadForResolve` reads and locks the report. If it isn't Open, roll back and return `Changed`.
2. Then, by decision:
   - **Dismiss:** update this report only.
   - **SuspendProduct:** `UPDATE Products SET IsSuspended = 1 WHERE ProductId = @id AND IsSuspended = 0`. No row means `Changed`.
   - **SuspendBrand:** `BrandStatusRules.Decide(Approved, Suspend, reason)`, then a transaction overload of `BrandRepository.ApplyDecision` guarded on Approved. No row means `Changed`.
3. A suspension updates every Open report on the product, or on the brand, to Actioned with its `AdminAction` and `ResolvedAt = now`. The rows affected give `Resolved.Reports`. `Reports.BrandId` is set on product reports too, so the brand update needs no join.
4. Commit. Any exception rolls back and is rethrown.

- A SuspendProduct on a brand report, or a blank reason for SuspendBrand, throws: the form prevents both.
- **Why a coordinator in `Data`:** it spans three tables, as `CheckoutService` and `OrderStatusService` do (ADR-0002, ADR-0006). `BrandService.Decide` opens its own connection, so it can't join the transaction.
- **Alternative rejected: `BrandService.Decide`, then a separate reports UPDATE.** A fault between them would leave a Suspended brand with Open reports that can only be dismissed.

**Reinstating** is `BrandService.Decide(brandId, Suspended, Reinstate, reason, now)`, unchanged. It touches one table and no report.

### 4. Texts: `InputChecks.Reports.cs`

- A new partial file holds every text of `rebrand-reports` and `report-resolution`, with exact-text tests.
- `Decided` and `DecisionFailed` become switches over the four `BrandDecision`s: "approved", "rejected", "suspended" and "reinstated". The Approve and Reject texts don't change.
- `FieldLimits.ReportNote = 1000`, and `FieldLimitsTests` checks it against `schema.sql`.

### 5. `ReportDialog` (Designer form)

- It is a small dialog like `OriginCardDialog`, not one of the SRS's 13 forms. FixedDialog, 880 wide, height to fit. The note uses the field and error columns of ui-guidelines Section 7.2, with its GroupBox caption as the label.
- **Contents:** the GroupBox "What's false?" with the "Tagged: …" line from `ProductRules.OriginLine`, the help line, then `rdoProduct` (checked) and `rdoBrand`, `UseMnemonic = false`; the GroupBox "Note" with `txtNote` (360 × 144, `MaxLength` 1000) and its error label; "Only the admin sees your report."; a status line; the footer [Cancel] [Send report].
- `AcceptButton` is [Send report] and `CancelButton` is [Cancel]. `txtNote` takes Enter as a new line.
- It takes the product page's `CatalogItem` and the Buyer. [Send report] is disabled, with the wait cursor, while `Send` runs. It closes with OK when the report was sent, and `ProductDetailForm` then shows the green line in `lblCartStatus`, the page's existing status line.
- `btnReport` goes in `flowFooter` after `btnClose`. The panel runs right to left, so it lands left of [Close].

### 6. `ReportsTab` (UserControl with a Designer file)

- **Layout:** the master-detail of ui-guidelines Section 7.1, as `PendingBrandsTab`. `dgvReports` is on the left. The detail scrolls on the right, with the decision strip under it always in view.
- **One strip, three states**, from `ReportRules`: an Open report shows the three radio buttons, the reason box and [Resolve report]. A resolved report of a Suspended brand shows the outcome line, the reason box and [Reinstate <brand name>]. Any other resolved report shows the outcome line only. So at most one primary button shows.
- The same `txtReason` serves both, with its label and error text switched by state. The reason box is enabled only when the decision needs a reason.
- `btnResolveReport` checks the reason first, then asks (a TaskDialog with [Cancel] as the default, for the two suspensions only), then calls `ReportService.Resolve`.
- `LoadReports(int? select)` keeps the selected report, as `OrdersTab.LoadOrders` does. Keeping it selected shows the outcome at once, and [Reinstate …] if the brand was just suspended. That button needs a typed reason, so a stray Enter can't undo a suspension.
- The catalog state in the detail is `ProductRules.Label(ProductRules.StateFor(…))`, the same words as the Seller's Products tab.
- Both saves run with their button disabled and the wait cursor. A failure gives the button its focus back.
- The details have no tab stops, so PageUp and PageDown scroll them while they overflow, as on the product page. In the reason box the keys stay the box's own.
- `AdminMainForm` calls `LoadReports()` when the tab is selected. `LoadPending()` already runs on its own tab.

### 7. Sorting in a pure class over the newest-first query

```csharp
public enum CatalogSort { Newest, PriceLowToHigh, PriceHighToLow, HighestRated }

public static class CatalogSorting
{
    public static IReadOnlyList<(CatalogSort Sort, string Label)> Choices { get; }
    public static IReadOnlyList<CatalogItem> Apply(IReadOnlyList<CatalogItem> newestFirst, CatalogSort sort,
                                                   IReadOnlyDictionary<int, RatingSummary> ratings);
}
```

- `Search` keeps its `ORDER BY`. LINQ's `OrderBy` is stable, so every tie stays newest first with no extra key.
- "Highest rated" compares the average rounded to one decimal away from zero, as `DisplayFormat.Rating` prints it, then the buyer count. The order on screen then always agrees with the cards. Unrated products come last.
- **`CatalogItem` moves from `Data/ProductRepository.cs` to `Rules/CatalogItem.cs`.** It is a plain read model like `CartLine` and `BrandReview`, and no Rules class refers to `Data`. Its members don't change.
- **`BuyerMainForm`:** `cboSort` (DropDownList, 200 wide) and a "Sort by" label follow `lblCount` in `flowSearch`. Its `SelectedIndexChanged` runs `ApplyFilters()`, which sorts after the query. The existing `SequenceEqual` on ids already notices an order change, moves the cached cards with `SetChildIndex` (re-adding 100 took up to 532 ms), sets each `TabIndex` to its place and scrolls to the top. `btnClearFilters_Click` doesn't touch `cboSort`.
- If the ratings still aren't loaded and the sort is "Highest rated", `ApplyFilters()` keeps the last cards and shows the red line. Otherwise it would silently show newest first under the wrong label.
- **Alternative rejected: `ORDER BY` in SQL.** Price would be easy, but rating would need the latest-review rule written a second time in SQL, which ADR-0006 already rejected.

### 8. Zone shipping is one call

- `CheckoutQuote.Quote` passes `ShippingZoneCalculator.FeeFor(lines[0].BrandRegion, province)` to `FeeCalculator.ForOrder`. Every line of an Order has the same brand, so the first line's region is the Order's.
- `CheckoutForm` and `CheckoutService` need no change. They already show and store the quote's numbers, and `Requote()` already runs on each province change.
- **`FlatFee` is deleted** with its test. Nothing else reads it, and the Section 12 fallback ends once FR-36 ships. If FR-36 is dropped instead, group 3 is skipped whole and `FlatFee` stays.
- `CheckoutQuoteTests.Line` gains a region parameter, because it hard-codes "CAR". Its flat-shipping test becomes the US-04 criterion 5 example. `CheckoutServiceTests` uses Benguet brands and Benguet delivery, so its ₱60 figures still hold.

### 9. Words and docs

- **`GLOSSARY.md`** gains **Report status** (Open, Dismissed or Actioned; avoid "Pending" and "closed"). "Rebrand report" is there already.
- **ADR-0006** gets a change 8 note and a longer build-order row, for `ReportRules`, `ReportRepository`, `ReportService`, `CatalogSorting`, the `CatalogItem` move and the end of `FlatFee`.
- **ui-guidelines** gains `ReportDialog`'s size and keys (Sections 6.3 and 12), the empty text (7.4), the two disabled notes (11.2), the two suspension questions (11.4), the sort box (9.2) and the final button names (15).
- The SRS isn't revised. The decisions in proposal.md fill its gaps and contradict nothing in it.

## Risks / Trade-offs

- [A report sent at the moment its brand is suspended stays Open] → The Admin can still dismiss it. `ReportRules` disables the suspensions with their notes.
- [Two copies of the app with the same Buyer could send two reports at the same instant, because `NOT EXISTS` takes no range lock] → A duplicate row is harmless, and suspending resolves both. The double click in one copy is blocked by the disabled button.
- [Two Admin copies resolving two reports of one brand at once could deadlock] → SQL Server rolls one back, and the form says "Couldn't resolve the report. Try again." There is one Admin.
- [A Buyer's send and a suspension of the same brand or product at the same instant could deadlock: each holds a row the other needs] → SQL Server rolls one back, and its form says "Try again." Nothing is half saved.
- [A suspended product can't come back] → The question says so and [Cancel] is its default. The demo database is rebuilt before each demo.
- [A brand that moves region while Checkout is open is charged its new region's fee] → Moving region sends it to Pending, which blocks Checkout. Only a re-approval in the same minutes gets through, and "Orders placed" shows the stored amounts, as for a changed price.
- [The search row is tight at the 1280 minimum width] → Search 480, the count, "Sort by" and 200 need about 850 of the 970 available. Check it at 100% and 125%.

## Migration Plan

No schema or data migration. Existing orders keep their stored fees. Rolling back is a revert of the merge commit.
