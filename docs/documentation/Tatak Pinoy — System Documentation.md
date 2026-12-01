<!--
Draft of the finals documentation (Event-Driven Programming and ADET), following
E-Commerce_System_Format.pdf with a Requirements Analysis section added as Section 2.
Final format: Times New Roman 12 pt, 1.5 line spacing, exported to .docx at the end.

Sources: main specs in openspec/specs/ and the code for what the app does; the SRS (v1.7)
for the overview and requirements; docs/adr/ for design decisions; docs/flows/ and the tests
for the user guide and testing. Sections 6–9 are written after changes 6–9 and the final pass.
Every "Status" column and every "(planned)" mark must be updated in the final pass.
-->

# Tatak Pinoy

A Verified Filipino-Brand Marketplace

Adolf James Urian

Event-Driven Programming · Application Development and Emerging Technologies (ADET)

December 2026

---

## 1. Project Overview

### 1.1 System Name

**Tatak Pinoy** ("Filipino brand"). The name belongs to the app only; it is not linked to any government program.

### 1.2 Purpose

Filipino shoppers want to support local brands, but they cannot tell a genuine local maker from a reseller of rebranded imports, and they no longer trust marketplace reviews. Small Filipino brands, in turn, are buried under cheap imports and high platform fees.

Tatak Pinoy is a Windows desktop marketplace that answers both problems. Only brands that have proven they are Filipino-owned can sell, every product states honestly where it was made, and reviews come only from buyers who received the product. A QR origin card on each product lets anyone check its origin with a phone camera, with no app or internet needed.

### 1.3 Main Features

- **Verified seller onboarding.** A seller submits their brand with DTI and BIR COR numbers, an ownership proof image and a sample owner-ID image. The Admin approves or rejects it, and only Approved brands carry the "✔ Verified Filipino-Owned" badge and can sell.
- **Honest origin tags.** Every product carries one origin tag, PH-Made, PH-Designed or Disclosed Import, with the province or country where it was made.
- **Local-first catalog.** Live search, and filters by category, brand region ("Brand from"), origin tag and price range, with a product page and a brand story page.
- **Cart and simulated checkout.** One order per brand, COD, GCash or Card (simulated), stock taken in one all-or-nothing transaction.
- **Order tracking.** Buyers see each order's status history, cancel while Placed and confirm receipt; sellers move orders Placed → Packed → Shipped → Delivered.
- **Trustworthy reviews.** Verified-purchase reviews with separate Product and Delivery ratings, a live quality check against padded reviews, and no way for anyone to edit or delete them.
- **QR origin card (the emerging-technology element).** A plain-text QR on each product page, and a "Check a product code" box on the login form that shows a product's current origin card without logging in.
- **Seller and admin tools (planned).** Margin calculator, sales dashboard and printable QR for sellers; rebrand reports, suspensions and a platform summary for the Admin.

### 1.4 Target Users

| User | Who they are | What they use the app for |
| --- | --- | --- |
| Buyer | Shoppers who want genuine Filipino products, mainly fashion, beauty, footwear and crafts | Browse and filter the catalog, check out, track orders, review purchases |
| Seller | Small Filipino-owned brands | Get verified, list products with honest origin tags, fulfil orders |
| Admin | The one platform operator | Verify brands and handle rebrand reports |

---

## 2. Requirements Analysis

This section records how the requirements were gathered, analysed and prioritised. The full specification is the project's Software Requirements Specification (SRS v1.7); the requirement IDs below (FR, NFR, US) are the same as in the SRS.

### 2.1 Problem Analysis and Research Basis

Every Must-have feature answers a complaint that came up repeatedly in Philippine Reddit discussions from about 2023 to 2026 (r/ShopeePH, r/phinvest, r/Philippines, r/beautytalkph, r/fashionph). The research was gathered with Gemini and then reviewed for strength of evidence.

| Finding | Threads | Feature it drives |
| --- | --- | --- |
| "Local" brands caught reselling Alibaba or Shopee items at 3–4× markup | 11 | Verified Filipino-Owned badge; origin tag; rebrand reports |
| Fake, coin-farmed and seller-pressured reviews | 10 | Verified-purchase reviews with a quality check; sellers cannot delete |
| Hard to find good local shops; buyers build their own lists | 7 | Catalog filters by region, origin tag and category; brand story pages |
| Buyers want sellers to disclose import sourcing | 4 | Required origin tag, including "Disclosed Import" |
| Requests for product-only reviews, separate from delivery | 6 | Split rating: Product vs. Delivery |
| Sellers report total platform deductions of about 20–25% | 9 | Flat, visible 5% platform fee; seller margin calculator |

