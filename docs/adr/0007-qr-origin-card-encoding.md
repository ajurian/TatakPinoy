# QR origin card: plain UTF-8, no ECI header, no byte-order mark

**Superseded by [ADR-0008](0008-remove-the-qr.md) on 2026-12-02.** The app no longer draws a QR. The rest of this record is kept as history, and its open iPhone scan no longer applies.

The origin card QR is generated with QRCoder at ECC level M, as plain UTF-8 bytes. It uses `forceUtf8: true`, `utf8BOM: false` and `eciMode: Default`, so there is no ECI header (SRS FR-32, FR-33, Section 5). The card text keeps the "—" separators and joins its seven lines with `\n`, as `OriginCardFormatter` produces it (ADR-0006).

## Day 1 scan test (2026-11-29)

The `qr-test` mode of `TatakPinoy.SeedGenerator` rendered the exact SRS Section 5 example card three ways. It came out at QR version 11 with 10 pixels per module. Each image was scanned from a monitor with a phone's stock camera app (step US06-M1):

| Variant | Settings | Android | iPhone |
| --- | --- | --- | --- |
| `utf8-eci` | UTF-8 with the ECI header | Pass | Not tested |
| `utf8-plain` | UTF-8, no ECI, no BOM | Pass | Not tested |
| `utf8-bom` | UTF-8 with a byte-order mark | Pass | Not tested |

"Pass" means the phone showed all seven lines, with their line breaks and the "—", exactly as in `card.txt`. No iPhone was available, so the SRS Section 12 two-phone check is half done.

## Why plain UTF-8

All three variants passed on Android, so this choice reduces risk on readers we haven't tested.

- **The ECI header** is optional in the QR standard. Some readers ignore it, and a few older ones show it as stray characters.
- **A byte-order mark** can appear as an invisible or garbled first character before "TATAK PINOY".
- **Plain UTF-8** adds nothing extra. It is what current Android and iOS camera apps assume when the bytes aren't valid in the QR default (ISO-8859-1), and the "—" makes sure they aren't.

## Consequences

- Change 4 (`add-qr-and-cart`) uses exactly these QRCoder settings for the product-page QR and change 7's saved PNG (FR-33).
- **Still open:** scan `artifacts/qr-test/utf8-plain.png` with an iPhone before the demo, for example a classmate's. Add the result to the table above.
  - If the iPhone fails on "—" but passes `utf8-eci`, switch to the ECI variant.
  - If every variant fails on "—", revise the SRS to use "-" on the card.
