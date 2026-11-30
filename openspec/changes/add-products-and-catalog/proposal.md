# Proposal

## Why

Sellers can now get a Brand approved, but they have nothing to sell, and Buyers land on an empty BuyerMainForm. The marketplace's promise (find genuine local products, with honest origin and verified brands) only becomes visible once Approved brands can list products and Buyers can search and filter them. The cart, QR card, checkout and reviews (changes 4 to 6) all start from a product page, so products and the catalog come next (SRS Section 11, Day 1).

## What Changes

- **Seller's Products tab (FR-06, FR-10, US-01 criterion 2).** The Products tab on SellerMainForm replaces its placeholder. It lists the Brand's products with their Product code, price, stock and catalog state ("In catalog", "Hidden", "Not in catalog" or "Suspended by admin"). [Add Product] is enabled only while the Brand is Approved. Otherwise it is disabled with the US01-S4 note for the Brand status: "Waiting for verification", "Brand rejected — see the Brand tab" or "Brand suspended by admin — see the Brand tab". The insert is also guarded in SQL, so a Brand that isn't Approved can never add a product.
- **ProductEditForm (FR-10).** It adds or edits a product: name, category (Appendix A), price, stock, description, image, materials, and a required Origin tag with its Made in field. PH-Made shows a province dropdown (the 85 Appendix A entries). PH-Designed and Disclosed Import show a "Made in" country box that refuses the Philippines. Errors show beside each field (NFR-06). The image is copied into `Images/products` (NFR-12). A stock edit is guarded on the stock the form loaded, so it can't silently undo a sale made in the meantime.
- **Hide and unhide (FR-10, Section 5 "Product visibility").** The Seller hides or unhides a product from the tab. An Admin-suspended product shows "Suspended by admin", and the Seller can't change its visibility.
- **One listed-product definition (Section 5, ADR-0006).** `ProductRepository` owns the one SQL condition for a listed product: `IsHidden = 0 AND IsSuspended = 0 AND Brands.Status = 'Approved'`. The catalog, the brand page and the product page use it now, and the cart and Checkout reuse it in changes 4 and 5.
- **Catalog on BuyerMainForm (FR-12, FR-13, FR-14, US-03).**
  - A grid of ProductCards. Each shows the image, name, price, brand, the "✔ Verified Filipino-Owned" badge, the Origin tag, the rating ("4.5 ★ (12 buyers)" or "No reviews yet") and "Out of stock" at stock 0 (FR-11).
  - Search by product or brand name that updates with each keystroke.
  - Filters for category, "Brand from" (Brand region), the three Origin tags and a minimum and maximum price, in any combination, plus [Clear filters].
  - The "No products match these filters" empty state, the result count, and refreshes in under 1 second with 100 products (NFR-03). Newest products come first until sorting (FR-15) lands.
- **ProductDetailForm (FR-16, US03-S3).** It shows the product's facts, the brand link with its badge, the Origin line ("Origin: PH-Made — Benguet"), the stock line ("12 in stock" or "Out of stock") and the review list. The QR panel and [Add to cart] are left for change 4.
- **Review list and average (FR-16, FR-24 display, Section 5 "Reviews").** The product page lists every review newest first, with both ratings, the text, the date, "Earlier review" on a buyer's older reviews, and any "Reply from <brand name>". The average uses only each buyer's Latest review, on the cards and on the product page alike. Writing reviews and replies stays in change 6.
- **BrandStoryForm (FR-16, US03-S4).** It shows the logo, the brand name with its badge, "Based in <province>, <region name (code)>", the story and the brand's listed products as cards. Clicking a card shows that product on the same product page, so the window stack stays two deep.
- **New logic, data and UI classes:**
  - pure rule classes, unit tested: `ProductRules` (the Made-in check, the catalog state label and the listed test), `ProductChecks` (every ProductEditForm field check and its exact message), `ProductRatings` (the Latest-review average and the "Earlier review" labels), `CatalogFilter` (filter defaults, the price-range adjustment and the search pattern);
  - repositories, integration tested: `ProductRepository` and `ReviewRepository`;
  - a service, integration tested: `ProductService` (save with the image copy, and the guarded insert and update);
  - shared controls: `ProductCard`.
