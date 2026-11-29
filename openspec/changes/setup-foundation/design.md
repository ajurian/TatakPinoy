# Design

## Context

The solution has only the template WinForms app (`Form1`) and an empty xUnit project. Both target `net10.0-windows`. SQL Server 2025 Developer runs on `localhost` with Windows authentication. These records already fix the shape:

- ADR-0002: plain SQL, one repository per table;
- ADR-0003: enum names equal the CHECK values;
- ADR-0004: money is `decimal`, rounded half away from zero;
- ADR-0005: unit tests plus integration tests on `TatakPinoy_Test`, with the schema separable from the seed;
- ADR-0006: rule classes with their exact signatures and test lists.

This design does not repeat those. It settles what they leave open for change 1: how the script is produced, how the seed content is written and checked, where images and config live, and how the QR spike runs.

On 2026-11-29 the developer moved `FeeCalculator.ForOrder`, `OrderStatusRules` and `ReviewQualityCheck` into this change so the full NFR-11 seed lands on Day 1 (proposal, What Changes). Their public interfaces are exactly the ones in ADR-0006.

## Goals / Non-Goals

**Goals:**

- One command regenerates `database/create-and-seed.sql` and the seed images from `seed/*.csv`, and one `sqlcmd` call rebuilds the demo database.
- The seed reuses the app's rule classes, so seeded hashes, fees, payment states and reviews can't drift from the app.
- Later changes find their Models, enums, Regions, config loader, image store and test fixture ready to use.

**Non-Goals:**

- No repositories. Each table's repository arrives with the first change that reads or writes it (change 2 onward).
- No real forms. `LoginForm` is an empty shell so `Program` has something to open; change 2 builds it.
- No in-app QR. The spike proves QRCoder and the phones; change 4 builds `OriginCardFormatter` and the product-page QR.
- No `CheckoutQuote`, `CheckoutService`, `OrderStatusService` or `FeeCalculator.ForMargin`. They stay in changes 5 and 7.

## Decisions

### 1. Projects and folders

```
TatakPinoy/                    WinExe, net10.0-windows
  Models/                      one class per table + enums + OriginTagText
  Rules/                       Regions, Categories, PasswordHasher, ShippingZoneCalculator,
                               FeeCalculator, OrderStatusRules, ReviewQualityCheck
  Data/                        AppConfig, ImageStore (repositories come later)
  Forms/                       LoginForm (shell)
  Images/                      products/ logos/ proofs/ ids/  (seeded PNGs, copied to output)
  appsettings.json
TatakPinoy.SeedGenerator/      Exe, net10.0-windows, UseWindowsForms (for System.Drawing)
TatakPinoy.Tests/              Rules/, Data/, Seed/
database/schema.sql            hand-written, the only schema definition
database/create-and-seed.sql   generated, committed
seed/*.csv                     content
README.md
```

- **Model classes per table, now.** The seed generator builds these nine plain classes, with properties named as the Section 9 columns (`User`, `Brand`, `Product`, `CartItem`, `Order`, `OrderItem`, `OrderStatusHistoryEntry`, `Review`, `Report`), and later repositories map into the same classes.
  - *Alternative:* private row records inside the generator. We rejected it because it duplicates the shapes that change 2's repositories need anyway.
- **The seed generator references the `TatakPinoy` project.** Referencing a WinExe from an Exe is supported. This is how `PasswordHasher`, `ShippingZoneCalculator`, `FeeCalculator`, `OrderStatusRules`, `ReviewQualityCheck`, `Regions` and the enums are reused (ADR-0006, Consequences).
- **`Categories` sits in `Rules` beside `Regions`.** Both are Appendix A lists, and ADR-0003 makes them string lists.
- **`IslandGroup` and `ShippingZone` are enums in `Rules`.** They are never stored, so ADR-0003's database-name rule doesn't apply. `ShippingZoneCalculator` gains `ZoneFor(brandRegion, deliveryProvince)` beside ADR-0006's `FeeFor`, so tests and the seed check can name the zone.
- **`Regions` interface:**
  - `All` (code, name, island group, in Appendix A order);
  - `Provinces` (the 85 names, in research-table order: they fill the checkout dropdown);
  - `RegionOf(province)`;
  - `IslandGroupOf(regionCode)`;
  - `IsProvince(name)`.

  Unknown names throw `ArgumentException`. Lookups are ordinal and case-sensitive, because the values come from dropdowns and the CSV and must match exactly.

