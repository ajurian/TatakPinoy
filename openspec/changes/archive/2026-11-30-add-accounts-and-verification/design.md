# Design

## Context

Change 1 left these in place:

- the schema, with `Users` and `Brands` as SRS Section 9 describes;
- `PasswordHasher`, `Regions` and `ImageStore` (password-hashing, philippine-regions and image-storage specs);
- the `User`, `Brand`, `Role` and `BrandStatus` models;
- `AppConfig`, and a `Program` that checks the database and runs an empty `LoginForm`;
- the `DatabaseFixture`, which builds `TatakPinoy_Test` from `schema.sql`.

There are no repositories, no `Theme` and no real forms yet. The csproj also still lacks the font and DPI settings from `docs/ui-guidelines.md` Section 2, which were meant for change 1. ADR-0006 already fixes the `BrandStatusRules` interface, and the US-01 and US-02 flows fix the screens and their text. This design covers what those leave open: how the app moves between forms, the field checks, the repository and service methods, and how images are handled. The developer settled the choices below in a grilling session on 2026-11-30.

The database's collation is `SQL_Latin1_General_CP1_CI_AS`, so the unique `Users.Email` and every email lookup already ignore case.

## Goals / Non-Goals

**Goals:**

- Forms hold no logic worth testing. Every rule, field check, message and display format lives in a pure class in `Rules/` with unit tests. Every multi-step data operation (log in, sign up, save a brand with its images, decide on a brand) lives in a service in `Data/` with integration tests.
- A stale form never overwrites a newer Brand status (the Seller's save and the Admin's decisions are both guarded).
- The forms built here set the pattern later forms copy: `Theme`, errors beside the field, the [Cancel] [Primary] footer, the status line, the master-detail layout and one UserControl per tab.

**Non-Goals:**

- Remembering the login between runs, password reset, editing an account, or locking an account after failed logins.
- The Products tab and its [Add Product] note, the catalog badge, and the Suspend and Reinstate UI. The proposal lists which change builds each.

## Decisions

### 1. Form navigation: LoginForm lives for the whole run

`Program` keeps `Application.Run(new LoginForm(config))`. When login succeeds, LoginForm hides itself and shows the role's main form, which is not modal and is given the logged-in `User`. Each main form has a `LoggedOut` flag. [Log out] sets the flag and closes the form. LoginForm's handler for the main form's `FormClosed` event then does one of two things:

- if the flag is set, it clears its fields and messages and shows itself again;
- otherwise (the close box) it closes itself, which ends the app.

- **Why:** one owner for the session, and no static "current user" for later forms to read. Forms opened later get the `User` or its id from their parent, as they're opened.
- **Rejected:** a custom `ApplicationContext` that swaps forms. It works too, but it's one more class to explain in the EDP demo. A static `Session.CurrentUser`: global state that tests and later forms would read implicitly.
- `User` keeps `PasswordHash` and `Salt` in memory after login. They never leave the process, so no separate "session user" type is needed.

### 2. `BrandStatusRules`: the ADR-0006 interface plus the field diff

The class is built exactly as ADR-0006 gives it: `Save`, `CanEditVerifiedFields`, `Allows`, `RequiresReason` and `Decide`, with `BrandProfile`, `BrandSave`, `BrandStatusChange` and `BrandDecision`. Three additions:

```csharp
public enum BrandField { BrandName, OwnerName, Province, Story, Logo, DtiBnNo, BirCorNo, ProofImage, OwnerIdImage }

public static IReadOnlyList<BrandField> ChangedFields(BrandProfile before, BrandProfile after); // trimmed compare, in enum order
public static bool IsVerified(BrandField field);
public static string DescribeChanges(IEnumerable<BrandField> fields); // "province and proof image"
```

