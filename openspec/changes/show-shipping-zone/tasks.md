# Tasks

## 1. SRS and roadmap

- [ ] 1.1 Revise the SRS to v1.9: FR-36 (Section 4) says each brand order's Shipping caption names its zone; US-04 criterion 5 (Section 7) reads "shipping shows Same region ₱60 for the first order and Different island group ₱130 for the second"; the CheckoutForm row of Section 8 says `cboProvince.SelectedIndexChanged` also updates each order's zone name; add a "v1.9 — Dec 10, 2026" entry at the top of Section 15. Verify the three sections and the entry agree with the checkout delta spec's wording.
- [ ] 1.2 Add a row to the roadmap table in `docs/workflow.md`: `| [ ] | 11 | \`show-shipping-zone\` | FR-36 (reworded): the zone name beside each Order's Shipping fee at Checkout | — |`. Verify the table still renders with five columns.

## 2. Fee from a zone (`ShippingZoneCalculator`)

- [ ] 2.1 Test first in `Rules/ShippingZoneCalculatorTests`: a theory that `FeeFor(ShippingZone)` gives ₱60, ₱90 and ₱130 for the three zones, and extend `Zone_and_fee` to assert `FeeFor(ZoneFor(region, province))` equals the two-argument `FeeFor`. Watch it fail to compile, then add the public `FeeFor(ShippingZone zone)` overload and make the two-argument `FeeFor` call it (design Decision 2). Verify `dotnet test TatakPinoy.slnx` passes, including the unchanged seed tests.
- [ ] 2.2 Update the ShippingZoneCalculator section of `docs/adr/0006-logic-classes-outside-the-forms.md`: its code block lists `ZoneFor`, both `FeeFor` overloads, and its tests list the fee per zone. Verify the method names match the code.

## 3. The zone of each Order (`CheckoutQuote`)

- [ ] 3.1 Test first in `Rules/CheckoutQuoteTests`: with no province (null, empty, spaces) every `OrderQuote.Zone` is null; in the Benguet / Davao del Sur theory the zones are `[SameRegion, DifferentIslandGroup]` for Benguet, `[DifferentIslandGroup, SameRegion]` for Davao del Sur and `[SameIslandGroup, DifferentIslandGroup]` for Metro Manila; a Benguet brand to Laguna is `SameIslandGroup`. Watch them fail, then add `ShippingZone? Zone` to `OrderQuote` and set it in `CheckoutQuote.Quote` from one `ZoneFor` call, passing that zone to `FeeFor(zone)` (design Decision 1). Verify `dotnet test TatakPinoy.slnx` passes, including `CheckoutServiceTests`.
- [ ] 3.2 Update the CheckoutQuote section of ADR-0006: the `OrderQuote` signature gains `Zone`, "Hides" names the zone beside the Shipping fee, and the tests list gains the zone per Order. Verify the signature matches `Rules/CheckoutQuote.cs`.

## 4. The caption text (`InputChecks`)

- [ ] 4.1 Test first in `Rules/InputChecksTests`: `ZoneName` gives "Same region", "Same island group" and "Different island group"; `ShippingCaption(null)` gives "Shipping", and `ShippingCaption(zone)` gives "Shipping (Same region)", "Shipping (Same island group)" and "Shipping (Different island group)". Watch them fail, then add both methods to `Rules/InputChecks.Checkout.cs` (design Decision 3). Verify `dotnet test TatakPinoy.slnx` passes.

## 5. CheckoutForm shows the zone

- [ ] 5.1 Wire `Forms/CheckoutForm.cs` (design Decision 4): `AddMoneyRow` returns its caption label too, `_moneyLabels` keeps `(ShippingCaption, Shipping, OrderTotal)`, and `Requote()` sets each caption to `InputChecks.ShippingCaption(order.Zone)` with the fee. The form calls no `ShippingZoneCalculator` method. Verify `dotnet build TatakPinoy.slnx` has 0 warnings and `dotnet test TatakPinoy.slnx` passes.
- [ ] 5.2 Update `docs/flows/US-04-check-out.md`: US04-S5's sketch keeps "Shipping —"; US04-P2's "Does" names the zone worked out with the fee; US04-S6's sketch shows "Shipping (Same region) ₱60.00"; the two zone-shipping test scenarios name each Order's zone as in the checkout delta spec. Verify every zone and amount in the flow matches the spec's scenarios.

## 6. Manual check

- [ ] 6.1 Walk US-04 in the running app against the seeded database, at 100% and at 125% display scaling: criterion 4 (no province: captions read "Shipping", amounts "—", [Place Order] disabled), criterion 5 (a Habi Co. (Benguet) and a Kalinaw Botanicals (Davao del Sur) item to Benguet: "Shipping (Same region) ₱60.00" and "Shipping (Different island group) ₱130.00"), the switch to Davao del Sur and to Metro Manila, Laguna for Same island group, and "Pick a province" again. Verify "Shipping (Different island group)" fits its block without wrapping or clipping at both scalings, and that a placed Order still stores and shows only its Shipping fee in My Orders.

## Workflow follow-up

- UI review (`docs/workflow.md` step 6), code review against `main` (step 7) and the manual checklist (step 8) come after the last task.
- Archive with `/openspec-archive-change show-shipping-zone`, then tick row 11 in `docs/workflow.md`.
- Merge into main only after the user confirms (step 10).
- Once both this branch and `add-system-documentation` are on main: update the System Documentation's FR-36 row, CheckoutForm row and sample test case 9, retake Figure 17 (`images/09-checkout.png`), and re-export the PDF.
