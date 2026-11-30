# user-accounts Specification

## Purpose

Lets people create a Buyer or Seller account, log in to the main form for their role and log out again, with passwords kept only as salted hashes (FR-01 to FR-04).

## Requirements

### Requirement: Anyone can sign up as a Buyer or Seller
The sign-up form SHALL create an account from a full name, an email, a password typed twice, a phone number and a role. Buyer SHALL be selected by default. Only Buyer and Seller SHALL be offered, so an Admin account can't be signed up. The only Admin account is the seeded one (SRS Section 3).

#### Scenario: Buyer signs up
- **WHEN** someone enters "Ana Cruz", "ana.cruz@example.com", the password "Demo123!" twice and "0917 123 4567", keeps Buyer selected and clicks [Sign up]
- **THEN** a Buyer account exists for "ana.cruz@example.com" with the phone stored as "09171234567"

#### Scenario: Seller signs up
- **WHEN** someone signs up with the same kind of details and Seller selected
- **THEN** a Seller account exists with no Brand yet

#### Scenario: No Admin option
- **WHEN** the sign-up form opens
- **THEN** it offers only Buyer and Seller

### Requirement: The Seller note explains verification
When Seller is selected, the sign-up form SHALL show the note "After you sign up, log in and set up your brand. Buyers see your products only after the admin verifies it. One account runs one brand." When Buyer is selected, it SHALL hide that note.

#### Scenario: Seller selected
- **WHEN** someone selects Seller on the sign-up form
- **THEN** the Seller note shows under the role choice

#### Scenario: Back to Buyer
- **WHEN** they select Buyer again
- **THEN** the Seller note is hidden

### Requirement: Sign-up fields are checked before saving
Sign-up SHALL trim every field except the passwords and check them when [Sign up] is clicked. A non-blank email SHALL also be checked when the user leaves the email field; a blank one is reported only by [Sign up], so passing through the field shows no error before anything is typed. Each failure SHALL show its message beside the field, keep everything typed, move focus to the first failing field and save nothing (NFR-06).

#### Scenario: Each rule has its message
- **WHEN** a field breaks one of these rules on [Sign up]
- **THEN** the matching message shows beside that field:

| Field | Rule | Message |
| --- | --- | --- |
| Full name | not blank | "Enter your full name." |
| Full name | at most 100 characters | "Use at most 100 characters." |
| Email | not blank | "Enter your email." |
| Email | email format, at most 254 characters | "Enter an email like ana@example.com." |
| Email | no other account has it (case ignored) | "An account with this email already exists." |
| Password | at least 8 characters | "Use at least 8 characters." |
| Password | at most 128 characters | "Use at most 128 characters." |
| Confirm password | equals the password | "The passwords don't match." |
| Phone | not blank | "Enter your mobile number." |
| Phone | a Philippine mobile number | "Enter a mobile number like 0917 123 4567." |

#### Scenario: Blank full name
- **WHEN** [Sign up] is clicked with the full name blank and every other field valid
- **THEN** "Enter your full name." shows beside the full name, focus moves there, the other entries are kept and no account is created

#### Scenario: Bad email format on leaving the field
- **WHEN** someone types "ana.cruz@" in the email field and moves to the next field
- **THEN** "Enter an email like ana@example.com." shows beside the email

#### Scenario: Blank email on leaving the field
- **WHEN** someone tabs through the empty email field
- **THEN** no error shows beside the email until [Sign up] is clicked

#### Scenario: Email already used
- **GIVEN** an account exists for "ana.cruz@example.com"
- **WHEN** someone signs up with "Ana.Cruz@Example.com"
- **THEN** "An account with this email already exists." shows beside the email and no account is created

#### Scenario: Email already used, with other errors
- **GIVEN** an account exists for "ana.cruz@example.com"
- **WHEN** someone clicks [Sign up] with that email, a blank full name and a 5-character password
- **THEN** "An account with this email already exists." shows beside the email together with the other fields' messages, not after they are fixed

#### Scenario: Short password
- **WHEN** the password is "Demo12!" (7 characters)
- **THEN** "Use at least 8 characters." shows beside the password

#### Scenario: Passwords differ
- **WHEN** the password is "Demo123!" and the confirmation is "Demo123?"
- **THEN** "The passwords don't match." shows beside the confirmation

#### Scenario: Error clears on change
- **GIVEN** an error shows beside the email
- **WHEN** the user changes the email text
- **THEN** that error clears

### Requirement: Phone numbers are Philippine mobile numbers stored in one form
Sign-up SHALL accept a Philippine mobile number written as "09" plus 9 digits or "+639" plus 9 digits, with spaces or dashes anywhere. It SHALL store the number as "09" plus 9 digits, with no spaces or dashes.

#### Scenario: Local form with spaces
- **WHEN** the phone is "0917 123 4567"
- **THEN** it is stored as "09171234567"

#### Scenario: International form with dashes
- **WHEN** the phone is "+63-917-123-4567"
- **THEN** it is stored as "09171234567"

#### Scenario: Landline refused
- **WHEN** the phone is "(02) 8123 4567"
- **THEN** "Enter a mobile number like 0917 123 4567." shows beside the phone

