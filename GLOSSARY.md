# Tatak Pinoy

A marketplace where buyers shop only from brands proven to be Filipino-owned, and every product states honestly where it was made.

## People and roles

**Buyer**:
A person who browses the catalog, checks out, tracks orders and reviews what they received.
_Avoid_: Customer, shopper (in code), user

**Seller**:
The account that runs exactly one Brand: it manages the brand's profile, products and orders.
_Avoid_: Merchant, vendor, brand owner (for the account)

**Admin**:
The single platform operator who verifies brands, handles Rebrand reports and suspends brands or products.
_Avoid_: Moderator, administrator

## Brands and verification

**Brand**:
A Filipino business that sells on the marketplace, owned by one Seller account.
_Avoid_: Shop, store, merchant

**Owner**:
The person who legally owns a Brand, proven by the ownership proof and the owner-ID image. The Owner may be the person running the Seller account or someone else.
_Avoid_: Seller (for the owner), proprietor

**Brand status**:
Where a Brand stands in verification: Pending, Approved, Rejected or Suspended.
_Avoid_: Verification state, badge state

**Approved**:
The Brand status that lets a Brand list products and shows the "Verified Filipino-Owned" badge. "Verified Filipino-Owned" is only the badge's label, never a status of its own.
_Avoid_: Verified (as a status), badged, active

**Verified field**:
A brand profile field the Admin checks before approval: brand name, owner name, province, DTI no., BIR COR no., proof image or owner-ID image. Story and logo are not verified fields.
_Avoid_: Protected field, key field

**Submission**:
A Seller sending the brand profile for the Admin to decide on. It is a first submission, a resubmission after a Rejection, or a resubmission of a Pending brand's edits.
_Avoid_: Application, registration

**Re-verification**:
An Approved Brand going back to Pending because its Seller changed a Verified field.
_Avoid_: Resubmission (that comes after a Rejection), re-approval

**Suspension**:
The Admin taking an Approved Brand out of the marketplace (Brand status Suspended), or taking one product out (Admin-suspended product), usually after a Rebrand report. Only an Admin reinstatement ends a Brand's Suspension.
_Avoid_: Ban, revocation, block

**Reinstatement**:
The Admin returning a Suspended Brand to Approved, with a reason.
_Avoid_: Unsuspend, restore

**Brand region**:
The region a Brand is based in, always derived from the Brand's province. It drives the "Brand from" filter and the Shipping zone.
_Avoid_: Product region, location

## Origin

**Origin tag**:
The required statement of where a product was physically made and who designed it: PH-Made, PH-Designed or Disclosed Import.
_Avoid_: Origin label, origin type, made-in tag

**PH-Made**:
An Origin tag for a product made in the Philippines, by the brand or by any local partner or workshop.
_Avoid_: Local, Philippine-made

**PH-Designed**:
An Origin tag for a product designed by the brand but made outside the Philippines by a partner manufacturer.
_Avoid_: Local design, PH-owned

**Disclosed Import**:
An Origin tag for a product the brand did not design and bought finished from abroad to resell.
_Avoid_: Import, imported, resold

**Made in**:
Where a product was physically made: a province for PH-Made, a country other than the Philippines for PH-Designed and Disclosed Import.
_Avoid_: Origin (for the place alone), source, country of origin

**Rebrand violation**:
A false Origin tag (for example an import tagged PH-Made) or a Brand that is not actually Filipino-owned. An honestly tagged Disclosed Import is never a violation.
_Avoid_: Fake, counterfeit, rebranding (for honest resale)

**Rebrand report**:
A Buyer's claim, with a note, that a Brand or product commits a Rebrand violation. The Admin dismisses it or acts on it.
_Avoid_: Complaint, flag, ticket

**Report status**:
Where a Rebrand report stands: Open, Dismissed or Actioned. It is Open until the Admin decides, and Actioned once the product or the brand was suspended for it.
_Avoid_: Pending, closed, resolved (as a status)

## Products and catalog

**Product code**:
A product's public identifier, "TP-" followed by its ID padded to six digits (for example TP-000123).
_Avoid_: SKU, item code, QR code

**Hidden**:
A product its Seller has taken off the catalog. Only the Seller sets or clears it.
_Avoid_: Unlisted, disabled, archived

**Admin-suspended product**:
A product the Admin has taken off the catalog after a Rebrand report. The Seller sees "Suspended by admin" and cannot undo it.
_Avoid_: Hidden, banned product

**Unlisted**:
Any product the catalog does not show: Hidden, Admin-suspended, or its Brand is not Approved. Unlisted items in a cart show "Unavailable" and block checkout. Orders already placed for them carry on.
_Avoid_: Hidden (for the umbrella case), inactive, off-catalog

**Out of stock**:
A listed product whose stock is 0. It still appears in the catalog but cannot be added to a cart.
_Avoid_: Sold out, unavailable

## Orders and money

**Checkout**:
A Buyer turning their cart into orders in one step, one order per Brand in the cart. It is an event, not a record.
_Avoid_: Purchase, transaction, parent order

