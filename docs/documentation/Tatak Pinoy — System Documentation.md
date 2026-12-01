<!--
Finals documentation (Event-Driven Programming and ADET). Self-contained: it is handed to the
instructor on its own, so it must not depend on other project documents.
Still to fill in after the final test run: the "Pending" results in Section 7 and the known issues.
PDF: rendered with the md2html script (Times New Roman 12 pt, 1.5 spacing, US Letter).
-->

# Tatak Pinoy

A Verified Filipino-Brand Marketplace

Adolf James Urian

Event-Driven Programming · Application Development and Emerging Technologies (ADET)

December 2026

---

## 1. Project Overview

### 1.1 System Name

**Tatak Pinoy** ("Filipino brand"). The name belongs to this app only; it is not linked to any government program.

### 1.2 Purpose

Filipino shoppers want to support local brands, but they cannot easily tell a genuine local maker from a reseller of rebranded imports, and marketplace reviews are often padded or pressured. Small Filipino brands, in turn, compete with cheap imports on platforms that charge them high fees.

Tatak Pinoy is a Windows desktop marketplace built around trust. Only brands whose Filipino ownership has been checked can sell, every product states honestly where it was made, and only buyers who received a product can review it. A QR origin card on each product lets anyone check its origin with a phone camera, with no app or internet needed.

### 1.3 Main Features

- **Verified seller onboarding.** A seller submits their brand with DTI and BIR COR numbers, an ownership proof image and a sample owner-ID image. The Admin approves or rejects it. Only Approved brands can sell, and they carry the "✔ Verified Filipino-Owned" badge.
- **Honest origin tags.** Every product carries one origin tag, PH-Made, PH-Designed or Disclosed Import, with the province or country where it was made.
- **Local-first catalog.** Live search; filters by category, brand region ("Brand from"), origin tag and price range; a product page and a brand story page.
- **Cart and simulated checkout.** One order per brand; payment by COD, GCash or Card (simulated); stock is taken in one all-or-nothing database transaction.
- **Order tracking.** Buyers see each order's status history, can cancel while it is Placed and confirm receipt; sellers move orders from Placed to Packed, Shipped and Delivered.
- **Trustworthy reviews.** Only buyers of a completed order can review, with separate Product and Delivery ratings and a live quality check against padded reviews. Sellers can reply once; no one can edit or delete a review.
- **QR origin card (the emerging-technology element).** Each product page shows a QR code holding the product's origin card as plain text. A "Check a product code" box on the login form shows the product's current origin card without logging in.

### 1.4 Target Users

| User | Who they are |
| --- | --- |
| Buyer | Shoppers who want genuine Filipino products, mainly fashion, beauty, footwear and crafts |
| Seller | Small Filipino-owned brands, one brand per seller account |
| Admin | The one platform operator, who verifies brands |

### 1.5 Abbreviations and Terms

| Term | Meaning |
| --- | --- |
| ADET | Application Development and Emerging Technologies |
| BIR COR | Bureau of Internal Revenue Certificate of Registration, a business's tax registration |
| CAR | Cordillera Administrative Region |
| COD | Cash on delivery |
| CRUD | Create, read, update and delete |
| DTI | Department of Trade and Industry, which registers business names |
| FR / NFR | Functional requirement / non-functional requirement |
| MoSCoW | A way to rank requirements: Must have, Should have, Could have, Won't have |
| ORM | Object-relational mapper, a library that writes SQL for the program |
| QR | Quick Response code, a square barcode that phone cameras can read |
| RA | Republic Act, a Philippine law |
| SSMS | SQL Server Management Studio |
| US | User story |
| Origin tag | PH-Made, PH-Designed or Disclosed Import (Section 2.4) |
| Origin card | The short text in a product's QR code that states its brand and origin |

---

## 2. Requirements Analysis

The requirements were analysed in five steps: identifying the users and what each may do; listing the functional requirements and ranking them with MoSCoW; setting the non-functional requirements; turning the requirements into exact business rules; and writing user stories whose acceptance criteria became the test cases. The scope and the build plan followed from the ranking.

### 2.1 Stakeholders and User Roles

One login form serves all three roles and opens a different main form for each. The Admin account is created with the database; buyers and sellers sign up themselves.

| Role | Can do | Cannot do |
| --- | --- | --- |
| Buyer | Browse, search and filter the catalog; view brand stories; use the cart; check out; track, cancel and confirm orders; review completed orders | Sell, approve brands, edit or delete reviews |
| Seller | Submit one brand for verification; manage its products and stock; move its orders along; reply to reviews | Sell before approval; edit or delete reviews; see buyers' phone numbers or emails; unhide a product the Admin suspended |
| Admin | Approve or reject pending brands, after viewing their proof and owner-ID images | Place orders or post reviews |

### 2.2 Functional Requirements

The app has 36 functional requirements: 27 Must, 7 Should and 2 Could. Every Must was built before any Should; Section 2.7 explains the Deferred ones.

