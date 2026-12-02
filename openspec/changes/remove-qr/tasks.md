# Tasks

No `design.md`: the change removes code and adds no pattern, dependency or schema change.

## 1. Requirements and decisions

- [x] 1.1 Revise the SRS to v1.8: reword FR-32, mark FR-33 Withdrawn, update FR-08, the six-line format in Section 5, US-06 and Sections 1, 8, 11 and 12, remove the emerging-tech paragraph, and add the Section 15 note with the reason. Verify: a search for "QR" finds only FR-33, the Section 11 and 12 records of what was built or decided, and the Section 15 history
- [x] 1.2 Write ADR-0008 (remove the QR), mark ADR-0007 superseded by it, and update ADR-0006 (`OriginCardFormatter` six lines, `OriginCardQr` gone). Verify: ADR-0007 and ADR-0008 link to each other

## 2. Origin card text and messages

- [x] 2.1 `OriginCardFormatter`, test-first: `OriginCardFormatterTests` expects the six-line Section 5 example, then drop the last line. Verify: `OriginCardFormatterTests` passes
- [x] 2.2 `InputChecks`, test-first: `InputChecksTests.Origin_card_messages_match_the_spec` expects the new `CodeNotFoundHelp` and `OriginCardTodayNote` texts. Verify: that test passes
- [x] 2.3 LoginForm's intro reads "Got a Tatak Pinoy product? Enter the code shown on its product page." Verify: `dotnet build TatakPinoy.slnx` passes and the full text shows on the form unclipped

## 3. Remove the QR

- [x] 3.1 ProductDetailForm: remove the QR panel, caption and drawing code, keep the Product code, and rename the link to [Show origin card] / [Hide origin card]. Remove `QrUnavailable`, `QrCaption` and `Theme.QrSize`. Verify: the solution builds and the page shows the code and link directly under the image
- [x] 3.2 Delete `OriginCardQr`, `OriginCardQrTests`, `QrTest.cs` and the `qr-test` command, and remove QRCoder from both projects. Verify: `git grep -i qrcode -- "*.cs" "*.csproj"` finds nothing, and `dotnet build TatakPinoy.slnx` and `dotnet test TatakPinoy.slnx` pass
- [x] 3.3 Update the US-06 and US-03 flows, `docs/flows/README.md`, `docs/ui-guidelines.md`, `README.md`, the `origin-card` main spec's Purpose and `docs/workflow.md` (row 10 `remove-qr`, FR-33 out of row 7). Verify: a search for "QR" in these files finds only roadmap history and the `origin-card` requirements that the archive step replaces

## 4. Manual check

- [ ] 4.1 Walk US-06 in the running app: the product page shows the code, and [Show origin card] shows six lines and hides them again (criterion 1); a checked code opens the dialog with today's status (criterion 2); TP-000999 and an empty box show their messages. Verify: each step matches the spec
- [ ] 4.2 Walk US03-S3 in the running app: the product page opens and scrolls normally, and switching products from the brand page updates the code and card. Verify: both products show their own code
