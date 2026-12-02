# US-03 · Find genuine local products

**Goal:** "Find products made in the Philippines by brands from a region I care about."
**User & context:** A signed-in Buyer browsing BuyerMainForm on the demo laptop, with about 60–100 listed products (NFR-03, NFR-11).
**Entry points:** US03-E1 the Buyer logs in, or comes back to BuyerMainForm from another form.
**Success end state:** The Buyer has found a product and added it to the cart (US03-X1).
**Other end states:** No product matches (US03-S2), and the Buyer changes or clears the filters. The Buyer only reads the product page or the brand story and leaves.
**Out of scope:** The sort box (FR-15), in the `product-catalog` spec. Rebrand reports (FR-28), in the `rebrand-reports` spec. The cart and Checkout, in [US-04](US-04-check-out.md). The origin card, in [US-06](US-06-check-a-products-origin.md). The review list on the product page is filled by [US-05](US-05-leave-an-honest-review.md).
**SRS:** FR-08, FR-11, FR-12, FR-13, FR-14, FR-16; Section 5 "Product visibility" and "Reviews"; US-03; Section 8 BuyerMainForm, ProductDetailForm, BrandStoryForm.
**Assumptions:**
- The grid shows the newest products first until the Buyer picks another sort (FR-15).
- With no Origin tag box ticked, every Origin tag shows. Ticking boxes keeps any of the ticked tags (OR). The filter groups combine with AND.
- The price range defaults to ₱0 to ₱100,000. If the minimum is raised above the maximum, the maximum moves up to match (and the other way round), so the range can never be invalid.
- A product with no reviews shows "No reviews yet" where the rating would be.

## Flow diagram

```mermaid
flowchart TD
    US03E1(["US03-E1 · Buyer opens the catalog"])
    US03P1[["US03-P1 · ApplyFilters"]]
    US03D1{"US03-D1 · Any matches?"}
    US03S1["US03-S1 · Catalog grid"]
    US03S2["US03-S2 · No products match"]
    US03S3["US03-S3 · ProductDetailForm"]
    US03S4["US03-S4 · BrandStoryForm"]
    US03P2[["US03-P2 · Add to cart"]]
    US03C1(("US03-C1 · Origin card, US-06"))
    US03X1(["US03-X1 · Item in cart"])

    US03E1 --> US03P1
    US03P1 --> US03D1
    US03D1 -->|"Yes"| US03S1
    US03D1 -->|"No"| US03S2
    US03S1 -->|"Type, tick or pick a filter"| US03P1
    US03S1 -->|"Clear filters"| US03P1
    US03S2 -->|"Change a filter"| US03P1
    US03S2 -->|"Clear filters"| US03P1
    US03S1 -->|"Click a product card"| US03S3
    US03S3 -->|"Click the brand link"| US03S4
    US03S4 -->|"Click a product card"| US03S3
    US03S4 -->|"Close"| US03S3
    US03S3 -->|"Close"| US03S1
    US03S3 -->|"Show origin card"| US03C1
    US03S3 -->|"Add to cart"| US03P2
    US03P2 -.-> US03X1

    classDef terminal fill:#e6eef8,stroke:#35608f,color:#111
    classDef system fill:#f1f1f1,stroke:#777,color:#111
    classDef error fill:#fdecea,stroke:#b3261e,color:#111
    classDef overlay stroke-dasharray:5 4
    class US03E1,US03X1 terminal
    class US03P1,US03P2,US03C1 system
    class US03S2 error
```

## Click budget (NFR-08)

| Screen | Path from BuyerMainForm | Clicks |
| --- | --- | --- |
| Filtered grid (US03-S1, S2) | Typing and ticking on the main form itself | 0 |
| ProductDetailForm (US03-S3) | Product card | 1 |
| BrandStoryForm (US03-S4) | Product card → brand link | 2 |
| Item in cart (US03-X1) | Product card → [Add to cart] | 2 |

## Steps

### US03-E1 · Buyer opens the catalog — Entry
- **Purpose:** LoginForm opens BuyerMainForm for the Buyer role (FR-02). Its `Load` runs US03-P1 with every filter at its default.
- **Actions:** → US03-P1

