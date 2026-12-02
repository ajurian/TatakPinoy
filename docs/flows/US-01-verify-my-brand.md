# US-01 · Verify my brand

**Goal:** "Prove my brand is Filipino-owned so buyers trust my products."
**User & context:** A Seller on the demo laptop, signed in to SellerMainForm. On a first login there is no Brand yet. On later logins the Brand is Pending, Rejected, Approved or Suspended.
**Entry points:** US01-E1 the Seller logs in. SellerMainForm always opens on the Brand tab.
**Success end state:** The brand has been submitted and shows as Pending (US01-S3). After the Admin approves it (US-02), Add Product is enabled (US01-X1).
**Other end states:** The Seller cancels the form, and nothing is saved (they're back on the Brand tab). Story or logo saved with the Brand status unchanged (US01-X2). The Seller logs out from any tab.
**Out of scope:** Sign-up (FR-01). The Admin's decision, in [US-02](US-02-approve-a-brand.md). Adding and editing products (change 3, FR-10). Suspension and reinstatement by the Admin (FR-29), in the `report-resolution` spec. The flow covers only what the Seller sees of them.
**SRS:** FR-05, FR-06, FR-08, FR-09; Section 5 "Brand verification states"; US-01; Section 8 SellerMainForm, BrandProfileForm.
**Assumptions:**
- Required fields: every Verified field (brand name, owner name, province, DTI no., BIR COR no., proof image, owner-ID image) plus the story. The logo is optional.
- The DTI no. and BIR COR no. only need to be non-blank, with at most 30 characters each (the `NVARCHAR(30)` columns). They have no format check, because real lookup is out of scope (Section 10).
- While the brand isn't Approved, Add Product is disabled but existing products can still be edited. They stay out of the catalog until the brand is Approved.

## Flow diagram

```mermaid
flowchart TD
    US01E1(["US01-E1 · Seller logs in"])
    US01D1{"US01-D1 · Brand status?"}
    US01S1["US01-S1 · Brand tab: no brand yet"]
    US01S2["US01-S2 · BrandProfileForm"]
    US01D2{"US01-D2 · Required fields valid?"}
    US01D3{"US01-D3 · Approved and a<br/>Verified field changed?"}
    US01O1["US01-O1 · Confirm re-verification"]:::overlay
    US01P1[["US01-P1 · Save brand"]]
    US01S3["US01-S3 · Brand tab: Pending"]
    US01S4["US01-S4 · Products tab:<br/>Add Product disabled"]
    US01C1(("US01-C1 · Admin decides, US-02"))
    US01S5["US01-S5 · Brand tab: Rejected"]
    US01S6["US01-S6 · Brand tab: Approved"]
    US01S7["US01-S7 · Brand tab: Suspended"]
    US01X1(["US01-X1 · Products tab:<br/>Add Product enabled"])
    US01X2(["US01-X2 · Story or logo saved,<br/>status unchanged"])

    US01E1 --> US01D1
    US01D1 -->|"No brand"| US01S1
    US01D1 -->|"Pending"| US01S3
    US01D1 -->|"Rejected"| US01S5
    US01D1 -->|"Approved"| US01S6
    US01D1 -->|"Suspended"| US01S7
    US01S1 -->|"Set up my brand"| US01S2
    US01S1 -->|"Products tab"| US01S4
    US01S2 -->|"Submit"| US01D2
    US01S2 -->|"Cancel"| US01D1
    US01D2 -->|"No: errors beside fields"| US01S2
    US01D2 -->|"Yes"| US01D3
    US01D3 -->|"Yes"| US01O1
    US01D3 -->|"No"| US01P1
    US01O1 -->|"Submit for verification"| US01P1
    US01O1 -->|"Cancel, edits kept"| US01S2
    US01P1 -.->|"Submission"| US01S3
    US01P1 -.->|"Story or logo only"| US01X2
    US01S3 -->|"Products tab"| US01S4
    US01S3 -->|"Edit brand"| US01S2
    US01S3 -.->|"Waits for the Admin"| US01C1
    US01C1 -.->|"Brand tab reloads"| US01D1
    US01S5 -->|"Edit and resubmit"| US01S2
    US01S5 -->|"Products tab"| US01S4
    US01S7 -->|"Edit story or logo"| US01S2
    US01S7 -->|"Products tab"| US01S4
    US01S4 -->|"Brand tab"| US01D1
    US01S6 -->|"Edit brand"| US01S2
    US01S6 -->|"Products tab"| US01X1

    classDef terminal fill:#e6eef8,stroke:#35608f,color:#111
    classDef system fill:#f1f1f1,stroke:#777,color:#111
    classDef error fill:#fdecea,stroke:#b3261e,color:#111
    classDef overlay stroke-dasharray:5 4
    class US01E1,US01X1,US01X2 terminal
    class US01P1,US01C1 system
    class US01S5,US01S7 error
```

## Click budget (NFR-08)

| Screen | Path from SellerMainForm | Clicks |
| --- | --- | --- |
| Brand tab (US01-S1, S3, S5, S6, S7) | Opens by default | 0 |
| BrandProfileForm (US01-S2) | [Set up my brand], [Edit brand], [Edit and resubmit] or [Edit story or logo] | 1 |
| Products tab (US01-S4, X1) | Products tab | 1 |

## Steps

### US01-E1 · Seller logs in — Entry
- **Purpose:** LoginForm checks the credentials (`PasswordHasher.Verify`, FR-02) and opens SellerMainForm on the Brand tab.
- **Actions:** → US01-D1

### US01-D1 · Brand status? — Decision (system)
- **Checks:** `BrandRepository` loads the Seller's one Brand (`Brands.SellerUserId`). It runs on login, on `tabControl.SelectedIndexChanged` to the Brand tab, and after BrandProfileForm closes.
- **Outcomes:** `No brand` → US01-S1 · `Pending` → US01-S3 · `Rejected` → US01-S5 · `Approved` → US01-S6 · `Suspended` → US01-S7

### US01-S1 · Brand tab: no brand yet — Screen
- **Purpose:** Tell a new Seller what to do first.
- **Screen sketch:**
  1. Header: "Tatak Pinoy — Seller", the Seller's name, [Log out]
  2. Tabs: **Brand** (selected) · Products · Orders · Reviews · Dashboard
  3. Empty-state panel: heading "You haven't submitted your brand yet". Text: "Buyers only see brands the admin has verified. Send your brand's details and ownership proof to start selling."
  4. **[Set up my brand]** (primary) → US01-S2
- **Actions:** `Set up my brand` → US01-S2 · `Products tab` → US01-S4 (with the Pending note, because there's nothing to list yet)

### US01-S2 · BrandProfileForm — Screen
- **Purpose:** Enter or edit the brand profile and ownership proof (FR-05).
- **Screen sketch:**
  1. Title: "Set up your brand" for a new brand, "Edit your brand" otherwise. For a Rejected brand, a red banner under the title repeats "Rejected: <StatusReason>".
  2. Legend, above the groups so "\*" is explained before the first starred field: "\* Checked by the admin. Changing one after approval sends your brand back for verification."
  3. Group "Brand": Brand name\*, Owner name\* (hint: "The person who legally owns the brand"), Province\* (dropdown of the 85 Appendix A entries, A–Z) with a read-only "Region: CAR" beside it, Story (multi-line, required), Logo (optional) with [Browse…] and a preview.
  4. Group "Ownership proof": DTI business name no.\*, BIR COR no.\*, Proof image\* with `btnBrowseProof` and a preview, Owner-ID image\* with `btnBrowseId`, a preview and the fixed label "Demo only — upload a sample image, never a real ID".
  5. Footer: [Cancel] → US01-D1 · **[Submit for verification]** (new, Pending or Rejected) or **[Save changes]** (Approved or Suspended) → US01-D2
- **Actions:** `Submit` → US01-D2 · `Cancel` or closing the window → US01-D1, with nothing saved
- **Rules:**
  - The fields marked \* are exactly the Verified fields (glossary). Story and logo are not Verified fields.
  - Region is never typed. It is shown, and later stored, from the province through `Regions` (Section 9).
  - Suspended: the Verified fields are read-only, with the note "Locked while your brand is suspended" (`BrandStatusRules.CanEditVerifiedFields` is false). Story and logo stay editable.
  - The file dialogs accept PNG and JPG only.
- **States:** Errors appear beside each field (NFR-06): "Enter the brand name.", "Pick a province.", "Choose a proof image.", and so on. Everything entered is kept.
- **Data:** When editing, every field is prefilled from the saved brand. The owner-ID image is never previewed again after it is saved: the field shows "Uploaded — only the admin can view it" (NFR-05).

### US01-D2 · Required fields valid? — Decision (system)
- **Checks:** Every required field is non-blank after trimming, and text fields are within their maximum length. A proof and an owner-ID image are chosen, or already saved.
- **Outcomes:** `Yes` → US01-D3 · `No` → US01-S2 with the errors beside the fields and focus on the first one

### US01-D3 · Approved and a Verified field changed? — Decision (system)
- **Checks:** `BrandStatusRules.Save(current, before, after)` is pure, so the form calls it before saving. The result is "Yes" when the current status is Approved and the result is a submission. Fields are compared after trimming, and choosing any new image counts as a change.
- **Outcomes:** `Yes` → US01-O1 · `No` → US01-P1

### US01-O1 · Confirm re-verification — Overlay (dialog)
- **Screen sketch:**
  1. Title "Send your brand back for verification?"
  2. Text: "You changed <list of changed Verified fields>. Your brand goes back to Pending, and your products leave the catalog until the admin approves it again. Existing orders carry on."
  3. [Cancel] (default button) → US01-S2 · **[Submit for verification]** → US01-P1
- **Rules:** Cancel is the default and the Esc action, so a stray Enter can't take a live brand off the catalog.

### US01-P1 · Save brand — System
- **Does:** It copies any newly chosen images into the app's Images folder and stores their relative paths (NFR-12). Then `BrandRepository` inserts or updates the row using the `BrandSave` that `BrandStatusRules.Save` returned. On a submission it sets the status to Pending, sets `SubmittedAt` to now and clears `StatusReason`. Region comes from the province.
- **Feedback:** The form closes and the Brand tab reloads in under a second, so no progress bar is needed.
- **On failure:** If an image can't be copied or SQL fails, a message box says "Your brand couldn't be saved. Nothing was changed." and the Seller stays on US01-S2 with their entries kept.
- **Outcomes:** `Submission` → US01-S3 · `Story or logo only` (Approved or Suspended) → US01-X2

### US01-S3 · Brand tab: Pending — Screen
- **Purpose:** Confirm the submission and say what happens next (US-01 criterion 1).
- **Screen sketch:**
  1. Header and tabs as in US01-S1
  2. Status panel: "Pending verification" in amber, and "Submitted <SubmittedAt, yyyy-MM-dd HH:mm>". Text: "The admin is checking your proof. Your products can't be listed until your brand is approved."
  3. Read-only summary: logo, brand name, owner name, province and region, story, DTI no., BIR COR no., "Proof image: uploaded", "Owner-ID image: uploaded"
  4. [Edit brand] → US01-S2
- **Actions:** `Edit brand` → US01-S2 (it resubmits and stays Pending, FR-09) · `Products tab` → US01-S4 · the Admin's decision → US01-C1

### US01-S4 · Products tab: Add Product disabled — Screen
- **Purpose:** Show that selling waits on verification (FR-06, US-01 criterion 2).
- **Screen sketch:**
  1. Header and tabs, with **Products** selected
  2. Toolbar: [Add Product] (disabled), and beside it a note that depends on the Brand status:
     - Pending or no brand: "Waiting for verification"
     - Rejected: "Brand rejected — see the Brand tab"
     - Suspended: "Brand suspended by admin — see the Brand tab"
  3. The product list, if any (after Re-verification or Suspension). Each row is labeled "Not in catalog".
- **Actions:** `Brand tab` → US01-D1

### US01-C1 · Admin decides (US-02) — Connector
- **Links to:** [US-02](US-02-approve-a-brand.md) US02-P1 (Approve) or US02-P2 (Reject).
- **Returns:** The next time the Brand tab loads → US01-D1.

### US01-S5 · Brand tab: Rejected — Screen
- **Purpose:** Show the reason and the way back (FR-09, US-01 criterion 3).
- **Screen sketch:**
  1. Header and tabs
  2. Status panel: "Rejected" in red, with "Reviewed <ReviewedAt>"
  3. Reason box: "Reason from the admin: <StatusReason>"
  4. Read-only summary as in US01-S3
  5. **[Edit and resubmit]** (primary) → US01-S2
- **Actions:** `Edit and resubmit` → US01-S2 · `Products tab` → US01-S4

### US01-S6 · Brand tab: Approved — Screen
- **Screen sketch:**
  1. Header and tabs
  2. Status panel: the "Verified Filipino-Owned" badge (FR-08), with "Approved <ReviewedAt>"
  3. Read-only summary as in US01-S3
  4. [Edit brand] → US01-S2
- **Actions:** `Edit brand` → US01-S2 · `Products tab` → US01-X1

### US01-S7 · Brand tab: Suspended — Screen
- **Screen sketch:**
  1. Header and tabs
  2. Status panel: "Suspended" in red. The badge is gone.
  3. Reason box: "Reason from the admin: <StatusReason>"
  4. Text: "Your products are out of the catalog. You can still fulfil existing orders on the Orders tab. Only the admin can reinstate your brand."
  5. [Edit story or logo] → US01-S2 (Verified fields locked)
- **Actions:** `Edit story or logo` → US01-S2 · `Products tab` → US01-S4

### US01-X1 · Products tab: Add Product enabled — End (success)
- [Add Product] is enabled and has no note. Adding products is change 3 (FR-10) and has no flow file.

### US01-X2 · Story or logo saved, status unchanged — End
- The Brand tab reloads still Approved (US01-S6) or Suspended (US01-S7). No dialog appears and nothing leaves the catalog.

## Edge cases & error paths

| ID / situation | What happens | Goes to |
| --- | --- | --- |
| US01-D2 · A required field is blank | Error beside the field, focus moves to it, nothing saved | US01-S2 |
| US01-S2 · The chosen file isn't a readable PNG or JPG | Error beside that image field: "Choose a PNG or JPG image." | US01-S2 |
| US01-S2 · A Pending brand is resubmitted with no changes | Allowed. It stays Pending and `SubmittedAt` is updated (Section 5). | US01-S3 |
| US01-S2 · A Rejected brand is resubmitted with no changes | Allowed. It goes back to Pending (Section 5). | US01-S3 |
| US01-S2 · An Approved brand is saved with no changes | Nothing is written. The form closes. | US01-X2 |
| US01-O1 · Re-verification goes ahead | Brand → Pending. Its products leave the catalog, buyers' cart items show "Unavailable" (US-04), and existing orders carry on. | US01-S3 |
| US01-S7 · Suspended Seller tries to change a Verified field | Not possible: the fields are read-only | US01-S2 |
| US01-P1 · Image copy or SQL fails | Message box, nothing saved, entries kept | US01-S2 |
| Any tab · [Log out] | Back to LoginForm. An unsaved BrandProfileForm is discarded. | — |

## Acceptance scenarios

- **US01-E1→S3 · Submit a new brand (US-01 criterion 1)**
  Given a Seller with no brand is on US01-S1
  When they fill every required field, choose a proof image and a sample owner-ID image, and click [Submit for verification]
  Then the Brand tab shows "Pending verification" with today's submission time
- **US01-S3→S4 · Pending brand can't add products (US-01 criterion 2)**
  Given the Seller's brand is Pending
  When they open the Products tab
  Then [Add Product] is disabled with the note "Waiting for verification"
- **US01-C1→S5→S3 · Rejected and resubmitted (US-01 criterion 3)**
  Given the Admin rejected the brand with the reason "Proof image is unreadable"
  When the Seller logs in
  Then the Brand tab shows "Rejected" and that reason, and after [Edit and resubmit] and Submit it shows "Pending verification"
- **US01-D2 · Missing proof image**
  Given the Seller is on US01-S2 with no proof image chosen
  When they click Submit
  Then "Choose a proof image." shows beside the proof field, their other entries are kept and nothing is saved
- **US01-D3→O1→S3 · Re-verification after a Verified field edit**
  Given the brand is Approved
  When the Seller changes the province and clicks [Save changes], then [Submit for verification] in the dialog
  Then the Brand tab shows "Pending verification" and the brand's products no longer appear in the buyer catalog
- **US01-O1→S2 · Back out of re-verification**
  Given the dialog US01-O1 is open
  When the Seller clicks [Cancel]
  Then they're back on the form with their edits, and the brand is still Approved
- **US01-P1→X2 · Story edit keeps Approved**
  Given the brand is Approved
  When the Seller changes only the story and saves
  Then no dialog appears and the Brand tab still shows the "Verified Filipino-Owned" badge
- **US01-S7→S2 · Suspended brand's fields are locked**
  Given the brand is Suspended
  When the Seller opens [Edit story or logo]
  Then every Verified field is read-only with "Locked while your brand is suspended", and saving a new story leaves the status Suspended
- **US01-S4 · Status-specific notes**
  Given the brand is Rejected (or Suspended)
  When the Seller opens the Products tab
  Then [Add Product] is disabled with "Brand rejected — see the Brand tab" (or "Brand suspended by admin — see the Brand tab")
- **US01-S6→X1 · Approved brand can add products**
  Given the brand is Approved
  When the Seller opens the Products tab
  Then [Add Product] is enabled

## State model

The Brand record's lifecycle. Names match the `BrandStatus` enum and the CHECK constraint (ADR-0003).

```mermaid
stateDiagram-v2
    [*] --> Pending: First submission
    Pending --> Pending: Seller edits and resubmits
    Pending --> Approved: Admin approves
    Pending --> Rejected: Admin rejects, with a reason
    Rejected --> Pending: Seller resubmits
    Approved --> Pending: Seller changes a Verified field
    Approved --> Suspended: Admin suspends, with a reason
    Suspended --> Approved: Admin reinstates, with a reason
```

Story and logo edits leave every status where it is. A Suspended brand can't change a Verified field.

## Build notes

- `BrandStatusRules.Save`, `CanEditVerifiedFields` (US01-S2, D3, P1). `BrandRepository` (D1, P1). `Regions` for the province dropdown and the derived region.
- The status-specific note on US01-S4 reads the same Brand status as US01-D1. Only the text differs.

## Open questions

- None left open. The developer settled the empty state, the status-specific notes and the re-verification dialog on 2026-11-29 (see the [README](README.md)).
