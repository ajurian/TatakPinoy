# Design

## Context

Change 1 left these in place:

- the schema, with `Users` and `Brands` as SRS Section 9 describes;
- `PasswordHasher`, `Regions` and `ImageStore` (password-hashing, philippine-regions and image-storage specs);
- the `User`, `Brand`, `Role` and `BrandStatus` models;
- `AppConfig`, and a `Program` that checks the database and runs an empty `LoginForm`;
- the `DatabaseFixture`, which builds `TatakPinoy_Test` from `schema.sql`.

There are no repositories, no `Theme` and no real forms yet. The csproj also still lacks the font and DPI settings from `docs/ui-guidelines.md` Section 2, which were meant for change 1. ADR-0006 already fixes the `BrandStatusRules` interface, and the US-01 and US-02 flows fix the screens and their text. This design covers what those leave open: how the app moves between forms, the field checks, the repository methods and how images are handled.

The database's collation is `SQL_Latin1_General_CP1_CI_AS`, so the unique `Users.Email` and every email lookup already ignore case.

## Goals / Non-Goals

**Goals:**

- Every Section 5 brand-status rule lives in `BrandStatusRules` and is unit tested. Every field check lives in `InputChecks` and is unit tested. The forms only call them.
- The forms built here set the pattern later forms copy: `Theme`, errors beside the field, the [Cancel] [Primary] footer, the status line and the master-detail layout.
- Each repository method has an integration test against `TatakPinoy_Test`.

**Non-Goals:**

- Remembering the login between runs, password reset, editing an account, or locking an account after failed logins.
- Making sure two app instances can't edit the same Brand at once. One app runs one session on the demo laptop (see Risks).
- The Products tab and its [Add Product] note, the catalog badge, and the Suspend and Reinstate UI. The proposal lists which change builds each.

## Decisions

### 1. Form navigation: LoginForm lives for the whole run

`Program` keeps `Application.Run(new LoginForm(config))`. When login succeeds, LoginForm hides itself and shows the role's main form, which is not modal and is given the logged-in `User`. Each main form has a `LoggedOut` flag. [Log out] sets the flag and closes the form. LoginForm's handler for the main form's `FormClosed` event then does one of two things:

- if the flag is set, it clears its fields and messages and shows itself again;
- otherwise (the close box) it closes itself, which ends the app.

- **Why:** one owner for the session, and no static "current user" for later forms to read. Forms opened later get the `User` or its id from their parent, as they're opened.
- **Rejected:** a custom `ApplicationContext` that swaps forms. It works too, but it's one more class to explain. A static `Session.CurrentUser`: global state that tests and later forms would read implicitly.
- `User` keeps `PasswordHash` and `Salt` in memory after login. They never leave the process, so no separate "session user" type is needed.

### 2. `BrandStatusRules`: the ADR-0006 interface plus one field-diff method

The class is built exactly as ADR-0006 gives it: `Save`, `CanEditVerifiedFields`, `Allows`, `RequiresReason` and `Decide`, with `BrandProfile`, `BrandSave`, `BrandStatusChange` and `BrandDecision`. One addition:

```csharp
public enum BrandField { BrandName, OwnerName, Province, Story, Logo, DtiBnNo, BirCorNo, ProofImage, OwnerIdImage }

public static IReadOnlyList<BrandField> ChangedFields(BrandProfile before, BrandProfile after); // trimmed compare, in enum order
public static bool IsVerified(BrandField field);
```

- `Save` uses `ChangedFields`, so the Verified-field rule is written once. The form uses it for two things:
  - the re-verification dialog's "You changed province and proof image." text, from the Verified fields in the list;
  - the "saved with no changes" case of an Approved or Suspended brand, where the list is empty and nothing is written.
