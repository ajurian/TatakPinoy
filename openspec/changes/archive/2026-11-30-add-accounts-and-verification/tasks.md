# Tasks

Rule classes, repositories and services are built test-first (`mattpocock-skills:tdd`): one failing test, then one passing change. Each task names the test class or seam it targets. In each slice the forms come last, after the logic beneath them passes. Forms follow `docs/ui-guidelines.md`, and their text comes from the specs and from `docs/flows/US-01-verify-my-brand.md` and `US-02-approve-a-brand.md`. Forms take every message from `InputChecks` constants and every display format from `DisplayFormat` (through `Theme`).

## 1. Shared UI foundation and doc updates

- [x] 1.1 Add the ui-guidelines Section 2 properties to `TatakPinoy/TatakPinoy.csproj`: `ApplicationHighDpiMode` PerMonitorV2, `ApplicationVisualStyles` true, `ApplicationUseCompatibleTextRendering` false, `ApplicationDefaultFont` "Segoe UI, 10pt". Verify `dotnet build TatakPinoy.slnx` succeeds and the placeholder LoginForm's text renders in Segoe UI 10 pt.
- [x] 1.2 Write `Tests/Rules/DisplayFormatTests` first:
  - `Money(1250m)` is "₱1,250.00", and the same under a `de-DE` current culture;
  - `MoneyOrDash(null)` is "—";
  - `DateTimeText` is "2026-12-03 14:05" and `DateText` is "2026-12-03";
  - `Rating(4.5m, 12)` is "4.5 ★ (12 buyers)", `Rating(5m, 1)` is "5.0 ★ (1 buyer)", and `Rating(null, 0)` is "No reviews yet".

  Then add `Rules/DisplayFormat` (design.md §4). Verify the tests pass.
- [x] 1.3 Add `Forms/Theme.cs` whole, as ui-guidelines Section 3 gives it: colors, fonts, sizes, the style helpers (`StylePrimary`, `StyleSecondary`, `StyleHeader`, `StyleHeaderButton`, `StyleLink`, `StyleGrid`, `ShowFieldError`, `ShowStatus`, `ShowDisabledReason`, `CreateBadge`, `StyleBrandStatus`), and format helpers that call `DisplayFormat`. The helpers return without recoloring under High Contrast. Add `Forms/BadgeLabel.cs` (Section 4.3 pills: "✔ Verified Filipino-Owned", "Pending verification", "Rejected", "Suspended"). Verify the build succeeds, and that `grep -nE "Color\.(FromArgb|[A-Z][a-z]+)|ColorTranslator|new Font\(" TatakPinoy/Forms --include=*.cs` hits only `Theme.cs`, `BadgeLabel.cs` and Designer files.
- [x] 1.4 Add `Forms/ImageFiles.TryLoad(fullPath)`, which returns a copied `Bitmap` or null without locking the file. Add `Forms/Dialogs.ShowImage(owner, fullPath, caption)`: Zoom inside 900 × 700, the caption, [Close], and Esc closes; a missing file shows "Image file not found". Verify by hand from a temporary call that a seeded proof image opens and a missing path shows the text.
- [x] 1.5 Update the docs to match design.md:
  - `docs/flows/US-01-verify-my-brand.md` assumptions: the DTI no. and BIR COR no. allow at most 30 characters, not 50;
  - `docs/adr/0006-logic-classes-outside-the-forms.md`: the additions listed in design.md §9, with a dated 2026-11-30 note;
  - `docs/ui-guidelines.md` Section 3: Theme's format helpers call `Rules/DisplayFormat`.

  Verify with `git diff docs/`.

## 2. Accounts slice: sign up, log in, log out (spec: user-accounts)

