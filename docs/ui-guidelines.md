# UI guidelines

The rulebook every Tatak Pinoy form is built against (workflow loop step 4) and reviewed against (loop step 5). It turns the SRS Section 6 NFRs, the Section 8 forms and the screen decisions in `docs/flows/` into general rules with concrete values.

- **Scope:** the 13 forms and the MarginCalculator panel (SRS Section 8), the shared ProductCard and StarRating controls, and every dialog.
- **Platform:** plain WinForms on `net10.0-windows` (ADR-0001), stock controls only, no third-party UI kits.
- **Forms stay thin** (ADR-0006). This file says how a form looks and behaves. The rule classes in `Rules/` decide what it shows.
- **Precedence:** where a flow and this file disagree, the flow wins for that screen's text and steps, and this file wins for looks and layout. Report the conflict so one of them is fixed.

**Decisions** (developer, 2026-11-29): flag blue brand color, light theme only, Segoe UI 10 pt, one static `Theme` class in `Forms/`, a 1920×1080 demo display at 125%, a green ✔ badge pill, a StarRating UserControl, "(optional)" marks instead of required asterisks, footer buttons ordered Cancel then primary, and modal secondary forms.

**Units.** Every size here is in logical pixels at 100% (96 DPI), the values you type in the Designer or in `Theme`. At the demo's 125% WinForms scales forms by their font, not by exactly 1.25: Segoe UI 10 pt grows from 7 × 17 to 9 × 23 pixels, so widths grow about 1.29 times and heights about 1.35 times. The demo screen has 1920 × 1020 pixels above the taskbar, so **no window may be taller than 680** (about 920 pixels plus the title bar at 125%); 760 measured about 1075 and ran past the taskbar. A size set in code after `InitializeComponent` is not scaled for you: pass it through `LogicalToDeviceUnits`, as `Theme.ShowFieldError` and `Theme.StyleGrid` do.

---

## 1. Principles

1. **Honest and calm.** Show facts plainly. Use no urgency tricks, motion or pop-ups (NFR-09).
2. **One primary action per screen.** It is the only filled blue button, and it sits in the same place on every form.
3. **Errors beside the field.** Red text next to the field that's wrong, never in a message box (NFR-06).
4. **Every state has words.** Color supports a status but never carries it alone.
5. **Same thing, same look.** Every form takes its colors, fonts and sizes from `Theme` (NFR-08 "consistent layout and colors").
6. **Glossary words on screen.** Status names and labels use `GLOSSARY.md` terms exactly: Brand status, Approved, Unlisted, Out of stock, Order, Checkout total, Review, Product rating, Delivery rating, Origin card.

---

## 2. Project setup (once, in change 1)

Add these to `TatakPinoy/TatakPinoy.csproj`. `ApplicationConfiguration.Initialize()` in `Program.cs` reads them:

```xml
<PropertyGroup>
  <ApplicationHighDpiMode>PerMonitorV2</ApplicationHighDpiMode>
  <ApplicationVisualStyles>true</ApplicationVisualStyles>
  <ApplicationUseCompatibleTextRendering>false</ApplicationUseCompatibleTextRendering>
  <ApplicationDefaultFont>Segoe UI, 10pt</ApplicationDefaultFont>
</PropertyGroup>
```

- **Light theme only.** Never call `Application.SetColorMode`, which is still experimental in .NET 10. If Windows High Contrast is on (`SystemInformation.HighContrast`), the `Theme` helpers return without changing any color, so Windows' own high-contrast colors apply.
- **DPI scaling:**
  - Every Form and UserControl keeps the Designer's `AutoScaleMode = Font`. Never mix `Dpi` and `Font` in one window.
  - Lay out with `TableLayoutPanel` and `FlowLayoutPanel`, using `AutoSize`, `Dock` and `Anchor`. Never position text-bearing controls by absolute coordinates that assume a size.
  - Labels are `AutoSize = true`. A label that wraps gets a `MaximumSize` width and no fixed height.
  - Owner-drawn controls (StarRating, BadgeLabel, ProductCard borders) convert their sizes with `LogicalToDeviceUnits(...)` and redraw on `DpiChangedAfterParent`.
  - Run every new form once at 100% and once at 125% (Settings → Display → Scale), and check that nothing is clipped.
- **Glyphs.** On Day 1, check that ₱, —, ★ and ✔ render on the demo laptop. Segoe UI covers ₱ and —. GDI font linking takes ★ and ✔ from Segoe UI Symbol.

---

## 3. The Theme class

All shared colors, fonts, sizes and display formats live in one static class, **`TatakPinoy.Forms.Theme`** (`TatakPinoy/Forms/Theme.cs`).

- No form has a color literal (`Color.FromArgb`, `Color.Red`, `ColorTranslator`) or a `new Font(...)`. Use `Theme` instead.
- No form formats money, dates or ratings itself. Use `Theme`'s format helpers.
- `Theme`'s format helpers call `Rules/DisplayFormat`, a pure class with unit tests that the seed generator and the origin card can also use without WinForms. Forms still call `Theme`, never `DisplayFormat` directly.
- The Designer may keep its default colors. The form's constructor calls the `Theme` helpers after `InitializeComponent()`.

