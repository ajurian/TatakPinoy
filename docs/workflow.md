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
| [x] | 2 | `add-accounts-and-verification` | FR-01–09 | 1 |
| [x] | 3 | `add-products-and-catalog` | FR-10–14, FR-16 | 1 |
| [x] | 4 | `add-qr-and-cart` | FR-32, FR-34, FR-17 | 2 |
| [x] | 5 | `add-checkout-and-orders` | FR-18, FR-19, FR-21, FR-22, NFR-07 | 2 |
| [x] | 6 | `add-reviews` | FR-23–27 | 2 |
| [x] | 10 | `remove-qr` | FR-32 (reworded), FR-33 (withdrawn), FR-34: the QR removed after the instructor confirmed ADET doesn't require it (ADR-0008) | 3 |
| [x] | 7 | `add-seller-tools` | FR-31, FR-30 (Should) | 3 |
| [x] | 8 | `add-marketplace-extras` | FR-28–29, FR-15, FR-36 (Should) | 3 |
| Dropped | 9 | `add-could-features` | FR-20, FR-35 (Could) | 3 |
| [x] | — | Final pass | Every user story's checklist, final build, database rebuilt from the seed script. Fix found earlier: the Cancelled status in TextMuted in the Orders tab and My Orders grids (ui-guidelines Section 4.2) | 3 |
| [x] | 11 | `show-shipping-zone` | FR-36 (reworded): the zone name beside each Order's Shipping fee at Checkout | — |

Change 9 was dropped on 2026-12-02, as SRS Section 12 allows, so day 3 ends with the final pass. The Admin's empty Summary tab was removed with it.

Final pass, 2026-12-02: a scratch harness drove the real forms on its own database, rebuilt before each walk. The acceptance criteria of US-01 to US-06 and the change 8 checklist passed 216 of 216 checks at 125% and at 100%. The clean Debug and Release builds had 0 warnings, `dotnet test` passed 986 of 986, and `TatakPinoy` was then rebuilt from the seed script.

Each day ends with the project, seed script and latest build copied off the laptop.

### The loop for each change

Each change lives on its own branch, named after the change, and reaches main through one `--no-ff` merge. Claude commits and pushes the change branch at each commit point below without asking. It asks before it merges into main or pushes main.

1. **Branch.** `git switch main`, `git pull`, `git switch -c <change>`.
2. **Explore (optional).** Use `/openspec-explore` only if the change still has open questions.
3. **Propose.** Run `/openspec-propose <change>`, naming the FR IDs and the matching `docs/flows/` files. It writes the proposal, delta specs, design and tasks, then stops before any code. Commit: `Propose <change>: <FR IDs>`.
4. **Check the plan.** Read the artifacts. Use `mattpocock-skills:grilling` on `design.md` for the risky changes (2 and 5). Use `/openspec-update-change` to revise them, including after any SRS revision. If anything changed, commit: `Revise <change> plan: <what changed>`.
5. **Build.** Run `/openspec-apply-change <change>`. Use `mattpocock-skills:tdd` test-first for the business-rule classes and the order transaction: agree which classes get tested, then go one failing test and one passing change at a time. Wire the forms last. When a task group in `tasks.md` passes `dotnet build` and `dotnet test`, tick it and commit: `<change>: <group title>`. Push the branch (`git push -u origin <change>`) at least at the end of each session.
6. **UI review.** Use `ui-ux-laws` in review mode on screenshots of the new forms, checked against `docs/ui-guidelines.md`. Commit any fixes: `Fix UI review findings in <change>`.
7. **Code review.** Use `mattpocock-skills:code-review` with `main` as the fixed point (the branch base) and `openspec/changes/<change>/` as the spec. Fix the confirmed findings, rerun `dotnet test`, and commit: `Fix code-review defects in <change>`.
8. **Manual checklist.** Walk the change's checklist, built from the SRS Section 7 acceptance criteria and the `docs/flows/` step IDs. Use `mattpocock-skills:diagnosing-bugs` for anything that fails. Commit each fix: `Fix <defect> in <change>`.
9. **Archive.** Run `/openspec-archive-change <change>` to merge the delta specs into `openspec/specs/`, tick the change in the table above, and commit: `Archive <change>: <n> main specs, change <#> done`.
10. **Merge.** After the user confirms: `git switch main`, `git pull`, `git merge --no-ff <change> -m "Merge <change>"`, rerun `dotnet build TatakPinoy.slnx` and `dotnet test TatakPinoy.slnx` on main, then `git push origin main`, `git branch -d <change>` and `git push origin --delete <change>`.

UI review comes before code review so the code review also covers the UI fixes. Code review and the checklist come before the archive so that any spec correction lands in the change's delta specs before they merge into `openspec/specs/`.

A change is done when its tasks are ticked, its tests pass, its manual checklist passes, it's archived and it's merged into main.

`/openspec-sync-specs` merges delta specs into the main specs before an archive, when a later change needs them.