| ID | Module | Requirement | Priority | Status |
| --- | --- | --- | --- | --- |
| FR-01 | Accounts | Sign up as Buyer or Seller with name, email, password and phone | Must | Built |
| FR-02 | Accounts | Log in and open the main form for the user's role | Must | Built |
| FR-03 | Accounts | Store passwords hashed, never as plain text | Must | Built |
| FR-04 | Accounts | Log out from any main form | Must | Built |
| FR-05 | Verification | Seller submits the brand profile with DTI and BIR COR numbers, a proof image, a sample owner-ID image and an optional logo; the region is filled in from the province | Must | Built |
| FR-06 | Verification | A brand stays Pending until the Admin decides; the seller cannot list products until it is Approved | Must | Built |
| FR-07 | Verification | Admin views pending brands with their proof and owner-ID images, and approves or rejects with a reason | Must | Built |
| FR-08 | Verification | Approved brands show the "Verified Filipino-Owned" badge on product cards, product pages, brand pages, the seller's Brand tab and the origin card | Must | Built |
| FR-09 | Verification | A Rejected or Pending seller edits and resubmits; editing a verified field of an Approved brand sends it back to Pending | Must | Built |
| FR-10 | Products | Seller adds, edits and hides products, each with a required origin tag and its province or "Made in" country | Must | Built |
| FR-11 | Products | Stock drops when an order is placed and returns if it is cancelled; at 0 the product shows "Out of stock" | Must | Built |
| FR-12 | Catalog | Product cards show image, name, price, brand, badge, origin tag and rating, e.g. "4.5 ★ (12 buyers)" | Must | Built |
| FR-13 | Catalog | Search by product or brand name; results update as the user types | Must | Built |
| FR-14 | Catalog | Filter by category, brand region, origin tag and price range, in any combination | Must | Built |
| FR-15 | Catalog | Sort by newest, price or rating | Should | Deferred |
| FR-16 | Catalog | Product page with its reviews; brand story page listing the brand's products | Must | Built |
| FR-17 | Cart | Add, change quantity and remove items; totals update live; quantity cannot exceed stock | Must | Built |
| FR-18 | Checkout | Street address, delivery province and payment method; one order per brand; the cart empties | Must | Built |
| FR-19 | Checkout | GCash and Card show a simulated confirmation and mark the order Paid; COD stays Unpaid until Delivered | Must | Built |
| FR-20 | Checkout | "Where your peso goes" panel: the brand's 95%, the platform's 5% and the courier's shipping fee | Could | Deferred |
| FR-21 | Orders | Buyer sees orders with their status history and can cancel while Placed | Must | Built |
| FR-22 | Orders | Seller moves orders Placed → Packed → Shipped → Delivered; the buyer confirms receipt to complete | Must | Built |
| FR-23 | Reviews | Review only after an order containing the product is Completed, once per product per order | Must | Built |
| FR-24 | Reviews | Product and Delivery ratings (1–5); averages use each buyer's latest review | Must | Built |
| FR-25 | Reviews | Live quality check; Submit stays disabled until every check passes | Must | Built |
| FR-26 | Reviews | One public seller reply per review; no one can edit or delete a buyer's review | Must | Built |
| FR-27 | Reviews | Reviews belong to one exact product; reviews of different products are never pooled | Must | Built |
| FR-28 | Reports | Buyer reports a suspected rebrand on a brand or product, with a note | Should | Deferred |
| FR-29 | Reports | Admin dismisses a report or suspends the product or brand; Admin can reinstate a brand | Should | Deferred |
| FR-30 | Seller dashboard | Orders by status, total sales and net earnings | Should | Deferred |
| FR-31 | Seller dashboard | Margin calculator: fee, net profit and margin %, updated live | Should | Deferred |
| FR-32 | QR origin card | Each product page shows a QR code holding the origin card text | Must | Built |
| FR-33 | QR origin card | Seller saves a product's QR code as a PNG to print on packaging | Should | Deferred |
| FR-34 | QR origin card | "Check a product code" on the login form shows the current origin card, no login needed | Must | Built |
| FR-35 | Admin | Platform summary: users, brands by status, total orders | Could | Deferred |
| FR-36 | Checkout | Shipping by zone, from the brand's region to the delivery province (₱60 / ₱90 / ₱130) | Should | Deferred |

### 2.3 Non-Functional Requirements

| ID | Requirement | How the app meets it |
| --- | --- | --- |
| NFR-01 | C# Windows Forms on .NET 10, running on Windows 10 or 11 | All projects target `net10.0-windows` |
| NFR-02 | SQL Server; one script creates and fills the database; the connection string is in one config file | `database/create-and-seed.sql`; `appsettings.json` |
| NFR-03 | Search and filters refresh in under 1 second with 100 products | Each search or filter change runs one parameterised query that returns listed products only |
| NFR-04 | Passwords hashed with PBKDF2 (SHA-256, 600,000 iterations) and a random per-user salt; parameterised SQL only | `PasswordHasher`; every query uses SQL parameters |
| NFR-05 | Sellers never see buyers' phone numbers or emails; owner-ID images are visible only to the Admin | Seller screens read the buyer's name and address only |
| NFR-06 | Required fields, number ranges and email format are checked before saving, with the error beside the field | `InputChecks` and an error label beside each field |
| NFR-07 | Placing an order saves in one transaction; on any error nothing is saved | `CheckoutService` with one `SqlTransaction` |
| NFR-08 | Consistent layout; no screen more than 3 clicks from the role's main form | A shared `Theme` class and main-form header |
| NFR-09 | Calm storefront: no autoplay media, no pop-up promotions | No animation; stock is stated as a plain fact |
| NFR-10 | Code in Forms, Models and Data folders, one class per table | Plus a `Rules` folder for the business rules |
| NFR-11 | Demo data: 15–20 brands in every status, 60+ products, orders in every status, reviews | 18 brands, 70 products, 31 orders, 19 reviews, 5 rebrand reports |
| NFR-12 | PNG or JPG images are copied into the app's Images folder and stored as relative paths | `ImageStore` |

### 2.4 Business Rules

The analysis turned the requirements into exact rules, so that the code and the test cases follow them without interpretation.

**Origin tags.** The tag is chosen by asking first where the product was physically made, then who designed it.

| Tag | Meaning | Extra field |
| --- | --- | --- |
| PH-Made | Made in the Philippines, by the brand or any local partner | Province where it was made |
| PH-Designed | Designed by the brand, made abroad by a partner manufacturer | "Made in" country (not the Philippines) |
| Disclosed Import | Not designed by the brand; bought finished from abroad and resold | "Made in" country (not the Philippines) |