**Order**:
One Buyer's purchase from one Brand, created at Checkout and moving through Order status.
_Avoid_: Brand order, sub-order, shipment

**Order status**:
Where an order stands in fulfilment: Placed, Packed, Shipped, Delivered, Completed or Cancelled.
_Avoid_: Order state, stage, shipping status

**Payment status**:
Whether the buyer has paid for an order: Unpaid or Paid. It records what happened and does not change when a Paid order is Cancelled.
_Avoid_: Paid flag, billing status

**Item subtotal**:
The sum of an order's item prices times quantities, excluding shipping.
_Avoid_: Subtotal (alone), gross, sales

**Platform fee**:
The marketplace's 5% of the Item subtotal, taken from the Seller's earnings and never added to what the Buyer pays.
_Avoid_: Commission, service fee, transaction fee

**Net earnings**:
What the Seller keeps from an order: Item subtotal minus Platform fee. Shipping is never part of it, and the Seller's own costs are not subtracted (that is Net profit).
_Avoid_: Profit, revenue, income

**Total sales**:
The sum of a Brand's Item subtotals over every Order except Cancelled, whether Paid or Unpaid. Shipping is never part of it.
_Avoid_: Revenue, gross sales, turnover

**Net profit**:
What one product leaves the Seller: its price minus the Platform fee, the product cost and the packaging cost. It is per item and subtracts the Seller's costs, while Net earnings is per order and does not.
_Avoid_: Net earnings (for an item), earnings, gain

**Margin %**:
The Net profit as a percentage of the price. It is unknown at a price of 0. On screen its label is "Margin", because the value carries the % sign.
_Avoid_: Markup, profit rate

**Shipping fee**:
The charge per order that passes through the Seller to the courier, fixed at checkout.
_Avoid_: Delivery fee, courier fee, postage

**Order total**:
What the Buyer pays for one order: Item subtotal plus Shipping fee.
_Avoid_: Total price, amount due

**Checkout total**:
The sum of the Order totals across every order one Checkout creates.
_Avoid_: Grand total, cart total

**Island group**:
One of Luzon, Visayas or Mindanao. Every region belongs to exactly one.
_Avoid_: Island, area, zone

**Shipping zone**:
How far an order travels, comparing the Brand region with the delivery province's region: Same region, Same island group or Different island group.
_Avoid_: Shipping area, distance band, rate tier

## Reviews

**Review**:
A Buyer's account of one exact product from one Completed order, with a Product rating, a Delivery rating and text. Once posted it never changes.
_Avoid_: Feedback, rating (for the whole thing), comment

**Product rating**:
A Review's 1–5 score for the product itself. Only this rating feeds a product's average.
_Avoid_: Stars, score, overall rating

**Delivery rating**:
A Review's separate 1–5 score for delivery and packaging, kept apart so it never drags the Product rating.
_Avoid_: Shipping rating, seller rating

**Latest review**:
A Buyer's most recently posted Review of a product. Only the latest review counts toward the product's average, so the average covers each Buyer once.
_Avoid_: Current review, active review

**Earlier review**:
Any of a Buyer's Reviews of a product other than their Latest review. It stays visible, labeled "Earlier review", but no longer counts toward the average.
_Avoid_: Old review, superseded review, outdated review

**Seller reply**:
The one public response a Seller may post under a Review.
_Avoid_: Response, comment, rebuttal

**Review quality check**:
The live checks a Review's ratings and text must pass before it can be submitted. It is a nudge against padded reviews, not a detector.
_Avoid_: Review filter, spam check, moderation

**Filler phrase**:
A whole phrase from the fixed list that says nothing about the product, such as "mabilis dumating" or "salamat po". The Review quality check strips these before counting what remains. A filler phrase is never a single word.
_Avoid_: Stop word, banned word, filler word

## Origin card

**Origin card**:
The fixed plain-text summary of a product's origin: Product code, Brand and its Brand status, Origin tag with where it was made, Brand region and a "Status as of" date.
_Avoid_: QR (for the text), certificate, label

## Flagged ambiguities

- "Hidden" was used both for the Seller's flag and for products out of the catalog because their Brand is not Approved. Resolved: **Hidden** means only the Seller's flag, and **Unlisted** is the umbrella term.
- "Verified" was used for a status, a badge and a purchase. Resolved: the status is **Approved**, "Verified Filipino-Owned" is only the badge label, and a Review's proof of purchase is its Completed order.
- "Suspension" covers both a Brand and a single product. Resolved: a Brand is **Suspended** (a Brand status) and a product is **Admin-suspended**. Neither one is **Hidden**.
- "Made in" was used both for the foreign-country field and for the column that also holds the PH-Made province. Resolved: **Made in** is the place of making, whether a province or a country.
- "Order" and "brand order" were used for the same thing. Resolved: an **Order** is always one Buyer and one Brand. **Checkout** is the event that creates several, and **Checkout total** is their sum.