- [x] 2.1 Write `Tests/Rules/InputChecksTests` first, covering every user-accounts message as an exact-text constant:
  - `Text`: blank, spaces only, exactly at the limit, one over ("Use at most 100 characters.");
  - `Email`: "ana.cruz@" and "ana cruz@x.com" fail and "ana.cruz@example.com" passes; 255 characters fails;
  - `Password`: 7 against 8 characters, and 129 fails;
  - `PasswordConfirm`: mismatch gives "The passwords don't match.";
  - `Phone` and `NormalizePhone`: "0917 123 4567" and "+63-917-123-4567" both give "09171234567"; "(02) 8123 4567" and "0917123456" fail; blank gives "Enter your mobile number.";
  - the login constants "Enter your password." and "Wrong email or password.".

  Then add `Rules/FieldLimits` and `Rules/InputChecks` (design.md §3) with the account messages. Add `Tests/Rules/FieldLimitsTests`, which reads `schema.sql` like `SeedColumnLengthTests` and checks each text limit against its column (Users.FullName, Users.Email, the Brands columns, Brands.StatusReason). Verify the tests pass.
- [x] 2.2 Write `Tests/Data/UserRepositoryTests` first, in the "Database" collection, using unique emails:
  - `Insert` returns an id, and the row holds the role, the phone and 32- and 16-byte hash and salt;
  - a second `Insert` with the same email in different case returns null;
  - `FindByEmail` ignores case and surrounding spaces, and returns null for an unknown email;
  - `EmailExists` is true or false accordingly.

  Then add `Data/UserRepository` (design.md §5). Verify the tests pass.
- [x] 2.3 Write `Tests/Data/AccountServiceTests` first, in the "Database" collection:
  - `SignUp` with valid input returns `Created`, and the stored row has the phone as "09171234567", the role, and a hash that `PasswordHasher.Verify` accepts for the typed password;
  - invalid input returns `Invalid` with every failing field's exact message at once, and creates nothing;
  - a duplicate email in other case returns the "An account with this email already exists." error;
  - `LogIn` returns the user for the right password with " Ana.Cruz@Example.com ", and null for a wrong password and for an unknown email;
  - an Admin role throws.

  Then add `Data/AccountService` (design.md §6), including the dummy `HashedPassword` for unknown emails. Verify the tests pass.
- [x] 2.4 Build `Forms/LoginForm` from the placeholder:
  - the "Log in" group: email, password, [Log in] primary and the [Sign up] link;
  - the error labels beside the fields, and the status line for "Account created. Log in to continue.";
  - `btnLogin.Click` and `txtPassword.KeyDown` (Enter): the blank checks from `InputChecks`, then `AccountService.LogIn` under the wait cursor;
  - the design.md §1 navigation, with the `AppConfig` passed in from `Program`.

  Add the three main-form shells, `BuyerMainForm`, `SellerMainForm` and `AdminMainForm`: blue header, AppName text, the user's name and [Log out] at the top right, and the `LoggedOut` flag. SellerMainForm has tabs Brand · Products · Orders · Reviews · Dashboard, and AdminMainForm has Pending brands · Reports · Summary. Non-built tabs show "Coming in a later update.".

  Verify by hand:
  - the seeded Admin, a Seller and a Buyer each reach their main form with their name shown;
  - [Log out] returns to a cleared login;
  - a wrong password shows "Wrong email or password." with the password cleared;
  - the close box on a main form exits the app.
- [x] 2.5 Build `Forms/SignUpForm` (848 wide, three-column grid):
  - full name, email, password, confirm password and phone;
  - the Buyer (default) and Seller radios, with the Seller note on `rdoSeller.CheckedChanged`;
  - `InputChecks.Email` on `txtEmail.Leave`;
  - a [Cancel] [Sign up] footer, and errors that clear when their field changes.

  `btnSignUp.Click` calls `AccountService.SignUp` under the wait cursor and maps each `Invalid` error to its field's label. On `Created` it closes, and LoginForm shows the message with the email filled in and focus in the password field.

  Verify by hand every user-accounts sign-up scenario: the Buyer and Seller sign-ups, each error message, the duplicate email in other case, and Cancel. Then log in with the new account.