**Legal basis for seller checks.** The implementing rules of the Internet Transactions Act (RA 11967) require e-marketplaces to collect each merchant's BIR Certificate of Registration, IDs and contact details. The app simulates these checks. Because government IDs are sensitive personal information under the Data Privacy Act (RA 10173), sellers upload a sample image only, never a real ID.

**Limits of the evidence.** Reddit posts are self-selected opinions, not a survey; buyer complaints come mostly from r/ShopeePH; fee figures are sellers' own estimates. Courier problems (COD scams, parcel theft) were common but cannot be solved by a single-PC app, so they are out of scope.

### 2.2 Stakeholders and User Roles

One login form serves all three roles and opens a different main form for each.

| Role | Can do | Cannot do |
| --- | --- | --- |
| Buyer | Browse, search, filter, view brand stories, use the cart, check out, track orders, review completed orders, report a suspected rebrand | Sell, approve brands, edit others' reviews |
| Seller | Register one brand, submit ownership proof, manage own products and stock, update own order statuses, reply to reviews, view sales and the margin calculator | Sell before approval, delete or edit reviews, see buyer phone numbers or emails, unhide a product the Admin suspended |
| Admin | Approve or reject brands, review rebrand reports, suspend or reinstate brands, suspend products, view the platform summary | Place orders or post reviews |

The Admin account is pre-seeded. Buyers and sellers sign up themselves. A seller account has exactly one brand.

### 2.3 Functional Requirements

The app has 36 functional requirements, prioritised with MoSCoW: 27 Must, 7 Should and 2 Could. Every Must is built before any Should.

| ID | Module | Requirement | Priority | Status |
| --- | --- | --- | --- | --- |
| FR-01 | Accounts | Sign up as Buyer or Seller with name, email, password and phone | Must | Built |
| FR-02 | Accounts | Log in and open the main form for the user's role | Must | Built |
| FR-03 | Accounts | Store passwords hashed, never as plain text | Must | Built |
| FR-04 | Accounts | Log out from any main form | Must | Built |
| FR-05 | Verification | Seller submits the brand profile with DTI and BIR COR numbers, a proof image and a sample owner-ID image; the region is filled from the province | Must | Built |
| FR-06 | Verification | A brand stays Pending until the Admin decides; the seller cannot list products until Approved | Must | Built |
| FR-07 | Verification | Admin views pending brands with their proof and owner-ID images, and approves or rejects with a reason | Must | Built |
| FR-08 | Verification | Approved brands show the "Verified Filipino-Owned" badge on product cards, product pages, brand pages, the seller's Brand tab and the origin card | Must | Built |
| FR-09 | Verification | A Rejected or Pending seller edits and resubmits; editing a verified field of an Approved brand sends it back to Pending | Must | Built |
| FR-10 | Products | Seller adds, edits and hides products, each with a required origin tag and its province or "Made in" country | Must | Built |
| FR-11 | Products | Stock drops when an order is placed and returns if cancelled; at 0 the product shows "Out of stock" | Must | Built |
| FR-12 | Catalog | Product cards show image, name, price, brand, badge, origin tag and rating, e.g. "4.5 ★ (12 buyers)" | Must | Built |
| FR-13 | Catalog | Search by product or brand name; results update as the user types | Must | Built |
| FR-14 | Catalog | Filter by category, brand region, origin tag and price range, in any combination | Must | Built |
| FR-15 | Catalog | Sort by newest, price or rating | Should | Planned (change 8) |
| FR-16 | Catalog | Product detail page with reviews; brand story page listing the brand's products | Must | Built |
| FR-17 | Cart | Add, change quantity and remove items; totals update live; quantity cannot exceed stock | Must | Built |
| FR-18 | Checkout | Street address, delivery province and payment method; one order per brand; the cart empties | Must | Built |
| FR-19 | Checkout | GCash and Card show a simulated confirmation and mark the order Paid; COD stays Unpaid until Delivered | Must | Built |
| FR-20 | Checkout | "Where your peso goes" panel: the brand's 95%, the platform's 5% and the courier's shipping fee | Could | Planned (change 9) |
| FR-21 | Orders | Buyer sees orders with status history and can cancel while Placed | Must | Built |
| FR-22 | Orders | Seller moves orders Placed → Packed → Shipped → Delivered; the buyer confirms receipt to complete | Must | Built |
| FR-23 | Reviews | Review only after an order containing the product is Completed, once per product per order | Must | Planned (change 6) |
| FR-24 | Reviews | Product and Delivery ratings (1–5); averages use each buyer's latest review | Must | Averages and review list built; writing reviews in change 6 |
| FR-25 | Reviews | Live quality check; Submit stays disabled until every check passes | Must | Rule built; review form in change 6 |
| FR-26 | Reviews | One public seller reply per review; no one can edit or delete a buyer's review | Must | Planned (change 6) |
| FR-27 | Reviews | Reviews belong to one exact product; no pooling | Must | Built (display); enforced again in change 6 |
| FR-28 | Reports | Buyer reports a suspected rebrand on a brand or product, with a note | Should | Planned (change 8) |
| FR-29 | Reports | Admin dismisses a report or suspends the product or brand; Admin can reinstate a brand | Should | Planned (change 8) |
| FR-30 | Seller dashboard | Orders by status, total sales and net earnings | Should | Planned (change 7) |
| FR-31 | Seller dashboard | Margin calculator: fee, net profit and margin %, updated live | Should | Planned (change 7) |
| FR-32 | QR origin card | Each product page shows a QR holding the origin card text | Must | Built |
| FR-33 | QR origin card | Seller saves a product's QR as a PNG to print on packaging | Should | Planned (change 7) |
| FR-34 | QR origin card | "Check a product code" on the login form shows the current origin card, no login needed | Must | Built |
| FR-35 | Admin | Platform summary: users, brands by status, total orders | Could | Planned (change 9) |
| FR-36 | Checkout | Zone-based shipping by brand region and delivery province (₱60 / ₱90 / ₱130); without it, a flat ₱60 | Should | Planned (change 8); flat ₱60 built |

