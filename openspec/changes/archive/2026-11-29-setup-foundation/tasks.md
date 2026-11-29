# Tasks

Rule classes are built test-first (`mattpocock-skills:tdd`): one failing test, then one passing change. Each task names the test class it targets.

## 1. Scaffolding

- [x] 1.1 Create the `Models`, `Rules`, `Data`, `Forms` and `Images/{products,logos,proofs,ids}` folders in `TatakPinoy` (keep the empty image folders with `.gitkeep`). Delete `Form1.*` and add an empty `Forms/LoginForm` shell titled "Tatak Pinoy", which `Program` runs. Verify with `dotnet build TatakPinoy.slnx` and confirm the app opens the empty LoginForm.
- [x] 1.2 Add `Microsoft.Data.SqlClient` (8.0.0, the latest stable) to `TatakPinoy` and `TatakPinoy.Tests`. In `TatakPinoy.csproj`, copy `appsettings.json` and `Images\**` to output with `PreserveNewest`. Verify the build output holds `appsettings.json` and `Images/`.
- [x] 1.3 Create `TatakPinoy.SeedGenerator` as a console project (`net10.0-windows`, `UseWindowsForms`, Nullable on). Reference `TatakPinoy`, add `QRCoder` pinned to an exact version and add the project to `TatakPinoy.slnx`. Make `TatakPinoy.Tests` reference it too. Add `artifacts/` to `.gitignore`. Verify `dotnet build TatakPinoy.slnx` succeeds, and that `dotnet run --project TatakPinoy.SeedGenerator -- --help` prints usage for `generate` and `qr-test`.

## 2. Fixed values (spec: fixed-values)

- [x] 2.1 Write `Tests/Rules/FixedValuesTests` first, then add `Models/Role`, `BrandStatus`, `OrderStatus`, `PaymentStatus`, `PaymentMethod`, `ReportStatus` and `AdminAction`. Each member name must equal its CHECK value, and `Enum.Parse` of "Verified" as BrandStatus must throw. Verify the tests pass.
- [x] 2.2 Write `Tests/Rules/OriginTagTextTests` first, then add `Models/OriginTag` (`PhMade`, `PhDesigned`, `DisclosedImport`) and `Models/OriginTagText` (`ToText` and `Parse`, two-way; "PH Made" is refused). Verify the tests pass.
- [x] 2.3 Write `Tests/Rules/CategoriesTests` first, then add `Rules/Categories.All` with the five Appendix A names in order. Verify the tests pass.
- [x] 2.4 Add the nine Models table classes: `User`, `Brand`, `Product`, `CartItem`, `Order`, `OrderItem`, `OrderStatusHistoryEntry`, `Review` and `Report`. Property names and types must match the SRS Section 9 columns: `decimal` for money, `DateTime` for dates, enums for listed values, `byte[]` for PasswordHash and Salt, nullable where design.md §2 says. Verify the build succeeds and that `Rules`/`Models` contain no `System.Windows.Forms` or `Microsoft.Data.SqlClient` usings (grep).

## 3. Philippine regions (spec: philippine-regions)

- [x] 3.1 Write `Tests/Rules/RegionsTests` first, covering every philippine-regions scenario:
  - 18 regions in order with their island groups (MIMAROPA Luzon, NIR Visayas, BARMM Mindanao);
  - 85 unique provinces;
  - the NIR provinces;
  - Sulu → IX, Metro Manila → NCR, Isabela → II, City of Isabela → IX;
  - every region has a province;
  - "Compostela Valley" throws.

  Then add `Rules/IslandGroup` and `Rules/Regions` (`All`, `Provinces`, `RegionOf`, `IslandGroupOf`, `IsProvince`), copying the 85 rows exactly from `docs/research/psgc-province-to-region.md` §2. Verify the tests pass.

## 4. Shipping zones (spec: shipping-zones)

- [x] 4.1 Write `Tests/Rules/ShippingZoneCalculatorTests` first:
  - the Section 5 Benguet/Davao del Sur example (₱60 and ₱130);
  - CAR to Laguna is ₱90;
  - NCR to Palawan is ₱90;
  - VII to Negros Occidental is ₱90;
  - NCR to Metro Manila is ₱60;
  - `FlatFee` is 60;
  - an unknown province or region throws.

  Then add `Rules/ShippingZone` and `Rules/ShippingZoneCalculator` (`ZoneFor`, `FeeFor`, `FlatFee`, with the ₱60, ₱90 and ₱130 constants only in this class). Verify the tests pass.

## 5. Password hashing (spec: password-hashing)

