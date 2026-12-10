<!--
Finals documentation (Event-Driven Programming and ADET). Self-contained: it is handed to the
instructor on its own, so it must not depend on other project documents.
PDF: rendered with the md2html script (Times New Roman 12 pt, 1.5 spacing, US Letter).
-->

# Tatak Pinoy

A Verified Filipino-Brand Marketplace

Adolf James Urian  
Homer Dominique Bitmal  
Isiah David Soriano  
Karl Vincent Gapaz

---

## 1. Project Overview

### 1.1 System Name

**Tatak Pinoy** ("Filipino brand"). The name belongs to this app only; it is not linked to any government program.

### 1.2 Purpose

Filipino shoppers want to support local brands, but they cannot easily tell a genuine local maker from a reseller of rebranded imports, and marketplace reviews are often padded or pressured. Small Filipino brands, in turn, compete with cheap imports on platforms that charge them high fees.

Tatak Pinoy is a Windows desktop marketplace built around trust. Only brands whose Filipino ownership has been checked can sell, every product states honestly where it was made, and only buyers who received a product can review it. Every product has an origin card, and anyone can check it by product code without logging in.

### 1.3 Main Features

- **Verified seller onboarding.** A seller submits their brand with DTI and BIR COR numbers, an ownership proof image and a sample owner-ID image. The Admin approves or rejects it. Only Approved brands can sell, and they carry the "✔ Verified Filipino-Owned" badge.
- **Honest origin tags.** Every product carries one origin tag, PH-Made, PH-Designed or Disclosed Import, with the province or country where it was made.
- **Local-first catalog.** Live search; filters by category, brand region ("Brand from"), origin tag and price range; sorting by newest, price or rating; a product page and a brand story page.
- **Cart and simulated checkout.** One order per brand, each with shipping based on the distance between the brand's region and the delivery province, its shipping zone named beside the fee; payment by COD, GCash or Card (simulated); stock is taken in one all-or-nothing database transaction.
- **Order tracking.** Buyers see each order's status history, can cancel while it is Placed and confirm receipt; sellers move orders from Placed to Packed, Shipped and Delivered.
- **Trustworthy reviews.** Only buyers of a completed order can review, with separate Product and Delivery ratings and a live quality check against padded reviews. Sellers can reply once; no one can edit or delete a review.
- **Rebrand reports.** Buyers report a false origin tag or a brand that is not Filipino-owned. The Admin dismisses the report or suspends the product or the brand, and can reinstate a suspended brand.
- **Seller dashboard.** Orders by status, total sales and net earnings, and a live margin calculator.
- **Origin card.** Each product page shows the product code and, on request, the product's origin card: its brand, origin and verification status in plain text. A "Check a product code" box on the login form shows the same card without logging in.

### 1.4 Target Users

| User | Who they are |
| --- | --- |
| Buyer | Shoppers who want genuine Filipino products, mainly fashion, beauty, footwear and crafts |
| Seller | Small Filipino-owned brands, one brand per seller account |
| Admin | The one platform operator, who verifies brands and resolves rebrand reports |

### 1.5 Abbreviations and Terms

| Term | Meaning |
| --- | --- |
| BIR COR | Bureau of Internal Revenue Certificate of Registration, a business's tax registration |
| CAR | Cordillera Administrative Region |
| COD | Cash on delivery |
| CRUD | Create, read, update and delete |
| DTI | Department of Trade and Industry, which registers business names |
| ERD | Entity-relationship diagram, a picture of the database tables and how they relate |
| FR / NFR | Functional requirement / non-functional requirement |
| MoSCoW | A way to rank requirements: Must have, Should have, Could have, Won't have |
| ORM | Object-relational mapper, a library that writes SQL for the program |
| PK / FK / UK | Primary key / foreign key / unique key |
| RA | Republic Act, a Philippine law |
| SSMS | SQL Server Management Studio |
| US | User story |
| Origin tag | PH-Made, PH-Designed or Disclosed Import (Section 2.4) |
| Origin card | The short text that states a product's brand, origin and verification status |

---

## 2. Requirements Analysis

The requirements were analysed in five steps: identifying the users and what each may do; listing the functional requirements and ranking them with MoSCoW; setting the non-functional requirements; turning the requirements into exact business rules; and writing user stories whose acceptance criteria became the test cases. The scope and the build plan followed from the ranking.

### 2.1 Stakeholders and User Roles

One login form serves all three roles and opens a different main form for each. The Admin account is created with the database; buyers and sellers sign up themselves.