### 2.4 Non-Functional Requirements

| ID | Area | Requirement | How the app meets it |
| --- | --- | --- | --- |
| NFR-01 | Platform | C# Windows Forms on .NET 10, Windows 10 or 11 | All projects target `net10.0-windows` |
| NFR-02 | Data | SQL Server, one create-and-seed script, connection string in one config file | `database/create-and-seed.sql`, generated from CSV files; `appsettings.json` |
| NFR-03 | Performance | Search and filters refresh in under 1 second with 100 products | Each change runs one parameterised catalog query that returns listed products only |
| NFR-04 | Security | PBKDF2 with SHA-256 (600,000 iterations) and a per-user salt; parameterised SQL only | `PasswordHasher`; every repository uses `SqlParameter` |
| NFR-05 | Privacy | Sellers never see buyer phone numbers or emails; owner-ID images visible only to the Admin | Seller order views select name and address only |
| NFR-06 | Validation | Required fields, number ranges and email format checked before saving, error beside the field | `InputChecks` and per-field error labels |
| NFR-07 | Reliability | Placing an order saves in one transaction; on error nothing is saved | `CheckoutService` with one `SqlTransaction` |
| NFR-08 | Usability | Consistent layout; no screen more than 3 clicks from the role's main form | Shared `Theme` class and `MainForm` header |
| NFR-09 | Usability | Calm storefront: no autoplay media, no pop-up promos | No animation; stock stated as a fact |
| NFR-10 | Maintainability | Forms, Models and Data folders; one class per table | Plus a `Rules` folder for business rules (Section 5) |
| NFR-11 | Demo data | 15–20 brands in every status, 60+ products, orders in every status, reviews | 18 brands, 70 products, 31 orders, 19 reviews |
| NFR-12 | Data | PNG or JPG images copied into the app's Images folder, stored as relative paths | `ImageStore` |

### 2.5 Business Rules

The analysis turned the requirements into exact rules, so that the code and the test cases can follow them without interpretation.

**Origin tags.** Pick the tag by asking first where the product was physically made, then who designed it.