- **FR-11 in this change:** "Out of stock" at stock 0 on cards, the product page and the Seller's list. The stock movements themselves (drop at Checkout, return on Cancel) are built in change 5 by `CheckoutService` and `OrderStatusService`, as ADR-0006 assigns.

**Covers:** FR-06 (cannot list until Approved, US-01 criterion 2), FR-08 (the badge on cards, the product page and the brand page), FR-10, FR-11 (Out of stock display), FR-12, FR-13, FR-14, FR-16, and the display half of FR-24 (the latest-review average). Also NFR-03, NFR-04 (parameterized SQL), NFR-06 and NFR-08 on the new forms, NFR-09 (calm catalog) and NFR-12 for product images. User stories US-01 criterion 2 and US-03 (all three criteria), flows `docs/flows/US-03-find-genuine-local-products.md` and `docs/flows/US-01-verify-my-brand.md` (US01-S4, US01-X1).

**Left for later:**

- [Add to cart], `numQty` and US03-P2 and US03-X1 (FR-17), and the QR panel (FR-32): change 4 `add-qr-and-cart`.
- The stock drop at Checkout and the return on Cancel (FR-11): change 5 `add-checkout-and-orders`.
- Writing reviews, the Seller's replies and the Reviews tab (FR-23 to FR-27): change 6 `add-reviews`.
- Saving a product's QR as a PNG (FR-33): change 7. Sorting (FR-15), [Report…] (FR-28) and the Admin suspending a product (FR-29): change 8. Until then, Admin-suspended products come only from the seed.

## Capabilities

### New Capabilities

- `product-management`: the Seller's Products tab and ProductEditForm. Adding and editing a product with its required Origin tag and Made in place, hiding and unhiding, the Admin-suspended lock, and the rule that only an Approved Brand can add products (FR-06, FR-10, SRS Section 5 "Origin tags" and "Product visibility").
- `product-catalog`: what a Buyer can find and open. The listed-product rule, ProductCard, search, filters and the empty state on BuyerMainForm, the product page's facts and the brand story page (FR-08 on these screens, FR-11 display, FR-12 to FR-14, FR-16, NFR-03).
- `product-reviews`: how a product's reviews are shown and averaged. The average over each buyer's Latest review with its buyer count, and the newest-first list with "Earlier review" and Seller replies (FR-16, FR-24, SRS Section 5 "Reviews"). Change 6 adds writing reviews and replies to this capability.

### Modified Capabilities

None. `brand-verification`'s badge rule (shown exactly when Approved) is reused as it is. `image-storage` already has the products subfolder, and `fixed-values` already has the categories and Origin tags.

## Impact

- **New code in `TatakPinoy`:**
  - in `Rules/`: `ProductRules`, `ProductChecks` (with `ProductField`, `ProductInput` and `ProductDraft`), `ProductRatings` and `CatalogFilter`;
  - in `Data/`: `ProductRepository`, `ReviewRepository` and `ProductService`;
  - in `Forms/`: `ProductCard`, `ProductsTab` (a UserControl on SellerMainForm), `ProductEditForm`, `ProductDetailForm` and `BrandStoryForm`, and the catalog on `BuyerMainForm`, which replaces its placeholder.
- **Changed:** `SellerMainForm` hosts `ProductsTab` in place of the placeholder label. `BuyerMainForm` gets the search box, filter panel, result count, status line and card grid. `FieldLimits` gains the product limits, `DisplayFormat` the stock, count and region texts, and `BrandRepository` a `FindById`.
- **Tests:**
  - unit tests: `Tests/Rules/ProductRulesTests`, `ProductChecksTests`, `ProductRatingsTests` and `CatalogFilterTests`, with `FieldLimitsTests` and `DisplayFormatTests` extended;
  - integration tests against `TatakPinoy_Test`: `Tests/Data/ProductRepositoryTests` (including a 100-product refresh timing), `ReviewRepositoryTests` and `ProductServiceTests`.
- **Docs:** ADR-0006 records the listed-product decision (a shared SQL condition in `ProductRepository`, not a view) and the new classes, with a dated note. `docs/flows/README.md` gains the ProductEditForm click budget (Products tab → [Add Product]: 2 clicks), and the US-03 flow's build note records the decision.
- **Database:** no schema change.
- **No new packages.**
