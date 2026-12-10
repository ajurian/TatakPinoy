# Design

## Context

- `ShippingZoneCalculator` already has `ZoneFor(brandRegion, deliveryProvince)`, tested in `ShippingZoneCalculatorTests`. Its `FeeFor` calls `ZoneFor` and maps the zone to a rate. Only the tests call `ZoneFor` today.
- `CheckoutQuote.For` is the one place that quotes an Order. CheckoutForm calls it on every `cboProvince.SelectedIndexChanged`, and `CheckoutService` calls it inside the order transaction (ADR-0006). `OrderQuote.Money` is null until a province is picked.
- CheckoutForm builds one block per Order in code. `AddMoneyRow` adds a caption label and an amount label, but returns only the amount, so `Requote()` can't change a caption today.
- `InputChecks` holds the checkout spec's screen texts, and `InputChecksTests` checks them word for word.

## Goals / Non-Goals

**Goals:**

- The zone and the fee of an Order come from one zone lookup, so the caption and the amount can never disagree.
- CheckoutForm stays thin: it shows a text it is given, and works out nothing.

**Non-Goals:**

- No change to `OrderMoney`, `FeeCalculator`, `CheckoutService`, the database or the seed.
- No zone on My Orders or the Seller's Orders tab (see proposal, "Left for later").

## Decisions

### 1. `OrderQuote` carries the zone, beside `Money`

`OrderQuote` gains `ShippingZone? Zone`, null exactly when `Money` is null. `CheckoutQuote.Quote` works out the zone once, then the fee from that zone.

- *Alternative: CheckoutForm calls `ShippingZoneCalculator.ZoneFor` itself.* That puts a rule call in the form, and the form would need each Order's Brand region. It also gives two places that look up the zone for one Order.
- *Alternative: `OrderMoney` gains the zone.* `OrderMoney` is `FeeCalculator`'s output, shared with the seed and `CheckoutService`, and holds amounts only. A zone isn't money.

### 2. `ShippingZoneCalculator.FeeFor(ShippingZone)` overload

The rate lookup becomes a public `FeeFor(ShippingZone zone)`. The existing `FeeFor(brandRegion, deliveryProvince)` becomes `FeeFor(ZoneFor(brandRegion, deliveryProvince))`, so the seed is unchanged. `CheckoutQuote` calls `ZoneFor` once and passes the zone to `FeeFor(zone)`. The three rates stay in this class only.

- *Alternative: call `ZoneFor` and the two-argument `FeeFor` side by side.* That gives the same result, because both are pure. But it works the zone out twice, and the code no longer shows that the fee follows from the zone.

### 3. The caption text lives in `InputChecks`

- `InputChecks.ZoneName(ShippingZone)` returns "Same region", "Same island group" or "Different island group" (SRS Section 5 table).
- `InputChecks.ShippingCaption(ShippingZone? zone)` returns "Shipping" for null, or "Shipping (<zone name>)".

The enum names are code (`SameIslandGroup`). Screen words come from one tested method, like the rest of the checkout texts, rather than from splitting the enum name in the form.

- *Alternative: a zone column or a separate line under Shipping.* That adds a row to every Order block, and a second line of text per Order. The parenthesised caption follows MarginCalculator's "Platform fee (5%)" and keeps the money column for amounts only.

### 4. CheckoutForm keeps the caption label

`AddMoneyRow` returns both labels. `_moneyLabels` becomes `(Label ShippingCaption, Label Shipping, Label OrderTotal)`. `Requote()` sets `ShippingCaption.Text = InputChecks.ShippingCaption(order.Zone)` with the fee, so a reset to "Pick a province" brings back plain "Shipping".

## Risks / Trade-offs

- [The longest caption, "Shipping (Different island group)", is wider than "Item subtotal"] → The caption cell spans the block's 100% column, so it has room. The UI review checks it at 100% and 125% scaling (`docs/workflow.md` step 6).
- [`OrderQuote` gains a positional parameter] → Its only constructor call is in `CheckoutQuote.cs`. Tests read the record's properties and never construct it.
- [Any future rate change must keep zone and fee together] → Decision 2 makes the fee a function of the zone, so they can't drift.