- **Why not compare in the form:** the comparison (trimming, and a newly chosen image always counting) is the rule the dialog depends on, so it belongs in the tested class.
- `Save(Suspended, before, after)` with a Verified field changed throws `InvalidOperationException`. The form makes that impossible by locking the fields (ADR-0006's convention for bugs).
- `Decide` returns the new status and the reason to store: null for Approve, the trimmed reason otherwise.
- ADR-0006 gets a one-line note recording `ChangedFields` and `IsVerified`.

### 3. `InputChecks` and `FieldLimits`: field checks as tested pure functions

```csharp
public static class FieldLimits   // equal to the NVARCHAR sizes in schema.sql
{
    public const int FullName = 100, Email = 254, BrandName = 100, OwnerName = 100, Story = 2000,
                     DtiBnNo = 30, BirCorNo = 30, StatusReason = 500, PasswordMin = 8, PasswordMax = 128;
}

public static class InputChecks   // each returns the message to show, or null when the value is fine
{
    public static string? Text(string? value, int maxLength, string whenBlank);  // trims; "Use at most N characters."
    public static string? Email(string? value);
    public static string? Password(string? value);
    public static string? PasswordConfirm(string? password, string? confirm);
    public static string? Phone(string? value);
    public static string? NormalizePhone(string? value);                         // "09XXXXXXXXX" or null
}
```

- **Email format:** the trimmed value matches `^[^@\s]+@[^@\s]+\.[^@\s]+$` and is at most 254 characters. The regex is easy to predict and to test. `MailAddress.TryCreate` was rejected because it accepts display-name forms such as `"Ana <ana@x.com>"`.
- **Phone:** take out spaces and dashes. Then accept `^09\d{9}$`, or `^\+639\d{9}$` rewritten to `09…`. A landline or any other form gets the spec message.
- **Messages:** each message is a constant in `InputChecks`, so tests assert the exact spec text. The brand profile's blank-field messages ("Enter the brand name.", and the rest) are passed in as `whenBlank` from the form. The spec table is the source, and the manual checklist checks them.
- **Limits test:** a test reads `schema.sql` the way `SeedColumnLengthTests` does and checks every text limit in `FieldLimits` against its column, so the form can't allow more than the database stores.
- **Why a class and not checks in the forms:** NFR-06 checks are easy to get subtly wrong (trimming, normalization), and forms get no automated tests (ADR-0005).

### 4. Repositories (one per table, ADR-0002)

`UserRepository(string connectionString)`:

- `User? FindByEmail(string email)`: matches on the trimmed email; the collation ignores case.
- `bool EmailExists(string email)`.
- `int? Insert(string fullName, string email, string phone, Role role, HashedPassword password, DateTime createdAt)`: returns the new `UserId`, or null when the unique email constraint refuses the row (SQL errors 2627 and 2601). This covers a race after the `EmailExists` pre-check.

`BrandRepository(string connectionString)`:

- `Brand? FindBySeller(int sellerUserId)`.
- `int Insert(int sellerUserId, BrandProfile profile, DateTime now)`: inserts as Pending, with `SubmittedAt = now` and `Region = Regions.RegionOf(profile.Province)`.
- `void Update(int brandId, BrandProfile profile, BrandSave save, DateTime now)`: writes every profile field and the derived region. When `save.IsSubmission` is true, it also sets `Status = 'Pending'`, `SubmittedAt = now` and `StatusReason = NULL`.
- `IReadOnlyList<Brand> ListPending()`: `ORDER BY SubmittedAt, BrandId`.
- `bool ApplyDecision(int brandId, BrandStatus expected, BrandStatusChange change, DateTime now)`: `UPDATE ... SET Status, StatusReason, ReviewedAt = @now WHERE BrandId = @id AND Status = @expected`. It returns false when no row changed, and the form then shows "This brand is no longer Pending. The list has been refreshed." Change 8 reuses it for Suspend and Reinstate.

Notes:

- Every SQL statement is parameterized (NFR-04). Enums are written with `ToString()` and read with `Enum.Parse` (ADR-0003).
- `now` is passed in, so tests can assert exact timestamps. Forms pass `DateTime.Now`, which is local time like the seeded values.
- The region is derived inside the repository, which is the only writer of Brands, so `Region` can never disagree with `Province` (Section 9).

### 5. Images on the brand profile form

- **Browsing:** `btnBrowseProof`, `btnBrowseId` and the logo's [Browse…] use an `OpenFileDialog` filtered to `*.png;*.jpg;*.jpeg`. The form loads the file once with the non-locking pattern from ui-guidelines Section 9.5 to prove it's an image and show a preview. A load failure shows "Choose a PNG or JPG image." The form remembers the chosen source path. It copies nothing yet.
- **Comparing:** the `after` profile carries the source path for a newly chosen image, and the stored relative path otherwise. A new pick therefore always differs from `before`, which matches the spec's "a new image counts as a change" with no special case.
- **Saving:** after any confirmation, the form copies each new pick with `ImageStore.Save` (logos to `Logo`, proofs to `Proof`, owner IDs to `OwnerId`). It swaps the copied relative paths into the profile, then inserts or updates. If the copy or the SQL throws, it deletes the copies made during this save, shows the failure message and stays open. The Brand row is untouched, because the SQL is one statement.
- **Owner ID (NFR-05):** the Seller's form and Brand tab never load `OwnerIdImagePath`. They show "Uploaded — only the admin can view it". Only AdminMainForm resolves and draws it.
- **Shared image loading:** an `ImageFiles.TryLoad(string fullPath)` helper in `Forms/` returns a copied `Bitmap` or null. Callers show "Image file not found" for null. `Dialogs.ShowImage` (ui-guidelines Section 11.4) uses it too.

### 6. Forms: names, events and shared UI

Control and event names follow SRS Section 8, which doubles as the Event-Driven Programming demo script:

- **LoginForm:** `btnLogin.Click`, `txtPassword.KeyDown` (Enter) and the [Sign up] link. The "Check a product code" group box is left out until change 4.
- **SignUpForm:** `rdoSeller.CheckedChanged`, `txtEmail.Leave` and `btnSignUp.Click`.
- **SellerMainForm:** `tabControl.SelectedIndexChanged`. Its Brand tab is a `UserControl` (`BrandTab`), so the five status views don't crowd the main form's code.
- **BrandProfileForm:** `btnBrowseProof.Click`, `btnBrowseId.Click` and `btnSubmit.Click`.
- **AdminMainForm:** `dgvPending.SelectionChanged`, `btnApprove.Click` and `btnReject.Click`.

Shared UI:

- `Theme` is built whole from ui-guidelines Section 3 now. It's one file, and every later change needs it. `BadgeLabel` draws the four Brand status pills from Section 4.3. `Dialogs.ShowImage` is the full-size image dialog. The re-verification confirmation is a `TaskDialog` whose default button is [Cancel] (Section 11.4).
- The csproj gains the Section 2 properties (`ApplicationHighDpiMode`, `ApplicationVisualStyles`, `ApplicationUseCompatibleTextRendering`, `ApplicationDefaultFont`).
- Login disables [Log in] and sets `UseWaitCursor` while PBKDF2 runs (about 0.3 s, Section 11.4). Sign-up does the same around its hash.
- **Placeholder tabs** (Products, Orders, Reviews, Dashboard, Reports, Summary) are empty `TabPage`s holding one TextMuted label, "Coming in a later update." Building each tab's real shell now would mean designing screens whose flows belong to later changes.

### 7. Login check

LoginForm calls `UserRepository.FindByEmail`, then `PasswordHasher.Verify(password, new HashedPassword(user.PasswordHash, user.Salt))`. An unknown email and a wrong password show the same message. A wrapping service class was rejected: it would be two lines, and both halves are already tested (password-hashing spec, plus the `FindByEmail` integration test).

## Risks / Trade-offs

- [A Seller's save uses the status read when the form opened] → if the Admin decides in another app instance meanwhile, the save can overwrite that decision. The demo runs one app with one session at a time, so `Update` isn't guarded on the status. Only the Admin's decisions, which the flows require, carry the `Status = @expected` guard.
- [An unknown email returns faster than a wrong password, because no hash is computed] → this reveals which emails exist only to someone timing a desktop app on the demo laptop. We accept it.
- [Image copies are orphaned if the app crashes between copying and the SQL] → the copies are cleaned up on any caught failure. A hard crash leaves an unused file in `Images/`, which is harmless.
- [The flow text allows 50 characters for the DTI and BIR COR numbers, but the columns hold 30] → `FieldLimits` follows the schema, and task 1 corrects the US01-S2 assumption in `docs/flows/US-01-verify-my-brand.md`.
- [Placeholder tabs could stay in the demo if later changes are dropped] → every Must tab is built by Day 2 (changes 3 to 6). Only the Dashboard (Should) and the Summary (Could) can remain placeholders, and their label is honest.

## Migration Plan

No schema change. The demo database and `TatakPinoy_Test` keep their structure. The seeded accounts already use `PasswordHasher` with the shared demo password, so they can log in as soon as this change lands.