Disclosed imports are allowed. A *rebrand violation* is a false origin tag or a brand that is not really Filipino-owned.

**Brand verification.** A new brand starts Pending, and the Admin approves it or rejects it with a reason. A Pending or Rejected brand can be edited and resubmitted. If an Approved brand changes a verified field (brand name, owner name, province, DTI or BIR COR number, proof or owner-ID image), it goes back to Pending and its products leave the catalog until it is approved again; story and logo changes keep it Approved. Only Approved brands appear in the catalog and show the badge.

A brand can also be *Suspended*, for example after a confirmed rebrand report. The Admin screens for suspending and reinstating were deferred (Section 2.7), so the Suspended brands in the demo come from the demo data. The app still follows the rule: a Suspended brand's products leave the catalog, show "Unavailable" in carts, and its existing orders carry on.

**Legal basis of the seller checks.** The implementing rules of the Internet Transactions Act (RA 11967) require online marketplaces to collect each merchant's BIR Certificate of Registration and identification. The app simulates these checks. Because government IDs are sensitive personal information under the Data Privacy Act (RA 10173), sellers upload a sample image only, never a real ID.

**Product visibility.** A product is listed only when the seller has not hidden it, the Admin has not suspended it and its brand is Approved. An unlisted product shows "Unavailable" in carts and blocks checkout; orders already placed for it carry on. (Admin-suspended products, like Suspended brands, come from the demo data.)

**Order statuses.** No other status changes are allowed.

| From | To | Set by | Notes |
| --- | --- | --- | --- |
| (new) | Placed | Buyer | Checkout succeeds |
| Placed | Packed | Seller | |
| Packed | Shipped | Seller | |
| Shipped | Delivered | Seller | A COD order becomes Paid here |
| Delivered | Completed | Buyer | "Confirm received"; reviews open |
| Placed | Cancelled | Buyer | Stock is restored; the payment status is unchanged |

**Money.**

- Platform fee = 5% of the item subtotal, rounded to 2 decimals with halves rounded away from zero. It is stored with each order.
- Order total (what the buyer pays) = item subtotal + shipping. The fee is never added to the buyer's total.
- Seller net earnings = item subtotal − platform fee. Shipping passes through to the courier.
- Shipping is a flat ₱60 per brand order. The demo orders were created with the zone rates planned for FR-36 (₱60 within a region, ₱90 within an island group, ₱130 across island groups), so some of them show ₱90 or ₱130.

**Placing an order.** In one transaction, the app refuses unlisted items, takes the stock only if enough remains, saves one order per brand with its items and first status, and empties the cart. If any step fails, nothing is saved and the buyer is told why.

**Review quality check.** The checks run in this order, and the hint of the first one that fails is shown: (1) both ratings are chosen; (2) the text is at least 40 characters after trimming spaces; (3) no letter repeats 5 or more times in a row, ignoring capitals ("gandaaaaa"); (4) at least 20 letters or digits remain after removing 21 filler phrases such as "mabilis dumating" and "salamat po". Submit is enabled only when all four pass. The check is a nudge against padded reviews, not a full detector.

**Origin card.** The QR code holds seven lines of plain text: a heading, the product code (such as TP-000001), the brand and its badge, the origin tag and place, the brand's region, the date of the status, and a line asking the reader to check the code in the app for the current status (Figure 12).

### 2.5 User Stories and Acceptance Criteria

Six user stories cover the main path through the app. Each acceptance criterion is a manual test case (Section 7).

| ID | Story | Key acceptance criteria |
| --- | --- | --- |
| US-01 | As a brand owner, I want to prove my brand is Filipino-owned so buyers trust my products. | Submitting shows Pending; a Pending brand's Add Product is disabled with "Waiting for verification"; a Rejected seller sees the reason and can resubmit |
| US-02 | As the Admin, I want to check ownership proof before a brand can sell. | Approving shows the badge on its products; rejecting with an empty reason is refused |
| US-03 | As a shopper, I want to find products made in the Philippines by brands from a region I care about. | "PH-Made" with "Brand from: CAR" shows only those products; search updates on each keystroke; no match shows "No products match these filters" |
| US-04 | As a shopper, I want to pay by COD or GCash and see my order. | A 2-brand cart makes 2 orders, stock drops and the cart empties; GCash shows a simulated confirmation and Paid; a quantity above stock is refused; Place Order is disabled until a province is picked |
| US-05 | As a shopper, I want my review to help others. | Review is hidden until the order is Completed; a filler-only review keeps Submit disabled; the seller can reply but not edit or delete |
| US-06 | As a shopper holding the product, I want to confirm where it came from. | The product page's QR code scans on a phone; the code checked on the login form shows the same card with the current status |

### 2.6 Constraints, Assumptions and Scope

**Constraints and assumptions.**

- One developer, who also handles the data, testing, design and documentation, with two to three days to build.
- Runs on Windows against a Microsoft SQL Server database managed in SSMS, as the course requires; no internet services.
- Developed and demonstrated on the same laptop.
- Payments are simulated (COD, GCash, Card); no real money moves.
- Seller ID checks use sample images; no real government IDs are collected.

**Out of scope.**

- *Real payment gateways* — need merchant accounts and internet; simulated instead.
- *Courier integration, live tracking and escrow* — courier problems happen outside the app.
- *Live or weight-based shipping rates* — need internet, or a weight for every product.
- *Disputes and refunds* — too large for a three-day build.
- *Tax computation and BIR forms* — complex rules that are easy to get wrong.
- *Vouchers, coins and flash sales* — the app keeps plain, honest prices.
- *Chat and live video* — heavy to build, and against the calm storefront (NFR-09).
- *Online multi-user access* — the course requires Windows Forms on one PC.
- *Real DTI or BIR number lookup* — no public service; the Admin checks the proof image by eye.
- *Collecting real government IDs* — sensitive personal information under RA 10173.
- *A complete detector for low-effort reviews* — a language-understanding problem; the quality check is a nudge.

