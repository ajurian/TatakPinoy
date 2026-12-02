# demo-seed Specification

## Purpose

Turns the developer's CSV content files in `seed/` into the demo database's rows and images. The seeded data shows every state the demo needs, and the seeded accounts can log in.

## Requirements

### Requirement: The seed generator writes the create-and-seed script
The seed generator SHALL read the CSV files in `seed/` and write the one create-and-seed SQL script: it creates the database, then applies the schema, then inserts the seed rows (NFR-02). It SHALL write no script when any CSV value is invalid.

#### Scenario: Valid content
- **WHEN** the seed generator runs on a valid `seed/` folder
- **THEN** it writes the create-and-seed script and reports how many rows of each table it wrote

#### Scenario: Invalid content
- **WHEN** any CSV row fails validation
- **THEN** the generator names the file, the row number and the bad value, writes no script and exits with a non-zero code

### Requirement: CSV values must come from the fixed lists
The seed generator SHALL reject any category, region, province, Origin tag, Brand status, Order status, Payment method or Role that is not written exactly as in SRS Appendix A or Section 5 (ADR-0003).

#### Scenario: Unknown category
- **WHEN** a product row has category "Accessories"
- **THEN** the generator rejects it, because the category list has "Bags & Accessories"

#### Scenario: Old province name
- **WHEN** a brand row has province "Compostela Valley"
- **THEN** the generator rejects it, because the current name is "Davao de Oro"

### Requirement: Seeded Brand regions come from the province
Each seeded Brand's Region SHALL be derived from its province through the province-to-region map. The CSV SHALL NOT give a region.

#### Scenario: Region derived
- **WHEN** a brand row has province "Benguet"
- **THEN** the seeded Brand's Region is "CAR"

### Requirement: Origin tags have a matching Made in
For PH-Made, the generator SHALL require a province from the province list in `MadeIn`. For PH-Designed and Disclosed Import it SHALL require a country other than the Philippines (Section 5, Origin tags).

#### Scenario: PH-Designed made in the Philippines
- **WHEN** a PH-Designed product row has Made in "Philippines"
- **THEN** the generator rejects it

#### Scenario: PH-Made with a country
- **WHEN** a PH-Made product row has Made in "Vietnam"
- **THEN** the generator rejects it

### Requirement: Seeded accounts share one demo password
Every seeded account, including the one pre-seeded Admin, SHALL log in with one shared demo password. Each SHALL be hashed with the app's own password hashing and its own fresh salt, and the README SHALL list it (NFR-02).

#### Scenario: Seeded account verifies
- **WHEN** the demo password is verified against any seeded Users row's PasswordHash and Salt
- **THEN** it verifies

#### Scenario: No shared salt
- **WHEN** two seeded accounts are compared
- **THEN** their Salt values differ

#### Scenario: Exactly one Admin
- **WHEN** the seed is loaded
- **THEN** exactly one Users row has Role "Admin"

### Requirement: Seeded data covers every demo state
The seed SHALL hold 15–20 Brands with at least one in each Brand status (Pending, Approved, Rejected, Suspended), 60 or more products, orders in every Order status, and reviews (NFR-11). Each Seller SHALL have exactly one Brand.

#### Scenario: Brand counts
- **WHEN** the seed is loaded
- **THEN** there are 15 to 20 Brands, and each of Pending, Approved, Rejected and Suspended has at least one

#### Scenario: Product count and spread
- **WHEN** the seed is loaded
- **THEN** there are at least 60 products, every category and every Origin tag appears, and at least one product is Hidden, one Admin-suspended and one Out of stock

#### Scenario: Order statuses
- **WHEN** the seed is loaded
- **THEN** each of Placed, Packed, Shipped, Delivered, Completed and Cancelled has at least one order

### Requirement: Seeded orders follow the Order and Money rules
Each seeded order SHALL be for one Buyer and one Brand. It SHALL have a ShipProvince from the province list, and a ShippingFee from its Shipping zone, with all three zones present. Its Subtotal, PlatformFee and Total SHALL follow the Money rules. Its Payment status SHALL match its payment method and Order status. Its OrderStatusHistory SHALL hold one row per step it passed through, starting with Placed.

