# Proposal

Status: ready-for-agent

## Why

Checkout charges each Order ₱60, ₱90 or ₱130 by its Shipping zone (FR-36), but shows only the amount. A Buyer who sees ₱130 for one brand and ₱60 for another has no way to tell why. Naming the zone beside the fee ("Shipping (Different island group)") explains the difference in the same words as SRS Section 5, so a Buyer can see why picking another province changes the fee.

## What Changes

- **Checkout names each Order's Shipping zone (FR-36).** Once a delivery province is picked, each Order's Shipping caption reads "Shipping (Same region)", "Shipping (Same island group)" or "Shipping (Different island group)", beside its fee. Before a province is picked, and after "Pick a province" is picked again, it reads "Shipping", with the fee "—" as today.
- **The zone changes with the province.** Picking another province updates the zone name together with the fee, Order total and Checkout total.
- **SRS v1.9.** FR-36, US-04 criterion 5 and the CheckoutForm row of Section 8 say the zone name is shown. A revision history entry records the change.
- **Roadmap.** `docs/workflow.md` gains a row for this change.

**Covers:** FR-36 (Should, reworded) and US-04 criterion 5 (reworded). From Section 5 it covers "Shipping zones (FR-36)", only to name the zones on screen; the rule and the rates don't change. From Section 8 it covers `cboProvince.SelectedIndexChanged` on CheckoutForm. It also covers NFR-08 (consistent layout) on the changed block. The matching flow is `docs/flows/US-04-check-out.md` (US04-S5, US04-P2 and US04-S6).

**Decided by the developer (2026-12-10), where the SRS is silent:**

- The zone goes in the Shipping caption, in parentheses, as MarginCalculator's "Platform fee (5%)" does, so the money column keeps only amounts.
- The zone names are the SRS Section 5 table's: "Same region", "Same island group", "Different island group".
- The zone is shown only at Checkout. It is not stored.

**Left for later:**

- The zone on My Orders and on the Seller's Orders tab. Orders store only the Shipping fee. Working the zone out again from the Brand's current region could contradict the stored fee after a brand moves (checkout spec, "Brand moves later"). Showing it there would need a stored zone, which means a schema change.
- The System Documentation (`docs/documentation/`): its CheckoutForm row, sample test case 9, Figure 17 and the PDF. That document lives on the unmerged `add-system-documentation` branch. It is updated after both branches reach main.
- The fee breakdown at Checkout (FR-20, Could): dropped with change 9.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `checkout`: a new requirement names each Order's Shipping zone in its Shipping caption and keeps it out of storage. The scenarios of "Shipping follows the Shipping zone of each Order" show the zone beside each fee. "Place Order waits for a delivery province" and "Changing the province updates shipping at once" gain the caption's reset and update (FR-36).

`shipping-zones` doesn't change: it already defines the three zones and their fees. `order-tracking` doesn't change, because My Orders keeps showing only the stored Shipping fee.

## Impact

- **Changed code in `TatakPinoy`:**
  - `Rules/ShippingZoneCalculator.cs`: a `FeeFor(ShippingZone)` overload, so the fee follows from a zone already worked out;
  - `Rules/CheckoutQuote.cs`: `OrderQuote` gains the Order's Shipping zone, null while no province is picked;
  - `Rules/InputChecks.Checkout.cs`: the zone names and the Shipping caption text;
  - `Forms/CheckoutForm.cs`: keeps each Order's Shipping caption label and sets it on every requote.
- **Database:** no change to the schema, the seed or `CheckoutService`. The zone is never stored.
- **Tests:** unit tests in `ShippingZoneCalculatorTests`, `CheckoutQuoteTests` and `InputChecksTests`. No integration test changes.
- **Docs:** the SRS (v1.9), `docs/flows/US-04-check-out.md`, ADR-0006 (the ShippingZoneCalculator and CheckoutQuote sections), and `docs/workflow.md` (a roadmap row).
