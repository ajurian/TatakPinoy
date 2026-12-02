# User flows

One wireflow per SRS Section 7 user story. Each file has a Mermaid diagram and a step-by-step spec. Both use the same step IDs, and those IDs are the manual test steps in each OpenSpec change's checklist.

| Story | File | Role | Built in change |
| --- | --- | --- | --- |
| US-01 Verify my brand | [US-01-verify-my-brand.md](US-01-verify-my-brand.md) | Seller | 2 `add-accounts-and-verification` (the Products tab note lands in 3) |
| US-02 Approve a brand | [US-02-approve-a-brand.md](US-02-approve-a-brand.md) | Admin | 2 `add-accounts-and-verification` |
| US-03 Find genuine local products | [US-03-find-genuine-local-products.md](US-03-find-genuine-local-products.md) | Buyer | 3 `add-products-and-catalog`; Add to cart in 4 |
| US-04 Check out | [US-04-check-out.md](US-04-check-out.md) | Buyer | 4 `add-qr-and-cart` (cart), 5 `add-checkout-and-orders`, 8 `add-marketplace-extras` (zone fees) |
| US-05 Leave an honest review | [US-05-leave-an-honest-review.md](US-05-leave-an-honest-review.md) | Buyer, Seller | 5 (Confirm received), 6 `add-reviews` |
| US-06 Check a product's origin | [US-06-check-a-products-origin.md](US-06-check-a-products-origin.md) | Anyone | 4 `add-qr-and-cart`; the QR was removed in 10 `remove-qr` |

## Step IDs

- An ID is the story number plus a step: `US04-S5` is step S5 of the US-04 flow. IDs are unique across all six files.
- Step letters: `E` entry point, `S` screen or screen state, `O` overlay (dialog or message box), `D` system decision, `P` system process with no UI, `M` something outside the app, `C` link to another flow, `X` end state.
- Mermaid node IDs drop the hyphen (`US04S05`) because the parser needs letters and digits only. Labels and the spec use the hyphenated form.
- IDs are stable. When a step is removed, its ID is retired, never reused, and the others are not renumbered.

## Shared screen rules

These hold on every flow, so the individual specs don't repeat them:

- Every main form (BuyerMainForm, SellerMainForm, AdminMainForm) has **[Log out]** in the same top-right place (FR-04). It returns to LoginForm with the fields cleared.
- BuyerMainForm's header holds **[Cart (n)]** and **[My Orders]**, so both are 1 click from the catalog.
- Input errors appear beside the field in red text, and the form keeps everything entered (NFR-06). Message boxes are only for outcomes, never for field errors.
- Layout, colors, button order and the other look-and-feel rules are in [`docs/ui-guidelines.md`](../ui-guidelines.md).
- Glossary terms are used for screen text and code names: Brand status, Approved, Unlisted, Out of stock, Order, Checkout total, Review, Product rating, Delivery rating, Origin card.

## NFR-08: at most 3 clicks from the role's main form

Each flow lists its own click budget. This is the combined list. Typing, picking from a list and the final Submit or Place Order don't count, because they act on a screen that's already open.

| Role | Screen | Path | Clicks |
| --- | --- | --- | --- |
| Seller | BrandProfileForm | Brand tab (opens by default) → [Set up my brand] or [Edit brand] | 1 |
| Seller | Products tab | Products tab | 1 |
| Seller | ProductEditForm | Products tab → [Add Product] or [Edit product] | 2 |
| Seller | Orders tab, the selected order and its next-status button | Orders tab (top row selected) | 1 |
| Seller | Reviews tab, reply box | Reviews tab → review row → [Reply] | 3 |
| Seller | Dashboard tab, the Brand's sales and the margin calculator | Dashboard tab | 1 |
| Admin | Brand detail with proof and owner-ID images | Pending brands tab (opens by default) → brand row | 1 |
| Admin | Reports tab, the selected report and its decisions | Reports tab (first row selected) | 1 |
| Admin | [Reinstate …] for a Suspended brand | Reports tab → report row | 2 |
| Buyer | ProductDetailForm (with the Product code) | Product card | 1 |
| Buyer | Origin card on the product page | Product card → [Show origin card] | 2 |
| Buyer | BrandStoryForm | Product card → brand link | 2 |
| Buyer | Report dialog | Product card → [Report…] | 2 |
| Buyer | CartForm | [Cart (n)] | 1 |
| Buyer | CheckoutForm | [Cart (n)] → [Checkout] | 2 |
| Buyer | Simulated payment dialog | [Cart (n)] → [Checkout] → [Place Order] | 3 |
| Buyer | MyOrdersForm | [My Orders] | 1 |
| Buyer | ReviewForm | [My Orders] → order row → item's [Review] | 3 |
| Anyone | Origin card dialog | LoginForm → [Check] | 1 (no login) |

## Decisions taken while writing these flows (2026-11-29)

The SRS left these open. The developer decided them:

1. The simulated GCash or Card dialog comes **before** the order is saved. Cancel saves nothing (US-04).
2. After Checkout the buyer lands on **My Orders** with the new orders selected (US-04).
3. Unavailable items are blocked **in the cart**: Checkout is disabled and the items are named. `CheckoutService`'s `Blocked` result is a backstop (US-04).
4. Reviews start **per item** in My Orders: each item of a Completed order has its own [Review] button (US-05).
5. A Seller with no brand sees the Brand tab's empty state with **[Set up my brand]** (US-01).
6. Add Product's disabled note depends on the Brand status: Pending, Rejected or Suspended (US-01).
7. Editing a Verified field of an Approved brand asks for **confirmation** before it saves (US-01).
8. "Check a product code" shows its result in a **modal dialog** (US-06).
