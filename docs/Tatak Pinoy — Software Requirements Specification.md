# Tatak Pinoy — Software Requirements Specification

Nov 28, 2026 · @Adolf James Urian · v1.9, revised Dec 10, 2026 (see Section 15)

## 1. Overview

Tatak Pinoy is a C# Windows Forms desktop marketplace where shoppers buy only from brands that have proven they are Filipino-owned and say honestly where each product is made. It is the shared finals project for Event-Driven Programming and Application Development and Emerging Technologies (ADET).

**Problem.** Filipino shoppers want to support local brands but say they cannot tell real local makers from resellers of rebranded imports, and they distrust marketplace reviews. Small local brands are buried under cheap imports and high platform fees (see Section 2).

**Target users**

- Shoppers who want to buy from genuine Filipino brands, mainly fashion, beauty, footwear and crafts.
- Small Filipino-owned brands that want a place to sell where being local is visible and verified.
- One platform admin who verifies brands and handles reports.

**Scope in one line.** Verified seller onboarding, origin-tagged catalog with local filters, cart and simulated checkout, order tracking, trustworthy reviews, and an origin card per product.

**Constraints and assumptions**

- One developer working alone, who also handles data, testing, design and documentation.
- Two to three days to build.
- Runs on Windows and connects to a Microsoft SQL Server database managed in SQL Server Management Studio (SSMS), as the instructor requires; no internet services.
- The app is developed and demonstrated on the same laptop.
- Payments are simulated (COD, GCash, card); no real money moves.
- Seller ID checks are simulated with sample images; no real government IDs are collected.
- "Tatak Pinoy" is the app's name only. It is not linked to any government program.

## 2. Research basis

Every Must-have feature answers a complaint that came up repeatedly in Philippine Reddit threads from about 2023 to 2026. The research was done with Gemini and reviewed for strength of evidence.

| Finding | Threads | Feature it drives |
| --- | --- | --- |
| "Local" brands caught reselling Alibaba or Shopee items at 3–4x markup | 11 | Verified Filipino-Owned badge; origin tag; rebrand reports |
| Fake, coin-farmed and seller-pressured reviews | 10 | Verified-purchase reviews with a quality check; sellers cannot delete |
| Hard to find good local shops; buyers build their own lists | 7 | Catalog filters by region, origin tag and category; brand story pages |
| Buyers want sellers to disclose import sourcing | 4 | Required origin tag, including "Disclosed Import" |
| Requests for product-only reviews, separate from delivery | 6 | Split rating: Product vs. Delivery |
| Sellers report total platform deductions of about 20–25% | 9 | Flat, visible platform fee; seller margin calculator |