### 2.7 Prioritisation and Build Plan

The requirements were grouped into nine increments, ordered so that every Must was built before any Should or Could. Each increment was specified, built with automated tests, reviewed and tested by hand before the next began.

| # | Increment | Requirements | Day | Outcome |
| --- | --- | --- | --- | --- |
| 1 | Foundation: database, demo data, configuration | NFR-02, NFR-10, NFR-11, NFR-12 | 1 | Built |
| 2 | Accounts and brand verification | FR-01–09 | 1 | Built |
| 3 | Products and catalog | FR-10–14, FR-16 | 1 | Built |
| 4 | QR origin card and cart | FR-32, FR-34, FR-17 | 2 | Built |
| 5 | Checkout and orders | FR-18, FR-19, FR-21, FR-22, NFR-07 | 2 | Built |
| 6 | Reviews | FR-23–27 | 2 | Built |
| 7 | Seller tools (Should) | FR-31, FR-30, FR-33 | 3 | Deferred |
| 8 | Marketplace extras (Should) | FR-28–29, FR-15, FR-36 | 3 | Deferred |
| 9 | Could items | FR-20, FR-35 | 3 | Deferred |

All 27 Must requirements were built. The Should and Could increments were deferred so the last day could go to testing and fixing, which is the trade-off MoSCoW ranking is meant to allow. The seller's Dashboard tab and the Admin's Reports and Summary tabs are in place but show "Coming in a later update."

---

## 3. System Requirements

These are the requirements for running the app. The demo laptop exceeds all of them.

| Item | Minimum | Recommended |
| --- | --- | --- |
| Operating system | Windows 10 or 11, 64-bit | Windows 11 |
| Processor | x64, 1.4 GHz | x64, 2.0 GHz or faster |
| Memory (RAM) | 4 GB | 8 GB |
| Storage | 7 GB free (mostly for SQL Server) | 10 GB free |
| Display | 1280 × 720 | 1920 × 1080 |
| .NET | .NET 10 Desktop Runtime (x64) | — |
| Database | Microsoft SQL Server 2025 Express or Developer | — |
| Other software | SQL Server Management Studio and the `sqlcmd` tool | — |
| Phone (optional) | Any phone whose camera app reads QR codes | — |

The app connects with Windows authentication to SQL Server on `localhost`, so no SQL login needs to be created.

---

## 4. Development Tools

| Tool | Version | Used for |
| --- | --- | --- |
| Visual Studio Community 2026 | 18.12 | Designing the forms and debugging |
| C# | 14 | All application code |
| Windows Forms (.NET) | .NET 10 (`net10.0-windows`) | The user interface |
| .NET SDK | 11.0.100, building for .NET 10 | Building and testing from the command line |
| Microsoft SQL Server | 2025 Developer (17.0) | The database |
| SQL Server Management Studio | 22 | Inspecting and managing the database |

**Libraries (NuGet packages).**

| Package | Version | Used for |
| --- | --- | --- |
| Microsoft.Data.SqlClient | 8.0.0 | Connecting to SQL Server with parameterised commands and transactions |
| QRCoder | 1.9.0 | Drawing the origin card QR code |
| xUnit | 2.9.3 | Automated unit and integration tests |

---

## 5. System Design

### 5.1 System Architecture

Tatak Pinoy is a single-user desktop application with a layered design.

```
┌──────────────────────────────────────────────────────────┐
│ Forms (Windows Forms)                                    │
│ LoginForm, BuyerMainForm, CheckoutForm, SellerMainForm...│
└───────────────┬──────────────────────────┬───────────────┘
                │                          │
┌───────────────▼──────────────┐ ┌─────────▼────────────────┐
│ Rules (pure C#)              │ │ Data (services and       │
│ PasswordHasher, FeeCalculator│ │ repositories)            │
│ OrderStatusRules,            │ │ CheckoutService,         │
│ ReviewQualityCheck,          │ │ OrderStatusService,      │
│ OriginCardFormatter, ...     │ │ one repository per table │
└──────────────────────────────┘ └─────────┬────────────────┘
                                           │ Microsoft.Data.SqlClient
                                 ┌─────────▼────────────────┐
                                 │ SQL Server: TatakPinoy   │
                                 └──────────────────────────┘
```

The **Forms** stay thin: they read the user's input, call a rule or the data layer, and show the result. The **Rules** are plain C# classes for every business rule in Section 2.4, with no reference to Windows Forms or SQL. The **Data** layer has one repository per table and two services that run a transaction across several tables: `CheckoutService` places an order and `OrderStatusService` changes an order's status. The **Models** are one class per table, with enums spelled exactly like the database values.

**Key design decisions.**

1. **Plain SQL, no ORM.** The order transaction depends on one exact guarded statement, `UPDATE Products SET Stock = Stock - @qty WHERE ProductId = @id AND Stock >= @qty`, which an ORM would hide.
2. **Money is `decimal`, rounded half away from zero.** C#'s default rounding would make 5% of ₱10.10 come out as ₱0.50 instead of ₱0.51.
3. **Business rules outside the forms.** Every rule lives in a class that the automated tests can call directly, without opening a form.
4. **QR code as plain UTF-8 text.** The QR code holds UTF-8 text with no header, which phone cameras read correctly, including the "—" characters.

### 5.2 Database Used