- [x] 5.1 Write `Tests/Rules/PasswordHasherTests` first, keeping it to about four hashes:
  - the right password verifies;
  - "demo123!" fails against "Demo123!";
  - two hashes of one password differ in salt and hash;
  - the lengths are 32 and 16.

  Then add `Rules/HashedPassword` and `Rules/PasswordHasher`, as ADR-0006 specifies (PBKDF2-SHA256, 600,000 iterations, `FixedTimeEquals`). Verify the tests pass.

## 6. Order money (spec: order-money)

- [x] 6.1 Write `Tests/Rules/FeeCalculatorTests` first:
  - 2 × ₱250.00 + 1 × ₱99.50 gives a subtotal of ₱599.50 and a fee of ₱29.98;
  - ₱10.10 gives ₱0.51;
  - ₱1,000.00 with ₱130 shipping gives ₱950.00 net and ₱1,130.00 total;
  - quantity 0, a negative price, negative shipping and an empty item list each throw.

  Then add `Rules/OrderMoney` and `Rules/FeeCalculator` with `PlatformRate` and `ForOrder` only (`ForMargin` stays in change 7). Verify the tests pass.

## 7. Order status (spec: order-status)

- [x] 7.1 Write `Tests/Rules/OrderStatusRulesTests` first:
  - `Placed` per method (COD Unpaid; GCash and Card Paid);
  - the Advance chain;
  - COD becomes Paid at Delivered and stays Unpaid at Shipped;
  - ConfirmReceived only from Delivered;
  - cancelling a Placed Paid order keeps it Paid and sets `RestoresStock`;
  - a theory over all 6 × 3 status-and-action pairs, with exactly the five allowed;
  - `Apply` throws when `Allows` is false.

  Then add `Rules/OrderAction`, `Rules/OrderChange` and `Rules/OrderStatusRules`, as ADR-0006 specifies. Verify the tests pass.

## 8. Review quality check (spec: review-quality-check)

- [x] 8.1 Write `Tests/Rules/ReviewQualityCheckTests` first, covering every review-quality-check scenario:
  - the first failing check's hint wins;
  - a missing or out-of-range rating;
  - 39 against 40 characters, with N in the hint;
  - trailing spaces don't count;
  - 4 against 5 repeated letters, and the mixed-case run;
  - "₱100000" and "....." are allowed;
  - the US-05 sentence gives "Tell others about the fit, material or quality.";
  - "maayos ang tahi" and "quality seller" survive the filler check;
  - capitals and punctuation are ignored;
  - a theory over all 21 filler phrases.

  Then add `Rules/ReviewQualityResult` and `Rules/ReviewQualityCheck`, as ADR-0006 specifies (filler list private, longest first, word boundaries, at least 20 letters or digits left). Verify the tests pass.

## 9. App configuration and startup (spec: app-configuration)

- [x] 9.1 Write `Tests/Data/AppConfigTests` first, using a temp folder:
  - loads the connection string;
  - a missing file or empty key throws a message naming `appsettings.json`;
  - `ForDatabase("TatakPinoy_Test")` changes only the database name.

  Then add `appsettings.json` (the CLAUDE.md connection string plus `Connect Timeout=5`) and `Data/AppConfig` (`Load`, `ConnectionString`, `ForDatabase`). Verify the tests pass.
- [x] 9.2 Wire `Program.Main`: load the config, test one connection, then run LoginForm. Each failure shows the message from design.md §7 and exits. Verify by hand that a renamed `appsettings.json` shows the missing-file message, that an edited database name of `NoSuchDb` shows the could-not-reach message with the rebuild command, and that the shipped config opens LoginForm once the database exists (after group 13).

## 10. Database schema and test fixture (spec: database-schema)

- [x] 10.1 Write `database/schema.sql`. It holds the nine Section 9 tables in foreign-key order, INT IDENTITY keys, DECIMAL(10,2) money, DATETIME2 dates and NVARCHAR text. It also holds the named CHECK constraints with the exact SRS values, the ratings 1–5, Stock ≥ 0, Price > 0 and Quantity ≥ 1 checks, and the uniques on Email, SellerUserId, ProductCode and OrderItemId. The persisted computed `ProductCode` comes from design.md §2, and PasswordHash and Salt are VARBINARY(32)/(16). There is no `CREATE DATABASE` or `USE`, and batches are split by `GO`. Verify it runs cleanly with `sqlcmd -S localhost -E -C -d <scratch db> -i database/schema.sql` against a scratch database.
- [x] 10.2 Add `Tests/Data/DatabaseFixture` and the `"Database"` collection: drop and recreate `TatakPinoy_Test` from `master`, then run the linked `schema.sql` split on `GO`. Verify that a trivial `[Collection("Database")]` test can count nine user tables in `TatakPinoy_Test`, and that the `TatakPinoy` database is untouched.
- [x] 10.3 Write `Tests/Data/SchemaTests`, using raw parameterized `SqlCommand` and unique emails and names per test, covering every database-schema scenario:
  - Status "Approved" accepted and "Verified" refused;
  - OriginTag "PH Made" refused;
  - ratings 0 and 6 refused;
  - ProductId 123 gives "TP-000123" (insert with `IDENTITY_INSERT`);
  - a second brand per seller, a second review per order item and a duplicate email each refused;
  - a negative stock UPDATE fails;
  - the column types for PasswordHash and Salt.

  Verify `dotnet test` passes.

