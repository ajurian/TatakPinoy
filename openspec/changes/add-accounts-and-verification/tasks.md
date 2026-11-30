# Tasks

Rule classes and repositories are built test-first (`mattpocock-skills:tdd`): one failing test, then one passing change. Each task names the test class or seam it targets. In each slice the forms come last, after the logic beneath them passes. Forms follow `docs/ui-guidelines.md`, and their text comes from the specs and from `docs/flows/US-01-verify-my-brand.md` and `US-02-approve-a-brand.md`.

## 1. Shared UI foundation and doc fixes

- [ ] 1.1 Add the ui-guidelines Section 2 properties to `TatakPinoy/TatakPinoy.csproj`: `ApplicationHighDpiMode` PerMonitorV2, `ApplicationVisualStyles` true, `ApplicationUseCompatibleTextRendering` false, `ApplicationDefaultFont` "Segoe UI, 10pt". Verify `dotnet build TatakPinoy.slnx` succeeds and the placeholder LoginForm's text renders in Segoe UI 10 pt.
- [ ] 1.2 Add `Forms/Theme.cs` whole, as ui-guidelines Section 3 gives it: colors, fonts, sizes, the style helpers (`StylePrimary`, `StyleSecondary`, `StyleHeader`, `StyleHeaderButton`, `StyleLink`, `StyleGrid`, `ShowFieldError`, `ShowStatus`, `ShowDisabledReason`, `CreateBadge`, `StyleBrandStatus`) and the format helpers. The helpers return without recoloring under High Contrast. Add `Forms/BadgeLabel.cs` (Section 4.3 pills: "✔ Verified Filipino-Owned", "Pending verification", "Rejected", "Suspended"). Verify the build succeeds, and that `grep -nE "Color\.(FromArgb|[A-Z][a-z]+)|ColorTranslator|new Font\(" TatakPinoy/Forms --include=*.cs` hits only `Theme.cs`, `BadgeLabel.cs` and Designer files.
- [ ] 1.3 Add `Forms/ImageFiles.TryLoad(fullPath)`, which returns a copied `Bitmap` or null without locking the file. Add `Forms/Dialogs.ShowImage(owner, fullPath, caption)`: Zoom inside 900 × 700, the caption, [Close], and Esc closes; a missing file shows "Image file not found". Verify by hand from a temporary call that a seeded proof image opens and a missing path shows the text.
- [ ] 1.4 Fix the docs to match design.md:
  - `docs/flows/US-01-verify-my-brand.md` assumptions: the DTI no. and BIR COR no. allow at most 30 characters, not 50;
  - `docs/adr/0006-logic-classes-outside-the-forms.md` BrandStatusRules section: add `BrandField`, `ChangedFields` and `IsVerified` (design.md §2).

  Verify with `git diff docs/`.

## 2. Accounts slice: sign up, log in, log out (spec: user-accounts)

- [ ] 2.1 Write `Tests/Rules/InputChecksTests` first, covering every user-accounts message:
  - `Text`: blank, spaces only, exactly at the limit, one over ("Use at most 100 characters.");
  - `Email`: "ana.cruz@" and "ana cruz@x.com" fail and "ana.cruz@example.com" passes; 255 characters fails;
  - `Password`: 7 against 8 characters, and 129 fails;
  - `PasswordConfirm`: mismatch gives "The passwords don't match.";
  - `Phone` and `NormalizePhone`: "0917 123 4567" and "+63-917-123-4567" both give "09171234567"; "(02) 8123 4567" and "0917123456" fail; blank gives "Enter your mobile number.".

  Then add `Rules/FieldLimits` and `Rules/InputChecks` as design.md §3 gives them. Add `Tests/Rules/FieldLimitsTests`, which reads `schema.sql` like `SeedColumnLengthTests` and checks each text limit against its column (Users.FullName, Users.Email, the Brands columns, Brands.StatusReason). Verify the tests pass.
- [ ] 2.2 Write `Tests/Data/UserRepositoryTests` first, in the "Database" collection, using unique emails:
  - `Insert` returns an id, and the row holds the role, the normalized phone and 32- and 16-byte hash and salt;
  - a second `Insert` with the same email in different case returns null;
  - `FindByEmail` ignores case and surrounding spaces, and returns null for an unknown email;
  - `EmailExists` is true or false accordingly;
  - `PasswordHasher.Verify` succeeds on the found row's hash and salt.

  Then add `Data/UserRepository` (design.md §4). Verify the tests pass.