| Tag | Meaning | Extra field |
| --- | --- | --- |
| PH-Made | Made in the Philippines, by the brand or any local partner | Province where made |
| PH-Designed | Designed by the brand, made abroad by a partner manufacturer | "Made in" country (not the Philippines) |
| Disclosed Import | Not designed by the brand; bought finished from abroad and resold | "Made in" country (not the Philippines) |

Disclosed Import products are allowed. A *rebrand violation* is a false origin tag or a brand that is not actually Filipino-owned.

**Brand verification states.** A brand is Pending, Approved, Rejected or Suspended.

- A new brand starts Pending. A Pending or Rejected brand can be edited and resubmitted, and becomes Pending.
- The Admin sets a Pending brand to Approved or Rejected; a rejection needs a reason.
- An Approved brand that edits a verified field (brand name, owner name, province, DTI no., BIR COR no., proof image or owner-ID image) goes back to Pending, and its products leave the catalog. Story and logo edits keep the status.
- The Admin can suspend an Approved brand and reinstate a Suspended one, each with a reason. Existing orders continue; cart items become "Unavailable".
- Only Approved brands appear in the catalog and show the badge.

**Product visibility.** A product is listed only when the seller has not hidden it, the Admin has not suspended it and its brand is Approved. An unlisted product shows "Unavailable" in carts and blocks checkout; orders already placed for it continue.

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

- Platform fee = 5% of the item subtotal, rounded to 2 decimals with halves rounded away from zero.
- Order total (what the buyer pays) = item subtotal + shipping. The fee is never added to the buyer's total.
- Seller net earnings = item subtotal − platform fee. Shipping passes through to the courier.
- Shipping is a flat ₱60 per brand order, or by zone once FR-36 is built: ₱60 within the same region, ₱90 within the same island group, ₱130 across island groups.

**Placing an order (one transaction).** (1) Unlisted items block checkout, named. (2) Stock is taken only if enough remains; otherwise everything rolls back and the buyer is told which item is short. (3) One order per brand is inserted with its items and first status-history row. (4) The cart is emptied. (5) Commit; on any error nothing is saved.

**Review quality check.** The checks run in order and the first failure's hint shows: (1) both ratings chosen; (2) at least 40 characters after trimming; (3) no letter repeated 5 or more times in a row, ignoring case; (4) at least 20 letters or digits left after removing the filler phrases ("mabilis dumating", "salamat po" and 19 others). Submit is enabled only when all four pass.

**QR origin card format.**

```
TATAK PINOY ORIGIN CARD
Code: TP-000123
Brand: Habi Co. — Verified Filipino-Owned
Origin: PH-Made — Benguet
Brand region: CAR
Status as of: 2026-12-03
Check this code in the Tatak Pinoy app for the current status.
```

### 2.6 User Stories and Acceptance Criteria

Six user stories cover the demo path. Each acceptance criterion is a test case on the manual checklist (Section 7).

| ID | Story | Key acceptance criteria |
| --- | --- | --- |
| US-01 | As a brand owner, I want to prove my brand is Filipino-owned so buyers trust my products. | Submitting shows Pending; a Pending brand's Add Product is disabled with "Waiting for verification"; a Rejected seller sees the reason and can resubmit |
| US-02 | As the admin, I want to check ownership proof before a brand can sell. | Approving shows the badge on its products; rejecting with an empty reason is refused |
| US-03 | As a shopper, I want to find products made in the Philippines by brands from a region I care about. | "PH-Made" + "Brand from: CAR" shows only those products; search updates on each keystroke; no match shows "No products match these filters" |
| US-04 | As a shopper, I want to pay by COD or GCash and see my order. | A 2-brand cart makes 2 orders, stock drops and the cart empties; GCash shows a simulated confirmation and Paid; a quantity above stock is refused; Place Order is disabled until a province is picked |
| US-05 | As a shopper, I want my review to help others. | Review hidden until Completed; a filler-only review keeps Submit disabled; the seller can reply but not edit or delete |
| US-06 | As a shopper holding the product, I want to confirm where it came from. | The product page QR scans on a phone; the code checked on the login form shows the same card with the current status |

Each story has a wireflow (a diagram plus a step-by-step spec) whose step IDs, such as `US04-S5`, are the manual test steps.

### 2.7 Constraints, Assumptions and Scope

**Constraints and assumptions.**

