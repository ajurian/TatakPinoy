# Unit tests on business rules, integration tests on a separate database

Tests live in `TatakPinoy.Tests` (xUnit) at two levels. Forms get no automated tests; the per-change manual checklist built from SRS Section 7 and `docs/flows/` covers them.

- **Unit tests** cover the plain C# business-rule classes through their public methods: fees, shipping zones, status transitions, the review quality check, origin card text and password hashing. They touch neither SQL nor WinForms, so they run in milliseconds and carry most of the Section 5 coverage.
- **Integration tests** cover the repositories and the order transaction (NFR-07: the guarded stock update, one order per brand, the first status-history row, emptying the cart and the rollback on a short item). They run against `TatakPinoy_Test` on the same `localhost` instance, never against the demo database `TatakPinoy`.

A fixture rebuilds `TatakPinoy_Test` once per test run from the schema part of the create-and-seed script, with no seed rows. Each test inserts the rows it needs, using unique emails and names, and asserts only on those rows. We rejected wrapping each test in a rolled-back `TransactionScope`, because the order transaction opens its own `SqlTransaction` and would then behave differently under test than in the app.

## Consequences

- The seed generator (change 1, `setup-foundation`) must write the schema and the seed rows as separable parts. The demo still builds from one create-and-seed script (NFR-02), and the test fixture runs only the schema part.
- The test connection string differs from the app's only in the database name.