- [ ] 2.3 Build `Forms/LoginForm` from the placeholder: the "Log in" group (email, password, [Log in] primary, [Sign up] link), the error labels beside the fields, and the status line for "Account created. Log in to continue.". Wire `btnLogin.Click` and `txtPassword.KeyDown` (Enter), with the wait cursor during the check. Implement the design.md §1 navigation, and pass the `AppConfig` in from `Program`. Add the three main-form shells, `BuyerMainForm`, `SellerMainForm` and `AdminMainForm`: blue header, AppName text, the user's name and [Log out] at the top right, and the `LoggedOut` flag. SellerMainForm has tabs Brand · Products · Orders · Reviews · Dashboard, and AdminMainForm has Pending brands · Reports · Summary. Non-built tabs show "Coming in a later update.". Verify by hand that the seeded Admin, a Seller and a Buyer each reach their main form with their name shown. Then check that [Log out] returns to a cleared login, that a wrong password shows "Wrong email or password." with the password cleared, and that the close box on a main form exits the app.
- [ ] 2.4 Build `Forms/SignUpForm` (848 wide, three-column grid): full name, email, password, confirm password, phone, and the Buyer (default) and Seller radios with the Seller note on `rdoSeller.CheckedChanged`. It has `txtEmail.Leave` validation, a [Cancel] [Sign up] footer, and errors that clear when their field changes. `btnSignUp.Click` runs every `InputChecks` check, then `EmailExists`, then hashes and calls `Insert`, treating null as the duplicate-email error. On success it closes and LoginForm shows the message with the email filled in and focus in the password field. Verify by hand every user-accounts sign-up scenario: the Buyer and Seller sign-ups, each error message, the duplicate email in other case, and Cancel. Then log in with the new account.

## 3. Brand profile slice: submit, resubmit, re-verify (spec: brand-verification)

- [ ] 3.1 Write `Tests/Rules/BrandStatusRulesTests` first:
  - every row of the ADR-0006 save table, including a new brand (`Save(null, null, after)`) and Suspended with a Verified field changed (throws);
  - a theory over the seven Verified fields making an Approved brand Pending, and a theory showing story and logo keep Approved and Suspended;
  - `ChangedFields`: trimmed values count as unchanged, a new image path counts as changed, and the order follows the enum;
  - `IsVerified` for all nine fields;
  - `CanEditVerifiedFields` is false only for Suspended;
  - every status-and-decision pair against `Allows` (exactly Pending→Approve, Pending→Reject, Approved→Suspend and Suspended→Reinstate);
  - `RequiresReason` is true for Reject, Suspend and Reinstate;
  - `Decide` clears the reason on Approve, trims it otherwise, and throws on a blank reason or a refused decision.

  Then add `Rules/BrandStatusRules` and its records (ADR-0006 plus design.md §2). Verify the tests pass.
- [ ] 3.2 Write `Tests/Data/BrandRepositoryTests` (seller side) first, inserting a fresh Seller per test:
  - `Insert` stores Pending, `SubmittedAt` equal to the passed time, and Region "CAR" for Benguet and "NIR" for Negros Occidental;
  - `FindBySeller` returns the brand, or null for a Seller with none;
  - `Update` with `IsSubmission` sets Pending, the new `SubmittedAt` and a null `StatusReason` from Rejected;
  - `Update` without a submission keeps the Approved status, `SubmittedAt` and reason, and re-derives Region when the province changes.

  Then add `Data/BrandRepository` with those three methods. Verify the tests pass.
- [ ] 3.3 Build the Brand tab as a `Forms/BrandTab` UserControl on SellerMainForm. It loads `FindBySeller` on open, on `tabControl.SelectedIndexChanged` to Brand and after BrandProfileForm closes. It shows the five views of the brand-verification spec: the no-brand empty state with [Set up my brand]; Pending with the time and text and [Edit brand]; Rejected with "Reason from the admin: …" and [Edit and resubmit]; Approved with the badge, the time and [Edit brand]; Suspended with the reason, the text and [Edit story or logo]. Each has the read-only summary, with "Uploaded — only the admin can view it" for the owner ID. Verify by hand with the seeded Sellers of each status that every view matches the spec text.
- [ ] 3.4 Build `Forms/BrandProfileForm` (US01-S2):
  - "Brand" and "Ownership proof" group boxes, the province dropdown of `Regions.Provinces` A to Z, and the read-only "Region: <code>";
  - the image pickers with previews (`btnBrowseProof`, `btnBrowseId`, logo [Browse…]), with "Choose a PNG or JPG image." when a file won't load;
  - the owner-ID label, the "\*" legend, and the Rejected banner;
  - Verified fields read-only with "Locked while your brand is suspended" when `CanEditVerifiedFields` is false;
  - the title and primary text by status.

  `btnSubmit.Click` runs these steps in order:
  1. the field checks with the spec messages;
  2. `ChangedFields` and `Save`;
  3. the re-verification `TaskDialog`, with [Cancel] as default, for Approved with a Verified field changed;
  4. the image copies through `ImageStore`, then `Insert` or `Update`, or nothing when an Approved or Suspended brand has no changes;
  5. on failure, delete this save's copies and show "Your brand couldn't be saved. Nothing was changed.".

  Verify by hand the US-01 acceptance scenarios: submit new, missing proof, Rejected → resubmit, Pending resubmit, re-verification and its Cancel and Enter, story-only keeps Approved, and Suspended locked. Check in SSMS that the new images landed in `Images/proofs` and `Images/ids` with relative paths.

