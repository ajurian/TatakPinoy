# US-06 · Check a product's origin

**Goal:** "Confirm where the product I'm holding came from."
**User & context:** Anyone. A signed-in Buyer on a product page, or anyone who has a Product code. No login is needed for the code: the "Check a product code" box is on LoginForm.
**Entry points:** US06-E1 a Buyer opens a product page (from US03-S3). US06-E3 someone uses "Check a product code" on LoginForm.
**Success end state:** The person has read the origin card with today's status, on the product page (US06-X1) or in the "Origin card" dialog (US06-X2).
**Other end states:** The code is unknown (US06-O2), and the person corrects it or gives up.
**Out of scope:** Reporting a false origin (FR-28), in the `rebrand-reports` spec.
**Retired steps:** US06-E2 (scans a printed QR) and US06-M1 (phone camera) went with the QR on 2026-12-02 (ADR-0008).
**SRS:** FR-32, FR-34; Section 5 "Origin card format"; US-06; Section 8 LoginForm (`btnCheckCode.Click`), ProductDetailForm (`lnkShowCard.LinkClicked`).
**Assumptions:**
- The product page shows the Product code under the image and has a [Show origin card] link that shows the card in a label, so the card can be checked against the dialog.
- Pressing Enter in the code box runs the check. LoginForm's other fields keep Enter for Log in.
- The code box holds at most 20 characters.

## Flow diagram

```mermaid
flowchart TD
    US06E1(["US06-E1 · Buyer opens a product page"])
    US06P1[["US06-P1 · Build the origin card"]]
    US06S1["US06-S1 · ProductDetailForm: Product code and origin card"]
    US06X1(["US06-X1 · Origin read on the product page"])
    US06E3(["US06-E3 · Opens the app on LoginForm"])
    US06S2["US06-S2 · LoginForm: Check a product code"]
    US06D1{"US06-D1 · Code entered?"}
    US06P2[["US06-P2 · Look up the code"]]
    US06D2{"US06-D2 · Product found?"}
    US06O1["US06-O1 · Origin card dialog"]:::overlay
    US06O2["US06-O2 · Code not found"]:::overlay
    US06X2(["US06-X2 · Current status confirmed"])

    US06E1 --> US06P1
    US06P1 -.-> US06S1
    US06S1 -->|"Show origin card"| US06X1
    US06E3 --> US06S2
    US06S2 -->|"Check"| US06D1
    US06D1 -->|"No: error beside the box"| US06S2
    US06D1 -->|"Yes"| US06P2
    US06P2 --> US06D2
    US06D2 -->|"Yes"| US06O1
    US06D2 -->|"No"| US06O2
    US06O1 -->|"Close"| US06X2
    US06O2 -->|"Close, fix the code"| US06S2

    classDef terminal fill:#e6eef8,stroke:#35608f,color:#111
    classDef system fill:#f1f1f1,stroke:#777,color:#111
    classDef error fill:#fdecea,stroke:#b3261e,color:#111
    classDef overlay stroke-dasharray:5 4
    class US06E1,US06E3,US06X1,US06X2 terminal
    class US06P1,US06P2 system
    class US06O2 error
```

## Click budget (NFR-08)

| Screen | Path | Clicks |
| --- | --- | --- |
| Product code (US06-S1) | BuyerMainForm → product card | 1 |
| Origin card on the product page (US06-S1) | BuyerMainForm → product card → [Show origin card] | 2 |
| Origin card dialog (US06-O1) | LoginForm → type the code → [Check] | 1, with no login |

## Steps

### US06-E1 · Buyer opens a product page — Entry
- **Purpose:** ProductDetailForm opens from a product card (US03-S3) or from a brand page.
- **Actions:** → US06-P1

### US06-P1 · Build the origin card — System
- **Does:** Each time ProductDetailForm shows a product, it builds `OriginCardFacts` from the product and its brand, then calls `OriginCardFormatter.Format(facts, today)`.
- **Outcomes:** → US06-S1

### US06-S1 · ProductDetailForm: Product code and origin card — Screen region
- **Purpose:** Show where the product was made (FR-32, US-06 criterion 1).
- **Screen sketch** (part of the US03-S3 layout, under the product image):
  1. The Product code "TP-000123" in large text
  2. Link [Show origin card], which shows the card in a label and then reads [Hide origin card]:
     ```
     TATAK PINOY ORIGIN CARD
     Code: TP-000123
     Brand: Habi Co. — Verified Filipino-Owned
     Origin: PH-Made — Benguet
     Brand region: CAR
     Status as of: 2026-12-03
     ```
- **Actions:** `Show origin card` → US06-X1

### US06-X1 · Origin read on the product page — End (success)
- The person knows the brand, its status today, the Origin tag with where it was made, and the Brand region (US-06 criterion 1).

### US06-E3 · Opens the app on LoginForm — Entry
- **Purpose:** Check a code without an account (FR-34).
- **Actions:** → US06-S2

### US06-S2 · LoginForm: Check a product code — Screen
- **Screen sketch:**
  1. App name and the Log in group: email, password, [Log in], [Sign up] link (FR-01, FR-02)
  2. A separate group, "Check a product code":
     - "Got a Tatak Pinoy product? Enter the code shown on its product page.";
     - `txtCode` with the placeholder "TP-000123";
     - **[Check]** (`btnCheckCode`) → US06-D1.