## 11. Image storage (spec: image-storage)

- [x] 11.1 Write `Tests/Data/ImageStoreTests` first, using a temp base directory:
  - `Save` copies to `Images/<kind>/` with a new name and the original extension, and leaves the original;
  - saving the same file twice gives two files;
  - the returned path starts with `Images/` and has no drive letter;
  - `Resolve` returns the copied file;
  - `.pdf` and a missing file throw, and nothing is copied.

  Then add `Data/ImageKind` and `Data/ImageStore`, as design.md §6 specifies. Verify the tests pass.

## 12. Seed generator (spec: demo-seed)

- [x] 12.1 Write `Tests/Seed/CsvReaderTests` first: quoted commas, doubled quotes, newlines inside quotes, UTF-8 "ñ" and "—", and an unknown or missing header error. Then add `SeedGenerator/CsvReader`. Verify the tests pass.
- [x] 12.2 Write `Tests/Seed/SeedValidationTests` first, using small inline CSV sets and a fake hasher. They cover every rejection in the demo-seed spec, and each one must name the file, the row and the value:
  - category "Accessories";
  - province "Compostela Valley";
  - PH-Designed made in "Philippines";
  - PH-Made made in "Vietnam";
  - a review on a Shipped order;
  - the US-05 padded review text;
  - an order on a Rejected brand, and on a Pending brand without `Reverification`;
  - all errors are collected before stopping.

  Then add `SeedGenerator/SeedBuilder`, which:
  - loads the eight CSVs from design.md §3;
  - validates them against `Categories`, `Regions`, `OriginTagText` and the enums;
  - assigns IDs in file order;
  - derives Region;
  - hashes the demo password per account through the injected hasher;
  - computes order money with `FeeCalculator.ForOrder` and the shipping fee with `ShippingZoneCalculator.FeeFor`;
  - replays Payment status and history through `OrderStatusRules`;
  - checks reviews with `ReviewQualityCheck`.

  Verify the tests pass.
- [x] 12.3 Add `SeedGenerator/ImageDrawer`, which draws the four image kinds from design.md §5 deterministically: the owner-ID specimen carries "SAMPLE — NOT A REAL ID", and only `seed-*` files are replaced. `SeedBuilder` sets each row's relative image path. Verify that a `Tests/Seed/ImageDrawerTests` test shows drawing the same brand twice gives byte-identical PNGs, and check one owner-ID image by eye.
- [x] 12.4 Add `SeedGenerator/SqlScriptWriter`, which writes UTF-8 with BOM:
  - the drop/create/`USE` header;
  - the `schema.sql` text;
  - per-table `INSERT`s under `IDENTITY_INSERT`, with `N''` literals, doubled quotes, `0x` hex binaries and invariant decimals and dates.

  Verify with `Tests/Seed/SqlScriptWriterTests`: an apostrophe and "ñ" are escaped correctly, a decimal is written as `29.98` under a comma-decimal culture (`de-DE`), and the file starts with the UTF-8 BOM.
- [x] 12.5 Wire `SeedGenerator/Program`. `generate` (the default) finds the repo root by walking up to `TatakPinoy.slnx`, builds the seed with the real `PasswordHasher`, writes the images and `database/create-and-seed.sql`, and prints row counts per table. A validation error exits 1, lists the errors and writes nothing. Verify by running it on a deliberately broken copy of one CSV and confirming that nothing is written and the exit code is 1.

## 13. Seed content (spec: demo-seed)

- [x] 13.1 Draft `seed/users.csv` and `seed/brands.csv` per design.md §4:
  - 1 Admin (`admin@tatakpinoy.test`), 18 Sellers and 8 Buyers, all on `.test` emails;
  - 18 brands: 12 Approved, 2 Pending (one Re-verification), 2 Rejected with reasons, 2 Suspended with reasons;
  - brands spread over all three island groups, including Benguet and Davao del Sur;
  - fashion and beauty heavy, with original brand names and stories (no real companies).

  Verify that the generator accepts the files.