The app uses one Microsoft SQL Server database, `TatakPinoy`, with nine tables. IDs are `INT IDENTITY`, money is `DECIMAL(10,2)` and dates are `DATETIME2`. Categories, regions, the province-to-region list, origin tags and filler phrases are fixed lists in code, not tables. Every column with a fixed set of values has a CHECK constraint.

| Table | Holds | Notable constraints |
| --- | --- | --- |
| Users | Every account: name, email, password hash and salt, phone, role | Email unique; Role is Buyer, Seller or Admin |
| Brands | A seller's brand: profile, proof and owner-ID image paths, status and reason | One brand per seller; Status is Pending, Approved, Rejected or Suspended; Region filled in from the province |
| Products | A brand's products with origin tag, "Made in" place, stock and visibility flags | ProductCode computed as "TP-" + the ID padded to 6 digits; Price > 0; Stock ≥ 0 |
| CartItems | Each buyer's cart lines | One line per product per buyer; Quantity ≥ 1 |
| Orders | One order per brand per checkout, with address, province, payment and money | PaymentMethod COD/GCash/Card; PaymentStatus Unpaid/Paid; six order statuses |
| OrderItems | The products in each order, with the price at checkout | Quantity ≥ 1 |
| OrderStatusHistory | Every status change with its date and time | Same six statuses |
| Reviews | Product and Delivery ratings, text and the seller's reply | One review per order item; ratings 1–5 |
| Reports | Rebrand reports and the Admin's action (demo data only; its screens were deferred) | Status Open/Dismissed/Actioned |

```
Users ──1:1── Brands ──1:n── Products
  │             │               │
  │ 1:n         │ 1:n           ├── CartItems (n:1 Users)
  │             │               │
  └── Orders ───┘               └── OrderItems ── Reviews (1:0..1)
        │
        ├── OrderItems (1:n)
        └── OrderStatusHistory (1:n)

Reports → Users (reporter), Brands, Products (optional)
```

One script, `database/create-and-seed.sql`, builds the whole database: the tables and the demo data. A small C# seed generator writes that script from CSV files, checks every value against the app's own rules, and draws the placeholder product images, logos and "SAMPLE — NOT A REAL ID" owner-ID images.

### 5.3 List of Forms and Modules

| Module | Forms and controls | Role |
| --- | --- | --- |
| Accounts | LoginForm, SignUpForm | Everyone |
| Origin check | OriginCardDialog (opened from LoginForm) | Anyone, no login |
| Catalog | BuyerMainForm, ProductCard, ProductDetailForm, BrandStoryForm | Buyer |
| Cart and checkout | CartForm, CheckoutForm | Buyer |
| Orders and reviews | MyOrdersForm, ReviewForm | Buyer |
| Seller workspace | SellerMainForm with Brand, Products, Orders and Reviews tabs; BrandProfileForm; ProductEditForm | Seller |
| Administration | AdminMainForm with the Pending brands tab | Admin |

### 5.4 Description of Each Form

| Form | Description | Key events |
| --- | --- | --- |
| LoginForm | Opens first. Logs in by email and password and opens the main form for the user's role. Holds the "Check a product code" box, usable without logging in. | `btnLogin.Click`, Enter in the password box, `btnCheckCode.Click` |
| SignUpForm | Creates a Buyer or Seller account. Explains verification when Seller is chosen and checks every field before saving. | `rdoSeller.CheckedChanged`, `txtEmail.Leave`, `btnSignUp.Click` |
| OriginCardDialog | Shows a product's origin card with today's status, or "No product has the code …" for an unknown code. | Opened by `btnCheckCode.Click` |
| BuyerMainForm | The catalog: a grid of product cards with live search and filters, and a header with [Cart (n)], [My Orders] and [Log out]. | `txtSearch.TextChanged` and every filter's change event run one `ApplyFilters()`; a card's `Click` opens the product |
| ProductCard | A reusable control showing one product's image, name, price, brand, badge, origin tag and rating. Used in the catalog and on brand pages. | `Click`, Enter or Space |
| ProductDetailForm | The product page: details, origin, stock, reviews, the QR origin card and Add to cart. | `Load` draws the QR code; quantity capped at stock; `btnAddToCart.Click`; `lnkBrand.LinkClicked` |
| BrandStoryForm | A brand's logo, story, "Based in" line and all of its listed products. | `Load` fills the story and products |
| CartForm | The buyer's cart with live totals, quantity changes and Remove; unavailable or over-stock lines are named. | `dgvCart.CellValueChanged`, `btnRemove.Click`, `btnCheckout.Click` |
| CheckoutForm | Street address, delivery province, payment method, and one block per brand order with its shipping and total. Places the order in one transaction. | `cboProvince.SelectedIndexChanged` enables Place Order; payment changes update the note; `btnPlaceOrder.Click` |
| MyOrdersForm | The buyer's orders, newest first, with items, money and status history; Cancel while Placed, Confirm received when Delivered, and a Review button for each item of a Completed order. | `dgvOrders.SelectionChanged`, `btnCancelOrder.Click`, `btnConfirmReceived.Click`, `dgvItems.CellContentClick` |
| ReviewForm | Write a review with Product and Delivery ratings; the quality check runs on every change and enables Submit. Asks before discarding entries. | Rating and text changes run one `ValidateReview()`; `btnSubmit.Click` |
| SellerMainForm | The seller's workspace in tabs. Brand: status, reason and profile. Products: the brand's products with their catalog state, Add, Edit, Hide and Unhide. Orders: the brand's orders with a next-status button. Reviews: the brand's reviews with one reply each. | `tabControl.SelectedIndexChanged` loads the tab; `btnNextStatus.Click`; `btnReply.Click` |
| BrandProfileForm | Submit, resubmit or edit the brand and its images. Asks before sending an Approved brand back to Pending. | `btnBrowseProof.Click`, `btnBrowseId.Click`, `btnSubmit.Click` |
| ProductEditForm | Add or edit a product. The origin tag decides whether the province list or the "Made in" country box shows. | `cboOriginTag.SelectedIndexChanged`, `btnSave.Click` |
| AdminMainForm | Pending brands tab: the oldest Pending brand first, its proof and owner-ID images side by side, Approve, and Reject with a reason. | `dgvPending.SelectionChanged`, `btnApprove.Click`, `btnReject.Click` |