- One developer, who also handles data, testing, design and documentation, in two to three days.
- Runs on Windows against a Microsoft SQL Server database managed in SSMS, as the instructor requires; no internet services.
- Developed and demonstrated on the same laptop.
- Payments are simulated (COD, GCash, Card); no real money moves.
- Seller ID checks use sample images; no real government IDs are collected.

**Out of scope.**

| Excluded | Reason |
| --- | --- |
| Real payment gateways | Need merchant accounts and internet; simulated instead |
| Courier integration, live tracking, escrow | Courier fraud happens outside the app |
| Live or weight-based shipping rates | Need internet or per-product weights; zones use regions the app already has |
| Disputes and refunds | Too large for a three-day build |
| Tax computation and BIR forms | Complex rules, easy to get wrong |
| Vouchers, coins, flash sales | Research shows these erode trust |
| Chat and live video | Heavy to build; buyers complained about autoplay noise |
| Online multi-user access | The course requires Windows Forms on one PC |
| Real DTI or BIR lookup | No public API; the Admin checks the proof image by eye |
| Collecting real government IDs | Sensitive personal information under RA 10173 |
| A complete low-effort review detector | A language-understanding problem; the quality check is a nudge |

### 2.8 Prioritisation and Build Plan

The requirements were split into nine OpenSpec changes, each with its own specification, design, tasks, tests and manual checklist.

| # | Change | Requirements | Day |
| --- | --- | --- | --- |
| 1 | Foundation | NFR-02, NFR-10, NFR-11, NFR-12 | 1 |
| 2 | Accounts and brand verification | FR-01–09 | 1 |
| 3 | Products and catalog | FR-10–14, FR-16 | 1 |
| 4 | QR origin card and cart | FR-32, FR-34, FR-17 | 2 |
| 5 | Checkout and orders | FR-18, FR-19, FR-21, FR-22, NFR-07 | 2 |
| 6 | Reviews | FR-23–27 | 2 |
| 7 | Seller tools (Should) | FR-31, FR-30, FR-33 | 3 |
| 8 | Marketplace extras (Should) | FR-28–29, FR-15, FR-36 | 3 |
| 9 | Could items | FR-20, FR-35 | 3 |

If the build falls behind, Should and Could items are dropped in this order: FR-35, FR-20, FR-36, FR-15, FR-28 and FR-29 together, FR-33, FR-30, FR-31.

---

## 3. System Requirements

These are the requirements for running the app. The demo laptop exceeds all of them.

| Item | Minimum | Recommended | Notes |
| --- | --- | --- | --- |
| Windows version | Windows 10 or Windows 11, 64-bit | Windows 11 | .NET 10 and SQL Server 2025 both support Windows 10 and 11 |
| Processor | x64, 1.4 GHz | x64, 2.0 GHz or faster | SQL Server's minimum |
| Memory (RAM) | 4 GB | 8 GB | SQL Server Express itself needs 512 MB minimum, 1 GB recommended; the rest is Windows and the app |
| Storage | 7 GB free | 10 GB free | SQL Server setup needs 6 GB free on the system drive; the app with its images is about 10 MB; the demo database is about 16 MB |
| Display | 1280 × 720 | 1920 × 1080 at 125% | Main forms open maximised with a 1280 × 720 minimum |
| .NET | .NET 10 Desktop Runtime (x64) | — | Needed to run the app; the .NET 10 SDK is needed to build it |
| Database | Microsoft SQL Server 2025 Express | — | Developer edition also works; the demo laptop runs 2025 Developer |
| Other software | SQL Server Management Studio (SSMS) and the `sqlcmd` tool | — | To build, inspect and rebuild the database |
| Phone (optional) | Any phone whose stock camera app reads QR codes | — | To scan the origin card; no app or internet needed |

The app connects with Windows authentication to the default instance on `localhost`, so no SQL login needs to be created.

---

## 4. Development Tools

| Tool | Version | Used for |
| --- | --- | --- |
| Visual Studio Community 2026 | 18.12 | Designing the forms and debugging |
| C# | C# 14 (with .NET 10) | All application code |
| Windows Forms (.NET) | .NET 10 (`net10.0-windows`) | The user interface |
| .NET SDK | 11.0.100, building for .NET 10 | Building and testing from the command line |
| Microsoft SQL Server | 2025 Developer (17.0) | The database |
| SQL Server Management Studio | 22 | Inspecting and managing the database |
| Git and GitHub | — | Version control, one branch per change |
| OpenSpec | — | Specifications and the per-change plan |

