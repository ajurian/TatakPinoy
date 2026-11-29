# Build workflow

How Tatak Pinoy is built from the SRS using OpenSpec and the project's skills. One developer, two to three days. Tick each box when it's done, so this file shows where the build stands.

## Phase 0: Setup

- [x] Git repository, .NET `.gitignore`, starting state committed
- [x] `TatakPinoy.Tests` xUnit project (.NET 10) in the solution
- [x] `openspec/config.yaml` project context and per-artifact rules
- [x] `CLAUDE.md`
- [x] SQL Server and SSMS checked (SQL Server 2025 Developer on `localhost`, SSMS 22; no manual setup needed)

## Phase 1: Shared understanding (once)

- [x] `mattpocock-skills:grilling` on the SRS: open questions closed, defaults confirmed, decisions recorded in SRS v1.4
- [x] `mattpocock-skills:domain-modeling`: write `GLOSSARY.md` and the first decision records in `docs/adr/` (stack and .NET 10, plain SQL repositories, status names matching the database CHECKs, money rounding, test strategy)
- [x] `mattpocock-skills:codebase-design`: write a decision record naming the logic classes that sit outside the forms: `PasswordHasher`, `ReviewQualityCheck`, `FeeCalculator`, `ShippingZoneCalculator`, `BrandStatusRules`, `OrderStatusRules`, `OriginCardFormatter`, `CheckoutService` (ADR-0006, which adds `CheckoutQuote` and `OrderStatusService`)
- [x] `mattpocock-skills:research`: build the province-to-region list from the PSA's PSGC list (SRS Appendix A)

## Phase 2: Flows and UI rules (once, full version)

- [x] `user-flows` in wireflow mode: one flow per user story (US-01 to US-06) in `docs/flows/`. Their step IDs are the steps of each change's manual checklist
- [x] `ui-ux-laws` in building mode: `docs/ui-guidelines.md` covering colors and fonts, control sizes, grouping, errors beside the field (NFR-06), at most 3 clicks (NFR-08), calm storefront (NFR-09) and filters under 1 second (NFR-03)

## Phase 3: OpenSpec changes

Build every Must before any Should. The Should groups are ordered so the items the SRS drops first (Section 12) come last; drop a whole group from the bottom if time runs out.

| Done | # | Change | Requirements | Day |
|---|---|---|---|---|
| [x] | 1 | `setup-foundation` | NFR-02, NFR-10, NFR-11, NFR-12: create-and-seed script, seed generator with CSVs in `seed/` and drawn images, connection config, province-to-region list, the rule classes the seed needs (`PasswordHasher`, `ShippingZoneCalculator` zone rates, `FeeCalculator.ForOrder`, `OrderStatusRules`, `ReviewQualityCheck`; ADR-0006), QRCoder test with a real origin card scanned on two phones | 1 |
| [ ] | 2 | `add-accounts-and-verification` | FR-01–09 | 1 |
| [ ] | 3 | `add-products-and-catalog` | FR-10–14, FR-16 | 1 |
| [ ] | 4 | `add-qr-and-cart` | FR-32, FR-34, FR-17 | 2 |
| [ ] | 5 | `add-checkout-and-orders` | FR-18, FR-19, FR-21, FR-22, NFR-07 | 2 |
| [ ] | 6 | `add-reviews` | FR-23–27 | 2 |
| [ ] | 7 | `add-seller-tools` | FR-31, FR-30, FR-33 (Should) | 3 |
| [ ] | 8 | `add-marketplace-extras` | FR-28–29, FR-15, FR-36 (Should) | 3 |
| [ ] | 9 | `add-could-features` | FR-20, FR-35 (Could) | 3 |
| [ ] | — | Final pass | Every user story's checklist, final build, database rebuilt from the seed script | 3 |

Each day ends with the project, seed script and latest build copied off the laptop.

### The loop for each change

1. **Explore (optional).** Use `/openspec-explore` only if the change still has open questions.
2. **Propose.** Run `/openspec-propose <change>`, naming the FR IDs and the matching `docs/flows/` files. It writes the proposal, delta specs, design and tasks, then stops before any code.
3. **Check the plan.** Read the artifacts. Use `mattpocock-skills:grilling` on `design.md` for the risky changes (2 and 5). Use `/openspec-update-change` to revise them, including after any SRS revision.
4. **Build.** Run `/openspec-apply-change <change>`. Use `mattpocock-skills:tdd` test-first for the business-rule classes and the order transaction: agree which classes get tested, then go one failing test and one passing change at a time. Wire the forms last.
5. **UI review.** Use `ui-ux-laws` in review mode on screenshots of the new forms, checked against `docs/ui-guidelines.md`.
6. **Code review.** Use `mattpocock-skills:code-review`, comparing against the commit before this change, with `openspec/changes/<change>/` as the spec.
7. **Manual checklist.** Walk the change's checklist, built from the SRS Section 7 acceptance criteria and the `docs/flows/` step IDs. Use `mattpocock-skills:diagnosing-bugs` for anything that fails.
8. **Finish.** Run `/openspec-archive-change` to merge the delta specs into `openspec/specs/`, tick the change in the table above, and commit.

A change is done when its tasks are ticked, its tests pass, its manual checklist passes and it's archived.

`/openspec-sync-specs` merges delta specs into the main specs before an archive, when a later change needs them.