- `Save` uses `ChangedFields`, so the Verified-field rule is written once. `BrandService` uses the same list to skip the write when an Approved or Suspended brand has no changes.
- `DescribeChanges` gives the re-verification dialog its "You changed … ." text. It uses lowercase display names ("brand name", "owner name", "province", "DTI no.", "BIR COR no.", "proof image", "owner-ID image", "story", "logo"), joined as "a", "a and b" or "a, b and c". The form passes only the Verified fields.
- `Save(Suspended, before, after)` with a Verified field changed throws `InvalidOperationException`. The form makes that impossible by locking the fields (ADR-0006's convention for bugs).
- `Decide` returns the new status and the reason to store: null for Approve, the trimmed reason otherwise.

### 3. `InputChecks` and `FieldLimits`: every field check and message, tested

```csharp
public static class FieldLimits   // equal to the NVARCHAR sizes in schema.sql
{
    public const int FullName = 100, Email = 254, BrandName = 100, OwnerName = 100, Story = 2000,
                     DtiBnNo = 30, BirCorNo = 30, StatusReason = 500, PasswordMin = 8, PasswordMax = 128;
}

public static class InputChecks   // each check returns the message to show, or null when the value is fine
{
    // Every message in the two specs is a public const here: EnterFullName = "Enter your full name.",
    // EnterBrandName = "Enter the brand name.", PickProvince = "Pick a province.", EnterRejectReason, WrongLogin, …
    public static string? Text(string? value, int maxLength, string whenBlank);  // trims; "Use at most N characters."
    public static string? Email(string? value);
    public static string? Password(string? value);
    public static string? PasswordConfirm(string? password, string? confirm);
    public static string? Phone(string? value);
    public static string? NormalizePhone(string? value);                         // "09XXXXXXXXX" or null
}
```

- **Messages:** every field message in the user-accounts and brand-verification specs is a named constant in `InputChecks`: sign-up, login, brand profile, image and reject reason. Callers pass the constant, for example `Text(name, FieldLimits.BrandName, InputChecks.EnterBrandName)`. Tests assert each constant's exact spec text, so a typo can't reach the screen.
- **Email format:** the trimmed value matches `^[^@\s]+@[^@\s]+\.[^@\s]+$` and is at most 254 characters. The regex is easy to predict and to test. `MailAddress.TryCreate` was rejected because it accepts display-name forms such as `"Ana <ana@x.com>"`.
- **Phone:** take out spaces and dashes. Then accept `^09\d{9}$`, or `^\+639\d{9}$` rewritten to `09…`. A landline or any other form gets the spec message.
- **Limits test:** a test reads `schema.sql` the way `SeedColumnLengthTests` does and checks every text limit in `FieldLimits` against its column, so the form can't allow more than the database stores.

### 4. `DisplayFormat`: display text as a pure, public class

`Rules/DisplayFormat` holds `Money` ("₱1,250.00"), `MoneyOrDash`, `DateTimeText` ("2026-12-03 14:05"), `DateText` and `Rating` ("4.5 ★ (12 buyers)", "No reviews yet"), as ui-guidelines Section 10 gives them, all with the invariant culture. Theme's format helpers call it.

- **Why not in `Theme` alone:** `Theme` is internal and lives in `Forms/`. Moving the pure formats out lets them be unit tested and reused (the seed generator, the origin card) without WinForms.
- ui-guidelines Section 3 gets a note saying so. The rule "no form formats money, dates or ratings itself" is unchanged.

### 5. Repositories (one per table, ADR-0002)

`UserRepository(string connectionString)`:

- `User? FindByEmail(string email)`: matches on the trimmed email; the collation ignores case.
- `bool EmailExists(string email)`.
- `int? Insert(string fullName, string email, string phone, Role role, HashedPassword password, DateTime createdAt)`: returns the new `UserId`, or null when the unique email constraint refuses the row (SQL errors 2627 and 2601).

`BrandRepository(string connectionString)`:

- `Brand? FindBySeller(int sellerUserId)`.
- `int? Insert(int sellerUserId, BrandProfile profile, DateTime now)`: inserts as Pending, with `SubmittedAt = now` and `Region = Regions.RegionOf(profile.Province)`. Returns null when the unique `SellerUserId` refuses the row.
- `bool Update(int brandId, BrandStatus expected, BrandProfile profile, BrandSave save, DateTime now)`: writes every profile field and the derived region, `WHERE BrandId = @id AND Status = @expected`. When `save.IsSubmission` is true, it also sets `Status = 'Pending'`, `SubmittedAt = now` and `StatusReason = NULL`. Returns false when no row changed.
- `IReadOnlyList<Brand> ListPending()`: `ORDER BY SubmittedAt, BrandId`.
- `bool ApplyDecision(int brandId, BrandStatus expected, BrandStatusChange change, DateTime now)`: `UPDATE ... SET Status, StatusReason, ReviewedAt = @now WHERE BrandId = @id AND Status = @expected`. Returns false when no row changed.

Notes:

- Every SQL statement is parameterized (NFR-04). Enums are written with `ToString()` and read with `Enum.Parse` (ADR-0003).
- `now` is passed in, so tests can assert exact timestamps. Forms pass `DateTime.Now`, which is local time like the seeded values (ADR-0006: dates are passed in).
- The region is derived inside the repository, which is the only writer of Brands, so `Region` can never disagree with `Province` (Section 9). The form calls `Regions.RegionOf` only to show "Region: CAR".

### 6. Services: the multi-step operations, integration tested

Both sit in `Data/` beside the repositories, like ADR-0006's coordinators. They take the connection string in the constructor, so tests point them at `TatakPinoy_Test`. They report expected outcomes as result records and throw only for real faults (ADR-0006).

**`AccountService(string connectionString)`** (FR-01 to FR-03):

```csharp
public enum SignUpField { FullName, Email, Password, ConfirmPassword, Phone }
public sealed record SignUpInput(string FullName, string Email, string Password, string ConfirmPassword,
                                 string Phone, Role Role);
public abstract record SignUpResult
{
    public sealed record Created(int UserId) : SignUpResult;
    public sealed record Invalid(IReadOnlyDictionary<SignUpField, string> Errors) : SignUpResult;
}

public User? LogIn(string email, string password);
public SignUpResult SignUp(SignUpInput input, DateTime now);
```

- **`LogIn`:** trims the email, then `FindByEmail`. If no account has it, it verifies the password against a fixed dummy `HashedPassword` (made once per run) and returns null, so both failures cost one PBKDF2 run (user-accounts spec). Otherwise it returns the user only when `PasswordHasher.Verify` succeeds. The blank-field messages are the form's job, through `InputChecks`.
- **`SignUp`:**
  1. Run every `InputChecks` check and collect all failures.
  2. If none failed, check `EmailExists`.
  3. Normalize the phone and hash the password.
  4. `Insert`, mapping null to the duplicate-email error.

  A role other than Buyer or Seller throws, because the form offers no other role. The form shows each error beside its field. It also calls `InputChecks.Email` alone on `txtEmail.Leave`.

**`BrandService(string connectionString, ImageStore images)`** (FR-05 to FR-09):

```csharp
public abstract record BrandSaveResult
{
    public sealed record Saved(BrandStatus Status) : BrandSaveResult;
    public sealed record StatusChanged : BrandSaveResult;   // the form was out of date
}
public abstract record BrandDecisionResult
{
    public sealed record Applied(BrandStatus Status) : BrandDecisionResult;
    public sealed record StatusChanged : BrandDecisionResult; // "This brand is no longer Pending."
}

public BrandSaveResult Save(int sellerUserId, Brand? current, BrandProfile after, DateTime now);
public BrandDecisionResult Decide(int brandId, BrandStatus expected, BrandDecision decision, string? reason, DateTime now);
```

- **`Save`:** `after` carries the source file path for each newly chosen image, and the stored relative path otherwise (§7). The service runs these steps:
  1. `BrandStatusRules.Save(current?.Status, profileOf(current), after)`.
  2. If it isn't a submission and nothing changed, return `Saved` without writing.
  3. Otherwise copy each new pick with `ImageStore.Save` (logos to `Logo`, proofs to `Proof`, owner IDs to `OwnerId`) and swap in the relative paths.
  4. `Insert` (for no current brand) or `Update` guarded on `current.Status`.
  5. If the write returns null or false, delete this save's copies and return `StatusChanged`. If anything throws, delete the copies and rethrow. The Brand row is untouched either way, because the write is one statement.

  The re-verification dialog stays in the form, before it calls `Save`. The form uses `ChangedFields`, `IsVerified` and `DescribeChanges` to decide whether to ask and what to say.
- **`Decide`:** `BrandStatusRules.Decide(expected, decision, reason)`, then `ApplyDecision` guarded on `expected`. A false result becomes `StatusChanged`. A blank reason never reaches the service, because the form checks `RequiresReason` first. Change 8 reuses `Decide` for Suspend and Reinstate.
- **Rejected:** orchestrating in the forms. The image cleanup and both guards would then be checked only by hand, and forms get no automated tests (ADR-0005).

### 7. Images on the brand profile form

- **Browsing:** `btnBrowseProof`, `btnBrowseId` and the logo's [Browse…] use an `OpenFileDialog` filtered to `*.png;*.jpg;*.jpeg`. The form loads the file once with `ImageFiles.TryLoad` to prove it's an image and show a preview. A load failure shows `InputChecks.ChooseImage` ("Choose a PNG or JPG image."). The form remembers the chosen source path. It copies nothing: `BrandService.Save` copies at save time (§6), so cancelling the form leaves no files behind.
- **Comparing:** a new pick carries its source path, which always differs from the stored relative path. So a new image always counts as a change, with no special case.
- **Owner ID (NFR-05):** the Seller's form and Brand tab never load `OwnerIdImagePath`. They show "Uploaded — only the admin can view it". Only AdminMainForm resolves and draws it.
- **Shared image loading:** `Forms/ImageFiles.TryLoad(string fullPath)` returns a copied `Bitmap`, using the non-locking pattern from ui-guidelines Section 9.5, or null. Callers show "Image file not found" for null. `Dialogs.ShowImage` (ui-guidelines Section 11.4) uses it too.

### 8. Forms: names, events and shared UI

Control and event names follow SRS Section 8, which doubles as the Event-Driven Programming demo script:

- **LoginForm:** `btnLogin.Click` and `txtPassword.KeyDown` (Enter), both calling `AccountService.LogIn`, and the [Sign up] link. The "Check a product code" group box is left out until change 4.
- **SignUpForm:** `rdoSeller.CheckedChanged`, `txtEmail.Leave` and `btnSignUp.Click` (`AccountService.SignUp`).
- **SellerMainForm:** `tabControl.SelectedIndexChanged`. Its Brand tab is a `UserControl` (`BrandTab`), and later changes add their tabs the same way, so SellerMainForm stays small.
- **BrandProfileForm:** `btnBrowseProof.Click`, `btnBrowseId.Click` and `btnSubmit.Click` (`BrandService.Save`).
- **AdminMainForm:** `dgvPending.SelectionChanged`, `btnApprove.Click` and `btnReject.Click` (`BrandService.Decide`). They sit in a `PendingBrandsTab` UserControl, for the same reason as `BrandTab`.

Shared UI:

- `Theme` is built whole from ui-guidelines Section 3 now, with its format helpers calling `DisplayFormat`. `BadgeLabel` draws the four Brand status pills from Section 4.3. `Dialogs.ShowImage` is the full-size image dialog. The re-verification confirmation is a `TaskDialog` whose default button is [Cancel] (Section 11.4).
- The csproj gains the Section 2 properties (`ApplicationHighDpiMode`, `ApplicationVisualStyles`, `ApplicationUseCompatibleTextRendering`, `ApplicationDefaultFont`).
- Login and sign-up disable their primary button and set `UseWaitCursor` while PBKDF2 runs (about 0.3 s, Section 11.4).
- **Placeholder tabs** (Products, Orders, Reviews, Dashboard, Reports, Summary) are empty `TabPage`s holding one TextMuted label, "Coming in a later update." The tab strip then matches SRS Section 8 from now on, and each later change only fills its tab.

### 9. ADR-0006 is amended, not superseded

ADR-0006 stays the single map of logic outside the forms. This change adds to it:

- `InputChecks`, `FieldLimits` and `DisplayFormat` in its Rules section;
- `BrandField`, `ChangedFields`, `IsVerified` and `DescribeChanges` in its BrandStatusRules section;
- `AccountService` and `BrandService` in its Data section;
- the new classes in its build-order table;
- a dated note (2026-11-30) like the existing 2026-11-29 one.

A separate ADR was rejected because readers would need both records to see every logic class.

## Risks / Trade-offs

- [The dummy hash makes an unknown email take about 0.3 s, like any login] → intended: it's what hides which emails exist (user-accounts spec). The dummy is hashed once per run, so the first unknown-email login costs about 0.6 s.
- [Image copies are orphaned if the app crashes between copying and the SQL] → `BrandService` deletes them on every caught failure and on `StatusChanged`. A hard crash leaves an unused file in `Images/`, which is harmless.
- [The guards compare the status only] → a second instance that changed only the story of a Pending brand isn't detected, and the later save wins. That is harmless: the story isn't a Verified field, and the Admin sees the final text.
- [The flow text allows 50 characters for the DTI and BIR COR numbers, but the columns hold 30] → `FieldLimits` follows the schema, and task 1.5 corrects the US01-S2 assumption in `docs/flows/US-01-verify-my-brand.md`.
- [Placeholder tabs could stay in the demo if later changes are dropped] → every Must tab is built by Day 2 (changes 3 to 6). Only the Dashboard (Should) and the Summary (Could) can remain placeholders, and their label is honest.

## Migration Plan

No schema change. The demo database and `TatakPinoy_Test` keep their structure. The seeded accounts already use `PasswordHasher` with the shared demo password, so they can log in as soon as this change lands.