### US03-P1 · ApplyFilters — System
- **Does:** One `ApplyFilters()` reads every filter control and runs one parameterized `ProductRepository` query (NFR-04). The query starts from the shared listed-product definition (`IsHidden = 0 AND IsSuspended = 0 AND Brands.Status = 'Approved'`, ADR-0006), so an Unlisted product can never appear, even in search. It also returns each product's average Product rating over each buyer's Latest review, with the buyer count.
- **Triggers:** `txtSearch.TextChanged`, `cboCategory.SelectedIndexChanged`, `cboRegion.SelectedIndexChanged`, `chkPhMade`, `chkPhDesigned` and `chkImport.CheckedChanged`, and `numMinPrice` and `numMaxPrice.ValueChanged` (Section 8).
- **Feedback:** The grid refreshes in under 1 second with 100 products (NFR-03), with no debounce or spinner. The result count updates with it.
- **On failure:** If SQL fails, the grid keeps its last results and a red line above it says "Couldn't refresh the catalog. Try again."
- **Outcomes:** → US03-D1

### US03-D1 · Any matches? — Decision (system)
- **Checks:** The query returned at least one row.
- **Outcomes:** `Yes` → US03-S1 · `No` → US03-S2

### US03-S1 · Catalog grid — Screen
- **Purpose:** Narrow the catalog to genuine local products (FR-12–14).
- **Screen sketch:**
  1. Header: "Tatak Pinoy", the Buyer's name, [Cart (n)], [My Orders], [Log out]
  2. Search: `txtSearch` with the placeholder "Search products or brands". It has focus on load.
  3. Filter panel (left):
     - Category `cboCategory`: "All categories", then the 5 Appendix A categories;
     - "Brand from" `cboRegion`: "Any region", then the 18 regions in Appendix A order, written "Name (Code)", for example "Cordillera Administrative Region (CAR)";
     - "Origin": ☐ PH-Made ☐ PH-Designed ☐ Disclosed Import;
     - "Price": `numMinPrice` – `numMaxPrice` in ₱;
     - [Clear filters] → US03-P1.
  4. Result count: "24 products"
  5. Grid of ProductCard controls. Each card shows the image, name, price "₱1,250.00", brand name with the "Verified Filipino-Owned" badge, the Origin tag, and the rating "4.5 ★ (12 buyers)" or "No reviews yet". An Out of stock product also shows "Out of stock".
- **Actions:** `Type, tick or pick a filter` → US03-P1 · `Clear filters` → US03-P1 · `Click a product card` → US03-S3
- **Notes:** The header's [Cart (n)] starts [US-04](US-04-check-out.md) (US04-E1) and [My Orders] starts [US-05](US-05-leave-an-honest-review.md) (US05-E1). They're outside this flow.
- **Rules:**
  - Search matches the product name or the brand name, contains, ignoring case, after trimming (FR-13).
  - "Brand from" filters on the Brand region, not on where the product was made (SRS v1.4 defaults).
  - Every card's brand is Approved, so every card shows the badge (Section 5).

### US03-S2 · No products match — Screen state of US03-S1
- **Screen sketch:** US03-S1 with the grid replaced by the centred text "No products match these filters" (US-03 criterion 3) and a **[Clear filters]** button under it. The filters keep their values so the Buyer can loosen one.
- **Actions:** `Change a filter` → US03-P1 · `Clear filters` → US03-P1, which resets every control to its default

### US03-S3 · ProductDetailForm — Screen
- **Purpose:** Decide whether this is the genuine local product the Buyer wants (FR-16).
- **Screen sketch:**
  1. Title bar: the product name, [Close]
  2. Left: the product image. Under it, the Product code "TP-000123" and the [Show origin card] link ([US-06](US-06-check-a-products-origin.md)).
  3. Right, top to bottom:
     - name, price, category;
     - `lnkBrand` (the brand name) with the "Verified Filipino-Owned" badge → US03-S4;
     - "Origin: PH-Made — Benguet", or "Origin: PH-Designed — Made in Vietnam";
     - materials and description;
     - stock line, "12 in stock" or "Out of stock";
     - `numQty` and **[Add to cart]** → US03-P2.
  4. Reviews: the average "4.5 ★ (12 buyers)", then every Review newest first, with an "Earlier review" label on a buyer's older ones and any Seller reply under its review.
- **Actions:** `Click the brand link` → US03-S4 · `Add to cart` → US03-P2 · `Show origin card` → US03-C1 · `Close` → US03-S1, with the filters and scroll position kept
- **Rules:**
  - `numQty` runs from 1 to the stock minus the quantity already in this Buyer's cart (`numQty.ValueChanged` caps it, FR-17). When that is 0, [Add to cart] is disabled with "All 12 are already in your cart".
  - Out of stock (stock 0): [Add to cart] and `numQty` are disabled and the stock line reads "Out of stock" (FR-11).

