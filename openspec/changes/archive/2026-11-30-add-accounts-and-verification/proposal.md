# Proposal

## Why

The app so far is a database, a seed and rule classes behind an empty LoginForm: nobody can sign in, and no brand can be verified. Every later change needs a logged-in Buyer, a Seller with a Brand, or the Admin, and the catalog (change 3) needs Approved brands. So accounts and the brand verification loop come next (SRS Section 11, Day 1).

## What Changes

- **Sign up (FR-01).** SignUpForm creates a Buyer or Seller account with full name, email, password (typed twice) and phone. The Admin account is seeded only. The password is stored only as a PBKDF2 hash with its salt (FR-03, reusing `PasswordHasher`). After sign-up, LoginForm shows "Account created. Log in to continue." with the email filled in.
- **Log in and log out (FR-02, FR-04).** LoginForm checks the email and password and opens BuyerMainForm, SellerMainForm or AdminMainForm by role. Every main form has [Log out] at the top right, which returns to a cleared LoginForm.
- **Brand profile (FR-05, FR-09).** On SellerMainForm's Brand tab, the Seller sees their Brand status (no brand, Pending, Rejected, Approved or Suspended) and opens BrandProfileForm. There they submit, resubmit or edit the brand: brand name, owner name, province (the region is filled in from it), story, optional logo, DTI no., BIR COR no., proof image and sample owner-ID image. Images are copied into the app's Images folder (NFR-12). Editing a Verified field of an Approved brand asks for confirmation and sends the brand back to Pending. While Suspended, only the story and logo can be edited.
- **Admin decision (FR-06, FR-07).** AdminMainForm's Pending brands tab lists Pending brands, oldest first, with the proof and owner-ID images (full size on request). The Admin approves, or rejects with a required reason. Both updates are guarded on `Status = 'Pending'`.
- **Badge (FR-08).** A shared "✔ Verified Filipino-Owned" badge control shows exactly when a brand is Approved. In this change it appears on the Seller's Brand tab. Change 3 puts it on product cards, the product page and the brand page.
- **New logic and data classes, so the forms stay thin:**
  - rule classes, unit tested:
    - `BrandStatusRules` (ADR-0006, plus `ChangedFields`, `IsVerified` and `DescribeChanges` for the re-verification dialog);
    - `InputChecks` and `FieldLimits` for every field check and its exact message;
    - `DisplayFormat` for money, date and rating text;
  - `UserRepository` and `BrandRepository`;
  - `AccountService` (sign up; log in, including a dummy hash for unknown emails so both login failures take equally long);
  - `BrandService` (save the profile with its images; the Admin's decisions).

  The repositories and services get integration tests.
- **Stale forms change nothing.** A Seller's save applies only if the Brand status is still what the form loaded, and the Admin's decisions only if the brand is still Pending.
- **Shared UI foundation:** the `Theme` class, `BadgeLabel`, `Dialogs.ShowImage` and the csproj font and DPI settings from `docs/ui-guidelines.md` Section 2, which every later form uses.
- **Main-form shells:** BuyerMainForm (header with the user's name and [Log out]; the catalog comes in change 3), SellerMainForm (Brand tab built; Products, Orders, Reviews and Dashboard tabs are placeholders) and AdminMainForm (Pending brands tab built; Reports and Summary are placeholders).

**Covers:** FR-01, FR-02, FR-03, FR-04, FR-05, FR-06 (the Pending wait), FR-07, FR-08 (the Brand tab), FR-09. Also NFR-04 (parameterized SQL), NFR-05 (owner-ID image visible only to the Admin), NFR-06 and NFR-08 on these forms, and NFR-12 for brand images. User stories US-01 (criteria 1 and 3) and US-02, flows `docs/flows/US-01-verify-my-brand.md` and `docs/flows/US-02-approve-a-brand.md`.

**Left for later:**

- FR-06's "cannot list products" and US-01 criterion 2 (the disabled [Add Product] with "Waiting for verification"): change 3 builds the Products tab, as the flows README says.
- FR-08's badge on catalog cards, the product page and the brand page: change 3.
- FR-34, the "Check a product code" box on LoginForm: change 4.
- Suspend and reinstate in the Admin UI (FR-29): change 8. `BrandStatusRules` already supports them, and the Seller's Suspended view (US01-S7) is built here because the seed has Suspended brands.
- The Admin summary (FR-35): change 9.

## Capabilities

### New Capabilities

- `user-accounts`: signing up as a Buyer or Seller, logging in to the role's main form, and logging out (FR-01 to FR-04), with the sign-up field checks.
- `brand-verification`: the Seller's brand profile and its Brand status (Pending, Approved, Rejected, Suspended), Submissions, Re-verification, the Admin's approve and reject decisions, and when the "Verified Filipino-Owned" badge shows (FR-05 to FR-09, SRS Section 5 "Brand verification states").

### Modified Capabilities

None. `password-hashing`, `image-storage` and `philippine-regions` are reused as they are.

## Impact

- **New code in `TatakPinoy`:**
  - in `Rules/`: `BrandStatusRules` and its records, `InputChecks`, `FieldLimits` and `DisplayFormat`;
  - in `Data/`: `UserRepository`, `BrandRepository`, `AccountService` and `BrandService`;
  - in `Forms/`: `Theme`, `BadgeLabel`, `ImageFiles`, `Dialogs`, `SignUpForm`, `BuyerMainForm`, `SellerMainForm`, `BrandTab`, `BrandProfileForm`, `AdminMainForm` and `PendingBrandsTab`, and LoginForm rebuilt from its placeholder.
- **Changed:** `TatakPinoy.csproj` gains the UI settings from ui-guidelines Section 2 (`ApplicationDefaultFont` Segoe UI 10 pt, PerMonitorV2). `Program.cs` keeps the startup checks and runs LoginForm as the app's lifetime form.
- **Tests:**
  - unit tests: `Tests/Rules/BrandStatusRulesTests`, `InputChecksTests`, `FieldLimitsTests` and `DisplayFormatTests`;
  - integration tests against `TatakPinoy_Test`: `Tests/Data/UserRepositoryTests`, `BrandRepositoryTests`, `AccountServiceTests` and `BrandServiceTests`.
- **Docs:**
  - ADR-0006 gains the new rule and service interfaces and its build-order table is updated, with a dated note;
  - `docs/ui-guidelines.md` Section 3 notes that Theme's format helpers call `DisplayFormat`;
  - the US-01 flow's DTI and BIR COR limit is corrected (below).
- **Database:** no schema change. One mismatch to note: US01-S2 allows 50 characters for the DTI and BIR COR numbers, but the schema's columns are `NVARCHAR(30)`. This change uses 30 and fixes the flow text.
- **No new packages.**