### 2. Schema is hand-written; the generator wraps it

`database/schema.sql` is the one schema definition: tables in foreign-key order, named CHECK and UNIQUE constraints, and batches separated by `GO`. It has no `CREATE DATABASE` or `USE`. Two scripts run it:

- **`create-and-seed.sql`**, written by the generator. It is:
  1. a header that, from `master`, sets any existing `TatakPinoy` to `SINGLE_USER WITH ROLLBACK IMMEDIATE`, drops it, creates it and runs `USE TatakPinoy`;
  2. the text of `schema.sql`;
  3. the seed `INSERT`s, one table at a time, each under `SET IDENTITY_INSERT ... ON`.
- **The test fixture**, which runs `schema.sql` against `TatakPinoy_Test`.

Notes on the schema:

- **Product code:** `ProductCode AS ('TP-' + RIGHT('000000' + CAST(ProductId AS VARCHAR(6)), 6)) PERSISTED UNIQUE`.
- **CHECK constraints:** each one lists the exact SRS values (ADR-0003). Extra guards: Stock ≥ 0, Price > 0, Quantity ≥ 1, ratings 1–5.
- **Optional columns:** `Products.MadeIn` is NOT NULL because every tag has one. `Reports.ProductId`, `Reports.AdminAction`, `Reviews.SellerReply`, `ReplyAt`, `Brands.StatusReason`, `ReviewedAt` and `LogoPath` are nullable.
- **Alternative rejected:** generating the schema from the C# Models. That hides the CHECK constraints the course wants visible and adds a code path to test.

### 3. The seed CSVs reference rows by readable keys, and the generator assigns IDs

People write CSVs, so they reference each other by keys a person can read, never by numeric IDs. The generator assigns IDs from 1 in file order and writes them with `IDENTITY_INSERT`, so the Product codes are predictable (the first product is TP-000001).