**NuGet packages.**

| Package | Version | Project | Why |
| --- | --- | --- | --- |
| Microsoft.Data.SqlClient | 8.0.0 | App, tests | Connecting to SQL Server with parameterised commands and transactions |
| QRCoder | 1.9.0 | App, seed generator | Drawing the origin card QR code |
| xUnit | 2.9.3 | Tests | Unit and integration tests |
| xunit.runner.visualstudio | 3.1.4 | Tests | Running tests in Visual Studio and `dotnet test` |
| Microsoft.NET.Test.Sdk | 17.14.1 | Tests | Test host |
| coverlet.collector | 6.0.4 | Tests | Code coverage |

No ORM is used. Data access is plain ADO.NET so that the SQL, including the guarded stock update, is visible and graded directly.

---

## 5. System Design

### 5.1 System Architecture

Tatak Pinoy is a single-user desktop application with a layered design. The forms stay thin: they read input, call a rule class or a service, and show the result.

```
┌──────────────────────────────────────────────────────────┐
│ Forms (Windows Forms)                                    │
│ LoginForm, BuyerMainForm, CheckoutForm, SellerMainForm…   │
└───────────────┬──────────────────────────┬───────────────┘
                │                          │
┌───────────────▼──────────────┐ ┌─────────▼────────────────┐
│ Rules (pure C#)              │ │ Data (services and       │
│ PasswordHasher, FeeCalculator│ │ repositories)            │
│ OrderStatusRules,            │ │ CheckoutService,         │
│ ReviewQualityCheck,          │ │ OrderStatusService,      │
│ OriginCardFormatter, …       │ │ one repository per table │
└──────────────────────────────┘ └─────────┬────────────────┘
                                           │ Microsoft.Data.SqlClient
                                 ┌─────────▼────────────────┐
                                 │ SQL Server: TatakPinoy   │
                                 └──────────────────────────┘
```

| Layer | Folder | Responsibility |
| --- | --- | --- |
| Forms | `Forms/` | Windows Forms, user controls (ProductCard, tabs) and the shared `Theme` class |
| Rules | `Rules/` | Business rules as plain static classes that reference neither WinForms nor SQL: password hashing, fees, shipping zones, brand and order status rules, the review quality check, origin card text, field checks |
| Data | `Data/` | One repository per table with parameterised SQL; two services that run one transaction across several tables (`CheckoutService` for placing an order, `OrderStatusService` for status changes); services that pair a save with its image copies or checks (`BrandService`, `ProductService`, `AccountService`); the config reader and the image store |
| Models | `Models/` | One class per table, plus enums whose names equal the database values (Role, BrandStatus, OrderStatus, PaymentMethod, …) |

**Key design decisions** (recorded as Architecture Decision Records):

1. **.NET 10 and Windows Forms.** .NET 10 is the current long-term-support release; the course requires Windows Forms.
2. **Plain SQL repositories, no ORM.** The order transaction depends on one exact guarded statement, `UPDATE Products SET Stock = Stock - @qty WHERE ProductId = @id AND Stock >= @qty`, which an ORM would hide.
3. **Fixed values match the database.** Every listed column has a CHECK constraint, and the C# enum names are spelled exactly like the allowed values, so nothing needs translating.
4. **Money is `decimal`, rounded half away from zero.** C#'s default rounding would make ₱10.10 × 5% come out as ₱0.50 instead of ₱0.51.
5. **Two levels of tests.** Unit tests for the business rules; integration tests for the repositories and the order transaction, run against a separate `TatakPinoy_Test` database.
6. **Business rules outside the forms.** Every Section 2.5 rule lives in a class that tests can call directly.
7. **QR as plain UTF-8.** The QR holds UTF-8 text with no header or byte-order mark, which phone cameras read correctly, including the "—" characters.

### 5.2 Database Used

The app uses one Microsoft SQL Server database, `TatakPinoy`, with nine tables. IDs are `INT IDENTITY`, money is `DECIMAL(10,2)` and dates are `DATETIME2`. Categories, regions, the province-to-region map, origin tags, shipping rates and filler phrases are fixed lists in code, not tables.

