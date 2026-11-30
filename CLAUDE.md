# Tatak Pinoy

A C# WinForms marketplace (net10.0-windows) on SQL Server. It is a finals project built by one developer in two to three days.

## Sources of truth

- **Requirements**: `docs/Tatak Pinoy — Software Requirements Specification.md`. Read the relevant section before you plan, build or test any feature. Use its FR/NFR IDs, Section 5 business rules and Appendix A lists exactly as written.
- **Vocabulary**: `GLOSSARY.md`. Use its terms in code, tests and specs. Read it whenever you name a class, table or method.
- **Decisions**: `docs/adr/`. Check it before you change architecture, data access or the stack.
- **User flows**: `docs/flows/`. Read the matching flow before you build or test a form. Its step IDs are the manual test steps.
- **UI rules**: `docs/ui-guidelines.md`. Apply it to every form you build or review.

## Workflow

- **Roadmap**: `docs/workflow.md`. It lists the phases, the ordered OpenSpec changes and the steps for each change. Read it before you start, resume or finish any change, and tick its boxes as work completes.
- **Per-change loop**: the "loop for each change" in `docs/workflow.md` sets the order of skills and the commit points from branch to merge. Each change runs on its own branch. Commit and push that branch at each commit point without asking. Ask before you merge into main or push main.
- `openspec/config.yaml` holds the per-artifact rules and the apply and archive guidance.

If time runs short, drop Should groups from the bottom of the roadmap table. Day 3 ends with bug fixes only.

## Code shape

- Business rules (fees, shipping zones, status transitions, review quality check, origin card text, password hashing) live in plain C# classes that reference neither WinForms nor SQL. xUnit tests in `TatakPinoy.Tests` cover them through their public methods.
- Forms stay thin: they read input, call those classes or a repository, and show the result.
- Data access goes through one repository class per table, using `Microsoft.Data.SqlClient` with parameterized SQL. Placing an order runs in one transaction (SRS Section 5).
- Status values match the database CHECK constraints and the C# enum names exactly.

## Commands

- Build: `dotnet build TatakPinoy.slnx`
- Test: `dotnet test TatakPinoy.slnx`

- Database: the default SQL Server instance `localhost` (SQL Server 2025 Developer, which covers the SRS's "Express is enough"), using Windows authentication. Connection string: `Server=localhost;Database=TatakPinoy;Integrated Security=True;TrustServerCertificate=True`. Run scripts with `sqlcmd -S localhost -E -C -i <file>`.

This machine's newest SDK is .NET 11. The projects deliberately target .NET 10 LTS (SRS NFR-01, v1.3), so keep `net10.0-windows`.

## Agent skills

### Issue tracker

Work is tracked as OpenSpec changes in `openspec/changes/`, ordered by the roadmap in `docs/workflow.md`; there are no GitHub issues. See `docs/agents/issue-tracker.md`.

### Triage labels

The five default labels, recorded as a `Status:` line in a change's `proposal.md`. See `docs/agents/triage-labels.md`.

### Domain docs

Single-context: `GLOSSARY.md` and `docs/adr/` at the repo root. See `docs/agents/domain.md`.