## 3. Brand profile slice: submit, resubmit, re-verify (spec: brand-verification)

- [x] 3.1 Write `Tests/Rules/BrandStatusRulesTests` first:
  - every row of the ADR-0006 save table, including a new brand (`Save(null, null, after)`) and Suspended with a Verified field changed (throws);
  - a theory over the seven Verified fields making an Approved brand Pending, and a theory showing story and logo keep Approved and Suspended;
  - `ChangedFields`: trimmed values count as unchanged, a new image path counts as changed, and the order follows the enum;
  - `IsVerified` for all nine fields;
  - `DescribeChanges`: one field gives "province", two give "province and proof image", three give "brand name, province and proof image";
  - `CanEditVerifiedFields` is false only for Suspended;
  - every status-and-decision pair against `Allows` (exactly Pending→Approve, Pending→Reject, Approved→Suspend and Suspended→Reinstate);
  - `RequiresReason` is true for Reject, Suspend and Reinstate;
  - `Decide` clears the reason on Approve, trims it otherwise, and throws on a blank reason or a refused decision.

  Then add `Rules/BrandStatusRules` and its records (ADR-0006 plus design.md §2). Verify the tests pass.
- [x] 3.2 Extend `Tests/Rules/InputChecksTests` with the brand-verification constants, each asserted against the spec's exact text:
  - the eight blank-field messages;
  - "Choose a PNG or JPG image.";
  - "Use at most 30 characters." for a 31-character DTI no.;
  - "Your brand's status changed while you were editing. Nothing was saved.";
  - "Your brand couldn't be saved. Nothing was changed.".

  Then add them to `InputChecks`. Verify the tests pass.
- [x] 3.3 Write `Tests/Data/BrandRepositoryTests` (seller side) first, inserting a fresh Seller per test:
  - `Insert` stores Pending, `SubmittedAt` equal to the passed time, and Region "CAR" for Benguet and "NIR" for Negros Occidental;
  - a second `Insert` for the same Seller returns null;
  - `FindBySeller` returns the brand, or null for a Seller with none;
  - `Update` with `IsSubmission` sets Pending, the new `SubmittedAt` and a null `StatusReason` from Rejected;
  - `Update` without a submission keeps the Approved status, `SubmittedAt` and reason, and re-derives Region when the province changes;
  - `Update` with an `expected` status that no longer matches returns false and changes nothing.

  Then add `Data/BrandRepository` with those three methods. Verify the tests pass.
