# Spec Delta

## ADDED Requirements

### Requirement: The cart's Checkout button opens Checkout
The cart SHALL have [Checkout] as its primary button at the far right of the footer, triggered by Enter when no quantity is being edited. Clicking it SHALL read the cart again and open Checkout only if the fresh cart still has lines and none is blocked; otherwise the cart SHALL show the fresh lines and stay open.

#### Scenario: Checkout from a clean cart (US04-S2→S5)
- **GIVEN** a cart whose lines are all available and within stock
- **WHEN** the Buyer clicks [Checkout]
- **THEN** the "Checkout" window opens

#### Scenario: Cart changed underneath
- **GIVEN** the cart opened with every line fine, and one product has since been hidden by its Seller
- **WHEN** the Buyer clicks [Checkout]
- **THEN** Checkout doesn't open, the line shows "Unavailable", and [Checkout] is disabled with the note naming it

#### Scenario: Enter while editing a quantity
- **GIVEN** the Buyer is typing a quantity
- **WHEN** they press Enter
- **THEN** the quantity is committed and Checkout doesn't open

### Requirement: Checkout is disabled while a line is blocked
While any line is Unavailable, over stock or out of stock, [Checkout] SHALL be disabled and the red note naming those lines SHALL sit directly left of it (Section 5 "Placing an order" step 1, US04-S4). [Checkout] SHALL become enabled as soon as no line is blocked.

#### Scenario: Unavailable item blocks Checkout (US04-D3→S4)
- **GIVEN** the cart holds an item whose brand has since been Suspended
- **WHEN** the Buyer opens the cart
- **THEN** that line shows "Unavailable", [Checkout] is disabled, and the note beside it names the item; after [Remove], [Checkout] is enabled

#### Scenario: Over-stock line blocks Checkout
- **GIVEN** the cart holds 5 of a product with 3 in stock
- **WHEN** the Buyer lowers the quantity to 3
- **THEN** the note disappears and [Checkout] becomes enabled

## MODIFIED Requirements

### Requirement: The Buyer header shows the cart count
The Buyer's main form header SHALL read, from left to right, the Buyer's name · [Cart (n)] · [My Orders] · [Log out], where n is the total quantity of every line in the Buyer's cart. The cart button's accessible name SHALL be "Cart, n items", or "Cart, 1 item" for one. It SHALL update whenever the cart changes, including when Checkout empties the cart (ui-guidelines Section 7.1).

#### Scenario: Count after adding
- **GIVEN** the header reads [Cart (3)]
- **WHEN** the Buyer adds 2 of a product from its page
- **THEN** the header reads [Cart (5)] without closing the product page

#### Scenario: Cart kept across logins
- **GIVEN** a Buyer with 3 items in the cart logs out
- **WHEN** they log in again
- **THEN** the header reads [Cart (3)] and the cart holds the same lines

#### Scenario: One item
- **GIVEN** the Buyer's cart holds 1 item
- **THEN** the cart button's accessible name is "Cart, 1 item"

#### Scenario: Count after Checkout
- **GIVEN** the header reads [Cart (4)]
- **WHEN** the Buyer places the order
- **THEN** the header reads [Cart (0)]

#### Scenario: Header order
- **WHEN** a Buyer logs in
- **THEN** the header shows their name, then [Cart (n)], then [My Orders], then [Log out] at the top-right corner

### Requirement: A red note names the lines that must change
While any line is Unavailable, over stock or out of stock, the cart SHALL show a red note beside [Checkout] naming them, one sentence per kind, in this order: "Remove unavailable items to check out: <names>.", "Remove items that are out of stock: <names>." and "Lower the quantity of: <name> (only <stock> left), …." Names SHALL be joined with ", " in cart order. The note SHALL disappear once no line is blocked.

#### Scenario: Unavailable items named
- **GIVEN** the cart holds "Inabel Throw" and "Abaca Tote", both now Unlisted
- **WHEN** the Buyer opens the cart
- **THEN** the note reads "Remove unavailable items to check out: Inabel Throw, Abaca Tote."

#### Scenario: Over-stock item named
- **GIVEN** the cart holds 5 of "Piña Barong", which has 3 in stock
- **WHEN** the Buyer opens the cart
- **THEN** the note reads "Lower the quantity of: Piña Barong (only 3 left)."

#### Scenario: Note clears after removal
- **GIVEN** the note names one Unavailable item
- **WHEN** the Buyer removes that line
- **THEN** the note disappears