- [x] 13.2 Draft `seed/products.csv` with about 70 products across all five categories and three Origin tags, with valid Made in values. At least one product each is Hidden, Admin-suspended and Out of stock, and some belong to non-Approved brands. Verify that the generator accepts the file.
- [x] 13.3 Draft `seed/orders.csv`, `seed/order_items.csv`, `seed/cart_items.csv` and `seed/reports.csv`:
  - about 30 orders in all six statuses and all three payment methods, covering all three zones;
  - one Buyer's Benguet-brand and Davao del Sur-brand orders delivered to Benguet;
  - a cart holding one Unlisted product;
  - Open, Dismissed and Actioned reports.

  Verify that the generator accepts the files.
- [x] 13.4 Draft `seed/reviews.csv` with about 25 reviews on Completed orders, all passing `ReviewQualityCheck`. Include one Buyer reviewing the same product from two orders, and several Seller replies. Verify that the generator accepts the file.
- [x] 13.5 Write `Tests/Seed/SeedCoverageTests` on the real `seed/` folder with a fake hasher, covering every demo-seed coverage scenario:
  - 15–20 brands, each status present;
  - at least 60 products, every category and tag, plus Hidden, Admin-suspended and Out of stock;
  - all six order statuses;
  - fees of ₱60, ₱90 and ₱130, each equal to `FeeFor`;
  - the Money invariants;
  - COD payment by status, and GCash and Card always Paid;
  - the Completed and Cancelled history chains;
  - an Earlier-review pair and a Seller reply;
  - exactly one Admin;
  - distinct salts;
  - reasons on Rejected and Suspended brands.

  Add one test using the real `PasswordHasher` on one seeded account with `TatakPinoy2026!`. Verify the tests pass.
- [x] 13.6 Run `dotnet run --project TatakPinoy.SeedGenerator`, then `sqlcmd -S localhost -E -C -i database/create-and-seed.sql`. Verify in SSMS:
  - the row counts match the generator's printout;
  - `SELECT ProductCode FROM Products WHERE ProductId = 1` gives `TP-000001`;
  - a story with "ñ" and an owner-ID path display correctly;
  - running the script a second time succeeds and gives the same counts.

  Commit the generated script and the images.

## 14. QR spike (risk check, SRS Section 12)

- [x] 14.1 Add `SeedGenerator/QrTest` (the `qr-test` mode). It writes `artifacts/qr-test/utf8-eci.png`, `utf8-plain.png` and `utf8-bom.png` of the exact Section 5 example card at ECC level M, as design.md §10 specifies. Verify that the three PNGs exist and open.
- [x] 14.2 Scan each PNG from a screen with two phones' stock camera apps (US06-M1). Note for each variant whether the seven lines, the line breaks and "—" show correctly. Record the result and the chosen QRCoder flags in `docs/adr/0007-qr-origin-card-encoding.md`. If no variant passes on both phones, write that down and flag the "—" → "-" fallback for an SRS revision before change 4.

## 15. Docs

- [x] 15.1 Update the Build order table in `docs/adr/0006-logic-classes-outside-the-forms.md`, moving `FeeCalculator.ForOrder`, `OrderStatusRules` and `ReviewQualityCheck` into change 1 and noting the 2026-11-29 decision. Update change 1's Requirements cell in `docs/workflow.md` to match. Verify that both files name the same classes for change 1.
- [x] 15.2 Write `README.md`. It covers what the app is, the demo password `TatakPinoy2026!`, the admin email, how to regenerate the seed, how to rebuild the database (with a warning that it closes open SSMS sessions on `TatakPinoy`) and how to run the tests. Verify by following its rebuild steps from a fresh terminal and confirming they work as written.

## 16. Final check

- [x] 16.1 Run `dotnet build TatakPinoy.slnx` and `dotnet test TatakPinoy.slnx`. Verify both succeed with no warnings about nullable models.
- [x] 16.2 Manual checklist. There is no user story for this change, so walk its spec scenarios end to end:
  - rebuild `TatakPinoy` from `database/create-and-seed.sql`;
  - start the app and confirm LoginForm opens (app-configuration);
  - in SSMS, confirm each Brand status, each Order status and each Shipping fee of ₱60, ₱90 and ₱130 is present;
  - confirm the Benguet/Davao del Sur pair delivered to Benguet stores ₱60 and ₱130 (the US-04 FR-36 criterion's data);
  - open a seeded owner-ID image and see "SAMPLE — NOT A REAL ID";
  - confirm ADR-0007 records a passing US06-M1 two-phone scan.

## Workflow follow-up

- UI review is not needed: no real form is built in this change.
- Run `mattpocock-skills:code-review` against `facd22a`, with `openspec/changes/setup-foundation/` as the spec.
- Copy the project, seed script and build off the laptop (end of Day 1).
- Archive with `/openspec-archive-change setup-foundation`, tick change 1 in `docs/workflow.md` and commit.