```csharp
namespace TatakPinoy.Forms;

internal static class Theme
{
    // Colors (Section 4)
    public static readonly Color Text           = ColorTranslator.FromHtml("#1F2328");
    public static readonly Color TextMuted      = ColorTranslator.FromHtml("#59636E");
    public static readonly Color Surface        = Color.White;
    public static readonly Color Page           = ColorTranslator.FromHtml("#F6F7F9");
    public static readonly Color Border         = ColorTranslator.FromHtml("#D0D7DE");
    public static readonly Color ControlEdge    = ColorTranslator.FromHtml("#8C959F");
    public static readonly Color Primary        = ColorTranslator.FromHtml("#0038A8");
    public static readonly Color PrimaryHover   = ColorTranslator.FromHtml("#002D86");
    public static readonly Color PrimaryPressed = ColorTranslator.FromHtml("#00226A");
    public static readonly Color OnPrimary      = Color.White;
    public static readonly Color OnPrimaryMuted = ColorTranslator.FromHtml("#D6E0F5");
    public static readonly Color Selection      = ColorTranslator.FromHtml("#DCE6F7");
    public static readonly Color DisabledFill   = ColorTranslator.FromHtml("#E1E4E8");
    public static readonly Color Error          = ColorTranslator.FromHtml("#B3261E");
    public static readonly Color ErrorTint      = ColorTranslator.FromHtml("#FDECEA");
    public static readonly Color Pending        = ColorTranslator.FromHtml("#8A5300");
    public static readonly Color PendingTint    = ColorTranslator.FromHtml("#FFF4DC");
    public static readonly Color Success        = ColorTranslator.FromHtml("#1A6B36");
    public static readonly Color SuccessTint    = ColorTranslator.FromHtml("#E6F4EA");
    public static readonly Color Star           = ColorTranslator.FromHtml("#C77700");
    public static readonly Color UnavailableRow = ColorTranslator.FromHtml("#EEF0F3");

    // Fonts (Section 5): created once, never disposed. Body is the app default font.
    public static readonly Font Title    = new("Segoe UI Semibold", 16f);
    public static readonly Font Heading  = new("Segoe UI Semibold", 12f);
    public static readonly Font BodyBold = new("Segoe UI Semibold", 10f);
    public static readonly Font Small    = new("Segoe UI", 9f);
    public static readonly Font SmallBold= new("Segoe UI Semibold", 9f);
    public static readonly Font AppName  = new("Segoe UI Semibold", 14f);
    public static readonly Font Mono     = new("Consolas", 10f);
    public static readonly Font CodeLarge= new("Consolas", 14f, FontStyle.Bold);

    // Spacing and sizes, logical px (Section 6)
    public const int Space1 = 4, Space2 = 8, Space3 = 16, Space4 = 24;
    public const int ButtonHeight = 32, ButtonMinWidth = 96, HeaderHeight = 56;
    public const int FieldWidth = 360, ShortFieldWidth = 120, LabelColumn = 160, ErrorColumn = 280;
    public const int GridRowHeight = 32, GridHeaderHeight = 36;
    public const int CardWidth = 264, CardHeight = 400;

    // Helpers (Sections 7 to 9)
    public static void StylePrimary(Button b);          // filled blue, hover/pressed/disabled/focus states
    public static void StyleSecondary(Button b);        // stock button, height 32, min width 96
    public static void StyleHeader(Panel header, Label appName); // blue bar, 56 high
    public static void StyleHeaderButton(Button b);     // white text, 1 px OnPrimaryMuted border
    public static void StyleLink(LinkLabel l);          // Primary, always underlined
    public static void StyleGrid(DataGridView g);       // Section 8 grid defaults
    public static void ShowFieldError(Label error, Control field, string? message); // null clears it
    public static void ShowStatus(Label statusLine, string text, bool failed);
    public static void ShowDisabledReason(Control action, Label note, string? reason); // null enables it
    public static void ShowLoss(Label l, bool loss);    // Error below zero, else Text
    public static Color CatalogStateColor(CatalogState state); // Products tab, Reports tab
    public static BadgeLabel CreateBadge();             // "✔ Verified Filipino-Owned"
    public static void StyleBrandStatus(BadgeLabel pill, BrandStatus status);

    // Display formats (Section 10), each calling Rules/DisplayFormat
    public static string Money(decimal amount);         // "₱1,250.00"
    public static string MoneyOrDash(decimal? amount);  // "—" while unknown (Checkout before a province)
    public static string Percent(decimal? percent);     // "43.8%", "—" while unknown
    public static string DateTimeText(DateTime t);      // "2026-12-03 14:05"
    public static string DateText(DateOnly d);          // "2026-12-03"
    public static string Rating(decimal? average, int buyers); // "4.5 ★ (12 buyers)" or "No reviews yet"
}
```

Shared controls live beside it in `Forms/`: `ProductCard` (SRS Section 8), `StarRating` (Section 9.4), `BadgeLabel` (Section 4.3, about 20 lines), and `Dialogs` (Section 11, the two small code-built dialogs).

---

## 4. Color

### 4.1 Tokens

Contrast ratios are WCAG 2.2, checked by script. Text needs at least 4.5:1 (AA). Icons, stars and control edges need at least 3:1.

| Token | Hex | Used for | Contrast |
| --- | --- | --- | --- |
| Text | `#1F2328` | Body text, labels, grid text, secondary-button text | 15.8:1 on white · 14.7:1 on Page |
| TextMuted | `#59636E` | Help text, captions, result count, "Earlier review", disabled-action reasons, "Not in catalog", "Hidden" | 6.1:1 on white · 5.7:1 on Page · 5.4:1 on UnavailableRow |
| Surface | `#FFFFFF` | Background of every form, dialog, card, grid and filter panel | — |
| Page | `#F6F7F9` | Background behind ProductCard grids only, so white cards stand out | — |
| Border | `#D0D7DE` | Card borders, dividers, grid lines (decoration only) | 1.45:1, not relied on |
| ControlEdge | `#8C959F` | Empty-star outline and the border of any owner-drawn control | 3.0:1 on white |
| Primary | `#0038A8` | Primary-button fill, header bar, links, selected or focused card border | 9.85:1 with white |
| PrimaryHover | `#002D86` | Primary and header buttons under the mouse | 12.2:1 with white |
| PrimaryPressed | `#00226A` | Primary buttons while pressed, the active link | 14.6:1 with white |
| OnPrimary | `#FFFFFF` | Text on Primary | 9.85:1 |
| OnPrimaryMuted | `#D6E0F5` | The user's name in the header, header-button border | 7.4:1 on Primary |
| Selection | `#DCE6F7` | Selected grid row background | Text on it 12.6:1 |
| DisabledFill | `#E1E4E8` | A disabled primary button's fill | Disabled controls are exempt |
| Error | `#B3261E` | Field errors, Rejected and Suspended, blocked cart notes, failure status lines, a loss in the margin calculator, the review hint while failing | 6.5:1 on white · 6.1:1 on Page · 5.7:1 on ErrorTint |
| ErrorTint | `#FDECEA` | The Rejected banner and the admin's reason box background | — |
| Pending | `#8A5300` | "Pending verification" | 6.3:1 on white · 5.8:1 on PendingTint |
| PendingTint | `#FFF4DC` | The Pending pill background | — |
| Success | `#1A6B36` | Badge text, "Ready to post.", success status lines | 6.6:1 on white · 5.8:1 on SuccessTint |
| SuccessTint | `#E6F4EA` | Badge background | — |
| Star | `#C77700` | Filled stars (a graphic, not text) | 3.5:1 on white · 3.2:1 on Page |
| UnavailableRow | `#EEF0F3` | Background of an Unavailable cart row | — |

### 4.2 What each color means

Each status color keeps one meaning across the whole app *(Similarity: users learn a color once and read it everywhere)*:

- **Blue (Primary)** means you can act: the primary button, links, the header and a focused card. Nothing that can't be clicked is blue.
- **Red (Error)** means something is wrong or blocked: a field error, Rejected, Suspended, "Suspended by admin", a cart line over stock, a failed save, a loss in the margin calculator. Red is never decoration. The flag's red stays reserved for this meaning.
- **Amber (Pending)** means waiting for someone else. It is used only for Pending verification.
- **Green (Success)** means good to go: the "Verified Filipino-Owned" badge, "Ready to post." and a success status line.
- **Grey (TextMuted, UnavailableRow)** means not available, or secondary information: Out of stock, Unavailable, Hidden, Not in catalog, Earlier review, Reviewed.
- **Order status and Payment status are plain Text.** They are the normal life of an order, not warnings, so the order grids stay calm. Cancelled is TextMuted, in the order grids and the status history.