- [x] 3.4 Write `Tests/Data/BrandServiceTests` (Save) first, with an `ImageStore` on a temp folder and temp source images:
  - a new brand copies the proof, owner-ID and logo into `Images/proofs`, `ids` and `logos`, stores their relative paths and returns `Saved(Pending)`;
  - an unchanged image keeps its stored path and copies nothing;
  - a story-only edit of an Approved brand returns `Saved(Approved)` without touching `SubmittedAt`;
  - an Approved brand saved with no changes writes nothing;
  - a stale `current` (status changed in the database) returns `StatusChanged`, changes nothing and leaves no new image files;
  - a duplicate first submission returns `StatusChanged`;
  - a write that throws (a 101-character brand name past the form's check) rethrows, deletes the copies and leaves the row unchanged.

  Then add `Data/BrandService.Save` (design.md §6). Verify the tests pass.
- [x] 3.5 Build the Brand tab as a `Forms/BrandTab` UserControl on SellerMainForm. It loads `FindBySeller` on open, on `tabControl.SelectedIndexChanged` to Brand and after BrandProfileForm closes. It shows the five views of the brand-verification spec:
  - no brand: the empty state with [Set up my brand];
  - Pending: the time and text, with [Edit brand];
  - Rejected: "Reason from the admin: …", with [Edit and resubmit];
  - Approved: the badge and the time, with [Edit brand];
  - Suspended: the reason and the text, with [Edit story or logo].

  Each has the read-only summary, with "Uploaded — only the admin can view it" for the owner ID. Verify by hand with the seeded Sellers of each status that every view matches the spec text.
- [x] 3.6 Build `Forms/BrandProfileForm` (US01-S2):
  - "Brand" and "Ownership proof" group boxes, the province dropdown of `Regions.Provinces` A to Z, and the read-only "Region: <code>";
  - the image pickers with previews (`btnBrowseProof`, `btnBrowseId`, logo [Browse…]), with `InputChecks.ChooseImage` when a file won't load;
  - the owner-ID label, the "\*" legend, and the Rejected banner;
  - Verified fields read-only with "Locked while your brand is suspended" when `CanEditVerifiedFields` is false;
  - the title and primary text by status.

  `btnSubmit.Click` runs these steps in order:
  1. the field checks through `InputChecks`;
  2. for an Approved brand whose `ChangedFields` include a Verified field, the re-verification `TaskDialog`, with [Cancel] as default and the text from `DescribeChanges`;
  3. `BrandService.Save`;
  4. on `Saved`, close; on `StatusChanged`, show the guard message, then close; on an exception, show "Your brand couldn't be saved. Nothing was changed." and stay open.

  Verify by hand the US-01 acceptance scenarios: submit new, missing proof, Rejected → resubmit, Pending resubmit, re-verification and its Cancel and Enter, story-only keeps Approved, and Suspended locked. Check in SSMS that the new images have relative paths under `Images/`.

## 4. Admin slice: approve and reject (spec: brand-verification)

- [x] 4.1 Extend `Tests/Data/BrandRepositoryTests` first:
  - `ListPending` returns only Pending brands, ordered by `SubmittedAt` then id;
  - `ApplyDecision` Approve sets Approved, a null reason and `ReviewedAt`;
  - Reject stores the trimmed reason;
  - a decision whose expected status no longer matches returns false and changes nothing;
  - Suspend and Reinstate through `ApplyDecision` store their reasons (the change 8 seam).

  Then add the two methods. Verify the tests pass.
- [x] 4.2 Extend `Tests/Data/BrandServiceTests` first with `Decide`:
  - Approve returns `Applied(Approved)`;
  - Reject with "  Proof image is unreadable " stores the trimmed reason;
  - a brand that is no longer Pending returns `StatusChanged` and is unchanged.

  Then add `BrandService.Decide`. Verify the tests pass.
- [x] 4.3 Build AdminMainForm's Pending brands tab (US02-S2) as a `Forms/PendingBrandsTab` UserControl, master-detail:
  - `dgvPending` with Brand name · Owner name · Province · Submitted, oldest first and the first row selected;
  - the empty state "No brands are waiting for verification.";
  - the detail on `dgvPending.SelectionChanged`: logo, fields, region, DTI and BIR COR numbers, the proof and owner-ID images at 240 × 180 with [View full size] → `Dialogs.ShowImage`, and "Image file not found" for a missing file;
  - `txtReason` (500 characters at most) with its error label, [Reject] secondary and [Approve <brand name>] primary.

  `btnReject.Click` checks `RequiresReason` and shows `InputChecks.EnterRejectReason` beside the box when the reason is blank. Both buttons call `BrandService.Decide`. They show "<brand> approved." or "<brand> rejected." in the status line, and on `StatusChanged` they show "This brand is no longer Pending. The list has been refreshed.". The list reloads after each. Selecting another row clears the reason and its error. Verify by hand every US-02 acceptance scenario in the brand-verification spec.

## 5. Manual checklist (US-01, US-02 and accounts)

- [x] 5.1 Rebuild the demo database (`sqlcmd -S localhost -E -C -i database/create-and-seed.sql`), run `dotnet build TatakPinoy.slnx` and `dotnet test TatakPinoy.slnx`, then walk these in the app at 125% scaling, noting each step ID's result in this task:
  - **Accounts:** sign up as a Buyer and as a Seller, a duplicate email, a wrong password and an unknown email (both about equally slow), logging out from each main form, and the close box exits.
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
  - **Out-of-date form:** run two copies of the app. A Seller opens [Edit brand] on a Pending brand in one copy, and the Admin approves it in the other. Submitting then shows "Your brand's status changed while you were editing. Nothing was saved." and the Brand tab shows Approved.
  - **NFR-08 click budget:** BrandProfileForm in 1 click and the brand detail in 1 click.

  Fix any failure before ticking. Rebuild the database afterwards so the demo data is clean.

  **Automated walk, 2026-11-30 (100% scaling).** Database rebuilt, build passed, 420 tests passed. A scratch harness drove the real forms against the demo database. It set field text, clicked buttons, sent keys to the TaskDialogs and ran each second app copy as its own process. It fed images through the form's own image-loading path rather than the file dialog. Every check below passed:
  - Accounts: Buyer and Seller sign-up, every sign-up error, the email checked on Leave, a duplicate email in other case, Cancel creating nothing, and login with the new account. A wrong password cleared the password and kept the email. An unknown email took 154 ms (including the one-time dummy hash) and a wrong password 74 ms. Log out from each main form returned to a cleared login, and the close box ended the app.
  - US-01: E1→S1, E1→S3 (criterion 1, paths under `Images/`), D2 (all eight messages, focus on the brand name, unreadable file), C1→S5→S3 (criterion 3), D3→O1→S3 with Enter and Esc both cancelling, P1→X2 story only, and S7→S2 locked.
  - US-02: S2→P1→X1 (criterion 1, Seller tab shows the badge), D2→S3 (empty and spaces only, focus on the reason box; criterion 2), D2→P2→X2 (trimmed reason stored), D1→S1, S2→O1 (Esc returns to the same brand), and a missing proof file ("Image file not found", owner-ID still shown).
  - Out-of-date form: the Seller's submit after the Admin approved in another copy showed the message, left the brand Approved and copied no files. A first submission sent from two copies left exactly one Brand.
  - NFR-08: BrandProfileForm is 1 click from the Brand tab and a brand's detail is 1 click (its row).

  **Screens at 125%, 2026-11-30.** The harness opened every screen and state of the walk at 125% on the 1920 × 1080 display (DPI 120) and drew each window, saving nothing:
  - login (default, blank, wrong login, database down);
  - sign-up (default, Seller note, every error);
  - the Brand tab with no Brand and in each status;
  - BrandProfileForm new, with every error, and for each status;
  - the re-verification dialog, cancelled;
  - the Admin tab with the reason error, the full-size image and a failed decision.

  Every window fit above the taskbar. Two failures were found and fixed:
  - **US02-S2:** the reason box and [Reject] and [Approve …] were below the scrolling detail, so deciding needed a scroll. They now sit in a strip under it that stays in view.
  - **Field errors and the "Locked while your brand is suspended" notes** wrapped onto two lines. `Theme.ShowFieldError` set their width in unscaled pixels.

  The cause of the earlier BrandProfileForm overflow was also measured: WinForms scales heights about 1.35 times at 125%, not 1.25. `docs/ui-guidelines.md` now caps window heights at 680, so the full-size image dialog went from 700 to 680.

  **By hand at 125%, 2026-11-30:** the user edited a brand with real clicks and picked an image through [Browse…] and the real Open-file dialog. It worked.

## Workflow follow-up

- After group 5, `docs/workflow.md` steps 6 to 8 follow: UI review of the new forms against `docs/ui-guidelines.md` Section 16, code review with `main` as the fixed point, and any manual-checklist fixes.
- Then archive with `/openspec-archive-change add-accounts-and-verification`, tick change 2 in `docs/workflow.md`, and ask before merging into main.