**Legal basis for seller checks.** The implementing rules of the [Internet Transactions Act (RA 11967)](https://insightplus.bakermckenzie.com/bm/consumer-goods-retail_1/philippines-implementing-rules-of-the-internet-transactions-act-issued) require e-marketplaces to collect each merchant's BIR Certificate of Registration, IDs and contact details. The app simulates these merchant checks: sellers give their DTI and BIR COR numbers, an ownership proof image and a sample owner-ID image, and their account holds their contact details. Real ID collection is out of scope (Section 10).

**Caveats**

- Reddit posts are self-selected opinions, not a survey.
- Buyer complaints come mostly from r/ShopeePH; local-brand evidence is mostly fashion and beauty, so seed data leans that way.
- Fee figures are sellers' own estimates, not official rates.
- Courier problems (COD scams, parcel theft) were common but cannot be solved by a single-PC app, so they are out of scope.

## 3. User roles

The app has three roles. One login form serves all three and opens a different main form per role.

| Role | Can do | Cannot do |
| --- | --- | --- |
| Buyer | Browse, search, filter, view brand stories, use cart, check out, track orders, review completed orders, report a suspected rebrand | Sell, approve brands, edit others' reviews |
| Seller | Register one brand, submit ownership proof, manage own products and stock, update own order statuses, reply to reviews, view sales and margin calculator | Sell before approval, delete or edit reviews, see buyer phone numbers, unhide a product the Admin suspended |
| Admin | Approve or reject brands, review rebrand reports, suspend or reinstate brands, suspend products, view platform summary | Place orders or post reviews |

The admin account is pre-seeded. Buyers and sellers sign up themselves. A seller account has exactly one brand; a second brand needs a second account.

## 4. Functional requirements

The app has 35 requirements: 27 Must, 6 Should, 2 Could. FR-33 is withdrawn. Build every Must before starting any Should.

| ID | Module | Requirement | Priority |
| --- | --- | --- | --- |
| FR-01 | Accounts | Sign up as Buyer or Seller with name, email, password and phone | Must |
| FR-02 | Accounts | Log in and open the main form for the user's role | Must |
| FR-03 | Accounts | Store passwords hashed, never as plain text | Must |
| FR-04 | Accounts | Log out from any main form | Must |
| FR-05 | Verification | Seller submits brand profile: brand name, owner name, province, story, an optional logo, DTI business name no., BIR COR no., proof image, owner-ID image (sample only). Region is filled from the province | Must |
| FR-06 | Verification | Brand stays Pending until Admin decides; seller cannot list products until Approved | Must |
| FR-07 | Verification | Admin views pending brands, opens the proof and owner-ID images, approves or rejects with a reason | Must |
| FR-08 | Verification | Approved brands show a "Verified Filipino-Owned" badge on product cards, the product detail page, the brand story page, the seller's Brand tab and the origin card. Carts and orders do not show it, since their brand may no longer be Approved | Must |
| FR-09 | Verification | Rejected seller sees the reason, edits the profile and resubmits. A Pending seller can also edit and resubmit. Editing a verified field of an Approved brand sends it back to Pending (Section 5) | Must |
| FR-10 | Products | Seller adds, edits and hides products: name, category, price, stock, description, image, materials, origin tag (required) with its province or "Made in" country | Must |
| FR-11 | Products | Stock drops when an order is placed and returns if cancelled; at 0 the product shows "Out of stock" | Must |
| FR-12 | Catalog | Product cards show image, name, price, brand, badge, origin tag and average product rating with its buyer count, for example "4.5 ★ (12 buyers)" (Section 5) | Must |
| FR-13 | Catalog | Search by product or brand name; results update as the user types | Must |
| FR-14 | Catalog | Filter by category, brand region ("Brand from"), origin tag (any of the three) and minimum and maximum price, in any combination | Must |
| FR-15 | Catalog | Sort by newest, price or rating | Should |
| FR-16 | Catalog | Product detail page with reviews; brand story page listing all the brand's products | Must |
| FR-17 | Cart | Add, change quantity and remove items; totals update live; quantity cannot exceed stock | Must |
| FR-18 | Checkout | Enter street address, pick the delivery province from a dropdown, and pick COD, GCash or Card; cart items from different brands become one order per brand; the cart empties when the order is placed | Must |
| FR-19 | Checkout | GCash and Card show a simulated confirmation dialog and mark the order Paid; COD stays Unpaid until Delivered | Must |
| FR-20 | Checkout | "Where your peso goes" panel shows the brand's 95% and the platform's 5% of the item subtotal, and the order's shipping fee that goes to the courier | Could |
| FR-21 | Orders | Buyer sees orders with status history; can cancel while the order is Placed | Must |
| FR-22 | Orders | Seller moves orders Placed → Packed → Shipped → Delivered; buyer confirms receipt to make it Completed | Must |
| FR-23 | Reviews | Buyer can review a product only after an order containing it is Completed, once per product per order | Must |
| FR-24 | Reviews | Each review has a Product rating and a Delivery rating (1–5); product averages use the Product rating of each buyer's latest review only (Section 5) | Must |
| FR-25 | Reviews | Live quality check while typing or rating; Submit stays disabled until every check passes (rules in Section 5) | Must |
| FR-26 | Reviews | Seller can post one public reply per review; no one can edit or delete a buyer's review in the app | Must |
| FR-27 | Reviews | Reviews belong to one exact product; no pooling of "similar product" reviews | Must |
| FR-28 | Reports | Buyer reports a suspected rebrand (a false origin tag or false Filipino ownership, Section 5) on a brand or product, with a note | Should |
| FR-29 | Reports | Admin dismisses a report or acts on it: suspend the product or suspend the brand. Admin can reinstate a Suspended brand with a reason | Should |
| FR-30 | Seller dashboard | Orders by status, total sales, and net earnings (item subtotal minus the 5% fee; shipping shown separately) | Should |
| FR-31 | Seller dashboard | Margin calculator: price, product cost and packaging cost give fee, net profit and margin %, updated live | Should |
| FR-32 | Origin card | Each product detail page shows the product code and, on request, the origin card text: product code, brand, verification status as of today, origin tag with province or country made in, and brand region (format in Section 5) | Must |
| FR-33 | Origin card | Withdrawn in v1.8 with the QR code. It read: Seller saves a product's QR as a PNG to print on packaging | Withdrawn |
| FR-34 | Origin card | A "Check a product code" box on the login form shows the current origin card for any entered code, with no login needed | Must |
| FR-35 | Admin | Platform summary: users, brands by status, total orders | Could |
| FR-36 | Checkout | Zone-based shipping: each brand order's shipping depends on the brand's region and the delivery province (rules in Section 5) and updates when the province changes. Each brand order names its zone beside the fee, e.g. "Shipping (Same region)". Without FR-36, shipping is the flat ₱60 | Should |

## 5. Business rules

These rules define the app's states and checks. Code and test cases should follow them exactly. Fixed lists (categories, regions, island groups, filler phrases) are in Appendix A.

**Origin tags (one required per product)**

Pick the tag by asking first where the product was physically made, then who designed it.

| Tag | Meaning | Extra field |
| --- | --- | --- |
| PH-Made | Made in the Philippines, by the brand or by any local partner or workshop | Province where made |
| PH-Designed | Designed by the brand, made outside the Philippines by a partner manufacturer | "Made in" country (cannot be the Philippines) |
| Disclosed Import | Not designed by the brand; bought finished from abroad and resold | "Made in" country (cannot be the Philippines) |

**Rebrand violations.** Disclosed Import products are allowed; the app promises honesty about origin, not that every product is made locally. A rebrand violation is a false origin tag (for example, an import tagged PH-Made or PH-Designed) or a brand that is not actually Filipino-owned. These are what buyers report under FR-28.

**Brand verification states**

Allowed values: Pending, Approved, Rejected, Suspended.

- New brands start as Pending.
- A Pending brand can be edited and resubmitted. It stays Pending, and `SubmittedAt` is updated.
- Admin sets Pending to Approved or Rejected. A rejection needs a reason.
- A Rejected brand that resubmits goes back to Pending.
- An Approved brand that edits a verified field (brand name, owner name, province, DTI no., BIR COR no., proof image or owner-ID image) goes back to Pending, and its products leave the catalog until it is approved again; existing orders and cart items are handled as for a Suspended brand (below). Story and logo edits do not change the status.
- Admin can set an Approved brand to Suspended after a report. Its products leave the catalog and its badge disappears. Existing orders continue normally: the seller can still fulfil them and the buyer can still cancel while Placed. Its items in buyers' carts show "Unavailable" and are blocked at checkout. The seller can still log in and sees the reason. While Suspended, the verified fields cannot be edited (story and logo still can), so only a reinstatement ends a suspension.
- Admin can reinstate a Suspended brand to Approved, with a reason.
- Only Approved brands can list products or appear in the catalog.
- The "Verified Filipino-Owned" badge shows exactly when the brand is Approved. There is no separate badge state.
- A seller has exactly one brand.

**Product visibility**

- `IsHidden` is set by the seller, and only the seller can change it.
- `IsSuspended` is set by the Admin (FR-29). The seller sees "Suspended by admin" and cannot change it.
- The catalog shows a product only when both flags are off and its brand is Approved. Any other product is unlisted: in a cart it shows "Unavailable" and blocks checkout, and orders already placed for it continue normally.

**Order rules**

Allowed values: Placed, Packed, Shipped, Delivered, Completed, Cancelled. No other status changes are allowed.

| From | To | Set by | Notes |
| --- | --- | --- | --- |
| (new) | Placed | Buyer | Checkout succeeds |
| Placed | Packed | Seller | |
| Packed | Shipped | Seller | |
| Shipped | Delivered | Seller | A COD order becomes Paid here |
| Delivered | Completed | Buyer | "Confirm received"; reviews open |
| Placed | Cancelled | Buyer | Stock is restored |

- The seller moves an order forward one step at a time, never backwards.
- GCash and Card orders are Paid at checkout. COD orders become Paid at Delivered.
- Cancelling never changes the payment status: a Paid order that is cancelled stays Paid. Refunds happen outside the app (Section 10).
- Every status change, including the first Placed, is saved with its date and time.

**Money**

- Shipping is charged once per brand order and passes through the seller to the courier. It is a flat ₱60 unless FR-36 is built, in which case it follows the zone table below.
- Platform fee = 5% of the item subtotal, rounded to 2 decimals with halves rounded away from zero (C# `MidpointRounding.AwayFromZero`, which matches SQL `ROUND`).
- Order total (what the buyer pays) = item subtotal + shipping.
- Seller net earnings = item subtotal − platform fee. Shipping is shown separately and is not counted as earnings.
- The platform fee is taken from the seller's earnings, never added to the buyer's total.

**Shipping zones (FR-36)**

The zone compares the brand's region (`Brands.Region`) with the region of the delivery province (`Orders.ShipProvince`, mapped through the province-to-region list in Appendix A). Each region belongs to one island group (Appendix A).

| Zone | When | Shipping per brand order |
| --- | --- | --- |
| Same region | Brand region = delivery region | ₱60 |
| Same island group | Different regions in the same island group | ₱90 |
| Different island group | Brand and delivery are in different island groups | ₱130 |

- The amounts are the app's own placeholder rates, not any courier's real prices. They are kept as constants in one class so they can be changed in one place.
- Item weight and parcel size do not affect shipping (Section 10).
- The cart shows "Shipping: calculated at checkout". At checkout, each brand order's shipping and the grand total update as soon as a province is picked; Place Order stays disabled until one is picked.
- The fee is computed once at checkout and saved in `Orders.ShippingFee`. Later changes to the rates or to a brand's province never change a past order.
- Example: a cart with items from a Benguet brand (CAR, Luzon) and a Davao del Sur brand (XI, Mindanao), delivered to Benguet, gets ₱60 for the first order and ₱130 for the second.

**Placing an order (one transaction)**

1. Items that are hidden, suspended or from a brand that is not Approved block checkout, with the item named.
2. For each item, reduce stock only if enough remains: `UPDATE Products SET Stock = Stock - @qty WHERE ProductId = @id AND Stock >= @qty`. If no row changes, roll back and tell the buyer which item is short and how many are left.
3. Insert one Orders row per brand (with ShipProvince and its ShippingFee per the Money rules), its OrderItems (UnitPrice = the current price), and its first OrderStatusHistory row (Placed).
4. Delete the buyer's CartItems.
5. Commit. On any error, roll back and nothing is saved.

**Reviews**

- A buyer can review a product only after an order containing it is Completed, once per product per order. A buyer who orders the same product again can review it again.
- A posted review never changes. Older reviews stay visible.
- A product's average uses only the Product rating of each buyer's latest review of that product, meaning the one posted most recently (by `CreatedAt`), whichever order it came from. Cards show it with the number of buyers it covers, for example "4.5 ★ (12 buyers)".
- The product page lists every review, newest first. A buyer's older reviews of the same product are labeled "Earlier review".

**Review quality check (FR-25)**

The check is a nudge against padded reviews, not a full detector. The trust promise rests on verified purchase, one review per product, no seller deletion and the separate Delivery rating; this check blocks the most common padding on top of those.

The checks run in this order. The hint label shows the first check that fails:

| # | Check | Hint when it fails |
| --- | --- | --- |
| 1 | Product rating and Delivery rating (1–5) are both chosen | "Rate both the product and the delivery." |
| 2 | Text is at least 40 characters after trimming spaces | "Write at least 40 characters (N more)." |
| 3 | No letter repeats 5 or more times in a row, ignoring capital letters ("sobrang gandaaaaa", "GandaAaAa"). Digits and punctuation do not count, so "₱100000" and "....." are allowed | "Avoid stretched words like 'gandaaaaa'." |
| 4 | Filler check: remove every phrase in the filler list (Appendix A), ignoring capital letters and punctuation. At least 20 letters or digits of other text must remain; spaces and punctuation do not count | "Tell others about the fit, material or quality." |

- The filler list holds whole phrases only, never single words. "Maayos packaging" is removed; "maayos ang tahi" (the stitching is neat) is not.
- The check re-runs whenever the text or either rating changes.
- Submit is enabled only when every check passes.

**Origin card format (FR-32, FR-34)**

The origin card is plain text in this fixed format:

```
TATAK PINOY ORIGIN CARD
Code: TP-000123
Brand: Habi Co. — Verified Filipino-Owned
Origin: PH-Made — Benguet
Brand region: CAR
Status as of: 2026-12-03
```

- For PH-Designed and Disclosed Import, the origin line reads, for example, "Origin: PH-Designed — Made in Vietnam".
- "Status as of" is the date the card is shown.
- The Brand line shows the brand's status: "Verified Filipino-Owned" when Approved, otherwise "Pending verification", "Rejected" or "Suspended", for example "Brand: Habi Co. — Suspended".
- The "Check a product code" box shows the same card with today's status. An unknown code shows "No product has the code TP-000999." with the entered code.
- The product code is "TP-" followed by the product ID padded to 6 digits, computed by the database (Section 9).

## 6. Non-functional requirements

| ID | Area | Requirement |
| --- | --- | --- |
| NFR-01 | Platform | C# Windows Forms on .NET 10 (the current long-term-support release), runs on Windows 10 or 11 |
| NFR-02 | Data | Microsoft SQL Server (Express edition is enough), managed in SSMS. One create-and-seed SQL script builds the database. A small C# seed generator writes that script from the CSV content files in `seed/`, using the app's own password hashing so seeded accounts can log in. All seeded accounts share one demo password, listed in the README. The app connects through Microsoft.Data.SqlClient with the connection string kept in one config file (a local Express install usually needs `TrustServerCertificate=True`) |
| NFR-03 | Performance | Catalog search and filters refresh in under 1 second with 100 products |
| NFR-04 | Security | Passwords hashed with PBKDF2 (`Rfc2898DeriveBytes.Pbkdf2`, SHA-256, 600,000 iterations) into a 32-byte hash with a random 16-byte per-user salt; SQL uses parameters, never string-joined input |
| NFR-05 | Privacy | Sellers see buyer name and address only; buyer phone numbers and emails stay hidden from sellers. Owner-ID images are samples only and visible only to the Admin |
| NFR-06 | Validation | Every form checks required fields, number ranges and email format before saving, and shows the error beside the field |
| NFR-07 | Reliability | Placing an order (stock, orders, items, first status-history row, emptying the cart) saves in one transaction, as in Section 5; on error nothing is saved |
| NFR-08 | Usability | Consistent layout and colors on every form; no screen needs more than 3 clicks from the role's main form |
| NFR-09 | Usability | Calm storefront: no autoplay media, no pop-up promos |
| NFR-10 | Maintainability | Code split into Forms, Models and Data (repository) folders; one class per table |
| NFR-11 | Demo data | Seeded with 15–20 brands in every status (including Suspended), 60+ products, sample orders in every status (each with a delivery province and its shipping fee, covering all three zones), and sample reviews (each on a Completed order). The seed generator draws placeholder product images and logos, and owner-ID specimens marked "SAMPLE — NOT A REAL ID" |
| NFR-12 | Data | Uploaded and seeded images are PNG or JPG files, copied into the app's own Images folder and stored as relative paths |

## 7. Key user stories

These six stories cover the demo path. Each acceptance criterion is a test case on the manual checklist.

**US-01 Verify my brand (Seller).** As a brand owner, I want to prove my brand is Filipino-owned so buyers trust my products.

- Given I submit the brand form with all required fields, a proof image and a sample owner-ID image, then my brand shows as Pending.
- Given my brand is Pending, when I open Products, then Add Product is disabled with the note "Waiting for verification".
- Given Admin rejects my brand, then I see the reason and can resubmit.

**US-02 Approve a brand (Admin).** As the admin, I want to check ownership proof before a brand can sell.

- Given a Pending brand, when I click Approve, then its status is Approved and the badge appears on its products.
- Given I click Reject with an empty reason, then the app refuses and asks for a reason.

**US-03 Find genuine local products (Buyer).** As a shopper, I want to find products made in the Philippines by brands from a region I care about.

- Given I tick "PH-Made" and pick "Cordillera Administrative Region (CAR)" under "Brand from", then only PH-Made products from approved brands based in CAR show.
- Given I type in the search box, then results update with each keystroke.
- Given no product matches, then the grid shows "No products match these filters".

**US-04 Check out (Buyer).** As a shopper, I want to pay by COD or GCash and see my order.

- Given my cart has items from 2 brands, when I check out, then 2 orders are created, stock drops for each item and my cart is empty.
- Given I pick GCash, then a simulated confirmation appears and the orders show Paid.
- Given a quantity above stock, then the cart refuses it and shows the stock left.
- Given I have not picked a delivery province, then Place Order is disabled.
- (FR-36) Given my cart has items from a Benguet brand and a Davao del Sur brand, when I pick Benguet as the delivery province, then shipping shows Same region ₱60 for the first order and Different island group ₱130 for the second, and the total updates.

**US-05 Leave an honest review (Buyer).** As a shopper, I want my review to help others.

- Given my order is not Completed, then the Review button is hidden.
- Given I type only "mabilis dumating, maayos packaging, salamat rider!" (50 characters), then Submit stays disabled and the hint says "Tell others about the fit, material or quality."
- Given I post a review, then the seller can reply but has no edit or delete option.

**US-06 Check a product's origin (anyone).** As a shopper holding the product, I want to confirm where it came from.

- Given a product page, then the product code shows; clicking "Show origin card" shows the brand, verification status with its date, origin tag with where it was made, and the brand's region.
- Given I enter that product code in "Check a product code" on the login form, then the same origin card opens with the current status.

## 8. Forms and key events

The app has 13 forms and one calculator panel. This table shows where event-driven logic lives, so it doubles as the demo script for the Event-Driven Programming grade.

| Form | Purpose | Key events and what they do |
| --- | --- | --- |
| LoginForm | Log in, link to sign-up, check a product code | `btnLogin.Click` checks credentials and opens the role's main form; `txtPassword.KeyDown` (Enter) logs in; `btnCheckCode.Click` opens the current origin card for the entered code, no login needed |
| SignUpForm | Create Buyer or Seller account | `rdoSeller.CheckedChanged` shows the seller note; `txtEmail.Leave` validates format; `btnSignUp.Click` saves |
| BuyerMainForm | Catalog grid with filters | `txtSearch.TextChanged`, `cboCategory.SelectedIndexChanged`, `cboRegion.SelectedIndexChanged` ("Brand from"), `chkPhMade` / `chkPhDesigned` / `chkImport.CheckedChanged`, `numMinPrice` / `numMaxPrice.ValueChanged` all re-run one `ApplyFilters()`; product card `Click` opens detail |
| ProductDetailForm | Product info, reviews, origin card | `lnkShowCard.LinkClicked` shows or hides the origin card; `numQty.ValueChanged` caps at stock; `btnAddToCart.Click`; `lnkBrand.LinkClicked` opens the brand page; `btnReport.Click` |
| BrandStoryForm | Brand story and its products | `Load` fills story and product list; a brand with no logo shows no logo area |
| CartForm | Edit cart, see totals | `dgvCart.CellValueChanged` recalculates totals; `btnRemove.Click`; `btnCheckout.Click` |
| CheckoutForm | Address, delivery province, payment, place order | `cboProvince.SelectedIndexChanged` recalculates each brand order's shipping and its zone name and the grand total, and enables `btnPlaceOrder`; `rdoGCash.CheckedChanged` / `rdoCod.CheckedChanged` change the payment note; `btnPlaceOrder.Click` runs the order transaction (Section 5) and shows the payment dialog |
| MyOrdersForm | Buyer order list and history | `dgvOrders.SelectionChanged` shows history; `btnCancel.Click` (Placed only); `btnConfirmReceived.Click`; `btnReview.Click` |
| ReviewForm | Write a review | `txtReview.TextChanged`, `ratingProduct` and `ratingDelivery` changes all run one `ValidateReview()`, which updates the hint and enables `btnSubmit` |
| SellerMainForm | Tabs: Brand, Products, Orders, Reviews, Dashboard | `tabControl.SelectedIndexChanged` loads the tab; `btnNextStatus.Click` advances an order; `btnReply.Click`; products suspended by the admin show "Suspended by admin" and cannot be unhidden |
| BrandProfileForm | Submit, resubmit or edit brand and proof | `btnBrowseProof.Click` and `btnBrowseId.Click` open a file dialog and preview the image (ID label: "Demo only — upload a sample image, never a real ID"); `btnSubmit.Click` saves and sets Pending when a verified field changed |
| ProductEditForm | Add or edit a product | `cboOriginTag.SelectedIndexChanged` shows the province field (PH-Made) or the "Made in" country field (PH-Designed and Disclosed Import refuse "Philippines") |
| MarginCalculator (panel) | Seller profit check | `txtPrice.TextChanged`, `txtCost.TextChanged`, `txtPackaging.TextChanged` recompute fee, profit and margin live |
| AdminMainForm | Tabs: Pending brands, Reports, Summary | `dgvPending.SelectionChanged` shows the proof and owner-ID images; `btnApprove.Click`; `btnReject.Click` requires a reason; `btnResolveReport.Click` dismisses, suspends the product or suspends the brand; `btnReinstate.Click` reinstates a Suspended brand with a reason |

One shared `UserControl` (ProductCard) is reused for every card in the catalog and on brand pages.

## 9. Data model

Nine SQL Server tables hold everything. IDs are INT IDENTITY, money is DECIMAL(10,2), dates are DATETIME2. Categories, regions, island groups, the province-to-region map, origin tags, shipping rates and filler phrases are fixed lists in code (Appendix A and Section 5), not tables.

| Table | Columns (PK first, FK marked) |
| --- | --- |
| Users | UserId, FullName, Email (unique), PasswordHash, Salt, Phone, Role (Buyer/Seller/Admin), CreatedAt |
| Brands | BrandId, SellerUserId (FK Users, unique), BrandName, OwnerName, Province, Region, Story, LogoPath, DtiBnNo, BirCorNo, ProofImagePath, OwnerIdImagePath, Status (Pending/Approved/Rejected/Suspended), StatusReason, SubmittedAt, ReviewedAt |
| Products | ProductId, BrandId (FK Brands), ProductCode (unique, computed and persisted from ProductId, e.g. TP-000123), Name, Category, Price, Stock, Description, ImagePath, Materials, OriginTag (PH-Made/PH-Designed/Disclosed Import), MadeIn, IsHidden, IsSuspended, CreatedAt |
| CartItems | CartItemId, BuyerUserId (FK Users), ProductId (FK Products), Quantity |
| Orders | OrderId, BuyerUserId (FK Users), BrandId (FK Brands), ShipAddress, ShipProvince, PaymentMethod (COD/GCash/Card), PaymentStatus (Unpaid/Paid), Status (Placed/Packed/Shipped/Delivered/Completed/Cancelled), Subtotal, ShippingFee, PlatformFee, Total, PlacedAt |
| OrderItems | OrderItemId, OrderId (FK Orders), ProductId (FK Products), Quantity, UnitPrice |
| OrderStatusHistory | HistoryId, OrderId (FK Orders), Status, ChangedAt |
| Reviews | ReviewId, OrderItemId (FK OrderItems), ProductId (FK Products), BuyerUserId (FK Users), ProductRating, DeliveryRating, Text, SellerReply, ReplyAt, CreatedAt; unique (OrderItemId) |
| Reports | ReportId, ReporterUserId (FK Users), BrandId (FK Brands), ProductId (FK Products, optional), Note, Status (Open/Dismissed/Actioned), AdminAction (SuspendProduct/SuspendBrand), CreatedAt, ResolvedAt |

- Every column with listed values has a CHECK constraint with exactly those values, and C# enums use the same names.
- `Brands.Region` is filled from `Province` using the map in Appendix A, never typed, so the two cannot disagree.
- `Brands.StatusReason` holds the reason for the latest rejection, suspension or reinstatement. It is cleared when the seller submits the brand for verification and when the Admin approves it.
- `CartItems` is unique on (BuyerUserId, ProductId): a buyer has one cart line per product, and adding the same product again raises its quantity.
- `Products.MadeIn` holds the province for PH-Made and the country for the other two tags; the country is never the Philippines.
- `OrderItems.UnitPrice` stores the price at checkout, so later price changes do not alter past orders.
- `Orders.ShipAddress` holds the street address; `Orders.ShipProvince` is picked from the Appendix A province list, never typed.
- `Orders.ShippingFee` stores the fee at checkout (Section 5), so later rate or brand-province changes do not alter past orders.
- The unique `OrderItemId` on Reviews enforces one review per product per order and proves the purchase.

## 10. Out of scope

These are excluded on purpose. If a panelist asks, the reason column is the answer.

| Excluded | Reason |
| --- | --- |
| Real payment gateways (GCash, Maya, cards) | Needs merchant accounts and internet; simulated instead |
| Courier integration, live tracking, delivery PINs, escrow | Courier fraud happens outside the app; a single-PC simulation would only act it out |
| Live courier rates and weight- or size-based shipping | Live rates need internet; weights would have to be entered for every product. Zones (FR-36) use regions the app already has |
| Dispute and refund workflow with photo comparison | Too large for a three-day build; can be future work |
| Tax computation and BIR forms | Rules are complex and easy to get wrong |
| Vouchers, coins, flash sales | Research shows these erode trust; the app uses plain, honest prices |
| Live video, chat between buyer and seller | Heavy to build; buyers complained about autoplay noise |
| Online multi-user access (server, web, mobile) | Course requires Windows Forms; one SQL Server database on the demo PC |
| Real DTI or BIR number lookup | No public API; Admin checks the proof image by eye |
| Collecting and storing real government IDs | Government-issued ID details are sensitive personal information under the Data Privacy Act (RA 10173); the app uses sample images only |
| A complete detector for low-effort reviews | A language-understanding problem; the app uses a short phrase list as a nudge (Section 5) |

## 11. Team and three-day plan

One developer builds and documents everything alone, in two to three days. The developer also writes the demo content as CSV files in `seed/`, writes the automated tests, follows a short manual checklist for each change, and keeps the UI guidelines and user flows in `docs/`. The build is split into ten OpenSpec changes, tracked in `docs/workflow.md`.

| Day | Changes | Covers |
| --- | --- | --- |
| 1 | Foundation: database script, seed generator with CSV content and drawn images, connection config, province-to-region list, QR test scanned on two phones | NFR-02, NFR-10, NFR-11, NFR-12 |
| 1 | Accounts and brand verification | FR-01–09 |
| 1 | Products and catalog | FR-10–14, FR-16 |
| 2 | QR origin card and cart (the QR was removed on Day 3) | FR-32, FR-34, FR-17 |
| 2 | Checkout and orders | FR-18, FR-19, FR-21, FR-22, NFR-07 |
| 2 | Reviews | FR-23–27 |
| 3 | Remove the QR | FR-32, FR-33, FR-34 |
| 3 | Seller tools (Should) | FR-31, FR-30 |
| 3 | Marketplace extras (Should) | FR-28–29, FR-15, FR-36 |
| 3 | Could items | FR-20, FR-35 |
| 3 | Final test pass, final build, database rebuilt from the seed script | All |

Every Must is built by the end of Day 2. Day 3 adds Should and Could items only while time remains, then ends with bug fixes. Each day ends with the project, seed script and latest build copied off the laptop (USB drive or cloud folder).

## 12. Risks and open questions

The biggest risk is one developer on a two-to-three-day build; the fallback is to ship Musts only.

| Risk | Fallback |
| --- | --- |
| Build falls behind | Drop Should and Could items in this order: FR-35, FR-20, FR-36, FR-15, FR-28 and FR-29 together, FR-30, FR-31. Suspended brands are seeded directly, so that state can still be shown. Dropping FR-36 leaves the flat ₱60, and the seeded orders keep their stored fees |
| Demo content takes too long to write | The seed generator works with as few as 5 brands; more are added only if time remains |
| SQL Server connection fails on the laptop | Checked at the start of Day 1; the create-and-seed script rebuilds the database in minutes |
| No separate tester | Automated tests cover the Section 5 rules and the order transaction; each change ends with a manual checklist from Section 7 and `docs/flows/` |
| Laptop fails before the demo | Daily copy of the project, seed script and build off the laptop |
| Demo database holds test junk | Rebuild from the seed script before the demo |

**Open questions**

- [x] ADET and the QR origin card: resolved in v1.8. The instructor confirmed ADET doesn't require an emerging-tech element, so the QR is removed.
- [x] Deadline: the build must finish within two to three days; the exact demo date does not change the plan.
- [x] .NET version: resolved in v1.3. The app targets .NET 10, the current long-term release, because .NET 8 support ended on November 10, 2026.

**Defaults confirmed in v1.4**

- [x] Shipping passes through to the courier and is not seller earnings (Section 5, Money).
- [x] Shipping zone amounts of ₱60, ₱90 and ₱130, and three island groups with MIMAROPA in Luzon and NIR in Visayas (Section 5, Appendix A).
- [x] Category list (Appendix A).
- [x] Region filter uses the brand's region, not where the product was made (FR-14, US-03).
- [x] Reviews: changed in v1.4 to one review per product per order, with averages using each buyer's latest review (FR-23, FR-24, Section 5).
- [x] Which brand fields send an Approved brand back to Pending (Section 5).
- [x] Suspension lets existing orders finish; Admin can reinstate (Section 5).
- [x] One brand per seller account (Section 3).

## 13. Appendix A — Fixed lists

These values are used exactly as written in code, the seed CSV files and the seed generator, which rejects any other value.

**Categories**

Fashion · Bags & Accessories · Footwear · Beauty · Crafts & Home

**Regions (18, per the Philippine Statistics Authority), with island group for shipping zones (FR-36)**

| Code | Name | Island group |
| --- | --- | --- |
| NCR | National Capital Region | Luzon |
| CAR | Cordillera Administrative Region | Luzon |
| I | Ilocos Region | Luzon |
| II | Cagayan Valley | Luzon |
| III | Central Luzon | Luzon |
| IV-A | CALABARZON | Luzon |
| MIMAROPA | MIMAROPA Region | Luzon |
| V | Bicol Region | Luzon |
| VI | Western Visayas | Visayas |
| VII | Central Visayas | Visayas |
| VIII | Eastern Visayas | Visayas |
| NIR | Negros Island Region | Visayas |
| IX | Zamboanga Peninsula | Mindanao |
| X | Northern Mindanao | Mindanao |
| XI | Davao Region | Mindanao |
| XII | SOCCSKSARGEN | Mindanao |
| XIII | Caraga | Mindanao |
| BARMM | Bangsamoro Autonomous Region in Muslim Mindanao | Mindanao |

**Province-to-region map.** Built in code from the PSA's current Philippine Standard Geographic Code (PSGC) list. Recent changes to check: Negros Occidental, Negros Oriental and Siquijor are in NIR (since 2024), and Sulu is no longer in BARMM. The same list fills the checkout province dropdown. It holds 85 entries: the 82 PSGC provinces, Metro Manila as one entry mapped to NCR, City of Isabela mapped to IX and Special Geographic Area mapped to BARMM. The list, with sources, is in `docs/research/psgc-province-to-region.md`.

**Origin tags**

PH-Made · PH-Designed · Disclosed Import

**Filler phrases (starter list)**

Matching ignores capital letters and punctuation. Whole phrases only, never single words.

| Delivery and packaging | Thanks and seller praise | Other |
| --- | --- | --- |
| mabilis dumating | thank you seller | di pa nagagamit |
| mabilis ang delivery | thank u seller | hindi pa nagagamit |
| fast delivery | ty seller | order received |
| fast shipping | salamat seller | item received |
| maayos packaging | salamat po | will order again |
| maayos ang packaging | salamat rider | highly recommended |
| well packed | thank you rider | legit seller |

## 14. Sources

- Gemini research report on Philippine Reddit discussions (r/ShopeePH, r/phinvest, r/Philippines, r/beautytalkph, r/fashionph), Nov 2026; thread links in the original report.
- [Implementing rules of the Internet Transactions Act](https://insightplus.bakermckenzie.com/bm/consumer-goods-retail_1/philippines-implementing-rules-of-the-internet-transactions-act-issued), Baker McKenzie.
- [Data Privacy Act of 2012 (RA 10173)](https://privacy.gov.ph/data-privacy-act/), National Privacy Commission.
- [Philippine Standard Geographic Code](https://psa.gov.ph/classification/psgc), Philippine Statistics Authority.
- [.NET 8 and .NET 9 end of support](https://devblogs.microsoft.com/dotnet/dotnet-8-9-end-of-support/), Microsoft .NET Blog.

## 15. Revision history

**v1.9 — Dec 10, 2026.** Checkout names each brand order's Shipping zone (change `show-shipping-zone`):

- **FR-36, US-04 criterion 5, Section 8.** Each brand order's Shipping caption names its zone beside the fee: "Shipping (Same region)", "Shipping (Same island group)" or "Shipping (Different island group)", in the words of the Section 5 table. It updates with the province. Before a province is picked the caption reads "Shipping".
- **Unchanged.** The zone rule and the rates of Section 5. The zone is shown at Checkout only and never stored; a placed order keeps only its shipping fee, so My Orders and the Seller's Orders tab show no zone.

**v1.8 — Dec 2, 2026.** Removed the QR code. The instructor confirmed ADET doesn't require an emerging-tech element (ADR-0008):

- **Origin card (FR-32, FR-08, Section 5, US-06, Section 8).** The product page shows the product code and the origin card as text, with no QR. The card has six lines: the line pointing to the app is gone, since the card now appears only in the app.
- **FR-33.** Withdrawn, which leaves 35 requirements (Section 4). Its ID is not reused.
- **Plan and risks (Sections 11 and 12).** The removal is its own change. The QR risk is dropped and the ADET question is resolved.

**v1.7 — Dec 1, 2026.** Brought the SRS in line with the built specs after changes 1–5:

- **Review quality check (Section 5).** Check 3 ignores capital letters. Check 4 counts only letters and digits, so spaces and punctuation cannot pad a review past 20.
- **Brand profile (FR-05, Section 8).** The logo is optional; a brand with no logo shows no logo area on its story page.
- **Badge (FR-08).** The places the badge shows are listed. Carts and orders leave it out, since their brand may no longer be Approved.
- **Data (Section 9).** `StatusReason` is cleared on submission and on approval. CartItems holds one line per product per buyer.
- **Security and images (NFR-04, NFR-12).** PBKDF2 uses 600,000 iterations, a 32-byte hash and a 16-byte salt. Images are PNG or JPG.

**v1.6 — Nov 29, 2026.** Province list from the PSGC research (Appendix A): 85 entries, adding City of Isabela (IX) and Special Geographic Area (BARMM) beside the 82 provinces and Metro Manila. These two units belong to no province, so a buyer there who picks the surrounding province would get the wrong region. Sulu is in Region IX.

**v1.5 — Nov 29, 2026.** Decisions from domain modeling (terms in `GLOSSARY.md`, records in `docs/adr/`):

- **Unlisted products (Section 5).** A product the catalog does not show (hidden, suspended, or its brand not Approved) shows "Unavailable" in carts and blocks checkout. Orders already placed for it continue. Re-verification now follows the same rule as suspension.
- **Suspension (Section 5).** A Suspended brand cannot edit its verified fields, so only a reinstatement ends a suspension.
- **Payment (Section 5).** Cancelling a Paid order leaves it Paid; refunds happen outside the app.
- **Origin tags (Section 5, Section 8, Section 9).** Disclosed Import, like PH-Designed, cannot have the Philippines as its "Made in" country.
- **Reviews (Section 5).** A buyer's latest review is the one posted most recently.

**v1.4 — Nov 29, 2026.** Decisions from the requirements grilling:

- **Team and plan.** One developer working alone, in two to three days (Section 11 rewritten, Section 12 risks updated). All Musts by the end of Day 2; Should and Could groups on Day 3. Open questions closed and all defaults confirmed.
- **Reviews (FR-23, FR-24, Section 5, Section 9).** One review per product per order instead of one per product; posted reviews never change; averages use each buyer's latest review; cards show the buyer count; older reviews are labeled "Earlier review". Reviews are now unique on OrderItemId.
- **FR-26.** No one, including the Admin, edits or deletes a buyer's review in the app.
- **Verification (FR-09, Section 5).** A Pending brand can be edited and resubmitted and stays Pending.
- **QR origin card (Section 5, Section 9).** The Brand line shows every status; an unknown code has its own message; product codes are computed from the product ID.
- **Seed data (NFR-02, NFR-11, Appendix A).** Content comes from CSV files in `seed/` written by the developer; the seed generator draws placeholder images and owner-ID specimens; one shared demo password; the province-to-region map is built in code.

**v1.3 — Nov 29, 2026.** Platform moved from .NET 8 to .NET 10 (NFR-01), since .NET 8 support ended on November 10, 2026. The .NET open question is closed.

**v1.2 — Nov 29, 2026.** Added zone-based shipping as a Should:

- **FR-36 (Should).** Shipping per brand order is ₱60, ₱90 or ₱130 depending on whether the brand and the delivery province share a region or an island group. Without FR-36, shipping stays a flat ₱60.
- **Checkout (FR-18, Must).** The buyer now picks the delivery province from a dropdown, and Place Order stays disabled until one is picked. FR-20 shows the order's actual shipping fee.
- **Rules and data.** Section 5 gains the zone table. Orders gain `ShipProvince`, and the fee is stored at checkout. Appendix A gains an island group for each region. Seed orders cover all three zones.
- **Plan and tests.** US-04 gains province and zone test cases. FR-36 is built on Day 6 with the other Shoulds and is dropped third if the build falls behind. Weight-based and live courier rates are out of scope.

**v1.1 — Nov 29, 2026.** Resolved the medium- and high-impact issues from the requirements review:

- **Seed data and security.** The seed script is generated from the content spreadsheet, and passwords use PBKDF2. Images are copied into the app's Images folder.
- **Origin.** Origin tags are now defined by where a product is made. Rebrand violations are defined. The QR card gains where the product was made and a "status as of" date, in a fixed format.
- **Scope.** FR-09 (resubmit) and FR-34 (check a product code, now on the login form) became Must. Owner-ID checks are simulated with sample images.
- **Ordering, money and data.** The order transaction now covers stock rechecks and emptying the cart. Status values and allowed changes are listed. Shipping, fee and earnings formulas are defined. Admin suspension of products has its own flag. The data model gains one brand per seller and one review per buyer per product.
- **Reviews.** The quality check has a fixed order and hints, a starter filler list, and re-runs when ratings change. It is described as a nudge, not a detector.
- **Brand states.** Re-verification after edits and suspension side effects are defined, with reinstatement. "Revoke the badge" was removed.
- **Catalog and plan.** Catalog filters match FR-14. The plan covers Day 1 environment checks, a demo-day database rebuild and daily backups. The drop order now drops FR-28 and FR-29 together.

**v1.0 — Nov 28, 2026.** First version.