#### Scenario: All three zones
- **WHEN** the seed is loaded
- **THEN** seeded orders have ShippingFee ₱60, ₱90 and ₱130, and each fee equals the zone fee for its Brand region and ShipProvince

#### Scenario: Money adds up
- **WHEN** any seeded order is read
- **THEN** Subtotal is the sum of its OrderItems' UnitPrice × Quantity, PlatformFee is 5% of Subtotal rounded half away from zero, and Total is Subtotal + ShippingFee

#### Scenario: COD payment follows the status
- **WHEN** a seeded COD order is Placed, Packed or Shipped
- **THEN** its PaymentStatus is Unpaid, and from Delivered on it is Paid

#### Scenario: GCash and Card are paid
- **WHEN** a seeded order paid by GCash or Card is read, in any status including Cancelled
- **THEN** its PaymentStatus is Paid

#### Scenario: History chain
- **WHEN** a seeded Completed order is read
- **THEN** its history rows are Placed, Packed, Shipped, Delivered and Completed, in that order with rising ChangedAt

#### Scenario: Cancelled history
- **WHEN** a seeded Cancelled order is read
- **THEN** its history rows are Placed then Cancelled

#### Scenario: No orders for a brand that was never Approved
- **WHEN** a seeded order belongs to a Rejected Brand, or to a Pending Brand whose CSV row does not mark it as a Re-verification
- **THEN** the generator rejects it

### Requirement: Seeded reviews follow the Review rules
Each seeded review SHALL be on an OrderItem of a Completed order placed by the same Buyer, for that item's product. There SHALL be at most one review per OrderItem, and its ratings and text SHALL pass the Review quality check.

#### Scenario: Review on a non-Completed order
- **WHEN** a review row points at an order item whose order is Shipped
- **THEN** the generator rejects it

#### Scenario: Padded review text
- **WHEN** a review row's text is "mabilis dumating, maayos packaging, salamat rider!"
- **THEN** the generator rejects it with the hint "Tell others about the fit, material or quality."

#### Scenario: Earlier review present
- **WHEN** the seed is loaded
- **THEN** at least one Buyer has two reviews of the same product from two Completed orders, so an "Earlier review" can be shown

#### Scenario: Seller reply present
- **WHEN** the seed is loaded
- **THEN** at least one review has a SellerReply and ReplyAt

### Requirement: Seeded brands carry their reasons
Seeded Rejected and Suspended Brands SHALL have a non-blank StatusReason. Pending Brands SHALL have SubmittedAt and no ReviewedAt.

#### Scenario: Rejected brand reason
- **WHEN** a seeded Rejected Brand is read
- **THEN** its StatusReason is not blank

### Requirement: Seeded suspensions have their report
Every seeded Suspended Brand SHALL have an Actioned report with SuspendBrand, and every seeded Admin-suspended product of an Approved Brand an Actioned report with SuspendProduct, as if the Admin had suspended them in the app (FR-29). The seed SHALL hold at least one Open report on a product of an Approved Brand.

#### Scenario: Suspended brands
- **WHEN** the seed is loaded
- **THEN** Lakbay Shades and Sinag Skincare each have an Actioned report with SuspendBrand

#### Scenario: Open report to demo
- **WHEN** the seed is loaded
- **THEN** there is an Open report on a product of an Approved Brand

### Requirement: The generator draws the seed images
The seed generator SHALL draw a placeholder image for every seeded product, a logo, a proof image and an owner-ID specimen for every Brand. Each owner-ID specimen SHALL carry the text "SAMPLE — NOT A REAL ID" (NFR-11). The images SHALL be written to the app's Images folder and stored as relative paths (NFR-12).

#### Scenario: Owner-ID specimen marked
- **WHEN** any seeded owner-ID image is opened
- **THEN** it shows "SAMPLE — NOT A REAL ID"

#### Scenario: Paths are relative and exist
- **WHEN** any seeded ImagePath, LogoPath, ProofImagePath or OwnerIdImagePath is read
- **THEN** it is a relative path under the Images folder and the file exists there after a build