### 4.3 Pills: the badge and Brand status

`BadgeLabel` is a `Label` subclass that paints a rounded rectangle with `Graphics.FillRoundedRectangle` (.NET 9 and later): radius 10, `Padding(8, 2, 8, 2)`, font `SmallBold`.

| Brand status | Pill text | Text / fill |
| --- | --- | --- |
| Approved | ✔ Verified Filipino-Owned | Success / SuccessTint |
| Pending | Pending verification | Pending / PendingTint |
| Rejected | Rejected | Error / ErrorTint |
| Suspended | Suspended | Error / ErrorTint |

- The badge is the Approved pill, not a status of its own (GLOSSARY "Approved"). It shows exactly when the brand is Approved (FR-08): on every ProductCard, ProductDetailForm, BrandStoryForm and the Seller's Brand tab.
- Buyers only ever see the badge, because the catalog shows Approved brands only. The other three pills appear on the Seller's Brand tab and in the Admin's lists.

### 4.4 Never color alone

- Every colored state also has its word ("Rejected", "Unavailable", "Only 3 left").
- A field error is a sentence, not just a red border.
- A star rating also shows its number wherever space allows ("4.5 ★").

---

## 5. Typography

The font is Segoe UI, the Windows UI font. Body text is **10 pt**, the app default, so plain controls need no font set.

| Role | Font | Used for |
| --- | --- | --- |
| Title | Segoe UI Semibold 16 pt | The one title at the top of a dialog or form ("Your cart", "Checkout", "Review Inabel Throw") |
| AppName | Segoe UI Semibold 14 pt | "Tatak Pinoy", "Tatak Pinoy — Seller", "Tatak Pinoy — Admin" in the header |
| Heading | Segoe UI Semibold 12 pt | Section headings, prices on cards and the product page, empty-state headings, the Checkout total |
| Body | Segoe UI 10 pt | Everything else: labels, inputs, grids, buttons |
| BodyBold | Segoe UI Semibold 10 pt | Primary-button text, grid headers, filter group labels, product names on cards |
| Small | Segoe UI 9 pt | Help text under fields, captions, the live character count, "Earlier review". Nothing smaller anywhere |
| Mono | Consolas 10 pt | The origin card text (US06-O1, [Show origin card]) |
| CodeLarge | Consolas 14 pt bold | The Product code on the product page, where 0 and O must not be confused |

- **Fonts cascade in WinForms.** Set Heading, Title and the other non-body fonts only on a `Label`, never on a `GroupBox`, `Panel` or `TabPage`, or every child inherits it.
- **Sentence case** for labels, headings, buttons and tabs ("Set up my brand", "Check a product code"). The SRS's own names keep their capitals: "Place Order", "Add Product", "My Orders", "Log out".
- **No colons after labels.** The label text is the field's AccessibleName.
- **Line length.** Multi-line read-only text (story, review text, descriptions) wraps at `MaximumSize` width 640, about 90 characters.

---

## 6. Spacing and control sizes

### 6.1 Spacing scale

Use only 4, 8, 16 and 24 px (`Space1` to `Space4`).

| Gap | Value |
| --- | --- |
| Label to its own field, a field to its help text | 4 |
| Rows inside a group, buttons in a row, a field to its error label | 8 |
| Form padding in dialogs, padding inside cards and panels, between cards | 16 |
| Between groups, a group to the footer, main-form content padding | 24 |