| Role | Can do | Cannot do |
| --- | --- | --- |
| Buyer | Browse, search and filter the catalog; view brand stories; use the cart; check out; track, cancel and confirm orders; review completed orders; report a suspected rebrand | Sell, approve brands, edit or delete reviews |
| Seller | Submit one brand for verification; manage its products and stock; move its orders along; reply to reviews; see its sales and work out margins | Sell before approval; edit or delete reviews; see buyers' phone numbers or emails; see reports; unhide a product the Admin suspended |
| Admin | Approve or reject pending brands, after viewing their proof and owner-ID images; resolve rebrand reports; suspend products and brands; reinstate brands | Place orders or post reviews |

### 2.2 Functional Requirements

The app has 35 functional requirements: 27 Must, 6 Should and 2 Could. Every Must was built before any Should, and every Should was built too. Section 2.7 explains the two Deferred Could requirements and the Withdrawn one (FR-33), which is not counted.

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
| FR-15 | Catalog | Sort by newest, price or rating | Should | Built |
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
| FR-28 | Reports | Buyer reports a suspected rebrand on a brand or product, with a note | Should | Built |
| FR-29 | Reports | Admin dismisses a report or suspends the product or brand; Admin can reinstate a brand | Should | Built |
| FR-30 | Seller dashboard | Orders by status, total sales and net earnings | Should | Built |
| FR-31 | Seller dashboard | Margin calculator: fee, net profit and margin %, updated live | Should | Built |
| FR-32 | Origin card | Each product page shows the product code and, on request, the origin card text | Must | Built |
| FR-33 | Origin card | Seller saves a product's QR code as a PNG to print on packaging | — | Withdrawn |
| FR-34 | Origin card | "Check a product code" on the login form shows the current origin card, no login needed | Must | Built |
| FR-35 | Admin | Platform summary: users, brands by status, total orders | Could | Deferred |
| FR-36 | Checkout | Shipping by zone, from the brand's region to the delivery province (₱60 / ₱90 / ₱130), with the zone named beside each order's fee | Should | Built |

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

The Admin can also *suspend* an Approved brand from a rebrand report, with a reason the seller sees. Its products leave the catalog and show "Unavailable" in carts, and its existing orders carry on. The Admin can later reinstate it, also with a reason.

**Rebrand reports.** A buyer reports either a product's origin tag or the brand's Filipino ownership, with a note. A report is Open until the Admin decides, and a buyer can have only one Open report on the same product or brand. The Admin dismisses it, suspends the product or suspends the brand. A suspension also resolves every other Open report it answers, and the suspension and the reports are saved together or not at all. Suspending a product cannot be undone in the app. Sellers never see reports.

**Legal basis of the seller checks.** The implementing rules of the Internet Transactions Act (RA 11967) require online marketplaces to collect each merchant's BIR Certificate of Registration and identification. The app simulates these checks. Because government IDs are sensitive personal information under the Data Privacy Act (RA 10173), sellers upload a sample image only, never a real ID.

**Product visibility.** A product is listed only when the seller has not hidden it, the Admin has not suspended it and its brand is Approved. An unlisted product shows "Unavailable" in carts and blocks checkout; orders already placed for it carry on.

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
- Shipping is charged per brand order, by comparing the brand's region with the delivery province's region: ₱60 within the same region, ₱90 within the same island group (Luzon, Visayas or Mindanao) and ₱130 across island groups. Checkout names the zone beside each order's fee ("Same region", "Same island group" or "Different island group"). Only the fee is stored with the order, so later changes never affect it.

**Placing an order.** In one transaction, the app refuses unlisted items, takes the stock only if enough remains, saves one order per brand with its items and first status, and empties the cart. If any step fails, nothing is saved and the buyer is told why.

**Review quality check.** The checks run in this order, and the hint of the first one that fails is shown: (1) both ratings are chosen; (2) the text is at least 40 characters after trimming spaces; (3) no letter repeats 5 or more times in a row, ignoring capitals ("gandaaaaa"); (4) at least 20 letters or digits remain after removing 21 filler phrases such as "mabilis dumating" and "salamat po". Submit is enabled only when all four pass. The check is a nudge against padded reviews, not a full detector.

**Origin card.** The card is six lines of plain text: a heading, the product code (such as TP-000001), the brand and its verification status, the origin tag and place, the brand's region, and the date of the status, which is always today (Figure 21).

### 2.5 User Stories and Acceptance Criteria

Six user stories cover the main path through the app. Each acceptance criterion is a walkthrough test case (Section 7).