### US03-S4 · BrandStoryForm — Screen
- **Purpose:** Learn who is behind the brand and see everything it sells (FR-16).
- **Screen sketch:**
  1. Title bar: the brand name, [Close]
  2. Logo, brand name with the badge, "Based in Benguet, Cordillera Administrative Region (CAR)"
  3. The story
  4. Grid of the brand's listed products, using ProductCard. If it has none: "This brand has no products in the catalog right now."
- **Actions:** `Click a product card` → US03-S3 · `Close` → US03-S3

### US03-P2 · Add to cart — System
- **Does:** `CartItemRepository` inserts the CartItems row, or adds to the existing row for the same Buyer and product. The quantity is capped at the stock, as a backstop to `numQty`'s cap.
- **Feedback:** A status line on US03-S3: "Added 2 × Inabel Throw to your cart." The header count changes to [Cart (n)].
- **On failure:** If SQL fails: "Couldn't add to your cart. Try again." Nothing is added.
- **Outcomes:** → US03-X1

### US03-C1 · Origin card (US-06) — Connector
- **Links to:** [US-06](US-06-check-a-products-origin.md) US06-S1, the origin card on this product page.

### US03-X1 · Item in cart — End (success)
- The item is in the cart and ProductDetailForm stays open. The Buyer continues shopping or opens [Cart (n)] ([US-04](US-04-check-out.md) US04-E1).

## Edge cases & error paths

| ID / situation | What happens | Goes to |
| --- | --- | --- |
| US03-P1 · Search for a Hidden, Admin-suspended or non-Approved brand's product | Never returned, because the query starts from the listed-product definition | US03-S2 if nothing else matches |
| US03-P1 · Search text with leading or trailing spaces | Trimmed before matching | US03-D1 |
| US03-S1 · Minimum price raised above the maximum | The maximum moves up to the same value, so the range stays valid | US03-P1 |
| US03-S1 · Every Origin box unticked again | All three tags show | US03-P1 |
| US03-S3 · Product is Out of stock | [Add to cart] disabled, "Out of stock" shown. The product still appears in the catalog (FR-11). | US03-S3 |
| US03-S3 · The cart already holds all the stock | [Add to cart] disabled, "All N are already in your cart" | US03-S3 |
| US03-S4 · The brand has no listed products | "This brand has no products in the catalog right now." | US03-S4 |
| US03-P1 / P2 · SQL error | Red message line, last results or cart kept | US03-S1 / S3 |

## Acceptance scenarios

- **US03-S1→P1→S1 · PH-Made from CAR (US-03 criterion 1)**
  Given the Buyer is on the catalog
  When they tick "PH-Made" and pick "Cordillera Administrative Region (CAR)" under "Brand from"
  Then only PH-Made products from Approved brands based in CAR show, and each card shows the "Verified Filipino-Owned" badge
- **US03-S1→P1 · Search as you type (US-03 criterion 2)**
  Given the Buyer is on the catalog
  When they type "habi" one letter at a time
  Then the grid and the result count update after each keystroke, in under 1 second
- **US03-D1→S2 · No matches (US-03 criterion 3)**
  Given the Buyer has filters that no product meets (for example "Disclosed Import" and "Brand from" "Caraga (XIII)")
  When the grid refreshes
  Then it shows "No products match these filters" with [Clear filters], and clicking it brings the full catalog back
- **US03-P1 · Unlisted products stay out**
  Given a product is Hidden, Admin-suspended or from a Suspended brand
  When the Buyer searches for its exact name
  Then it doesn't appear
- **US03-S1→S3→S4 · Brand story**
  Given the Buyer opens a product's detail
  When they click the brand link
  Then BrandStoryForm shows the brand's story, region and badge, and every listed product of that brand
- **US03-S3 · Out of stock**
  Given a listed product with stock 0
  When the Buyer opens it
  Then it shows "Out of stock" and [Add to cart] is disabled
- **US03-S3→P2→X1 · Add to cart**
  Given a product with 12 in stock and none in the cart
  When the Buyer sets the quantity to 2 and clicks [Add to cart]
  Then "Added 2 × <name> to your cart." shows and the header reads [Cart (2)], or the count plus 2

## Build notes

- `ProductRepository` owns the listed-product definition as one shared SQL condition, `ProductRepository.ListedCondition`, not a view (change 3, ADR-0006). The catalog, BrandStoryForm, the product page, the cart and Checkout all use it.
- The card ratings come from `ProductRatings.ByProduct`, loaded once when BuyerMainForm opens, so the per-keystroke query in US03-P1 needs no rating join (change 3 design).
- The rating comes from the Latest review per buyer (Section 5). See US05-X1.

## Open questions

- None left open.