#### Scenario: Full-width digits refused
- **WHEN** the phone is "09" followed by nine full-width digits, as an IME types them
- **THEN** "Enter a mobile number like 0917 123 4567." shows beside the phone

### Requirement: A database failure during sign-up or login keeps the entries
If the database can't be reached when [Sign up] or [Log in] is clicked, the form SHALL show a red status line and keep every entry, so trying again is one click (ui-guidelines Section 11.3). Sign-up SHALL show "Couldn't create your account. Try again." and create nothing. Login SHALL show "Couldn't log in. Try again." and open no main form.

#### Scenario: Database down at login
- **GIVEN** SQL Server stops after the app started
- **WHEN** someone clicks [Log in] with an email and password
- **THEN** "Couldn't log in. Try again." shows in red, both fields keep their text and the login form stays open

### Requirement: Passwords are stored only as hashes
Sign-up SHALL store the password only as its PBKDF2 hash and salt (FR-03, NFR-04). No table or file SHALL hold the plain password. Account rows SHALL be written with parameterized SQL only.

#### Scenario: No plain password stored
- **WHEN** an account is created with the password "Demo123!"
- **THEN** its stored row holds a 32-byte hash and a 16-byte salt, and the text "Demo123!" appears in no column

### Requirement: After sign-up the user logs in
After a successful sign-up, the sign-up form SHALL close and the login form SHALL show "Account created. Log in to continue." with the new email filled in and focus in the password field. Cancelling sign-up SHALL return to the login form and create nothing.

#### Scenario: Back to login with the email filled in
- **WHEN** a sign-up succeeds for "ana.cruz@example.com"
- **THEN** the login form shows "Account created. Log in to continue.", the email field holds "ana.cruz@example.com" and the password field has focus

#### Scenario: Cancel sign-up
- **WHEN** someone opens sign-up, types some details and clicks [Cancel]
- **THEN** the login form shows again and no account is created

### Requirement: Login opens the main form for the user's role
Login SHALL find the account by email, ignoring case and surrounding spaces, and verify the password against the stored hash (FR-02). On success it SHALL hide the login form and open BuyerMainForm for a Buyer, SellerMainForm for a Seller or AdminMainForm for the Admin. Each main form SHALL show the user's full name in its header.

#### Scenario: Buyer logs in
- **GIVEN** a Buyer account "ana.cruz@example.com" with the password "Demo123!"
- **WHEN** they enter " Ana.Cruz@example.com " and "Demo123!" and click [Log in]
- **THEN** BuyerMainForm opens with "Ana Cruz" in its header

#### Scenario: Seller logs in
- **WHEN** a seeded Seller logs in with the demo password
- **THEN** SellerMainForm opens on the Brand tab

#### Scenario: Admin logs in
- **WHEN** "admin@tatakpinoy.test" logs in with the demo password
- **THEN** AdminMainForm opens on the Pending brands tab

#### Scenario: Enter in the password field logs in
- **WHEN** the user presses Enter in the password field
- **THEN** login runs as if [Log in] were clicked

### Requirement: A failed login says so without telling which part was wrong
A blank email SHALL show "Enter your email." and a blank password "Enter your password." beside their fields. An unknown email or a wrong password SHALL both show "Wrong email or password." beside the password field, clear the password and keep the email. No main form SHALL open.

#### Scenario: Wrong password
- **GIVEN** an account "ana.cruz@example.com" with the password "Demo123!"
- **WHEN** someone logs in with "demo123!"
- **THEN** "Wrong email or password." shows beside the password, the password field is cleared and the email is kept

#### Scenario: Unknown email
- **WHEN** someone logs in with "nobody@example.com"
- **THEN** the same "Wrong email or password." shows

#### Scenario: Blank fields
- **WHEN** [Log in] is clicked with both fields blank
- **THEN** "Enter your email." shows beside the email and "Enter your password." beside the password

### Requirement: Both login failures take equally long
Login SHALL run the password check even when no account has the email, so refusing an unknown email takes about as long as refusing a wrong password. How long login takes SHALL NOT reveal which emails have accounts (NFR-04).

#### Scenario: Unknown email still runs the password check
- **WHEN** someone logs in with "nobody@example.com"
- **THEN** a full password hash is computed before "Wrong email or password." shows, the same as for a wrong password

### Requirement: Every main form can log out
BuyerMainForm, SellerMainForm and AdminMainForm SHALL each have [Log out] at the top-right of their header (FR-04). It SHALL close the main form, discard any unsaved entries and show the login form with its fields and messages cleared.

#### Scenario: Log out from the Seller's main form
- **GIVEN** a Seller is logged in
- **WHEN** they click [Log out]
- **THEN** SellerMainForm closes and the login form shows with an empty email and password

#### Scenario: Log out and log in as another role
- **GIVEN** a Buyer logged out
- **WHEN** the Admin logs in on the same login form
- **THEN** AdminMainForm opens, and nothing of the Buyer's session remains

### Requirement: Closing a main form closes the app
Closing a main form with the window's close box SHALL end the app, the same as closing the login form.

#### Scenario: Close box on a main form
- **GIVEN** the Admin is logged in
- **WHEN** they close AdminMainForm with the close box
- **THEN** the app exits