*(Proximity: the gap inside a group must be clearly smaller than the gap between groups, or users can't tell which label belongs to which field.)*

### 6.2 Control sizes

| Control | Size and settings |
| --- | --- |
| Button | Height 32. Min width 96. `AutoSize = true` with `Padding(12, 0, 12, 0)` so long names ("Approve Habi Co.", "Submit for verification") fit |
| Header button | Height 32, inside the 56 px header bar |
| TextBox, single line | Width 360 (`FieldWidth`), or 120 (`ShortFieldWidth`) for the MarginCalculator's amounts. Its height follows the font (about 25). `MaxLength` set from the flow's limit |
| TextBox, multi-line | Width 360, or the full content width for review and story text. Height 96 (4 lines) or 144 (6 lines) for review and story. `ScrollBars = Vertical`, `AcceptsReturn = true` |
| ComboBox | `DropDownStyle = DropDownList` for every fixed list (province, category, region, Origin tag). Width 360. `DropDownHeight = 320` for the 85 provinces. Type-to-jump comes built in |
| NumericUpDown | Width 120. Price fields: `ThousandsSeparator = true`, `DecimalPlaces = 2`. Quantity: `DecimalPlaces = 0`, `Minimum = 1`. Catalog price filter: 0 to 100,000, `Increment = 100`, `DecimalPlaces = 0` |
| CheckBox, RadioButton | `MinimumSize = (0, 24)`, so the target meets WCAG 2.2's 24 × 24 px minimum. 8 px between options |
| DataGridView row / header | 32 / 36 (Section 8) |
| TabControl tabs | `Padding = new Point(16, 6)`, so each tab is a comfortable target |
| PictureBox | `SizeMode = Zoom`. `BackColor = Page`, so an empty slot is visible |

**Targets.** Nothing clickable is smaller than 24 × 24 px, and buttons are 32 px tall. A ProductCard is clickable over its whole 264 × 400 area, not only its name *(Fitts: a bigger target closer to the eye is faster to hit)*.

### 6.3 Window sizes

| Window | Size (logical px) | Border |
| --- | --- | --- |
| BuyerMainForm, SellerMainForm, AdminMainForm | Open maximized. `MinimumSize` 1280 × 720 | Sizable |
| LoginForm | 800 × 480 | FixedSingle, no maximize, centered on screen |
| SignUpForm | 880 wide, height to fit (at most 680) | FixedDialog |
| ProductDetailForm, BrandStoryForm | 1100 × 680. `MinimumSize` 960 × 640 | Sizable |
| CartForm | 960 × 600 | Sizable |
| CheckoutForm | 1000 × 680. The orders area scrolls; the Checkout total stays pinned above the footer | Sizable |
| MyOrdersForm | 1200 × 680 | Sizable |
| BrandProfileForm, ProductEditForm | 960 × 680. The content panel has `AutoScroll = true` | Sizable |
| ReviewForm | 720 × 640 | FixedDialog |
| ReportDialog | 880 wide, height to fit | FixedDialog |
| Small dialogs | TaskDialog sizes itself. The origin card and full-size image dialogs are 560 × 480 and 900 × 680 | FixedDialog |

Every secondary form opens with `ShowDialog(owner)` and `StartPosition = CenterParent`. Dialogs set `MinimizeBox = false`, `ShowInTaskbar = false` and `ShowIcon = false`.

---

## 7. Layout and grouping

### 7.1 Main-form skeleton

```
┌───────────────────────────────────────────────────────────────┐
│ Tatak Pinoy — Seller                      Ana Cruz  [Log out] │  header, 56, Primary
├───────────────────────────────────────────────────────────────┤
│ Brand │ Products │ Orders │ Reviews │ Dashboard               │  tabs (Seller, Admin)
│ Story saved.                                                  │  status line, 28
│                                                               │
│   content, 24 padding                                         │
└───────────────────────────────────────────────────────────────┘
Buyer header:  Tatak Pinoy              Ana Cruz  [Cart (2)]  [My Orders]  [Log out]
```

- **Header** is a `Panel` docked Top, 56 high, Primary. On the left is the app name in AppName font: "Tatak Pinoy" for the Buyer, "Tatak Pinoy — Seller" and "Tatak Pinoy — Admin" for the others. On the right, a `FlowLayoutPanel` holds the user's name in OnPrimaryMuted, then the role's header buttons, with **[Log out] always last, at the top-right corner** (FR-04, flows README).
- **Buyer header buttons:** [Cart (n)] and [My Orders], both one click from the catalog. [Cart (n)] updates whenever the cart changes. Its AccessibleName is "Cart, n items".
- **Seller and Admin tabs** sit under the header. A main form always opens on its first tab (Brand, Pending brands).
- **Status line.** A Label under the tab strip, or under the header on BuyerMainForm. It is Body text, and it shows the outcome of the last action (Section 11.3).
- **Master-detail tabs** (the Admin's Pending brands, the Seller's Orders and Reviews): the grid on the left (about 55%), the selected row's detail on the right, and the actions under the detail. Use a `TableLayoutPanel` with two percentage columns.

### 7.2 Input forms: the three-column grid

Every group of inputs is a `TableLayoutPanel` with three columns:

| Column | Width | Holds |
| --- | --- | --- |
| Label | 160, AutoSize | The field's label, left-aligned and vertically centered on the field's first line |
| Field | 360 | The input. Its help text sits under it in Small, TextMuted |
| Error | 280, AutoSize | The field's error label (Section 11.1), empty until needed |

- A dialog with one group is therefore 16 + 160 + 8 + 360 + 8 + 280 + 16 = **848** wide. This fits SignUpForm, BrandProfileForm and ProductEditForm.
- Groups are `GroupBox`es with a sentence-case caption ("Brand", "Ownership proof", "Deliver to", "Payment"), 24 apart *(Common Region: a border around related fields shows they belong together without extra words)*.
- **Optional fields say "(optional)"** after the label, for example "Logo (optional)". Required fields have no mark, because almost every field is required. On BrandProfileForm, "\*" marks Verified fields only, with its legend (US01-S2).
- **Read-only, not disabled,** for values the user still has to read: the derived "Region: CAR", the Verified fields locked while Suspended. `ReadOnly = true` keeps Text contrast. `Enabled = false` greys text below 4.5:1.

### 7.3 Footer and the primary button

- Every dialog-like form ends with a footer: a `FlowLayoutPanel` docked Bottom, `FlowDirection = RightToLeft`, padding 16, buttons 8 apart. Add the primary to it first, because the first control added ends up rightmost.
- **Order, reading left to right: [Cancel] [Primary]**, so the primary is always at the far right. Extra secondary buttons go left of Cancel. The note for a disabled primary sits left of it (Section 11.2).
- *(Jakob: the target buyers know this order from Shopee and Lazada. Keeping the primary in one fixed spot on every form also makes it fast to find.)*
- **One primary per screen.** Exactly one filled-blue button is visible per form, per tab or per dialog. Everything else is a stock secondary button or a link *(Von Restorff: one thing that looks different gets noticed; two look like noise)*.
- **Buttons say what happens:** "Submit for verification", "Place Order", "Approve Habi Co.", "Post reply". Never "OK", "Yes" or "Submit" alone, except ReviewForm's [Submit], which the SRS names. A button that opens a picker ends with "…" ("Browse…").
- **A button that can't be undone names its target or asks first.** [Approve Habi Co.] names the brand (US-02). Re-verification and discarding a review ask, with the safe button as the default (Section 11.4).

### 7.4 Empty states

Every list or grid that can be empty has one: a heading in Heading font, centered in the list's area, one line of TextMuted help if needed, and at most one button. Use the flows' texts exactly:

| Where | Text | Button |
| --- | --- | --- |
| Catalog with no match | "No products match these filters" | [Clear filters] (primary) |
| Cart | "Your cart is empty." | [Browse products] (primary) |
| My Orders | "You haven't placed any orders yet." | [Browse products] |
| Brand tab, no brand | "You haven't submitted your brand yet" + the US01-S1 text | [Set up my brand] (primary) |
| Admin Pending brands | "No brands are waiting for verification." | — |
| Admin Reports | "No reports yet." | — |
| BrandStoryForm | "This brand has no products in the catalog right now." | — |

---

## 8. Stock controls: settings that every form shares

**Buttons** (`Theme.StylePrimary`, `StyleSecondary`, `StyleHeaderButton`):

- **Primary:** `FlatStyle.Flat`, `FlatAppearance.BorderSize = 0`, BackColor Primary, ForeColor OnPrimary, font BodyBold.
  - `MouseOverBackColor` is PrimaryHover and `MouseDownBackColor` is PrimaryPressed.
  - On `EnabledChanged`, the fill swaps to DisabledFill while disabled.
  - On `GotFocus` and `LostFocus`, a 2 px OnPrimary inner border shows while the button has focus, because the flat style's dotted focus rectangle is hard to see on blue.
- **Secondary:** the stock visual-styles button (`FlatStyle.Standard`, `UseVisualStyleBackColor = true`), which gets Windows' own hover and focus.
- **Header button:** flat, BackColor Primary, ForeColor OnPrimary, a 1 px OnPrimaryMuted border, hover PrimaryHover.

**LinkLabel** (`Theme.StyleLink`): `LinkColor` and `VisitedLinkColor` are Primary, `ActiveLinkColor` is PrimaryPressed, and `LinkBehavior = AlwaysUnderline`. Links look like links *(Jakob)*. Use a link for navigation ([Sign up], the brand name, [Show origin card]) and a button for actions.

**DataGridView** (`Theme.StyleGrid`):

- `SelectionMode = FullRowSelect`, `MultiSelect = false`, `ReadOnly = true` except the cart's Quantity column.
- `AllowUserToAddRows`, `AllowUserToDeleteRows` and `AllowUserToResizeRows` are false.
- `RowHeadersVisible = false`, except CartForm, which needs the row header for the error icon (US04-S3).
- `BackgroundColor` Surface, `BorderStyle = None`, `CellBorderStyle = SingleHorizontal`, `GridColor` Border.
- `EnableHeadersVisualStyles = false`. Headers are 36 high, Surface, BodyBold Text, and can't be resized. Rows are 32 high.
- Selected rows use `SelectionBackColor` Selection and `SelectionForeColor` Text.
- `AutoSizeColumnsMode = Fill` with `FillWeight`s. Money columns are right-aligned (`DataGridViewContentAlignment.MiddleRight`). Dates use `Theme.DateTimeText`.
- Per-row buttons ([Review], US05-S3) are a `DataGridViewButtonColumn`. Space activates them from the keyboard. A row that has no button shows a plain grey text cell ("Reviewed").
- Grids select their first row on load when a flow says so (Admin Pending brands, My Orders), so the detail is never blank.

**TabControl:** the stock control, not owner-drawn. `Padding = new Point(16, 6)`. Load a tab's data on `SelectedIndexChanged` (SRS Section 8).

**TextBox:** set `PlaceholderText` where the flows give one ("Search products or brands", "TP-000123"). A placeholder never replaces a label, except the catalog search box, whose placeholder is its label and whose AccessibleName is "Search products or brands". Passwords use `UseSystemPasswordChar = true`.

**ErrorProvider is not used for fields.** Its message hides in a tooltip, and NFR-06 wants the text visible beside the field. The cart's row error icon (`DataGridViewRow.ErrorText`) is the one exception, and it always comes with the red line under the grid (US04-S3).

**ToolTip is never the only explanation.** WinForms shows no tooltip on a disabled control, and keyboard users never see one.

---

## 9. Shared custom controls

### 9.1 ProductCard (UserControl)

- **Size:** 264 × 400, Surface, a 1 px Border edge, padding 16, `Cursor = Hand`.
- **Contents, top to bottom:**
  - the image, 232 × 174 (4:3, Zoom);
  - the name in BodyBold, at most 2 lines, `AutoEllipsis`;
  - the price `Theme.Money` in Heading;
  - the brand name;
  - the badge;
  - the Origin tag text;
  - `Theme.Rating(...)`, either "4.5 ★ (12 buyers)" or "No reviews yet" in TextMuted;
  - "Out of stock" in SmallBold TextMuted when the stock is 0 (FR-11).
- **Selection and focus:** on hover or keyboard focus the edge becomes a 2 px Primary edge. `TabStop = true`. Enter and Space open the product, and so does a click anywhere: every child control's `Click` forwards to the card's.
- **AccessibleRole** `PushButton`, AccessibleName "Inabel Throw, ₱1,250.00, Habi Co., Verified Filipino-Owned, PH-Made, 4.5 stars from 12 buyers".
- **In grids:** cards sit in a `FlowLayoutPanel` with `AutoScroll`, BackColor Page and 16 px gaps (each card's margin is 8; the panel itself has no padding). At the demo's maximized size at 125% that is **4 per row**, and 3 at the 1280 minimum width. The card was 280 wide until change 3 measured that WinForms scales widths about 1.29× at 125%, not 1.25×, which left room for only 3. All cards are the same size *(Similarity)*.

### 9.2 Catalog layout (BuyerMainForm, US03-S1)

- **Filter panel** on the left: 260 wide, Surface, padding 16. It holds the "Category", "Brand from", "Origin" and "Price" groups (labels in BodyBold, 16 apart) and [Clear filters].
- **Above the grid:** `txtSearch`, 480 wide, focused on load, then the result count ("24 products", or "1 product") in TextMuted, then "Sort by" and `cboSort`, 200 wide (FR-15). The count has a minimum width, so the sort box stays still while the count changes. [Clear filters] leaves the sort alone.
- **Filters refresh with no debounce, spinner or Apply button** (NFR-03, US03-P1):
  - Every filter event calls one `ApplyFilters()`. It runs one query, then shows cached cards in the picked sort: `SuspendLayout`, `Controls.Clear()` without disposing, `Controls.AddRange(cards)`, `ResumeLayout`. When only the order changed, it moves the same cards with `SetChildIndex` instead, which takes about a third of the time. Either way each card's `TabIndex` is set to its place, so Tab follows the order on screen.
  - Create each ProductCard once, keep it in a `Dictionary<int, ProductCard>`, and load each image once as a 232 × 174 thumbnail. Building 100 cards and decoding 100 images on every keystroke would break the 1 second limit.
  - Focus stays in the control being used. A refresh never moves focus. Scroll goes back to the top only when the results or their order change.
  - **Budget:** under 400 ms per refresh, measured with a `Stopwatch` in a Debug build and 100 products. The hard limit is 1 second *(Doherty: below about 400 ms the app feels like it's keeping up; above it, users wait and lose their thread)*.

### 9.3 Product code and origin card (ProductDetailForm, US06-S1)

- Under the product image come the Product code in CodeLarge, then the [Show origin card] link.
- The link shows the card in Mono, in its own full-width row so its six lines never wrap, and then reads [Hide origin card].

### 9.4 StarRating (UserControl)

- **Size:** 5 stars at 32 × 32 with 4 px gaps, 176 × 32 in all. The read-only display variant uses 16 × 16 stars.
- **Value** `int?`, null meaning unrated. It starts null (US-05). A `ValueChanged` event drives `ValidateReview()`.
- **Drawing:** a star polygon with anti-aliasing. Filled stars are Star. Empty ones have a 1.5 px ControlEdge outline. On hover the stars fill up to the pointer as a preview.
- **Keyboard:** `TabStop = true`. Right or Up adds 1, Left or Down subtracts 1, Home sets 1 and End sets 5, the digits 1–5 set that value, and 0, Delete or Backspace clear it. Focus shows as a 2 px Primary rounded rectangle around the control.
- **Accessibility:** AccessibleRole `Slider`, AccessibleName from its label ("Product rating", "Delivery rating"). AccessibleDescription is "3 of 5 stars" or "Not rated" and updates with the value.

### 9.5 Images

- Load an image without locking the file: `using var src = Image.FromFile(path); return new Bitmap(src);`.
- A missing file shows "Image file not found", centered in TextMuted inside the slot (US02-S2). The rest of the form still works.

| Image | Size |
| --- | --- |
| Card image | 232 × 174 |
| Product page image | 360 × 270 |
| Brand logo | 96 × 96 on BrandStoryForm and the Brand tab |
| Proof and owner-ID previews | 240 × 180 each, side by side |
| Full-size image dialog | Zoom inside 900 × 700 |

- The owner-ID field always carries the fixed label "Demo only — upload a sample image, never a real ID" in BodyBold Text, next to the field (SRS Section 8).
- After saving, the owner-ID image is never shown to the Seller again (NFR-05, US01-S2).

---

## 10. Text and number formats

| What | Format | Example |
| --- | --- | --- |
| Money | `"₱" + amount.ToString("#,##0.00", CultureInfo.InvariantCulture)` | ₱1,250.00 |
| Money below zero | The minus sign (U+2212) before the peso sign | −₱25.00 |
| Unknown amount | An em dash | Shipping — |
| Date and time | `yyyy-MM-dd HH:mm`, 24-hour | 2026-12-03 14:05 |
| Date | `yyyy-MM-dd` | 2026-12-03 |
| Product rating | One decimal, the ★, then the buyer count | 4.5 ★ (12 buyers) · 5.0 ★ (1 buyer) · No reviews yet |
| Counts | A number and a noun, singular for 1 | 24 products · 1 product · 12 in stock |
| Margin % | One decimal, rounded half away from zero, with the minus sign (U+2212) below zero. An em dash while unknown | 18.4% · −25.0% · — |
| Product code | As stored | TP-000123 |
| Region | "Name (Code)" in lists, the code alone on the origin card | Cordillera Administrative Region (CAR) |
| Order number | "#" and the OrderId | Order #1042 |

**Copy rules**

- Copy every SRS and flow message exactly, including its final period: hints, errors, statuses, notes (`openspec/config.yaml` spec rule).
- A field error says what to do, starts with a verb and ends with a period: "Enter the brand name.", "Pick a province.", "Choose a proof image." Never write "Error:", "Invalid" or "Failed to".
- A failure status line or dialog says what happened, what was kept and what to do: "Couldn't place your order. Nothing was saved. Try again."
- Use "you" and "your", and plain words. Name items by name ("Only 3 left of Piña Barong.").
- Every window has a title: dialogs use the flow's title ("Your cart", "Checkout", "Origin card"). ProductDetailForm and BrandStoryForm use the product or brand name, and the main forms use the AppName text.

**Input tolerance** *(Postel: accept the forms people naturally type, then normalize)*:

- Money text boxes (MarginCalculator) accept "1250", "1,250", "₱1,250.00" and surrounding spaces. Strip "₱", commas and spaces before `decimal.TryParse`.
- Trim every text field before checking and saving.
- Product codes are trimmed and matched case-insensitively (US06-P2). No other rewriting is done (ADR-0006).
- The province is always picked, never typed. Values the app can derive are shown, not asked for: the region from the province, the "Made in" field from the Origin tag *(Tesler: the app takes on that work so the user can't get it wrong)*.

---

## 11. Feedback: errors, disabled actions, outcomes, dialogs

### 11.1 Field errors (NFR-06)

- **Where:** the field's own error label, in the third column, right beside the field (Section 7.2). Red (Error), Body font, `MaximumSize` width 280 so it wraps. `TabStop = false`.
- **When:**
  - every required field, number range and email format is checked when the user clicks the primary button;
  - email is also checked on `txtEmail.Leave` (SRS Section 8);
  - a field's error clears as soon as its value changes;
  - only the review hint and the MarginCalculator check on every keystroke, because the SRS asks them to be live.
- **What happens:**
  - nothing is saved;
  - everything entered is kept;
  - focus moves to the first field with an error;
  - `Theme.ShowFieldError` also sets that field's `AccessibleDescription` to the message, so a screen reader reads it on focus.
- **Never in a message box.** Message boxes are for outcomes only (flows README).
- The review hint (`lblHint`) is a live check, not an error label. It is Error red while failing and Success green "Ready to post." when passing (US05-S5, S6). It is announced on change with `AccessibilityObject.RaiseAutomationNotification(AutomationNotificationKind.Other, AutomationNotificationProcessing.MostRecent, text)`.

### 11.2 Disabled actions show their reason

- **Disable or hide:**
  - disable an action the user can make available, and say how next to it;
  - hide one that never applies in this state: the [Review] button before an order is Completed (US-05 criterion 1);
  - an action that doesn't exist for a role isn't drawn at all: no Edit or Delete on reviews (FR-26).
- **The reason sits right beside the disabled control,** 8 px away, in TextMuted Body, and it is visible without hovering. It turns Error red only when the reason is a blocked item the user must fix (the cart's Checkout note). Set it with `Theme.ShowDisabledReason`, which also copies it into the control's AccessibleDescription.

| Disabled control | Reason text | Source |
| --- | --- | --- |
| [Add Product], Pending or no brand | Waiting for verification | US01-S4 |
| [Add Product], Rejected | Brand rejected — see the Brand tab | US01-S4 |
| [Add Product], Suspended | Brand suspended by admin — see the Brand tab | US01-S4 |
| Verified fields while Suspended (read-only) | Locked while your brand is suspended | US01-S2 |
| [Add to cart], cart holds all the stock | All 12 are already in your cart | US03-S3 |
| [Add to cart], stock 0 | The stock line reads "Out of stock" | US03-S3 |
| [Checkout], blocked lines (red) | Remove unavailable items to check out: Inabel Throw, Abaca Tote. / Lower the quantity of: Piña Barong (only 3 left). | US04-S4 |
| [Place Order], no province | Pick a delivery province first. | US04-S5 |
| ReviewForm [Submit] | `lblHint` shows the first failing check | US05-S5 |
| [Reply], already replied | Already replied | US05-X2 |
| [Cancel order] / [Confirm received] | One note line under the order buttons for the selected order. Placed "You can cancel until the brand packs it." · Packed, Shipped "Confirm received once it's Delivered." · Delivered "Got everything? Confirm to complete the order and review it." Completed and Cancelled hide both buttons and the note. | US05-S2 |
| Seller's next-status button at Delivered, Completed, Cancelled | "Next status", disabled, with Delivered "Waiting for the buyer to confirm receipt." · Completed "Order completed." · Cancelled "Order cancelled." beside it | FR-22 |
| "Suspend the product", product Admin-suspended | Already suspended by admin | FR-29 |
| "Suspend the brand", brand not Approved | Only an Approved brand can be suspended | FR-29 |

Texts marked *proposed* are defaults. The change that builds the screen fixes the final wording in its spec.

### 11.3 Outcomes: status line or dialog

- **Success that needs no decision → the status line,** in Success green: "Habi Co. approved.", "Added 2 × Inabel Throw to your cart.", "Review posted. It's on the product page now."
  - On ProductDetailForm the line sits directly under [Add to cart], where the eye already is.
  - It stays until the next action or tab change, never on a timer.
- **Failure that leaves the user on the same screen → the status line, in Error red,** with entries kept: "Couldn't refresh the catalog. Try again." (above the grid) or "Couldn't add to your cart. Try again."
- **A dialog only when the user must decide, or the outcome moves them somewhere else:** the re-verification confirmation, the simulated payment, "Orders placed", "Your order wasn't placed", save failures that end a form, and "This brand is no longer Pending."
- **The Checkout ending is designed, not a bare MessageBox.** "Orders placed" lists every order with its brand, Order total and Payment status, then the Checkout total, then one next step: [View my orders] (US04-O2). *(Peak-End: people judge a purchase by its last moment, so the confirmation is worth the extra lines.)*

### 11.4 Dialogs

- **Use `TaskDialog`** (System.Windows.Forms, .NET 5 and later) for every confirmation and outcome dialog.
  - It is stock, takes custom button text and a default button, and closes on Esc when `AllowCancel = true`.
  - Add custom buttons in **[Cancel] [Primary]** order (Section 7.3). Treat any result other than the primary button as Cancel, which covers Esc and the close box.
  - Use `TaskDialogIcon.Error` only for failures. Outcome and confirmation dialogs have no icon and therefore no system sound (NFR-09).
- **The default button** is the primary, except where the action takes something away. There **the safe button is the default**: on re-verification (US01-O1) [Cancel] is the default, so a stray Enter can't take a live brand off the catalog. On "Discard this review?" [Keep writing] is the default. On the Reports tab's "Suspend <product name>?" ([Cancel] [Suspend product]) and "Suspend <brand name>?" ([Cancel] [Suspend brand]), [Cancel] is the default (FR-29).
- **Two small dialogs exist because a TaskDialog can't show them:**
  - `OriginCardDialog(cardText)`, a Designer form (change 4): the title "Origin card", the 6 lines in Mono, then the note "This is the status today.", then [Close] (US06-O1);
  - `Dialogs.ShowImage(owner, path, caption)`, built in code in `Forms/Dialogs.cs`: the image, Zoom-scaled, then [Close] (US02-O1).
- **Busy feedback:** an action that can take more than about 300 ms (login's PBKDF2 hash, Place Order's transaction) disables its button and sets `UseWaitCursor = true` until it returns. This also stops a double click from placing an order twice (US04-P3).

---

## 12. Keyboard and accessibility

**AcceptButton and CancelButton.** Every dialog-like form sets both:

| Form | AcceptButton (Enter) | CancelButton (Esc) |
| --- | --- | --- |
| LoginForm | [Log in]. Enter in `txtCode` runs [Check] instead: `txtCode.PreviewKeyDown` marks Enter an input key and `KeyDown` runs the check, as `txtPassword` does for [Log in] (US06-S2) | — (closing exits the app) |
| SignUpForm | [Sign up] | [Cancel] |
| ProductDetailForm | [Add to cart] | [Close] |
| BrandStoryForm | — | [Close] |
| CartForm | [Checkout] | [Continue shopping] |
| CheckoutForm | [Place Order] | [Back to cart] |
| MyOrdersForm | — (actions depend on the row) | [Close] |
| ReviewForm | [Submit] | [Cancel] |
| ReportDialog | [Send report] | [Cancel] |
| BrandProfileForm | [Submit for verification] / [Save changes] | [Cancel] |
| ProductEditForm | [Save product] | [Cancel] |
| Main forms | — | — |

- A disabled AcceptButton does nothing on Enter, which is what ReviewForm and CheckoutForm need.
- Multi-line TextBoxes set `AcceptsReturn = true`, so Enter types a new line there instead of submitting.

**Tab order**

- `TabIndex` follows reading order: header, then content top to bottom and left to right, then the footer.
- Labels, help text and error labels are not tab stops. A scrolling area with no tab stops scrolls with PageUp and PageDown instead: the product page, and the report details on the Reports tab.
- Set `ActiveControl` to the first field (LoginForm: email; BuyerMainForm: search; CheckoutForm: street address).
- Check the order with the Designer's View → Tab Order before each screenshot review.

**AccessibleName**

- Set it on every input, using its label text: "Brand name", "Delivery province".
- Also set it on every PictureBox ("Proof image", "Owner-ID image"), on ProductCard and on StarRating.
- Set the label's `TabIndex` to the field's minus one too, so the inferred name matches if one is ever missed.
- Header buttons whose text carries a count get a full name: "Cart, 2 items".

**Focus is always visible:**

- stock controls draw their own focus cue;
- the primary button gets its 2 px inner border;
- ProductCard and StarRating draw a 2 px Primary edge.

---

## 13. NFR-08: at most 3 clicks, consistent layout

- **Every screen is at most 3 clicks from its role's main form.** Count clicks as the flows README does: typing, picking from a list and the final Submit or Place Order don't count. The combined budget table is in `docs/flows/README.md`. A change that adds a screen adds its row there.
- **Main forms open where the work is:** Brand tab for the Seller, Pending brands for the Admin, the catalog with search focused for the Buyer.
- **The header, footer, colors and fonts are the same on every form,** because they come from `Theme` (Sections 3, 7). [Log out] is in the same top-right spot on all three main forms.
- **Modal depth is 3 at most** (Buyer: BuyerMainForm → CartForm → CheckoutForm → payment dialog). Closing a modal returns to its parent with that parent's state kept (filters, scroll, selection), and the parent refreshes what may have changed: the cart count, the Brand tab, the order row.

---

## 14. NFR-09: a calm storefront

- No autoplay media, sound, animation, marquee, blinking, carousel or timer that changes the screen. Nothing moves unless the user acts.
- No pop-up on launch, login or browsing. No promos, banners, "Sale", countdowns or strike-through prices (vouchers and flash sales are out of scope, SRS Section 10).
- Stock is stated as a fact ("12 in stock", "Out of stock"), never as pressure ("Only 2 left — hurry!"). "Only 3 left" appears only as the cart's reason for a refused quantity.
- At most one saturated color per region beside the status colors. Cards are white on a light grey page, with the badge as the only green.
- Out of stock products stay visible in the catalog (FR-11). Unlisted products never appear (US03-P1).

---

## 15. Form-by-form notes

These are the extra points per form. Everything above still applies. Button and note texts that neither the SRS nor a flow gives are proposed defaults, and the change that builds the form fixes them in its spec: [Save product] and "Mark as Packed".

| Form | Primary | Notes |
| --- | --- | --- |
| LoginForm | [Log in] | Two GroupBoxes, stacked and full width, sharing one label column: "Log in" (email, password, [Log in], [Sign up] link) above "Check a product code" (US06-S2). Side by side doesn't fit 800 px with two 280-px error columns. The empty-code error sits beside `txtCode`. Logging out returns here with the fields cleared |
| SignUpForm | [Sign up] | Buyer and Seller radio buttons. `rdoSeller` shows the seller note under them. Email checked on Leave |
| BuyerMainForm | none (filters act live) | Section 9.2. [Clear filters] becomes the primary only in the empty state |
| ProductDetailForm | [Add to cart] | Image, Product code and [Show origin card] on the left, facts on the right, reviews under them, newest first. "Earlier review" in Small TextMuted. Seller replies are indented 24 under their review, labeled "Reply from <brand name>". [Report…] is a secondary button in the footer, left of [Close]. It opens ReportDialog (FR-28), and "Report sent. The admin will check it." then shows under [Add to cart] |
| BrandStoryForm | none | Logo 96, name, badge, "Based in <province>, <region name (code)>", story wrapped at 640, card grid |
| CartForm | [Checkout] | Grid grouped by brand. Unavailable rows have UnavailableRow fill and "Unavailable" in the Quantity cell. "Shipping: calculated at checkout" under the totals |
| CheckoutForm | [Place Order] | "Deliver to" and "Payment" groups. One bordered block per Order ("Order 1 of 2 — Habi Co."). The Checkout total in Heading, pinned above the footer so it is always in view beside [Place Order]. Amounts show "—" until a province is picked |
| MyOrdersForm | none | Orders grid, detail with status history (oldest first), items grid with the per-row [Review]. A [Close] button in the footer |
| ReviewForm | [Submit] | Two StarRatings with help text, `txtReview` full width with its live count "23 characters (40 minimum)", `lblHint`, the permanence note in Small TextMuted |
| SellerMainForm | one per tab | Brand tab: the status pill and summary, primary [Set up my brand] or [Edit and resubmit] by state (US-01). Products: [Add Product]. Orders: the next-status button, named for the next status ("Mark as Packed"). Reviews: [Reply]. Dashboard: no primary button, because the tab has no action. Product rows show "Hidden", "Not in catalog" (TextMuted) or "Suspended by admin" (Error) |
| BrandProfileForm | [Submit for verification] / [Save changes] | The Rejected banner under the title: ErrorTint fill, Error text "Rejected: <reason>". The "\*" legend for Verified fields. "Region: <code>" read-only beside the province |
| ProductEditForm | [Save product] | `cboOriginTag` switches between the province field (PH-Made) and the "Made in" country field. The hidden one is removed from the layout, not just disabled. |
| MarginCalculator | none (live) | Inputs (price, product cost, packaging cost) in the three-column grid, then the help line, then the results under the inputs, right-aligned in Heading: "Platform fee (5%)", "Net profit", "Margin". They show "—" until all three amounts are filled in and valid. A negative profit shows "−₱25.00" and "Loss at this price" in Error |
| AdminMainForm | [Approve <brand name>] on Pending brands. [Resolve report] or [Reinstate <brand name>] on Reports | Master-detail (Section 7.1). The reason box sits above [Reject] (secondary) and [Approve …] (primary), in a strip under the brand's details that stays in view while the details scroll. Its error is beside it. Reports: the same layout, with one strip in three states. An Open report shows "Dismiss", "Suspend the product" and "Suspend the brand", the reason box (enabled only for the brand) and [Resolve report]. A resolved report of a Suspended brand shows its outcome, the reason box and [Reinstate …]. Any other resolved report shows its outcome only. There is no Summary tab: FR-35 was dropped |

---

## 16. Review checklist (loop step 5)

For each new form, take screenshots at 125% in these states: **default**, **every field error shown**, **each disabled-with-reason state**, **empty**, and **each Brand or Order status the form can show**. Check each item and note the step ID that failed.

**Layout and consistency**
- [ ] Main forms: blue 56 px header, app name on the left, [Log out] at the top-right corner. The Buyer header has [Cart (n)] and [My Orders].
- [ ] Exactly one filled-blue button is visible, at the far right of the footer (or in the empty state). Cancel sits left of it.
- [ ] Inputs line up in the label, field and error columns. Groups are GroupBoxes, 24 apart, with 8 between rows.
- [ ] No text is clipped, overlapped or cut by an ellipsis, except card names at 2 lines.
- [ ] No window is taller than the screen at 125%. Dialogs are centered on their parent.
- [ ] All text is Segoe UI, with body text at 10 pt. Body text that looks as small as the help text means `ApplicationDefaultFont` is missing from the .csproj. No text is smaller than 9 pt.

**Errors and states**
- [ ] Each field error is red text right beside its field, worded as in the flow, with the entries kept. No message box appears for a field error.
- [ ] Every disabled button has its reason visible beside it, without hovering.
- [ ] Each Brand status shows as its pill, with its word. The badge reads "✔ Verified Filipino-Owned" in green.
- [ ] Red appears only for errors, Rejected, Suspended, blocked items and a loss in the margin calculator. Amber only for Pending. Green only for the badge, "Ready to post." and success lines.
- [ ] Empty lists show the flow's empty-state text, and at most one button.
- [ ] Success shows in the status line, not a dialog. Dialogs appear only for decisions and outcomes that move the user.

**Content**
- [ ] Money reads "₱1,250.00", dates "yyyy-MM-dd HH:mm", ratings "4.5 ★ (12 buyers)" or "No reviews yet".
- [ ] Screen words match `GLOSSARY.md` and the SRS text exactly (for example "Checkout total", not "Grand total"; "Shipping fee", not "Delivery fee").
- [ ] Buttons say what they do. None reads "OK" or "Yes" on its own.
- [ ] The Product code shows in large monospace under the product image.

**Calm and fast**
- [ ] Nothing moves, blinks or pops up on its own. There are no promos or urgency wording.
- [ ] Catalog: the grid and count update on every keystroke and tick, with no Apply button, in under 1 second with 100 products (watch the Debug `Stopwatch` output).
- [ ] The screen is reachable within the click budget in `docs/flows/README.md`.

**Keyboard** (check live, not from a screenshot)
- [ ] Tab follows reading order and starts in the right field. Focus is visible on every control, including the primary button, cards and stars.
- [ ] Enter triggers the primary, and Esc triggers Cancel or Close. In the re-verification dialog, Enter means Cancel.
- [ ] Star ratings change with the arrow keys and the digits 1–5, and clear with 0.

**Code checks** (run with the loop step 6 code review)
- [ ] `grep -nE "Color\.(FromArgb|[A-Z][a-z]+)|ColorTranslator|new Font\(" TatakPinoy/Forms --include=*.cs` finds hits only in `Theme.cs`, `BadgeLabel.cs`, `StarRating.cs` and `*.Designer.cs` defaults.
- [ ] No `ErrorProvider` in any form, and no `MessageBox.Show` that reports a field error.
- [ ] Every dialog-like form sets `AcceptButton` and `CancelButton` as in Section 12.
