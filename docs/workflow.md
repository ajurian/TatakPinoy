# Build workflow

How Tatak Pinoy is built from the SRS using OpenSpec and the project's skills. Tick each box when it's done, so this file shows where the build stands.

## Phase 0: Setup

- [x] Git repository, .NET `.gitignore`, starting state committed
- [x] `TatakPinoy.Tests` xUnit project (.NET 10) in the solution
- [x] `openspec/config.yaml` project context and per-artifact rules
- [x] `CLAUDE.md`
- [x] SQL Server and SSMS checked (SQL Server 2025 Developer on `localhost`, SSMS 22; no manual setup needed)

## Phase 1: Shared understanding (once)

- [ ] `mattpocock-skills:grilling` on the SRS: close the Section 12 open questions and confirm or change the v1.1/v1.2 defaults, then update the SRS
- [ ] `mattpocock-skills:domain-modeling`: write `GLOSSARY.md` and the first decision records in `docs/adr/` (stack and .NET 10, plain SQL repositories, status names matching the database CHECKs, money rounding, test strategy)
- [ ] `mattpocock-skills:codebase-design`: write a decision record naming the logic classes that sit outside the forms: `PasswordHasher`, `ReviewQualityCheck`, `FeeCalculator`, `ShippingZoneCalculator`, `BrandStatusRules`, `OrderStatusRules`, `OriginCardFormatter`, `CheckoutService`
- [ ] Optional: `mattpocock-skills:prototype` (logic branch) as a clickable demo of the brand and order status models for Member 3 to try

## Phase 2: Flows and UI rules (once, with Member 4)

- [ ] `user-flows` in wireflow mode: one flow per user story (US-01 to US-06) in `docs/flows/`; the step IDs become the manual test steps
- [ ] `ui-ux-laws` in building mode: `docs/ui-guidelines.md` covering control sizes, grouping, errors beside the field (NFR-06), at most 3 clicks (NFR-08), calm storefront (NFR-09) and filters under 1 second (NFR-03), plus Member 4's color and font guide

## Phase 3: One OpenSpec change per slice

Build the changes in this order. Build every Must before any Should. Build the Shoulds in the reverse of the SRS Section 12 drop order, so the items that would be dropped first come last.

| Done | # | Change | Requirements | Day |
|---|---|---|---|---|
| [ ] | 1 | `setup-foundation` | NFR-02, NFR-10, NFR-12, create-and-seed script, seed generator, QRCoder spike scanned on two phones | 1 |
| [ ] | 2 | `add-accounts` | FR-01–04, NFR-04 | 1 |
| [ ] | 3 | `add-brand-verification` | FR-05–09 | 2 |
| [ ] | 4 | `add-product-management` | FR-10–11 | 3 |
| [ ] | 5 | `add-catalog` | FR-12–14, FR-16 | 3–4 |
| [ ] | 6 | `add-qr-origin-card` | FR-32, FR-34 | 4 |
| [ ] | 7 | `add-cart` | FR-17 | 4 |
| [ ] | 8 | `add-checkout-and-orders` | FR-18, FR-19, FR-21, FR-22, NFR-07 | 5 |
| [ ] | 9 | `add-reviews` | FR-23–27 | 6 |
| [ ] | 10 | `add-margin-calculator` | FR-31 (Should) | 6 |
| [ ] | 11 | `add-seller-dashboard` | FR-30 (Should) | 6 |
| [ ] | 12 | `add-qr-png-export` | FR-33 (Should) | 6 |
| [ ] | 13 | `add-rebrand-reports` | FR-28–29 (Should, kept together) | 6 |
| [ ] | 14 | `add-catalog-sort` | FR-15 (Should) | 6 |
| [ ] | 15 | `add-shipping-zones` | FR-36 (Should) | 6 |
| [ ] | 16 | `add-peso-breakdown` | FR-20 (Could) | 6 |
| [ ] | 17 | `add-platform-summary` | FR-35 (Could) | 6 |

Feature freeze is the end of Day 6. Day 7 is bug fixes, the final build and a database rebuild from the seed script.

### The loop for each change

1. **Explore (optional).** Use `/openspec-explore` only if the slice still has open questions.
2. **Propose.** Run `/openspec-propose <change>`, naming the FR IDs and the matching `docs/flows/` file. It writes the proposal, delta specs, design and tasks, then stops before any code.
3. **Check the plan.** Read the artifacts. Use `mattpocock-skills:grilling` on `design.md` for risky changes (brand verification, checkout). Use `/openspec-update-change` to revise them, including after any SRS revision.
4. **Build.** Run `/openspec-apply-change <change>` test-first with `mattpocock-skills:tdd`. Agree which classes get tested before writing tests, then go one failing test and one passing change at a time. Wire the forms last.
5. **UI review.** Use `ui-ux-laws` in review mode on screenshots of the new forms, checked against `docs/ui-guidelines.md`.
6. **Code review.** Use `mattpocock-skills:code-review`, comparing against the commit before this change, with `openspec/changes/<change>/` as the spec.
7. **Bugs.** Use `mattpocock-skills:diagnosing-bugs` for issues Member 3 reports.
8. **Finish.** Run `/openspec-archive-change` to merge the delta specs into `openspec/specs/`, tick the change in the table above, commit, and back up the project off the laptop.

A change is done when its tasks are ticked, its tests pass, every acceptance criterion of its user story has been checked by hand, and it's archived.

Other helpers: `mattpocock-skills:research` for facts such as the QRCoder API or the PSGC province-to-region list. `/openspec-sync-specs` merges delta specs into the main specs before an archive, when a later change needs them.