---

## 6. Implementation

### 6.1 Creating the Windows Forms Project

The solution holds three projects, all targeting .NET 10:

| Project | Type | Purpose |
| --- | --- | --- |
| TatakPinoy | Windows Forms app (`net10.0-windows`) | The application |
| TatakPinoy.SeedGenerator | Console app | Writes `create-and-seed.sql` and the demo images from CSV files |
| TatakPinoy.Tests | xUnit test project | Unit and integration tests |

The project file sets high-DPI support (`PerMonitorV2`) and the default font (Segoe UI 10 pt), which `ApplicationConfiguration.Initialize()` applies when the app starts. The `Images` folder and `appsettings.json` are copied next to the program when it is built.

### 6.2 Designing the Forms

All forms share one `Theme` class that holds the colors (a deep blue, #0038A8, as the main color), the fonts (Segoe UI) and the spacing, so every screen looks alike (NFR-08). Each main form has the same blue header with the app name, the user's name and [Log out]. Input forms put labels on the left and inputs on the right, and show each error in red directly beside its field (NFR-06). Lists use a grid on the left with the selected item's details on the right (Figure 1).

![Figure 1. A seller's Orders tab: the shared header, tabs, the order list and the selected order's details](images/14-seller-orders.png)

### 6.3 Connecting to the Database

The connection string lives in one file, `appsettings.json`, next to the program (NFR-02):

```json
{
  "ConnectionStrings": {
    "TatakPinoy": "Server=localhost;Database=TatakPinoy;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=5"
  }
}
```

At start-up, `Program.cs` loads it through the `AppConfig` class and opens a test connection. If the database cannot be reached, the app explains how to rebuild it and closes. Every repository then opens its own `SqlConnection` with this string and passes every value as a SQL parameter, never by joining strings (NFR-04).

### 6.4 Implementing CRUD Operations

| Table | Create | Read | Update | Delete |
| --- | --- | --- | --- | --- |
| Users | Sign up | Log in | — | — |
| Brands | Submit for verification | Brand tab, brand pages, Admin list | Edit and resubmit; Admin approve or reject | Never: a brand changes status instead |
| Products | Add product | Catalog, product page, Products tab | Edit; hide or unhide | Never: hidden instead, so old orders keep their products |
| CartItems | Add to cart | Cart | Change quantity | Remove a line; emptied at checkout |
| Orders, OrderItems, OrderStatusHistory | Checkout | My Orders, seller's Orders tab | Status changes, each adding a history row | Never: cancelled instead |
| Reviews | Post a review | Product page, seller's Reviews tab | Add the one seller reply | Never: reviews are permanent |

Placing an order is the most important write. It runs in one transaction, and the stock is taken by a guarded `UPDATE` that changes nothing when too little stock is left, so two buyers can never buy the last item twice:

```csharp
using var transaction = connection.BeginTransaction(); // disposing without Commit rolls back
// ... read the cart and refuse unavailable items ...
foreach (var line in quote.Orders.SelectMany(o => o.Lines))
{
    if (!ProductRepository.TakeStock(connection, transaction, line.ProductId, line.Quantity))
    {
        var left = ProductRepository.StockOf(connection, transaction, line.ProductId);
        transaction.Rollback();
        return new PlaceOrderResult.Short(line.ProductName, left);
    }
}
// ... insert one order per brand, its items and its first status ...
CartItemRepository.ClearForBuyer(connection, transaction, buyerUserId);
transaction.Commit();

// ProductRepository.TakeStock
using var command = new SqlCommand(
    "UPDATE Products SET Stock = Stock - @qty WHERE ProductId = @id AND Stock >= @qty",
    connection, transaction);
command.Parameters.Add("@qty", SqlDbType.Int).Value = quantity;
command.Parameters.Add("@id", SqlDbType.Int).Value = productId;
return command.ExecuteNonQuery() == 1;
```

### 6.5 Implementing Button and Event Functions

The app is event-driven: nothing happens until the user acts, and each control's event calls one method. The catalog is the clearest example. Typing in the search box, picking a category or region, or ticking an origin tag all raise the same handler, which runs one query and redraws the cards (FR-13, FR-14):

```csharp
txtSearch.TextChanged += Filter_Changed;
cboCategory.SelectedIndexChanged += Filter_Changed;
cboRegion.SelectedIndexChanged += Filter_Changed;
chkPhMade.CheckedChanged += Filter_Changed;

private void Filter_Changed(object? sender, EventArgs e)
{
    if (!_resetting)
        ApplyFilters();
}

private void ApplyFilters()
{
    IReadOnlyList<CatalogItem> items;
    try
    {
        items = _products.Search(BuildFilter()); // one parameterised query
    }
    catch (SqlException)
    {
        Theme.ShowStatus(lblStatus, InputChecks.CatalogRefreshFailed, failed: true);
        return;
    }
    // ... show the product cards in the returned order ...
    lblCount.Text = Theme.Count(items.Count, "product", "products");
    layoutEmpty.Visible = items.Count == 0;
}
```

Other key events: `cboProvince.SelectedIndexChanged` on the checkout enables Place Order once a province is picked; `btnNextStatus.Click` on the seller's Orders tab moves an order one step through `OrderStatusService`; and `btnCheckCode.Click` on the login form looks up a product code and opens its origin card.

### 6.6 Input Validation

Every form checks its fields before saving, shows each error in red beside its field, keeps what the user typed, and moves the focus to the first wrong field (NFR-06). The checks live in the `InputChecks` and `ProductChecks` rule classes, so the tests can call them directly.

| Form | Main checks |
| --- | --- |
| SignUpForm | Name required; email format and not already used; password at least 8 characters and confirmed; Philippine mobile number |
| BrandProfileForm | Every field required except the logo; length limits; PNG or JPG images only |
| ProductEditForm | Name, category and description required; price above ₱0.00 and at most ₱100,000; stock 0 to 10,000; "Made in" never the Philippines for PH-Designed or Disclosed Import |
| CartForm, ProductDetailForm | Quantity at least 1 and never above the stock |
| CheckoutForm | Street address required; Place Order disabled until a province is picked |
| ReviewForm | The four review quality checks, run on every change |
| AdminMainForm | A reason is required to reject a brand |
| LoginForm | A product code is required before checking it |

The database is the last line of defence: its CHECK and UNIQUE constraints refuse any value the forms might have missed.

The review form shows live validation best. Changing either rating or the text runs the quality check again, shows the first failing hint, and enables Submit only when every check passes (FR-25):

```csharp
ratingProduct.ValueChanged += Review_Changed;
ratingDelivery.ValueChanged += Review_Changed;
txtReview.TextChanged += Review_Changed;

private void Review_Changed(object? sender, EventArgs e) => ValidateReview();

private void ValidateReview()
{
    lblCount.Text = InputChecks.ReviewLength(txtReview.Text.Trim().Length);
    var result = ReviewQualityCheck.Evaluate(ratingProduct.Value, ratingDelivery.Value, txtReview.Text);
    var hint = result.Hint ?? InputChecks.ReadyToPost;
    Theme.ShowStatus(lblHint, hint, failed: !result.Passed);
    btnSubmit.Enabled = result.Passed;
}
```

---

## 7. Testing

### 7.1 Testing Approach

The app was tested in two ways:

- **Automated tests (xUnit).** *Unit tests* call the rule classes directly, with no form or database. *Integration tests* run the repositories and transactions against a separate test database, `TatakPinoy_Test`, which is rebuilt on every run so the demo data is never touched. *Seed tests* check the demo data and the generated script.
- **Manual tests.** Each acceptance criterion in Section 2.5 was walked through in the running app with the demo accounts.

### 7.2 What Was Tested

| Area | Automated tests | Manual tests |
| --- | --- | --- |
| Login and accounts | Password hashing and checking; sign-up field checks; duplicate email; login for each role | Log in as each role; wrong password shows "Wrong email or password."; log out |
| Add, edit and delete | Adding and editing products; hiding; cart add, change and remove; cancelling an order; posting a review and a reply | Add and edit a product as an Approved seller; change and remove cart lines; cancel a Placed order |
| Database | Table constraints; the checkout transaction and its rollback when stock runs out; status changes; changes refused on an out-of-date screen | Place a 2-brand order and check the stock and the empty cart; rebuild the database from the script |
| Input validation | Every field check; the four review quality checks; product origin checks | Leave required fields blank; enter a bad email; post a filler-only review |
| Business rules | Fees and rounding; shipping; the order status table; brand status rules; origin card text | Follow one order from Placed to Completed |

### 7.3 Sample Test Cases

| # | Test | Steps | Expected result | Result |
| --- | --- | --- | --- | --- |
| 1 | Wrong password | Log in as ana.reyes@tatakpinoy.test with a wrong password | "Wrong email or password." and no main form opens | Pending |
| 2 | Pending seller | Log in as lani.bernardo@tatakpinoy.test and open Products | Add Product is disabled with "Waiting for verification" | Pending |
| 3 | Reject without a reason | As the Admin, select a Pending brand and click Reject with the reason empty | "Enter a reason for rejecting this brand." and the brand stays Pending | Pending |
| 4 | Filter by origin and region | As a buyer, tick PH-Made and pick Brand from: Cordillera Administrative Region (CAR) | Only PH-Made products from CAR brands show | Pending |
| 5 | No match | Search for "zzz" | "No products match these filters" | Pending |
| 6 | Two-brand checkout | Check out a cart holding products from two brands with GCash | Two orders, both Paid; stock drops; the cart is empty | Pending |
| 7 | Filler-only review | Review a Completed order's item with "mabilis dumating, maayos packaging, salamat rider!" | Hint "Tell others about the fit, material or quality." and Submit stays disabled | Pending |
| 8 | Check a product code | On the login form, check TP-000001 | The origin card for Inabel Tote Bag with today's date | Pending |

### 7.4 Test Results

- **Automated:** 861 tests, all passing (546 unit, 241 integration, 74 seed), on December 2, 2026.
- **Manual:** to be recorded after the final test run.

### 7.5 Known Issues

To be recorded after the final test run.

---

## 8. User Guide

### 8.1 Starting the Application

1. Make sure SQL Server is running on the computer.
2. From the project folder, build the demo database with `sqlcmd -S localhost -E -C -i database/create-and-seed.sql`. This deletes and recreates the `TatakPinoy` database, so it always starts with only the demo data.
3. Run `TatakPinoy.exe`. The login form opens. If the database cannot be reached, the app says so and shows the command above.

### 8.2 Logging In

Enter an email and password and click **Log in**, or press Enter. New users click **Sign up** and choose Buyer or Seller. Every demo account uses the password `TatakPinoy2026!`.

| Role | Email |
| --- | --- |
| Admin | admin@tatakpinoy.test |
| Seller with an Approved brand (Habi Co.) | liza.bautista@tatakpinoy.test |
| Seller with a Pending brand (Lupa Ceramics) | lani.bernardo@tatakpinoy.test |
| Seller with a Rejected brand (Kopya Trading) | jerry.tan@tatakpinoy.test |
| Seller with a Suspended brand (Lakbay Shades) | noel.sarmiento@tatakpinoy.test |
| Buyer | ana.reyes@tatakpinoy.test |

![Figure 2. The login form, with the "Check a product code" box below](images/01-login.png)

### 8.3 Using the Main Features

**Getting a brand verified (Seller).** On the **Brand** tab, click the button to submit your brand and fill in the profile: brand name, owner name, province, DTI and BIR COR numbers, a proof image and a sample owner-ID image. The brand becomes Pending. Until the Admin approves it, **Add Product** on the Products tab is disabled with "Waiting for verification" (Figure 3). If the brand is rejected, the Brand tab shows the reason and lets you edit and resubmit.

![Figure 3. A Pending seller's Products tab](images/03-seller-pending.png)

**Approving a brand (Admin).** The **Pending brands** tab lists Pending brands, oldest first. Select one to see its details and its proof and owner-ID images side by side. Click **Approve**, or type a reason and click **Reject** (Figure 4).

![Figure 4. The Admin's Pending brands tab](images/04-admin-pending.png)

**Finding products (Buyer).** The catalog opens after logging in. Type in the search box or use the filters on the left; the products update as you type or click (Figure 5). **Clear filters** shows everything again. Click a product card to open its page, which shows its details, origin, stock, reviews and QR code (Figure 6). Click the brand's name to read its story.

![Figure 5. The catalog filtered to PH-Made products from CAR brands](images/06-catalog-filtered.png)

![Figure 6. A product page with its QR origin card](images/07-product-detail.png)

**Buying (Buyer).** On a product page, choose a quantity and click **Add to cart**. Click **Cart (n)** in the header to review the cart, change quantities or remove items (Figure 7), then click **Checkout**. Enter the street address, pick the delivery province and the payment method, and check the order for each brand (Figure 8). Click **Place Order**. GCash and Card show a simulated confirmation; no real money moves.

![Figure 7. A cart holding products from two brands](images/08-cart.png)

![Figure 8. Checkout: one order per brand, each with its own shipping and total](images/09-checkout.png)

**Tracking orders and reviewing (Buyer).** Click **My Orders** in the header. Select an order to see its items, money and status history (Figure 9). **Cancel order** works while the order is Placed; **Confirm received** works once it is Delivered and completes it. For a Completed order, click **Review** beside an item, choose both ratings and describe the product. **Submit** stays disabled until the review passes the quality check, and the hint in red says what is missing (Figure 10).

![Figure 9. My Orders with a Completed order selected](images/10-my-orders.png)

![Figure 10. The review form refusing a review that only praises the delivery](images/11-review-filler.png)

**Handling orders and reviews (Seller).** On the **Orders** tab, select an order and click the next-status button, such as **Mark as Packed** (Figure 1). On the **Reviews** tab, select a review and click **Reply** to post one public reply (Figure 11). Neither the seller nor anyone else can edit or delete a review.

![Figure 11. The seller's Reviews tab](images/13-seller-reviews.png)

**Checking a product's origin (anyone).** Scan the QR code on a product page (Figure 6) with a phone camera to read its origin card. Or, on the login form, type the code printed under the QR code (for example TP-000001) and click **Check**, with no login needed. The card shows today's status of the brand (Figure 12).

![Figure 12. The origin card shown by "Check a product code"](images/02-origin-card.png)

### 8.4 Exiting the Application

Click **Log out** on any main form to return to the login form. Closing the login form, or closing a main form with its close box, ends the application.

---

## 9. Maintenance / Future Improvements

### 9.1 Known Limitations

- The app runs on one PC with one local database; it is not an online, multi-user system.
- Payments, ID checks and DTI and BIR checks are simulated.
- Shipping is a flat ₱60 per brand order; the zone rates are not yet used for new orders.
- The review quality check is a nudge against padded reviews, not a full detector.
- Suspending brands and products is possible only through the demo data, because the Admin screens for it were deferred.
- The seller's Dashboard tab and the Admin's Reports and Summary tabs show "Coming in a later update."

### 9.2 Possible Improvements

**The deferred requirements, in planned order.**

- Seller tools: a margin calculator (FR-31), a sales dashboard with net earnings (FR-30), and saving a product's QR code as a PNG for packaging (FR-33).
- Marketplace extras: rebrand reports from buyers and the Admin's dismiss, suspend and reinstate actions (FR-28, FR-29); sorting the catalog (FR-15); zone-based shipping (FR-36).
- A "Where your peso goes" panel at checkout (FR-20) and a platform summary for the Admin (FR-35).

**Larger improvements.** Real payment gateways; courier integration and live tracking; disputes and refunds; and an online version with a shared server so many users can use it at once.

### 9.3 How to Modify or Update the System

- **Shipping rates** live in one class, `ShippingZoneCalculator`; turning on zone shipping means calling it from `CheckoutQuote` instead of the flat fee.
- **Fixed lists** (categories, regions and provinces, origin tags, filler phrases) are in the `Rules` folder.
- **Demo data** is edited in the CSV files in `seed/`. Then regenerate the script with `dotnet run --project TatakPinoy.SeedGenerator` and rebuild the database with the `sqlcmd` command in Section 8.1. The generator refuses invalid data and says which file, row and value is wrong.
- **A new table** needs its definition in `database/schema.sql`, a model class in `Models`, and a repository in `Data`.
- **Before a demo,** rebuild the database from the script so it holds only the demo data.
- **After any change,** run `dotnet test TatakPinoy.slnx`; every test must pass.
