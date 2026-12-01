# Proposal

## Why

Buyers can now find genuine local products, but they can't prove a product's origin or buy anything. The QR origin card is the app's emerging-tech element and its main promise: any phone camera can read where a product was made, with no app or internet, and anyone can check the current status on the login form. The cart is the first half of buying, and change 5's Checkout reads it. Both start from the product page change 3 built (SRS Section 11, Day 2).

## What Changes

- **QR panel on the product page (FR-32, US-06 criterion 1, US06-P1 and S1).** Under the product image, ProductDetailForm draws a QR that holds the origin card text in the fixed Section 5 format, with "Status as of" set to today. Under it are the Product code in large monospace, the caption "Scan with any phone camera to see where this product was made." and a [Show card text] link that shows the same seven lines in a label. If QRCoder fails, the panel shows "QR unavailable", and [Show card text] still works. The QR uses ADR-0007's settings: plain UTF-8 with no ECI header and no byte-order mark, at ECC level M.
- **"Check a product code" on LoginForm (FR-34, US-06 criterion 2, US06-S2 to O2).** A separate group on LoginForm takes a code and needs no login. [Check], or Enter in the box, looks the code up with only trimming applied. It ignores the listed-product filter, so a Hidden product or one from a Suspended brand still has a card, showing its brand's real status. A found code opens the "Origin card" dialog with today's status. An unknown code shows "No product has the code TP-000999.". An empty box shows "Enter a product code, for example TP-000123." beside it.
- **Add to cart on the product page (FR-17, US03-S3, P2 and X1).** `numQty` and [Add to cart] sit on the product page. The quantity is capped at the stock minus what this Buyer already has in the cart. When nothing is left to add, [Add to cart] is disabled with "All 12 are already in your cart", and at stock 0 with "Out of stock". A successful add shows "Added 2 × Inabel Throw to your cart." and updates the header count. Adding to a product already in the cart raises that row's quantity, and the database caps it at the stock.
- **[Cart (n)] in the Buyer header (ui-guidelines Section 7.1).** It shows the total quantity in the cart, with the AccessibleName "Cart, n items", and updates whenever the cart changes. [My Orders] comes in change 5 with MyOrdersForm.
- **CartForm (FR-17, US04-D1 to S4, P1).** The cart lists lines grouped by brand: Product · Brand · Unit price · Quantity (editable) · Line total. It also has [Remove], "Items: ₱2,480.00", "Shipping: calculated at checkout" and [Continue shopping]. A quantity edit is checked at once. Above stock it is refused with "Only 3 left of Piña Barong.". 0 or blank is refused with "Quantity must be at least 1. Use Remove to take it out.". Otherwise it is saved, and the line total and items total update live. An empty cart shows "Your cart is empty." with [Browse products].
- **Blocked lines in the cart (Section 5 "Product visibility", US04-S4).** A line whose product is Unlisted shows "Unavailable", greyed and not editable. A line whose quantity is now above the stock shows "Only 3 left" or "Out of stock" in red. A red note names them: "Remove unavailable items to check out: Inabel Throw, Abaca Tote." or "Lower the quantity of: Piña Barong (only 3 left).". [Checkout], and the rule that disables it while a line is blocked, come in change 5 with CheckoutForm. Change 4 builds no dead button.
- **New logic and data classes:**
  - pure rule classes, unit tested: `OriginCardFormatter`, the ADR-0006 card text and not-found message; `OriginCardQr`, the QR PNG with ADR-0007's settings, which change 7 reuses for FR-33; `CartRules`, the add cap, the quantity check and its messages, each line's state, the items total and the blocked note;
  - a repository, integration tested: `CartItemRepository`, for the Buyer's lines with the listed flag and current stock, add with the stock cap, set quantity guarded on stock, remove, and the count;
  - `ProductRepository.FindOriginCard(code)`, which looks a code up without the listed-product filter.

**Covers:** FR-17, FR-32 and FR-34. It also covers the cart side of Section 5 "Product visibility" (Unavailable lines), NFR-04 (parameterized SQL), NFR-06, NFR-08 and NFR-09 on the new screens, and US-06 (both criteria). From US-04 it covers criterion 3, a quantity above stock. Flows: `docs/flows/US-06-check-a-products-origin.md` (all steps), `docs/flows/US-04-check-out.md` US04-E1 to US04-P1, and `docs/flows/US-03-find-genuine-local-products.md` US03-P2 and US03-X1.

**Left for later:**

- [Checkout], CheckoutForm, `CheckoutQuote`, `CheckoutService` and the US-04 criteria other than 3 (FR-18, FR-19, NFR-07), plus [My Orders] and MyOrdersForm (FR-21, FR-22): change 5 `add-checkout-and-orders`. The stock drop at Checkout (FR-11) also lands in change 5.
- Saving the QR as a PNG for packaging (FR-33, Should): change 7 `add-seller-tools`, reusing `OriginCardQr`.
- Reporting a false origin from the product page (FR-28, Should): change 8.
- The open question in the US-06 flow stays open. An Admin-suspended product whose brand is still Approved gets a card that reads "Verified Filipino-Owned", because the fixed Section 5 format has no product-status line. This change keeps the SRS format.

## Capabilities

### New Capabilities

- `origin-card`: the origin card text in the fixed Section 5 format, the QR that carries it on the product page, and the "Check a product code" lookup on LoginForm with its not-found and empty-box outcomes (FR-32, FR-34, US-06).
- `shopping-cart`: a Buyer's cart. Add to cart from the product page with the stock cap, the header count, CartForm's quantity edits, removal and live totals, and Unavailable or over-stock lines with the note that names them (FR-17, Section 5 "Product visibility" for cart lines, US-04 criterion 3).

### Modified Capabilities

None. `product-catalog` keeps its product page requirements as they are. The QR panel and [Add to cart] are additions owned by `origin-card` and `shopping-cart`. `database-schema` is unchanged: the `CartItems` table already has the needed columns and its `Quantity >= 1` CHECK.

## Impact

- **New code in `TatakPinoy`:**
  - in `Rules/`: `OriginCardFormatter` and `OriginCardFacts`, `OriginCardQr`, and `CartRules` with `CartLine` and its result records;
  - in `Data/`: `CartItemRepository`;
  - in `Forms/`: `CartForm` and `OriginCardDialog`.
- **Changed:**
  - `ProductDetailForm` gains the QR panel, `numQty`, [Add to cart] and a status line. It now takes the Buyer.
  - `BuyerMainForm` gains [Cart (n)] in the header.
  - `MainForm` gains a way for a main form to add header buttons beside [Log out].
  - `LoginForm` gains the "Check a product code" group.
  - `ProductRepository` gains `FindOriginCard`, and `ProductPage` gains the Brand region.
  - `InputChecks` gains the cart and origin card messages.
- **Package:** `QRCoder` 1.9.0 is added to `TatakPinoy`, the same version the seed generator already uses for the Day 1 scan test.
- **Tests:**
  - unit tests: `Tests/Rules/OriginCardFormatterTests`, `OriginCardQrTests` and `CartRulesTests`;
  - integration tests against `TatakPinoy_Test`: `Tests/Data/CartItemRepositoryTests`, with `ProductRepositoryTests` extended for `FindOriginCard`.
- **Docs:**
  - ADR-0006 gets a dated note on `CartRules`, `OriginCardQr` and the fields `CartLine` gains for the cart (`CartItemId`, `Stock`), plus the build-order rows;
  - ADR-0007's iPhone scan stays an open item for the manual checklist;
  - the US-04 flow gets a note that [Checkout] lands in change 5.
- **Database:** no schema change.
