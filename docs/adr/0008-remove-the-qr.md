# Remove the QR from the origin card

On 2026-12-02 the developer removed the QR code from the app. This supersedes [ADR-0007](0007-qr-origin-card-encoding.md). The QR was in scope as the emerging-tech element for ADET, and the instructor confirmed ADET doesn't require one. "Check a product code" on LoginForm already shows anyone the current status with no login (FR-34), so the QR added a package and a dated copy of the card for little benefit.

The origin card itself stays, as text. The product page shows the Product code and a [Show origin card] link (FR-32). The card loses its last line, "Check this code in the Tatak Pinoy app for the current status.", because it now appears only inside the app. It keeps "Status as of", so a screenshot or photo of it is still dated.

## Considered options

- **Remove the origin card and the code check too.** Rejected: they prove where a product was made, which is the app's main promise, and US-06 depends on them.
- **Hide the QR and keep its code.** Rejected: it leaves dead code and an unused package.

## Consequences

- `OriginCardQr`, the seed generator's `qr-test` command and the QRCoder package are deleted.
- FR-33 (save the QR as a PNG) is withdrawn in SRS v1.8. Its ID is not reused.
- Nothing in the app prints a Product code. A shopper reads it on the product page, and a Seller in the Products tab.