| ID | Story | Key acceptance criteria |
| --- | --- | --- |
| US-01 | As a brand owner, I want to prove my brand is Filipino-owned so buyers trust my products. | Submitting shows Pending; a Pending brand's Add Product is disabled with "Waiting for verification"; a Rejected seller sees the reason and can resubmit |
| US-02 | As the Admin, I want to check ownership proof before a brand can sell. | Approving shows the badge on its products; rejecting with an empty reason is refused |
| US-03 | As a shopper, I want to find products made in the Philippines by brands from a region I care about. | "PH-Made" with "Brand from: CAR" shows only those products; search updates on each keystroke; no match shows "No products match these filters" |
| US-04 | As a shopper, I want to pay by COD or GCash and see my order. | A 2-brand cart makes 2 orders, stock drops and the cart empties; GCash shows a simulated confirmation and Paid; a quantity above stock is refused; Place Order is disabled until a province is picked; a Benguet brand and a Davao del Sur brand delivered to Benguet show Same region ₱60 and Different island group ₱130 shipping |
| US-05 | As a shopper, I want my review to help others. | Review is hidden until the order is Completed; a filler-only review keeps Submit disabled; the seller can reply but not edit or delete |
| US-06 | As a shopper holding the product, I want to confirm where it came from. | The product page shows the product code, and Show origin card shows the card; the code checked on the login form shows the same card with the current status |

### 2.6 Constraints, Assumptions and Scope

**Constraints and assumptions.**

- Runs on Windows against a Microsoft SQL Server database managed in SSMS, as the course requires; no internet services.
- Developed on a desktop PC and demonstrated on a separate laptop, which runs its own SQL Server and builds the database from the same script.
- Payments are simulated (COD, GCash, Card); no real money moves.
- Seller ID checks use sample images; no real government IDs are collected.

**Out of scope.**

- *Real payment gateways* — need merchant accounts and internet; simulated instead.
- *Courier integration, live tracking and escrow* — courier problems happen outside the app.
- *Live or weight-based shipping rates* — need internet, or a weight for every product.
- *Disputes and refunds* — too large for this project.
- *Tax computation and BIR forms* — complex rules that are easy to get wrong.
- *Vouchers, coins and flash sales* — the app keeps plain, honest prices.
- *Chat and live video* — heavy to build, and against the calm storefront (NFR-09).
- *Online multi-user access* — the course requires Windows Forms on one PC.
- *Real DTI or BIR number lookup* — no public service; the Admin checks the proof image by eye.
- *Collecting real government IDs* — sensitive personal information under RA 10173.
- *A complete detector for low-effort reviews* — a language-understanding problem; the quality check is a nudge.

### 2.7 Prioritisation and Build Plan

The requirements were grouped into nine increments, ordered so that every Must was built before any Should or Could. Each increment was specified, built with automated tests, reviewed and tested by hand before the next began. A tenth increment removed the QR code that increment 4 had built, after the instructor confirmed it was not required. The origin card stayed as text, and FR-33, which depended on the QR code, was withdrawn. An eleventh increment named each order's shipping zone beside its fee at checkout.

| # | Increment | Requirements | Outcome |
| --- | --- | --- | --- |
| 1 | Foundation: database, demo data, configuration | NFR-02, NFR-10, NFR-11, NFR-12 | Built |
| 2 | Accounts and brand verification | FR-01–09 | Built |
| 3 | Products and catalog | FR-10–14, FR-16 | Built |
| 4 | Origin card and cart | FR-32, FR-34, FR-17 | Built |
| 5 | Checkout and orders | FR-18, FR-19, FR-21, FR-22, NFR-07 | Built |
| 6 | Reviews | FR-23–27 | Built |
| 7 | Seller tools (Should) | FR-31, FR-30 | Built |
| 8 | Marketplace extras (Should) | FR-28–29, FR-15, FR-36 | Built |
| 9 | Could items | FR-20, FR-35 | Deferred |
| 10 | Removal of the QR code | FR-32, FR-33, FR-34 | Built |
| 11 | Shipping zone names at checkout | FR-36 | Built |

All 27 Must and all 6 Should requirements were built. The two Could requirements were deferred so the remaining time could go to the final testing and fixing, which is the trade-off MoSCoW ranking is meant to allow.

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

The **Forms** stay thin: they read the user's input, call a rule or the data layer, and show the result. The **Rules** are plain C# classes for every business rule in Section 2.4, with no reference to Windows Forms or SQL. The **Data** layer has one repository per table and services that run a transaction across several tables: `CheckoutService` places an order, `OrderStatusService` changes an order's status and `ReportService` resolves a rebrand report. The **Models** are one class per table, with enums spelled exactly like the database values.

