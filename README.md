# Tatak Pinoy

A Windows Forms marketplace where buyers shop only from brands proven to be Filipino-owned, and every product states honestly where it was made. It is a finals project for Event-Driven Programming and ADET. The requirements are in [`docs/Tatak Pinoy — Software Requirements Specification.md`](docs/Tatak%20Pinoy%20—%20Software%20Requirements%20Specification.md).

- C# Windows Forms on .NET 10 (`net10.0-windows`)
- SQL Server on `localhost` with Windows authentication, through `Microsoft.Data.SqlClient`

## Demo accounts

Every seeded account uses the same password:

```
TatakPinoy2026!
```

| Role | Email |
| --- | --- |
| Admin | `admin@tatakpinoy.test` |
| Seller (Approved brand, Habi Co.) | `liza.bautista@tatakpinoy.test` |
| Seller (Pending brand, Lupa Ceramics) | `lani.bernardo@tatakpinoy.test` |
| Seller (Rejected brand, Kopya Trading) | `jerry.tan@tatakpinoy.test` |
| Seller (Suspended brand, Lakbay Shades) | `noel.sarmiento@tatakpinoy.test` |
| Buyer | `ana.reyes@tatakpinoy.test` |

The full list is in [`seed/users.csv`](seed/users.csv). Every email is on the reserved `.test` domain, and all people and brands are made up.

## Build the database

The app connects with the connection string in `TatakPinoy/appsettings.json`:

```
Server=localhost;Database=TatakPinoy;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=5
```

Run this from the repository root to rebuild the demo database from scratch:

```
sqlcmd -S localhost -E -C -i database/create-and-seed.sql
```

> **Warning:** the script drops `TatakPinoy` first. It closes any open session on that database, SSMS query windows included. Reconnect afterwards.

Rebuild before every demo, so the database holds only the seed data. SQL Server must be running, but SSMS doesn't need to be open.

## Change the demo data

The demo content lives in the CSV files in [`seed/`](seed/). After editing them, regenerate the script and images, then rebuild:

```
dotnet run --project TatakPinoy.SeedGenerator
sqlcmd -S localhost -E -C -i database/create-and-seed.sql
```

The generator checks every value against the app's fixed lists and rules: provinces, categories, Origin tags, statuses, Shipping zones and the Review quality check. If anything is wrong, it lists each problem with its file, row and value, and writes nothing. When the content is valid, it writes `database/create-and-seed.sql` and the placeholder images in `TatakPinoy/Images/`.

Only `database/schema.sql` defines the tables. Never edit `create-and-seed.sql` by hand.

## Run the tests

```
dotnet build TatakPinoy.slnx
dotnet test TatakPinoy.slnx
```

Integration tests rebuild their own database, `TatakPinoy_Test`, on every run. They never touch `TatakPinoy`.

## QR scan test

```
dotnet run --project TatakPinoy.SeedGenerator -- qr-test
```

This writes test QR codes of the SRS example origin card to `artifacts/qr-test/`. The scan results are in [ADR-0007](docs/adr/0007-qr-origin-card-encoding.md).

## Where things are

| Path | What |
| --- | --- |
| `TatakPinoy/` | The app: `Forms`, `Models` (one class per table), `Data` (repositories, config, images), `Rules` (business rules with no UI or SQL) |
| `TatakPinoy.SeedGenerator/` | Builds the create-and-seed script and the images from `seed/` |
| `TatakPinoy.Tests/` | xUnit tests: `Rules/` unit tests, `Data/` integration tests, `Seed/` generator tests |
| `database/` | `schema.sql` (hand-written) and `create-and-seed.sql` (generated) |
| `docs/` | SRS, decision records (`adr/`), user flows, UI guidelines, build workflow |
| `openspec/` | Planned and archived changes |
