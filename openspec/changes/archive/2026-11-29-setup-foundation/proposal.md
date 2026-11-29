# Proposal

## Why

Every later change needs a database to run against, demo data in every state, and the Section 5 rules the seed depends on. Change 1 builds that base on Day 1, so changes 2–9 only add features. It also runs the QR two-phone scan early, while there is still time to change the card format (SRS Section 12).

## What Changes

- **Schema script.** `database/schema.sql` creates the nine SRS Section 9 tables. Every listed-value column gets a CHECK constraint, `Products.ProductCode` is computed and persisted, and the uniques are `Users.Email`, `Brands.SellerUserId`, `Products.ProductCode` and `Reviews.OrderItemId`. It has no `CREATE DATABASE` or `USE`, so the demo script and the test fixture can both run it (ADR-0005).
- **Seed generator.** A new console project, `TatakPinoy.SeedGenerator`, reads the CSV files in `seed/` and checks every value against the app's own fixed lists. It draws the placeholder product images, logos, proof images and owner-ID specimens marked "SAMPLE — NOT A REAL ID". It writes `database/create-and-seed.sql`: drop and create `TatakPinoy`, then the schema, then the seed rows. Every seeded account shares one demo password, hashed with `PasswordHasher` and a fresh salt per account.
- **Seed content.** The full `seed/` CSV set at NFR-11 size:
  - 15–20 Brands across all four Brand statuses, Suspended included;
  - 60+ products over every category and Origin tag;
  - orders in every Order status, with a delivery province and Shipping fee covering all three Shipping zones;
  - reviews, each on a Completed order and each passing the Review quality check.
- **Fixed values (ADR-0003).** The Models enums whose names equal the CHECK values, the `OriginTag` display mapping, and the Appendix A category list.
- **Philippine regions.** `Rules/Regions` holds the 85-entry province-to-region map from `docs/research/psgc-province-to-region.md` and the region-to-island-group map.
- **Rule classes pulled forward.** The seed needs them, so these move up from later changes. The developer decided this on 2026-11-29; it changes the ADR-0006 build order.
  - `PasswordHasher` (FR-03, NFR-04);
  - `ShippingZoneCalculator` with full zones (FR-36 rule only);
  - `FeeCalculator.ForOrder` (Money rules), moved from change 5;
  - `OrderStatusRules` (Order rules), moved from change 5;
  - `ReviewQualityCheck` (FR-25 rule only), moved from change 6.
- **Connection config.** One `appsettings.json` holds the connection string (NFR-02). The test database name `TatakPinoy_Test` is derived from it.
- **Image storage (NFR-12).** `ImageStore` copies a chosen image into the app's `Images` folder and returns the relative path to store. Seeded images ship in that folder.
- **Test fixture.** It rebuilds `TatakPinoy_Test` from `schema.sql` once per test run (ADR-0005).
- **QR spike.** A `qr-test` mode in the seed generator renders the SRS Section 5 example origin card with QRCoder, UTF-8 forced. It is scanned by hand on two phones.
- **Project structure (NFR-10).** The app gets its Forms, Models, Data and Rules folders. The template `Form1` is removed.

## Capabilities

### New Capabilities

- `database-schema`: the nine-table schema, its CHECK and unique constraints, the computed Product code, the create-and-seed script and the separate test database.
- `demo-seed`: the CSV content rules, the seed generator's validation, the drawn images and the NFR-11 coverage of the seeded data.
- `fixed-values`: the enums matching the database values, the Origin tag display text and the category list.
- `philippine-regions`: the province-to-region map and the region-to-island-group map (Appendix A).
- `password-hashing`: hashing and verifying passwords with PBKDF2 (FR-03, NFR-04).
- `shipping-zones`: the Shipping zone and its fee from a Brand region and a delivery province (FR-36 rule, Money rules).
- `order-money`: Item subtotal, Platform fee, Net earnings and Order total for one order (Money rules).
- `order-status`: allowed Order status changes and the Payment status they set (Order rules).
- `review-quality-check`: the four ordered checks and their hints (FR-25, Review quality check).
- `image-storage`: copying images into the app's Images folder and storing relative paths (NFR-12).
- `app-configuration`: the one config file holding the connection string (NFR-02).

### Modified Capabilities

None. No specs exist yet.

## Impact

**Requirements covered:** NFR-02, NFR-10, NFR-11 and NFR-12 in full. The pulled-forward rules cover these only as plain classes with unit tests:

- FR-03 and NFR-04: password hashing;
- FR-25: the Review quality check;
- FR-36: the zone rule;
- the Section 5 Money and Order rules.

**Left for later on purpose:**

- FR-01, FR-02 and FR-04: sign-up, login and logout use `PasswordHasher` in change 2.
- FR-32 and FR-34: `OriginCardFormatter` and the in-app QR in change 4. The spike here only proves QRCoder and the phones.
- FR-18, FR-19, FR-21, FR-22 and NFR-07: `CheckoutQuote`, `CheckoutService` and `OrderStatusService` in change 5.
- FR-25 form wiring: ReviewForm in change 6.
- FR-31: `FeeCalculator.ForMargin` in change 7.
- FR-36 checkout wiring: change 8. Until then checkout charges `ShippingZoneCalculator.FlatFee`.
- NFR-04's parameterized SQL applies to every repository as it is written, from change 2 on.

**Code and projects:**

- `TatakPinoy`: new `Models`, `Rules` and `Data` folders, `appsettings.json` and an `Images` folder; `Form1` is deleted.
- New project `TatakPinoy.SeedGenerator`, added to `TatakPinoy.slnx`.
- New `database/` and `seed/` folders.
- `TatakPinoy.Tests` gains `Rules/` and `Data/` test folders and a database fixture.

**Dependencies:**

- `Microsoft.Data.SqlClient` in the app and tests;
- `QRCoder` in the seed generator, and later in the app;
- the seed generator draws its images with `System.Drawing`, which ships with `net10.0-windows` Windows Forms.

**Docs:** the ADR-0006 build-order table and the `docs/workflow.md` row for change 1 are updated to match the classes pulled forward. A README gives the demo password and the rebuild command.

**Systems:** SQL Server `localhost` gets two databases, `TatakPinoy` (demo) and `TatakPinoy_Test` (tests).