**Key design decisions.**

1. **Plain SQL, no ORM.** The order transaction depends on one exact guarded statement, `UPDATE Products SET Stock = Stock - @qty WHERE ProductId = @id AND Stock >= @qty`, which an ORM would hide.
2. **Money is `decimal`, rounded half away from zero.** C#'s default rounding would make 5% of ₱10.10 come out as ₱0.50 instead of ₱0.51.
3. **Business rules outside the forms.** Every rule lives in a class that the automated tests can call directly, without opening a form.

### 5.2 Database Used

The app uses one Microsoft SQL Server database, `TatakPinoy`, with nine tables. IDs are `INT IDENTITY`, money is `DECIMAL(10,2)` and dates are `DATETIME2`. Categories, regions, the province-to-region list, origin tags and filler phrases are fixed lists in code, not tables. Every column with a fixed set of values has a CHECK constraint.

Figure 1 shows every table's columns and keys and how the tables relate, in crow's-foot notation: a double bar means exactly one, a bar and a circle mean zero or one, a crow's foot and a circle mean zero or many, and a crow's foot and a bar mean one or many.

![Figure 1. Entity-relationship diagram of the TatakPinoy database (PK primary key, FK foreign key, UK unique)](images/00-erd.png)

One script, `database/create-and-seed.sql`, builds the whole database: the tables and the demo data. A small C# seed generator writes that script from CSV files, checks every value against the app's own rules, and draws the placeholder product images, logos and "SAMPLE — NOT A REAL ID" owner-ID images.

### 5.3 List of Forms and Modules

| Module | Forms and controls | Role |
| --- | --- | --- |
| Accounts | LoginForm, SignUpForm | Everyone |
| Origin check | OriginCardDialog (opened from LoginForm) | Anyone, no login |
| Catalog | BuyerMainForm, ProductCard, ProductDetailForm, BrandStoryForm | Buyer |
| Cart and checkout | CartForm, CheckoutForm | Buyer |
| Orders and reviews | MyOrdersForm, ReviewForm | Buyer |
| Rebrand reports | ReportDialog (opened from ProductDetailForm) | Buyer |
| Seller workspace | SellerMainForm with Brand, Products, Orders, Reviews and Dashboard tabs; MarginCalculator; BrandProfileForm; ProductEditForm | Seller |
| Administration | AdminMainForm with the Pending brands and Reports tabs | Admin |

### 5.4 Description of Each Form