## 4. Admin slice: approve and reject (spec: brand-verification)

- [ ] 4.1 Extend `Tests/Data/BrandRepositoryTests` first:
  - `ListPending` returns only Pending brands, ordered by `SubmittedAt` then id;
  - `ApplyDecision` Approve sets Approved, a null reason and `ReviewedAt`;
  - Reject stores the trimmed reason;
  - a decision whose expected status no longer matches returns false and changes nothing;
  - Suspend and Reinstate through `ApplyDecision` store their reasons (the change 8 seam).

  Then add the two methods. Verify the tests pass.
- [ ] 4.2 Build AdminMainForm's Pending brands tab (US02-S2), master-detail:
  - `dgvPending` with Brand name · Owner name · Province · Submitted, oldest first and the first row selected;
  - the empty state "No brands are waiting for verification.";
  - the detail on `dgvPending.SelectionChanged`: logo, fields, region, DTI and BIR COR numbers, the proof and owner-ID images at 240 × 180 with [View full size] → `Dialogs.ShowImage`, and "Image file not found" for a missing file;
  - `txtReason` (500 characters at most) with its error label, [Reject] secondary and [Approve <brand name>] primary.

  `btnApprove.Click` and `btnReject.Click` call `RequiresReason`, `Decide` and `ApplyDecision`. They show "<brand> approved." or "<brand> rejected." in the status line, and on false they show "This brand is no longer Pending. The list has been refreshed.". The list reloads after each. Selecting another row clears the reason and its error. Verify by hand every US-02 acceptance scenario in the brand-verification spec.

## 5. Manual checklist (US-01, US-02 and accounts)

- [ ] 5.1 Rebuild the demo database (`sqlcmd -S localhost -E -C -i database/create-and-seed.sql`), run `dotnet build TatakPinoy.slnx` and `dotnet test TatakPinoy.slnx`, then walk these in the app at 125% scaling, noting each step ID's result in this task:
  - **Accounts:** sign up as a Buyer and as a Seller, a duplicate email, a wrong password, logging out from each main form, and the close box exits.
  - **US-01** (`docs/flows/US-01-verify-my-brand.md`):
    - US01-E1→S1;
    - US01-E1→S3, criterion 1;
    - US01-D2, missing proof;
    - US01-C1→S5→S3, criterion 3, after rejecting it as the Admin;
    - US01-D3→O1→S3, and O1→S2 Cancel;
    - US01-P1→X2, story only;
    - US01-S7→S2, Suspended locked, with a seeded Suspended Seller.

    Criterion 2 (US01-S3→S4) is checked in change 3.
  - **US-02** (`docs/flows/US-02-approve-a-brand.md`):
    - US02-S2→P1→X1, criterion 1: the seller's Brand tab shows the badge (the catalog badge comes in change 3);
    - US02-D2→S3, criterion 2;
    - US02-D2→P2→X2;
    - US02-D1→S1, after deciding every Pending brand;
    - US02-S2→O1;
    - a missing image file.
  - **NFR-08 click budget:** BrandProfileForm in 1 click and the brand detail in 1 click.

  Fix any failure before ticking. Rebuild the database afterwards so the demo data is clean.

## Workflow follow-up

- After group 5, `docs/workflow.md` steps 6 to 8 follow: UI review of the new forms against `docs/ui-guidelines.md` Section 16, code review with `main` as the fixed point, and any manual-checklist fixes.
- Then archive with `/openspec-archive-change add-accounts-and-verification`, tick change 2 in `docs/workflow.md`, and ask before merging into main.