- **Actions:** `Check` (or Enter in `txtCode`) → US06-D1
- **States:** If the box is empty, red text beside it says "Enter a product code, for example TP-000123." After US06-O2 the box keeps the code, with all its text selected so it can be retyped.

### US06-D1 · Code entered? — Decision (system)
- **Checks:** The trimmed `txtCode` is not blank.
- **Outcomes:** `Yes` → US06-P2 · `No` → US06-S2, with the error beside the box

### US06-P2 · Look up the code — System
- **Does:** `ProductRepository` finds the product by `ProductCode` using the trimmed text only. The database's default CI collation makes "tp-000123" match. The lookup ignores the listed-product filter, so a Hidden product or one from a non-Approved brand still has a card.
- **Feedback:** Instant.
- **On failure:** If SQL fails: "Couldn't check the code. Try again." beside the box.
- **Outcomes:** → US06-D2

### US06-D2 · Product found? — Decision (system)
- **Outcomes:** `Yes` → US06-O1 · `No` → US06-O2

### US06-O1 · Origin card dialog — Overlay (dialog)
- **Purpose:** Show the same card with today's status (US-06 criterion 2).
- **Screen sketch:**
  1. Title "Origin card"
  2. `OriginCardFormatter.Format(facts, today)` in a monospace Label, 6 lines (the `\n` line breaks show correctly in a Label, ADR-0006). PH-Designed and Disclosed Import read, for example, "Origin: PH-Designed — Made in Vietnam". The Brand line shows "Verified Filipino-Owned" when the brand is Approved, otherwise "Pending verification", "Rejected" or "Suspended".
  3. Note: "This is the status today."
  4. **[Close]** → US06-X2
- **Rules:** The login fields behind the dialog are untouched.

### US06-O2 · Code not found — Overlay (dialog)
- **Screen sketch:**
  1. `OriginCardFormatter.NotFound(code)`: "No product has the code TP-000999." with the code as entered (trimmed)
  2. "Check the code on the product page. It starts with TP- and has 6 digits."
  3. [Close] → US06-S2
- **Actions:** `Close, fix the code` → US06-S2

### US06-X2 · Current status confirmed — End (success)
- The person has seen today's status.

## Edge cases & error paths

| ID / situation | What happens | Goes to |
| --- | --- | --- |
| US06-D1 · Blank or spaces only | "Enter a product code, for example TP-000123." beside the box | US06-S2 |
| US06-P2 · Lowercase "tp-000123" | Found (CI collation) | US06-O1 |
| US06-P2 · "TP-123" or "123" | Not found. Only trimming is applied (ADR-0006). | US06-O2 |
| US06-P2 · The brand is Suspended | The card shows "Brand: <name> — Suspended" | US06-O1 |
| US06-P2 · The product is Hidden, or its brand is Pending after Re-verification | The card still shows, with the brand's real status | US06-O1 |

## Acceptance scenarios

- **US06-E1→S1→X1 · Origin card on the product page (US-06 criterion 1)**
  Given a Buyer opens a product page
  When they click [Show origin card]
  Then the page shows the Product code and the 6-line card with the brand, its verification status, the Origin tag with where it was made, the Brand region and "Status as of" today's date
- **US06-S2→O1→X2 · Check a product code (US-06 criterion 2)**
  Given someone on LoginForm, not logged in
  When they enter that product's code and click [Check]
  Then the "Origin card" dialog shows the same card with today's status and date
- **US06-D2→O2 · Unknown code**
  Given someone enters "TP-000999" and no product has it
  When they click [Check]
  Then the dialog says "No product has the code TP-000999.", and closing it leaves the code selected in the box
- **US06-D1 · Empty box**
  Given the code box is empty
  When someone clicks [Check]
  Then "Enter a product code, for example TP-000123." shows beside the box and no dialog opens
- **US06-O1 · Suspended brand's card**
  Given a product whose brand is Suspended
  When its code is checked
  Then the Brand line reads "Brand: <name> — Suspended"
- **US06-S1 · Hide the card**
  Given the origin card shows on the product page
  When the Buyer clicks [Hide origin card]
  Then the card is hidden and the link reads [Show origin card]

## Build notes

- US06-P1 and US06-O1: `OriginCardFormatter.Format`, with `statusAsOf` = today. US06-O2: `OriginCardFormatter.NotFound`. US06-P2: `ProductRepository` lookup by code, without the listed filter.
- US06-P1 needs no second query: a listed product's brand is Approved, and `ProductPage.BrandRegion` gives the region code. US06-P2 is `ProductRepository.FindOriginCard`, the one Products read without `ListedCondition`.
- US06-O1 is `OriginCardDialog`. US06-O2 is a TaskDialog with the caption "Origin card", `NotFound` as its heading and the help line as its text.

## Open questions

- An Admin-suspended product whose brand is still Approved gets a card that reads "Verified Filipino-Owned", because the fixed Section 5 format has no product-status line. The default is to keep the SRS format unchanged. If the panel should see the suspension, a later SRS revision could add a line such as "Product: Suspended by admin".