| Form | Description | Key events |
| --- | --- | --- |
| LoginForm | Opens first. Logs in by email and password and opens the main form for the user's role. Holds the "Check a product code" box, usable without logging in. | `btnLogin.Click`, Enter in the password box, `btnCheckCode.Click` |
| SignUpForm | Creates a Buyer or Seller account. Explains verification when Seller is chosen and checks every field before saving. | `rdoSeller.CheckedChanged`, `txtEmail.Leave`, `btnSignUp.Click` |
| OriginCardDialog | Shows a product's origin card with today's status, or "No product has the code …" for an unknown code. | Opened by `btnCheckCode.Click` |
| BuyerMainForm | The catalog: a grid of product cards with live search, filters and sorting, and a header with [Cart (n)], [My Orders] and [Log out]. | `txtSearch.TextChanged`, `cboSort.SelectedIndexChanged` and every filter's change event run one `ApplyFilters()`; a card's `Click` opens the product |
| ProductCard | A reusable control showing one product's image, name, price, brand, badge, origin tag and rating. Used in the catalog and on brand pages. | `Click`, Enter or Space |
| ProductDetailForm | The product page: details, origin, stock, reviews, the product code and origin card, Add to cart, and Report…. | `lnkShowCard.LinkClicked` shows or hides the origin card; quantity capped at stock; `btnAddToCart.Click`; `lnkBrand.LinkClicked`; `btnReport.Click` |
| ReportDialog | Report a suspected rebrand: pick which claim is false and write a note for the Admin. | `btnSend.Click`, `txtNote.TextChanged` |
| BrandStoryForm | A brand's logo, story, "Based in" line and all of its listed products. | `Load` fills the story and products |
| CartForm | The buyer's cart with live totals, quantity changes and Remove; unavailable or over-stock lines are named. | `dgvCart.CellValueChanged`, `btnRemove.Click`, `btnCheckout.Click` |
| CheckoutForm | Street address, delivery province, payment method, and one block per brand order with its shipping zone, shipping fee and total. Places the order in one transaction. | `cboProvince.SelectedIndexChanged` recalculates each order's shipping zone and fee and the total, and enables Place Order; payment changes update the note; `btnPlaceOrder.Click` |
| MyOrdersForm | The buyer's orders, newest first, with items, money and status history; Cancel while Placed, Confirm received when Delivered, and a Review button for each item of a Completed order. | `dgvOrders.SelectionChanged`, `btnCancelOrder.Click`, `btnConfirmReceived.Click`, `dgvItems.CellContentClick` |
| ReviewForm | Write a review with Product and Delivery ratings; the quality check runs on every change and enables Submit. Asks before discarding entries. | Rating and text changes run one `ValidateReview()`; `btnSubmit.Click` |
| SellerMainForm | The seller's workspace in tabs. Brand: status, reason and profile. Products: the brand's products with their catalog state, Add, Edit, Hide and Unhide. Orders: the brand's orders with a next-status button. Reviews: the brand's reviews with one reply each. Dashboard: orders by status, total sales and net earnings, beside the margin calculator. | `tabControl.SelectedIndexChanged` loads the tab; `btnNextStatus.Click`; `btnReply.Click` |
| MarginCalculator | A control on the Dashboard tab. Price, product cost and packaging cost give the platform fee, net profit and margin. | `txtPrice.TextChanged`, `txtCost.TextChanged` and `txtPackaging.TextChanged` recompute the results |
| BrandProfileForm | Submit, resubmit or edit the brand and its images. Asks before sending an Approved brand back to Pending. | `btnBrowseProof.Click`, `btnBrowseId.Click`, `btnSubmit.Click` |
| ProductEditForm | Add or edit a product. The origin tag decides whether the province list or the "Made in" country box shows. | `cboOriginTag.SelectedIndexChanged`, `btnSave.Click` |
| AdminMainForm | Pending brands tab: the oldest Pending brand first, its proof and owner-ID images side by side, Approve, and Reject with a reason. Reports tab: Open reports first, then the decisions that apply to the selected one: dismiss, suspend the product, suspend the brand, or reinstate a Suspended brand. | `dgvPending.SelectionChanged`, `btnApprove.Click`, `btnReject.Click`, `btnResolveReport.Click`, `btnReinstate.Click` |

### 5.5 User Flowcharts

Figures 2 to 9 show how a user moves through the app in each user story of Section 2.5. A rounded box is a start or an end, a rectangle is a screen, a diamond is a decision the app makes, a box with double sides is work the app does without a screen, and a dashed box is a dialog or message. Arrow labels are what the user clicks or types; dotted arrows are steps the app takes by itself.

| Figure | Story | What it shows |
| --- | --- | --- |
| 2 | US-01 | The seller submits the brand profile, and the brand stays Pending until the Admin decides. |
| 3 | US-02 | The Admin checks a Pending brand's images, then approves it or rejects it with a reason. |
| 4 | US-03 | Every search, filter or sort change refreshes the catalog, and a product card opens the product page. |
| 5 | US-04 | The cart refuses a quantity above the stock and blocks checkout while an item is unavailable. |
| 6 | US-04 | Checkout needs a province and an address, and saves the orders in one transaction. |
| 7 | US-05 | A buyer can review only the items of a Completed order, and Submit is enabled only while the quality check passes. |
| 8 | US-05 | The seller can post one reply to each review. |
| 9 | US-06 | The origin card opens from the product page, or by product code on the login form. |

![Figure 2. Flowchart: a seller gets a brand verified (US-01)](images/flow-01-verify-brand.png)

![Figure 3. Flowchart: the Admin approves or rejects a brand (US-02)](images/flow-02-approve-brand.png)

![Figure 4. Flowchart: a buyer finds a product (US-03)](images/flow-03-find-products.png)

![Figure 5. Flowchart: a buyer manages the cart (US-04)](images/flow-04-cart.png)

![Figure 6. Flowchart: a buyer checks out (US-04)](images/flow-05-checkout.png)

![Figure 7. Flowchart: a buyer reviews a product (US-05)](images/flow-06-review.png)

![Figure 8. Flowchart: a seller replies to a review (US-05)](images/flow-07-reply.png)