| File | Key | Main columns |
| --- | --- | --- |
| `users.csv` | Email | FullName, Phone, Role, CreatedAt |
| `brands.csv` | BrandName | SellerEmail, OwnerName, Province, Story, DtiBnNo, BirCorNo, Status, StatusReason, SubmittedAt, ReviewedAt, Reverification (yes/blank) |
| `products.csv` | ProductKey (slug) | BrandName, Name, Category, Price, Stock, Description, Materials, OriginTag, MadeIn, IsHidden, IsSuspended, CreatedAt |
| `orders.csv` | OrderKey | BuyerEmail, BrandName, ShipAddress, ShipProvince, PaymentMethod, Status, PlacedAt |
| `order_items.csv` | — | OrderKey, ProductKey, Quantity, UnitPrice (blank = the product's price) |
| `reviews.csv` | — | OrderKey, ProductKey, ProductRating, DeliveryRating, Text, SellerReply, CreatedAt |
| `cart_items.csv` | — | BuyerEmail, ProductKey, Quantity (includes one Unlisted product for the "Unavailable" demo) |
| `reports.csv` | — | ReporterEmail, BrandName, ProductKey (optional), Note, Status, AdminAction, CreatedAt |

- **Computed by the generator, never written in a CSV:**
  - Region, from the province (`Regions.RegionOf`);
  - image paths;
  - PasswordHash and Salt;
  - Subtotal, PlatformFee and Total (`FeeCalculator.ForOrder`);
  - ShippingFee (`ShippingZoneCalculator.FeeFor`);
  - PaymentStatus and the history rows;
  - ReplyAt (`CreatedAt` + 1 day when there is a reply);
  - ResolvedAt (`CreatedAt` + 1 day for a resolved report).
- **ShippingFee uses the full zone rate for every seeded order**, even though checkout charges the flat ₱60 until change 8. Section 12 says seeded orders keep their stored fees whether or not FR-36 ships.
- **Payment and history are replayed through `OrderStatusRules`:**
  - start with `Placed(method)`;
  - apply Advance up to the target status, then ConfirmReceived for Completed;
  - for Cancelled, apply only Cancel.

  Each step writes one history row, with `ChangedAt` = PlacedAt + 1 day per step. The rules class therefore decides Paid and Unpaid, and the seed can't disagree with the app.
- **Reviews are checked by `ReviewQualityCheck.Evaluate`.** A failure stops the generator with the hint. The generator also checks:
  - the order is Completed;
  - the buyer is the order's buyer;
  - the product is in the order;
  - `CreatedAt` is after the Completed history row.
- **Orders on non-Approved brands:**
  - Rejected brands may not have orders.
  - Pending brands may have orders only when the row says `Reverification=yes`.
  - Suspended brands may have them, since the orders were placed while the brand was Approved.
- **Dates:** ISO `yyyy-MM-ddTHH:mm` in the CSVs, read with the invariant culture. They are fixed in the content, so the seed is the same on every run.
- **CSV reading:** a small hand-written reader for RFC 4180 (quoted fields, doubled quotes, commas and newlines inside quotes). Files are UTF-8. Header names are matched exactly, and an unknown or missing header is an error.
  - *Alternative:* CsvHelper. We rejected it because the reader is about 50 lines and tested, and the generator's dependencies should stay small.
- **Validation collects every error before stopping.** Each error gives the file, the row and the value, and the generator exits 1 without writing anything. Fixing ten typos then takes one run, not ten.

### 4. Seed content (drafted by Claude in apply, reviewed by the developer)

The content is fashion- and beauty-heavy (SRS Section 2, Caveats).

- **Accounts:** 1 Admin, 18 Sellers each with one Brand, and 8 Buyers.
- **Brands:** 12 Approved, 2 Pending (one new, one Re-verification), 2 Rejected and 2 Suspended. They are spread across all three island groups, including at least one brand each in CAR (Benguet), XI (Davao del Sur), IV-A, VII and NIR.
- **Products:** about 70 across all five categories and three Origin tags. At least one each is Hidden, Admin-suspended and Out of stock, and at least four belong to non-Approved brands. That gives US-03 and the "Unavailable" cart something to show.
- **Orders:** about 30 in every status and payment method, covering all three zones, including the exact Section 5 Benguet/Davao del Sur pair delivered to Benguet.
- **Reviews:** about 25, at least one Buyer reviewing the same product from two orders (for "Earlier review"), and several Seller replies.
- **Demo password:** `TatakPinoy2026!`, a constant in the generator and listed in the README.
- **Email domain:** `.test`, for example `admin@tatakpinoy.test`, so no real address is used.

### 5. Seed images are drawn deterministically and committed

`ImageDrawer` uses `System.Drawing` to draw PNGs into `TatakPinoy/Images/<kind>/`:

| Kind | File name | Size | What it shows |
| --- | --- | --- | --- |
| Product | `seed-TP-000001.png` | 600×600 | a category color, a simple category glyph and the product name |
| Logo | `seed-brand-01-logo.png` | 300×300 | the brand's initials in a circle |
| Proof | `seed-brand-01-proof.png` | 800×600 | a mock "DTI Business Name Certificate (SAMPLE)" with the brand name and DTI no. |
| Owner ID | `seed-brand-01-id.png` | 640×400 | an ID-card layout with a diagonal red "SAMPLE — NOT A REAL ID" band |

- **Colors come from a hash of the name**, so a rerun gives byte-identical files and git shows no churn.
- **The images are committed**, so a fresh clone builds and runs without running the generator. This also covers the daily off-laptop copy. About 140 small PNGs, roughly 2 MB.
- **Build output:** the app's `.csproj` copies `Images\**` to the output folder with `PreserveNewest`.
- **The generator writes images and the script together.** The generator deletes only `seed-*` files before redrawing, so uploads made during testing survive.

### 6. ImageStore

`Data/ImageStore` is an instance class that takes the base directory, so tests use a temp folder; the app passes `AppContext.BaseDirectory`.

- `Save(sourcePath, ImageKind)` copies the file to `Images/<kind>/<guid><ext>` and returns the relative path, for example `Images/products/3f2a….jpg`. Paths always use `/`, so the stored value doesn't depend on the OS.
- `Resolve(relativePath)` returns the full path.
- `ImageKind` is `Product`, `Logo`, `Proof` or `OwnerId`.
- Allowed extensions are `.png`, `.jpg`, `.jpeg` and `.bmp`, compared ignoring case. Anything else, or a missing file, throws `ArgumentException`: the form's file dialog filter makes that a bug (ADR-0006 conventions).

**Trade-off:** uploads live in the build output, so `dotnet clean` or a rebuild into a new folder loses them. That is acceptable, because the demo database is rebuilt from the seed before the demo anyway (SRS Section 12).

### 7. Config: `appsettings.json` read with System.Text.Json

`appsettings.json` sits beside the exe and holds `{ "ConnectionStrings": { "TatakPinoy": "..." } }`, with `Connect Timeout=5` added to the CLAUDE.md string. `Data/AppConfig.Load(directory)` reads it with `System.Text.Json` and exposes `ConnectionString`. It throws `InvalidOperationException` naming the file when the file is missing or the key is empty. `AppConfig.ForDatabase(name)` swaps the database name through `SqlConnectionStringBuilder` (the tests use it for `TatakPinoy_Test`).

- *Alternative:* `App.config` with `System.Configuration.ConfigurationManager`. It adds a package and XML for one value.
- *Alternative:* `Microsoft.Extensions.Configuration`. That is three packages for one string.

`Program.Main` order: load config, then open and close one connection (the timeout keeps a down server to about 5 s), then run `LoginForm`. A failure shows a `MessageBox` and returns. The could-not-reach message is "Can't reach the TatakPinoy database. Rebuild it with: sqlcmd -S localhost -E -C -i database\create-and-seed.sql".

The app's `appsettings.json` is copied to output, and because it is a project-reference content item it also lands in the test and generator outputs. The tests load it, then call `ForDatabase("TatakPinoy_Test")`.

### 8. Test fixture and test layout

- **`Data/DatabaseFixture`** is an xUnit collection fixture (`[Collection("Database")]`). It is created once per run for every integration test class.
  1. It connects to `master` on the configured server.
  2. It drops `TatakPinoy_Test` (with `SINGLE_USER WITH ROLLBACK IMMEDIATE`) and creates it again.
  3. It runs `schema.sql`, split on lines that are only `GO`.

  `schema.sql` reaches the test output through a linked `<None Include="..\database\schema.sql" Link="schema.sql" CopyToOutputDirectory="PreserveNewest" />`.
- **`Data/SchemaTests`** inserts rows with raw parameterized `SqlCommand`s, since there are no repositories yet. It checks the CHECK refusals, the computed Product code, the three uniques and the stock guard. Names and emails are unique per test (ADR-0005).
- **`Rules/*Tests`** has one file per rule class, as ADR-0006 lists, plus `RegionsTests` and `CategoriesTests`.
  - `PasswordHasherTests` keeps to about four hashes, because each takes about 0.25 s.
- **`Seed/*Tests`** makes the test project reference the generator project. These tests cover:
  - `CsvReaderTests`: quoting edge cases;
  - `SeedValidationTests`: small inline CSV fixtures for each rejection in the demo-seed spec;
  - `SeedCoverageTests`: builds the real `seed/` content in memory and asserts the NFR-11 counts, the three zones, the money and payment invariants, an "Earlier review" pair and the single Admin.

  The builder takes the password hasher as a `Func<string, HashedPassword>`, so coverage tests pass a fast fake. One test uses the real `PasswordHasher` on one account to prove the demo password verifies.

### 9. Script encoding

The script holds "₱", "—", "ñ" and Filipino text, so the generator writes it as UTF-8 **with BOM**. `sqlcmd` then reads it as UTF-8 with no `-f` flag. Every string literal is `N'...'` with `'` doubled. Binary values are `0x…` hex. Decimals and dates are written in the invariant culture (`2026-11-20T10:00:00`). Text columns are `NVARCHAR`.

### 10. QR spike: `TatakPinoy.SeedGenerator qr-test`

This mode writes three PNGs of the exact Section 5 example card (with "—") to `artifacts/qr-test/`, which is git-ignored:

- `utf8-eci.png`: `forceUtf8: true` with the UTF-8 ECI header;
- `utf8-plain.png`: `forceUtf8: true`, no ECI and no BOM;
- `utf8-bom.png`: `forceUtf8: true`, `utf8BOM: true`.

All three use ECC level M. The developer scans each on two phones, using the stock camera apps (one Android, one iPhone if available), and records which variants show the "—" and the line breaks correctly. The settings that pass both phones go into the `docs/adr/` record this change adds (ADR-0007) for change 4 to copy.

If no variant shows "—" on both phones, the fallback is an SRS revision replacing "—" with "-" on the card. That would be decided before change 4, not here. QRCoder is pinned to an exact version in the generator `.csproj`.

### 11. Doc updates

- `docs/adr/0006-logic-classes-outside-the-forms.md`: the Build order table moves `FeeCalculator.ForOrder`, `OrderStatusRules` and `ReviewQualityCheck` into change 1.
- `docs/workflow.md`: change 1's Requirements cell lists them.
- `README.md` (new): what the app is, the demo password, the admin email, the rebuild command, how to regenerate the seed and how to run the tests.

## Risks / Trade-offs

- **[A ~70-product and ~30-order CSV draft takes hours on Day 1]** → Claude drafts it during apply, and the generator's validation catches inconsistencies at once. If time runs short, cut to the Section 12 floor of 5 brands, keeping one per status and all three zones, and grow later.
- **[600,000 PBKDF2 iterations × ~27 accounts ≈ 7–10 s per generator run]** → Accepted (ADR-0006). Coverage tests use a fake hasher, so `dotnet test` stays fast.
- **[`sqlcmd` reads the script in the wrong code page and mangles "₱", "—" or "ñ"]** → UTF-8 with BOM plus `N''` literals. A manual task checks a seeded "—" and "ñ" in SSMS after the rebuild.
- **[Pulled-forward rule classes are built before their forms, so their interfaces might not fit]** → They follow ADR-0006's signatures exactly, which were designed around those forms. Changes 5 and 6 may extend them but should not need to change them.
- **[Phones mis-show "—" or ignore line breaks in the QR]** → Three encodings tested on Day 1. The fallback ("-") is an SRS-level decision taken before change 4.
- **[Referencing the WinExe app from the generator and the tests pulls WinForms into both]** → Harmless on `net10.0-windows`, and the rule classes themselves reference no WinForms (verified by `Rules` having no `System.Windows.Forms` usings).
- **[Uploaded images live in the build output and vanish on clean]** → Accepted; the demo rebuilds from the seed (Decision 6).
- **[Dropping `TatakPinoy` with `ROLLBACK IMMEDIATE` kills an open SSMS session on it]** → Intended for a rebuild. The README says so.

## Migration Plan

No existing data. To build:

1. `dotnet run --project TatakPinoy.SeedGenerator` writes `database/create-and-seed.sql` and the `Images/` PNGs.
2. `sqlcmd -S localhost -E -C -i database/create-and-seed.sql` builds `TatakPinoy`.
3. `dotnet test TatakPinoy.slnx` builds `TatakPinoy_Test` by itself.

To roll back, delete the two databases in SSMS. Nothing else depends on them yet.

## Open Questions

- Which QR encoding variant passes on both phones. This is answered by the manual spike, and the result goes into ADR-0007. Only the encoder flags change, not this plan.
