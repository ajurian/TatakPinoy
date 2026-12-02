# US-02 · Approve a brand

**Goal:** "Check the ownership proof before a brand can sell."
**User & context:** The single Admin on the demo laptop, signed in to AdminMainForm. Brands reach the list through a Seller's first submission, a resubmission or a Re-verification ([US-01](US-01-verify-my-brand.md)).
**Entry points:** US02-E1 the Admin logs in. AdminMainForm always opens on the Pending brands tab.
**Success end state:** The brand is Approved, leaves the Pending list, and its products show the "Verified Filipino-Owned" badge (US02-X1).
**Other end states:** The brand is Rejected with a reason, which the Seller sees (US02-X2). There's nothing to review (US02-S1).
**Out of scope:** The Reports tab, with suspend and reinstate (FR-29), in the `report-resolution` spec. The Summary tab (FR-35, change 9).
**SRS:** FR-07, FR-08; Section 5 "Brand verification states"; US-02; Section 8 AdminMainForm.
**Assumptions:**
- The Pending list is sorted by `SubmittedAt`, oldest first, and its first row is selected when the tab loads.
- The reason box holds at most 500 characters. Approve ignores any text in it and clears it.
- Approve has no confirmation dialog. Instead the button names the brand ("Approve Habi Co."), so the Admin can see which brand they're acting on.

## Flow diagram

```mermaid
flowchart TD
    US02E1(["US02-E1 · Admin logs in"])
    US02D1{"US02-D1 · Any Pending brands?"}
    US02S1["US02-S1 · Pending tab: empty"]
    US02S2["US02-S2 · Pending tab:<br/>list and brand detail"]
    US02O1["US02-O1 · Full-size image"]:::overlay
    US02P1[["US02-P1 · Approve brand"]]
    US02D2{"US02-D2 · Reason entered?"}
    US02S3["US02-S3 · Reason required error"]
    US02P2[["US02-P2 · Reject brand"]]
    US02X1(["US02-X1 · Brand Approved,<br/>badge on its products"])
    US02X2(["US02-X2 · Brand Rejected,<br/>Seller sees the reason"])

    US02E1 --> US02D1
    US02D1 -->|"No"| US02S1
    US02D1 -->|"Yes"| US02S2
    US02S2 -->|"Select another brand"| US02S2
    US02S2 -->|"View full size"| US02O1
    US02O1 -->|"Close"| US02S2
    US02S2 -->|"Approve"| US02P1
    US02S2 -->|"Reject"| US02D2
    US02D2 -->|"No"| US02S3
    US02D2 -->|"Yes"| US02P2
    US02S3 -->|"Type reason, Reject"| US02D2
    US02S3 -->|"Approve"| US02P1
    US02P1 -.-> US02X1
    US02P2 -.-> US02X2

    classDef terminal fill:#e6eef8,stroke:#35608f,color:#111
    classDef system fill:#f1f1f1,stroke:#777,color:#111
    classDef error fill:#fdecea,stroke:#b3261e,color:#111
    classDef overlay stroke-dasharray:5 4
    class US02E1,US02X1,US02X2 terminal
    class US02P1,US02P2 system
    class US02S3 error
```

## Click budget (NFR-08)

| Screen | Path from AdminMainForm | Clicks |
| --- | --- | --- |
| Pending tab with the oldest brand's detail (US02-S2) | Opens by default | 0 |
| Another brand's detail | Its row | 1 |
| Full-size proof or owner-ID image (US02-O1) | Row → [View full size] | 2 |
| Approve or Reject done | Row → [Approve …], or row → type reason → [Reject] | 2 |

## Steps

### US02-E1 · Admin logs in — Entry
- **Purpose:** LoginForm opens AdminMainForm on the Pending brands tab (FR-02). The admin account is seeded (Section 3).
- **Actions:** → US02-D1

### US02-D1 · Any Pending brands? — Decision (system)
- **Checks:** `BrandRepository` loads every brand whose Status is `Pending`. It runs on tab load and again after each decision.
- **Outcomes:** `No` → US02-S1 · `Yes` → US02-S2, with the oldest row selected

### US02-S1 · Pending tab: empty — Screen
- **Screen sketch:**
  1. Header: "Tatak Pinoy — Admin", [Log out]
  2. Tabs: **Pending brands** (selected) · Reports · Summary
  3. Empty state: "No brands are waiting for verification."
- **Actions:** Other tabs, or [Log out]. Both are outside this flow.

### US02-S2 · Pending tab: list and brand detail — Screen
- **Purpose:** Compare what the Seller claims with the proof (FR-07).
- **Screen sketch:**
  1. Header and tabs as in US02-S1
  2. Left: `dgvPending` with the columns Brand name · Owner name · Province · Submitted (yyyy-MM-dd HH:mm), oldest first
  3. Right, the detail for the selected row (`dgvPending.SelectionChanged`):
     - logo, brand name, owner name, province with its region, story;
     - DTI business name no., BIR COR no.;
     - the proof image and the owner-ID image side by side, each with [View full size] → US02-O1.
  4. Decision area under the detail:
     - "Reason (required to reject)": multi-line `txtReason`, 500 characters at most;
     - **[Approve <brand name>]** (primary) → US02-P1;
     - [Reject] → US02-D2.