![Figure 9. Flowchart: checking a product's origin (US-06)](images/flow-08-origin.png)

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

All forms share one `Theme` class that holds the colors (a deep blue, #0038A8, as the main color), the fonts (Segoe UI) and the spacing, so every screen looks alike (NFR-08). Each main form has the same blue header with the app name, the user's name and [Log out]. Input forms put labels on the left and inputs on the right, and show each error in red directly beside its field (NFR-06). Lists use a grid on the left with the selected item's details on the right (Figure 10).

![Figure 10. A seller's Orders tab: the shared header, tabs, the order list and the selected order's details](images/14-seller-orders.png)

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
| Brands | Submit for verification | Brand tab, brand pages, Admin list | Edit and resubmit; Admin approve, reject, suspend or reinstate | Never: a brand changes status instead |
| Products | Add product | Catalog, product page, Products tab | Edit; hide or unhide; Admin suspend | Never: hidden instead, so old orders keep their products |
| CartItems | Add to cart | Cart | Change quantity | Remove a line; emptied at checkout |
| Orders, OrderItems, OrderStatusHistory | Checkout | My Orders, seller's Orders tab | Status changes, each adding a history row | Never: cancelled instead |
| Reviews | Post a review | Product page, seller's Reviews tab | Add the one seller reply | Never: reviews are permanent |
| Reports | Send a report | Admin's Reports tab | Dismiss, or act on it | Never: resolved instead |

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

The app is event-driven: nothing happens until the user acts, and each control's event calls one method. The catalog is the clearest example. Typing in the search box, picking a category, region or sort order, or ticking an origin tag all raise the same handler, which runs one query, sorts the result and redraws the cards (FR-13, FR-14, FR-15):

```csharp
txtSearch.TextChanged += Filter_Changed;
cboCategory.SelectedIndexChanged += Filter_Changed;
cboRegion.SelectedIndexChanged += Filter_Changed;
cboSort.SelectedIndexChanged += Filter_Changed;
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
    var sort = CatalogSorting.Choices[cboSort.SelectedIndex].Sort;
    // ... load the ratings if they are not loaded yet ...
    items = CatalogSorting.Apply(items, sort, _ratings);
    // ... show the product cards in that order ...
    lblCount.Text = Theme.Count(items.Count, "product", "products");
    layoutEmpty.Visible = items.Count == 0;
}
```

Other key events: `cboProvince.SelectedIndexChanged` on the checkout works out each order's shipping zone and fee and enables Place Order once a province is picked; `btnNextStatus.Click` on the seller's Orders tab moves an order one step through `OrderStatusService`; `btnResolveReport.Click` on the Admin's Reports tab applies the chosen decision through `ReportService`; and `btnCheckCode.Click` on the login form looks up a product code and opens its origin card.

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
| ReportDialog | A note is required, at most 1,000 characters |
| MarginCalculator | Each amount a number from ₱0 to ₱100,000 with at most 2 decimals |
| AdminMainForm | A reason is required to reject, suspend or reinstate a brand |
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
- **Walkthrough tests.** Each acceptance criterion in Section 2.5 was walked through on the app's real forms. A small test program opened the forms, typed, clicked and read what they showed, on its own copy of the demo database that was rebuilt before each walk. It ran at 100% and 125% display scaling, and a sample of its screenshots was checked by eye. Each increment had its own walkthrough when it was built, and Section 7.2 covers those too.

### 7.2 What Was Tested

| Area | Automated tests | Walkthrough tests |
| --- | --- | --- |
| Login and accounts | Password hashing and checking; sign-up field checks; duplicate email; login for each role | Log in as each role; wrong password shows "Wrong email or password."; log out |
| Add, edit and delete | Adding and editing products; hiding; cart add, change and remove; cancelling an order; posting a review and a reply | Add and edit a product as an Approved seller; change and remove cart lines; cancel a Placed order |
| Database | Table constraints; the checkout transaction and its rollback when stock runs out; status changes; changes refused on an out-of-date screen | Place a 2-brand order and check the stock and the empty cart; rebuild the database from the script |
| Input validation | Every field check; the four review quality checks; product origin checks | Leave required fields blank; enter a bad email; post a filler-only review |
| Business rules | Fees and rounding; shipping zones; the order status table; brand status rules; report decisions; catalog sorting; origin card text | Check zone shipping for three provinces; suspend and reinstate a brand; sort 100 products |

### 7.3 Sample Test Cases

| # | Test | Steps | Expected result | Result |
| --- | --- | --- | --- | --- |
| 1 | Wrong password | Log in as ana.reyes@tatakpinoy.test with a wrong password | "Wrong email or password." and no main form opens | Passed |
| 2 | Pending seller | Log in as lani.bernardo@tatakpinoy.test and open Products | Add Product is disabled with "Waiting for verification" | Passed |
| 3 | Reject without a reason | As the Admin, select a Pending brand and click Reject with the reason empty | "Enter a reason for rejecting this brand." and the brand stays Pending | Passed |
| 4 | Filter by origin and region | As a buyer, tick PH-Made and pick Brand from: Cordillera Administrative Region (CAR) | Only PH-Made products from CAR brands show | Passed |
| 5 | No match | Search for "zzz" | "No products match these filters" | Passed |
| 6 | Two-brand checkout | Check out a cart holding products from two brands with GCash | Two orders, both Paid; stock drops; the cart is empty | Passed |
| 7 | Filler-only review | Review a Completed order's item with "mabilis dumating, maayos packaging, salamat rider!" | Hint "Tell others about the fit, material or quality." and Submit stays disabled | Passed |
| 8 | Check a product code | On the login form, check TP-000001 | The origin card for Inabel Tote Bag with today's date | Passed |
| 9 | Zone shipping | Check out one Habi Co. (Benguet) and one Kalinaw Botanicals (Davao del Sur) product for delivery to Benguet | "Shipping (Same region) ₱60.00" for the first order and "Shipping (Different island group) ₱130.00" for the second | Passed |
| 10 | Sort by price | As a buyer, pick "Price: low to high" | Every listed product shows, cheapest first | Passed |
| 11 | Suspend a reported product | As the Admin, open Reports, select the Espadrille Flats report, pick "Suspend the product", click Resolve report and confirm | "Espadrille Flats suspended. 1 report resolved." and the product leaves the catalog | Passed |
| 12 | Margin calculator | As an Approved seller, open Dashboard and enter price 1000, product cost 600 and packaging cost 50 | Platform fee ₱50.00, net profit ₱300.00, margin 30.0% | Passed |

### 7.4 Test Results

- **Automated:** 996 tests, all passing (646 unit, 275 integration, 75 seed), on December 10, 2026.
- **Walkthrough:** 216 checks, covering US-01 to US-06, rebrand reports, sorting and zone shipping, all passing at both 100% and 125% display scaling. The 12 sample cases above also passed, at 125%. Increment 11 added 16 checks, all passing: the zone captions in seven checkout steps at each scaling, and two placed orders in My Orders showing only their shipping fee.
- **Speed (NFR-03):** with 100 products, each sort refreshed the catalog in under 0.4 seconds.

### 7.5 Known Issues

No open defects were known after the final test run. The limits of the design are listed in Section 9.1.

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

![Figure 11. The login form, with the "Check a product code" box below](images/01-login.png)

### 8.3 Using the Main Features

**Getting a brand verified (Seller).** On the **Brand** tab, click the button to submit your brand and fill in the profile: brand name, owner name, province, DTI and BIR COR numbers, a proof image and a sample owner-ID image. The brand becomes Pending. Until the Admin approves it, **Add Product** on the Products tab is disabled with "Waiting for verification" (Figure 12). If the brand is rejected, the Brand tab shows the reason and lets you edit and resubmit.

![Figure 12. A Pending seller's Products tab](images/03-seller-pending.png)

**Approving a brand (Admin).** The **Pending brands** tab lists Pending brands, oldest first. Select one to see its details and its proof and owner-ID images side by side. Click **Approve**, or type a reason and click **Reject** (Figure 13).

![Figure 13. The Admin's Pending brands tab](images/04-admin-pending.png)

**Finding products (Buyer).** The catalog opens after logging in. Type in the search box or use the filters on the left; the products update as you type or click (Figure 14). **Sort by** orders them by newest, price or rating. **Clear filters** shows everything again and keeps the sort. Click a product card to open its page, which shows its details, origin, stock, reviews and product code (Figure 15). Click the brand's name to read its story.

![Figure 14. The catalog filtered to PH-Made products from CAR brands](images/06-catalog-filtered.png)

![Figure 15. A product page with its origin card shown](images/07-product-detail.png)

**Buying (Buyer).** On a product page, choose a quantity and click **Add to cart**. Click **Cart (n)** in the header to review the cart, change quantities or remove items (Figure 16), then click **Checkout**. Enter the street address, pick the delivery province and the payment method, and check the order for each brand (Figure 17). Shipping depends on how far the brand's region is from the province, and each order's shipping line names its zone: Same region, Same island group or Different island group. Click **Place Order**. GCash and Card show a simulated confirmation; no real money moves.

![Figure 16. A cart holding products from two brands](images/08-cart.png)

![Figure 17. Checkout: one order per brand, each with its own shipping zone, fee and total](images/09-checkout.png)

**Tracking orders and reviewing (Buyer).** Click **My Orders** in the header. Select an order to see its items, money and status history (Figure 18). **Cancel order** works while the order is Placed; **Confirm received** works once it is Delivered and completes it. For a Completed order, click **Review** beside an item, choose both ratings and describe the product. **Submit** stays disabled until the review passes the quality check, and the hint in red says what is missing (Figure 19).

![Figure 18. My Orders with a Completed order selected](images/10-my-orders.png)

![Figure 19. The review form refusing a review that only praises the delivery](images/11-review-filler.png)

**Handling orders and reviews (Seller).** On the **Orders** tab, select an order and click the next-status button, such as **Mark as Packed** (Figure 10). On the **Reviews** tab, select a review and click **Reply** to post one public reply (Figure 20). Neither the seller nor anyone else can edit or delete a review.

![Figure 20. The seller's Reviews tab](images/13-seller-reviews.png)

**Checking a product's origin (anyone).** On a product page, click **Show origin card** under the product code (Figure 15). Or, on the login form, type the code shown on the product page (for example TP-000001) and click **Check**, with no login needed. The card shows today's status of the brand (Figure 21).

![Figure 21. The origin card shown by "Check a product code"](images/02-origin-card.png)

**Reporting a suspected rebrand (Buyer).** On a product page, click **Report…**. Choose whether the origin tag or the brand's Filipino ownership is false, write what you noticed and click **Send report** (Figure 22). Only the Admin sees it.

![Figure 22. Reporting a suspected rebrand](images/15-report-dialog.png)

**Resolving reports (Admin).** The **Reports** tab lists Open reports first. Select one, choose **Dismiss**, **Suspend the product** or **Suspend the brand**, and click **Resolve report** (Figure 23). Suspending a brand needs a reason, and every suspension asks for confirmation. To bring a brand back, select a resolved report of that Suspended brand, type a reason and click **Reinstate**.

![Figure 23. The Admin's Reports tab with an Open report selected](images/16-admin-reports.png)

**Checking sales and margins (Seller).** The **Dashboard** tab shows the brand's orders by status, total sales, platform fee and net earnings. Beside them, the margin calculator updates as you type a price and its costs (Figure 24).

![Figure 24. The seller's Dashboard tab](images/17-seller-dashboard.png)

### 8.4 Exiting the Application

Click **Log out** on any main form to return to the login form. Closing the login form, or closing a main form with its close box, ends the application.

---

## 9. Maintenance / Future Improvements

### 9.1 Known Limitations

- The app runs on one PC with one local database; it is not an online, multi-user system.
- Payments, ID checks and DTI and BIR checks are simulated.
- The three shipping rates are placeholders; they do not depend on weight or on a real courier's prices.
- The review quality check is a nudge against padded reviews, not a full detector.
- A suspended product cannot be reinstated in the app; only a suspended brand can.
- Brands and products can be suspended only from a rebrand report.
- The buyer's mobile number is collected at sign-up but never used; no screen shows it, so nobody can call the buyer when an order is delivered.
- There is no "Forgot password" and no way to change a password. A user who forgets theirs cannot get back in, and nobody, the Admin included, can reset it from inside the app. A self-service reset needs an emailed link or an SMS code, and the app uses no internet services. Every demo account shares one password, listed in the README.

### 9.2 Possible Improvements

**The deferred requirements.**

- A "Where your peso goes" panel at checkout (FR-20) and a platform summary for the Admin (FR-35).

**Delivery contact.** Give the buyer's mobile number to the courier with each order, so the rider can call the buyer on delivery. It would still stay hidden from sellers (NFR-05).

**Password recovery.** Two steps work without internet: a Change password dialog for a logged-in user, which asks for the current password and then the new one twice; and an Admin reset that sets a temporary password, which the user must change at the next login. A real "Forgot password" that emails a reset link or texts a one-time code would come with the online version.

**Larger improvements.** Real payment gateways; courier integration and live tracking; disputes and refunds; and an online version with a shared server so many users can use it at once.

### 9.3 How to Modify or Update the System

- **Shipping rates** live in one class, `ShippingZoneCalculator`.
- **Fixed lists** (categories, regions and provinces, origin tags, filler phrases) are in the `Rules` folder.
- **Demo data** is edited in the CSV files in `seed/`. Then regenerate the script with `dotnet run --project TatakPinoy.SeedGenerator` and rebuild the database with the `sqlcmd` command in Section 8.1. The generator refuses invalid data and says which file, row and value is wrong.
- **A new table** needs its definition in `database/schema.sql`, a model class in `Models`, and a repository in `Data`.
- **Before a demo,** rebuild the database from the script so it holds only the demo data.
- **After any change,** run `dotnet test TatakPinoy.slnx`; every test must pass.