| Table | Holds | Notable constraints |
| --- | --- | --- |
| Users | Every account: name, email, password hash and salt, phone, role | Email unique; Role is Buyer, Seller or Admin |
| Brands | A seller's brand: profile, proof and owner-ID image paths, status and reason | One brand per seller; Status is Pending, Approved, Rejected or Suspended; Region filled from the province |
| Products | A brand's products with origin tag, "Made in" place, stock and visibility flags | ProductCode computed as "TP-" + the ID padded to 6 digits; Price > 0; Stock ≥ 0 |
| CartItems | Each buyer's cart lines | One line per product per buyer; Quantity ≥ 1 |
| Orders | One order per brand per checkout, with address, province, payment and money | PaymentMethod COD/GCash/Card; PaymentStatus Unpaid/Paid; six order statuses |
| OrderItems | The products in each order, with the price at checkout | Quantity ≥ 1 |
| OrderStatusHistory | Every status change with its date and time | Same six statuses |
| Reviews | Product and Delivery ratings, text and the seller's reply | One review per order item; ratings 1–5 |
| Reports | Rebrand reports and the Admin's action | Status Open/Dismissed/Actioned; action SuspendProduct/SuspendBrand |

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

The whole database, schema and demo data, is built by one script, `database/create-and-seed.sql`. A small C# seed generator writes that script from the CSV files in `seed/`, checking every value against the app's own rules, and draws the placeholder product images, logos and "SAMPLE — NOT A REAL ID" owner-ID specimens.

### 5.3 List of Forms and Modules

| Module | Forms and controls | Role |
| --- | --- | --- |
| Accounts | LoginForm, SignUpForm | Everyone |
| Origin check | OriginCardDialog (from LoginForm) | Anyone, no login |
| Catalog | BuyerMainForm, ProductCard, ProductDetailForm, BrandStoryForm | Buyer |
| Cart and checkout | CartForm, CheckoutForm | Buyer |
| Orders | MyOrdersForm | Buyer |
| Reviews | ReviewForm (planned) | Buyer |
| Seller workspace | SellerMainForm with Brand, Products, Orders, Reviews (planned) and Dashboard (planned) tabs; BrandProfileForm; ProductEditForm; MarginCalculator panel (planned) | Seller |
| Administration | AdminMainForm with Pending brands, Reports (planned) and Summary (planned) tabs | Admin |

### 5.4 Description of Each Form

| Form | Description | Key events |
| --- | --- | --- |
| LoginForm | Opens first. Logs in by email and password and opens the main form for the user's role. Holds the "Check a product code" box, usable without logging in. | `btnLogin.Click`, Enter in the password box, `btnCheckCode.Click` |
| SignUpForm | Creates a Buyer or Seller account. Shows a note about verification when Seller is chosen, and checks every field before saving. | `rdoSeller.CheckedChanged`, `txtEmail.Leave`, `btnSignUp.Click` |
| OriginCardDialog | Shows a product's origin card with today's status, or "No product has the code …" for an unknown code. | Opened by `btnCheckCode.Click` |
| BuyerMainForm | The catalog: a grid of product cards with live search and filters, and a header with [Cart (n)], [My Orders] and [Log out]. | `txtSearch.TextChanged` and every filter's change event run one `ApplyFilters()`; card `Click` opens the product |
| ProductCard | A reusable user control showing one product's image, name, price, brand, badge, origin tag and rating. Used in the catalog and on brand pages. | `Click`, Enter or Space |
| ProductDetailForm | The product page: details, origin line, stock, reviews, the QR origin card and Add to cart. | `Load` draws the QR; quantity capped at stock; `btnAddToCart.Click`; `lnkBrand.LinkClicked` |
| BrandStoryForm | A brand's logo, story, "Based in" line and all of its listed products. | `Load` fills the story and products |
| CartForm | The buyer's cart grouped by brand, with live totals, quantity edits, Remove, and "Unavailable" or over-stock lines named. | `dgvCart.CellValueChanged`, `btnRemove.Click`, `btnCheckout.Click` |
| CheckoutForm | Street address, delivery province, payment method, and one block per brand order with its shipping and total. Places the order in one transaction. | `cboProvince.SelectedIndexChanged` recalculates shipping and enables Place Order; payment change events update the note; `btnPlaceOrder.Click` |
| MyOrdersForm | The buyer's orders, newest first, with items, money and status history; Cancel while Placed and Confirm received when Delivered. | `dgvOrders.SelectionChanged`, `btnCancelOrder.Click`, `btnConfirmReceived.Click` |
| ReviewForm (planned) | Write a review with Product and Delivery ratings; the quality check runs live. | Text and rating changes run one `ValidateReview()` |
| SellerMainForm | The seller's workspace in tabs. Brand tab: status, reason and profile. Products tab: the brand's products with their catalog state, Add, Edit, Hide and Unhide. Orders tab: the brand's orders with a next-status button. | `tabControl.SelectedIndexChanged` loads the tab; `btnNextStatus.Click` |
| BrandProfileForm | Submit, resubmit or edit the brand and its proof images. Asks before sending an Approved brand back to Pending; locks verified fields while Suspended. | `btnBrowseProof.Click`, `btnBrowseId.Click`, `btnSubmit.Click` |
| ProductEditForm | Add or edit a product. The origin tag decides whether the province list or the "Made in" country box shows. | `cboOriginTag.SelectedIndexChanged`, `btnSave.Click` |
| MarginCalculator (planned) | Price, product cost and packaging cost give the fee, net profit and margin %, live. | Three `TextChanged` events |
| AdminMainForm | Pending brands tab: the oldest Pending brand first, its proof and owner-ID images side by side, Approve and Reject with a reason. Reports and Summary tabs are planned. | `dgvPending.SelectionChanged`, `btnApprove.Click`, `btnReject.Click` |

