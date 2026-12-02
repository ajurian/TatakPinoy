# Proposal

Status: ready-for-agent

## Why

The instructor confirmed that ADET doesn't require an emerging-tech element, which was the QR's reason for being in scope. "Check a product code" already shows the current status to anyone, so the QR adds a package and a dated copy of the card without a need behind it.

## What Changes

- **BREAKING: the QR is removed from the product page.** The QR image, its caption and the "QR unavailable" fallback go. Under the product image stay the Product code in large monospace and a link, now [Show origin card] / [Hide origin card] instead of [Show card text] / [Hide card text].
- **The origin card has six lines.** "Check this code in the Tatak Pinoy app for the current status." goes, because the card now appears only inside the app. "Status as of" stays as the last line.
- **Wording that pointed to a QR or a printed card changes:**
  - LoginForm: "Got a Tatak Pinoy product? Enter the code shown on its product page."
  - Unknown code: "Check the code on the product page. It starts with TP- and has 6 digits."
  - "Origin card" dialog note: "This is the status today."
- **Deleted:** `OriginCardQr`, the seed generator's `qr-test` command and the QRCoder package.
- **SRS v1.8:** FR-32 becomes the origin card on the product page, FR-33 is marked Withdrawn and keeps its ID, and the emerging-tech paragraph goes. ADR-0008 supersedes ADR-0007.

**Covers:** FR-32 (reworded), FR-33 (withdrawn), FR-34 (wording only), FR-08 (its "QR origin card" mention), NFR-08 and US-06. Flows: `docs/flows/US-06-check-a-products-origin.md` and `docs/flows/US-03-find-genuine-local-products.md` (US03-S3, US03-C1).

**Left for later:** the system documentation, its screenshots and its PDF are on `add-system-documentation` and are updated there after this change merges.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `origin-card`: the QR requirements are removed, the card has six lines, the product page shows the code and the card on request, and the code-check texts no longer mention a QR.

## Impact

- **Code:** `ProductDetailForm`, `LoginForm`, `OriginCardFormatter`, `InputChecks.OriginCard.cs`, `Theme` (`QrSize`), and `Program.cs` in `TatakPinoy.SeedGenerator`. `OriginCardDialog` only reads the changed note.
- **Deleted files:** `Rules/OriginCardQr.cs`, `OriginCardQrTests.cs` and `QrTest.cs`.
- **Dependencies:** QRCoder 1.9.0 leaves both projects.
- **Docs:** SRS, ADR-0006, ADR-0007, new ADR-0008, the US-03 and US-06 flows, the flows README, the UI guidelines, `README.md` and `docs/workflow.md`.
- **Unchanged:** the database, the seed data and the archived changes.