- **Actions:** `Select another brand` → US02-S2 (the detail updates and the reason box clears) · `View full size` → US02-O1 · `Approve` → US02-P1 · `Reject` → US02-D2
- **Rules:** Only Pending brands are listed, so `BrandStatusRules.Allows(Pending, Approve | Reject)` is always true here. The owner-ID image is shown only on this tab (NFR-05).
- **States:** If an image file is missing, its slot shows "Image file not found" and the other image still shows.

### US02-O1 · Full-size image — Overlay (dialog)
- **Screen sketch:** the image scaled to fit the dialog, with its caption ("Proof image" or "Owner-ID image") and [Close].
- **Actions:** `Close` or Esc → US02-S2

### US02-P1 · Approve brand — System
- **Does:** It calls `BrandStatusRules.Decide(Pending, Approve, null)`, which returns Approved and clears the reason. `BrandRepository` then runs `UPDATE Brands SET Status = 'Approved', StatusReason = NULL, ReviewedAt = now WHERE BrandId = @id AND Status = 'Pending'`.
- **Feedback:** The list reloads (US02-D1) and a status line under the tabs says "Habi Co. approved."
- **On failure:** If no row changed, a message box says "This brand is no longer Pending. The list has been refreshed." and the flow returns to US02-D1.
- **Outcomes:** → US02-X1

### US02-D2 · Reason entered? — Decision (system)
- **Checks:** `BrandStatusRules.RequiresReason(Reject)` is true, so the trimmed `txtReason` must not be blank.
- **Outcomes:** `Yes` → US02-P2 · `No` → US02-S3

### US02-S3 · Reason required error — Screen state of US02-S2
- **Purpose:** Refuse a rejection without a reason (US-02 criterion 2).
- **Screen sketch:** US02-S2 with red text beside `txtReason`: "Enter a reason for rejecting this brand." Focus moves to the reason box. Nothing is saved.
- **Actions:** `Type reason, Reject` → US02-D2 · `Approve` → US02-P1 · `Select another brand` → US02-S2 (the error clears)

### US02-P2 · Reject brand — System
- **Does:** It calls `BrandStatusRules.Decide(Pending, Reject, reason)`. `BrandRepository` then updates the row to Rejected, with `StatusReason` set to the trimmed reason and `ReviewedAt` set to now, guarded on `Status = 'Pending'`.
- **Feedback:** The list reloads and the status line says "Habi Co. rejected."
- **On failure:** The same as in US02-P1.
- **Outcomes:** → US02-X2

### US02-X1 · Brand Approved, badge on its products — End (success)
- The brand leaves the Pending list. Wherever it appears it shows the "Verified Filipino-Owned" badge (FR-08): on its product cards, on ProductDetailForm, on BrandStoryForm ([US-03](US-03-find-genuine-local-products.md)) and on the Seller's Brand tab (US01-S6). Its products are listed again unless they are Hidden or Admin-suspended.

### US02-X2 · Brand Rejected, Seller sees the reason — End
- The brand leaves the Pending list. The Seller sees "Rejected" and the reason on their Brand tab (US01-S5).

## Edge cases & error paths

| ID / situation | What happens | Goes to |
| --- | --- | --- |
| US02-D2 · The reason is only spaces | Treated as blank: the error shows and nothing is saved | US02-S3 |
| US02-S3 · The Admin approves instead | Allowed. The reason text is ignored and cleared. | US02-P1 |
| US02-S2 · An image file is missing from the Images folder | "Image file not found" in that slot. The Admin can still reject. | US02-S2 |
| US02-P1 / P2 · The brand is no longer Pending (guarded UPDATE changed 0 rows) | Message box, list refreshed, nothing changed | US02-D1 |
| US02-S2 · A brand is approved after Re-verification | Its existing products are listed again with the badge. Buyers' cart items for them are no longer "Unavailable". | US02-X1 |
| Any tab · [Log out] | Back to LoginForm. Any typed reason is discarded. | — |

## Acceptance scenarios

- **US02-S2→P1→X1 · Approve a brand (US-02 criterion 1)**
  Given a Pending brand that has products (the seed's Re-verification brand)
  When the Admin selects it and clicks [Approve <brand name>]
  Then it leaves the Pending list, its Brand tab shows Approved, and its product cards in the catalog show the "Verified Filipino-Owned" badge
- **US02-D2→S3 · Reject with an empty reason (US-02 criterion 2)**
  Given a Pending brand is selected and the reason box is empty
  When the Admin clicks [Reject]
  Then the brand stays Pending, "Enter a reason for rejecting this brand." shows beside the reason box, and focus moves to it
- **US02-D2→P2→X2 · Reject with a reason**
  Given a Pending brand is selected
  When the Admin types "Proof image is unreadable" and clicks [Reject]
  Then the brand leaves the list, and its Seller sees "Rejected" with that reason (US01-S5)
- **US02-D1→S1 · Nothing to review**
  Given no brand is Pending
  When the Admin opens the Pending brands tab
  Then it shows "No brands are waiting for verification."
- **US02-S2→O1 · Read the proof**
  Given a Pending brand is selected
  When the Admin clicks [View full size] on the proof image
  Then the image opens large enough to read, and [Close] returns to the same brand

## State model

See the Brand status diagram in [US-01](US-01-verify-my-brand.md#state-model). This flow covers only Pending → Approved and Pending → Rejected.

## Build notes

- `BrandStatusRules.Allows`, `RequiresReason`, `Decide` (US02-D2, P1, P2). `BrandRepository` (D1, P1, P2), with the `AND Status = 'Pending'` guard.

## Open questions

- None left open.