---

## 6. Implementation

*To be written after changes 6–9. Planned content and sources:*

- **Creating the Windows Forms project:** the solution's three projects (app, seed generator, tests), the `net10.0-windows` target and the high-DPI and default-font settings.
- **Designing the forms:** the shared `Theme` class (colors, Segoe UI 10 pt, spacing), the main-form header, the three-column input grid, error labels beside fields; screenshots.
- **Connecting to the database:** `appsettings.json`, `AppConfig`, the startup database check in `Program.cs`, a repository method as an example.
- **Implementing CRUD operations:** a table of each entity and its operations. Products are hidden rather than deleted, reviews can never be edited or deleted, and orders are cancelled, each because of a business rule; the real deletes are removing a cart line and emptying the cart at checkout.
- **Implementing button and event functions:** the SRS Section 8 events with short code excerpts (`ApplyFilters()`, `cboProvince.SelectedIndexChanged`, `ValidateReview()`), and the checkout transaction.
- **Input validation:** the per-form validation tables from the specs, `InputChecks`, and the database CHECK constraints as the last line of defence.

## 7. Testing

*To be written after the final pass. Planned content and sources:*

- **Login testing:** `AccountServiceTests`, `PasswordHasherTests` and the US-01/US-02 checklist steps.
- **Add/Edit/Delete testing:** product add and edit, cart add, change and remove, order cancel; with the reason products and reviews are not deleted.
- **Database testing:** the integration tests against `TatakPinoy_Test`, schema and constraint tests, the checkout transaction's rollback tests.
- **Input validation testing:** `InputChecksTests`, `ProductChecksTests`, `ReviewQualityCheckTests` and the field-error checklist steps.
- **Test results:** the final test count and the manual checklist results per user story.
- **Known issues:** whatever remains after the final pass, and the iPhone QR scan if still untested.

## 8. User Guide

*To be written after the final pass, from `docs/flows/` with screenshots:*

- **How to start the application:** build the database with `sqlcmd -S localhost -E -C -i database/create-and-seed.sql`, then run `TatakPinoy.exe`.
- **How to log in:** the demo accounts and the shared demo password.
- **How to use each major feature:** one walkthrough per user story (US-01 to US-06), and the seller and admin tools.
- **How to exit the application:** [Log out] returns to the login form; closing the login form or a main form ends the app.

## 9. Maintenance / Future Improvements

*To be written after the final pass. Planned content and sources:*

- **Known limitations:** single PC; simulated payments and ID checks; placeholder shipping rates; the review check is a nudge, not a detector; any dropped Should or Could items.
- **Possible improvements:** the SRS Section 10 items as future work (real payments, courier integration, disputes and refunds, online multi-user access).
- **How the developer can modify or update the system:** shipping rates live in one class; categories, regions and filler phrases are fixed lists in `Rules`; demo data is edited in `seed/` and regenerated; a new table gets a model, a repository and a schema change; rebuild the database from the script before a demo.
