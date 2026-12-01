# shopping-cart Specification

## Purpose

Holds what a Buyer means to buy before Checkout: adding a product from its page with the stock cap, the header's cart count, and the cart window where quantities change, lines are removed and totals update live, with Unlisted and over-stock lines named (FR-17, SRS Section 5 "Product visibility", US-04 criterion 3).

## Requirements

### Requirement: The product page adds to the cart within the stock left
The product page SHALL show a quantity box and [Add to cart]. The quantity SHALL run from 1 up to the product's stock minus what this Buyer already has in the cart, starting at 1 (FR-17).

#### Scenario: Add to cart (US03-S3→P2→X1)
- **GIVEN** a product with 12 in stock and none of it in the Buyer's cart
- **WHEN** the Buyer sets the quantity to 2 and clicks [Add to cart]
- **THEN** the line under the button says "Added 2 × <name> to your cart." in green, the header's cart count rises by 2, and the product page stays open

#### Scenario: Quantity capped by what is already in the cart
- **GIVEN** a product with 12 in stock and 10 of it already in the Buyer's cart
- **WHEN** the Buyer opens its product page
- **THEN** the quantity box allows at most 2

#### Scenario: Adding again raises the same cart line
- **GIVEN** the Buyer's cart holds 2 of a product
- **WHEN** they add 3 more from its product page
- **THEN** the cart holds one line for that product with quantity 5

### Requirement: Add to cart is disabled when nothing can be added
When the Buyer's cart already holds all the stock, [Add to cart] and the quantity box SHALL be disabled with "All <stock> are already in your cart" beside the button. When the stock is 0, they SHALL be disabled and the stock line SHALL read "Out of stock" (FR-11).

#### Scenario: Cart holds all the stock
- **GIVEN** a product with 12 in stock and 12 of it in the Buyer's cart
- **WHEN** the Buyer opens its product page
- **THEN** [Add to cart] is disabled with "All 12 are already in your cart" beside it

#### Scenario: Out of stock
- **GIVEN** a listed product with stock 0
- **WHEN** the Buyer opens its product page
- **THEN** the quantity box and [Add to cart] are disabled and the stock line reads "Out of stock"

### Requirement: The cart never holds more than the stock
Adding to the cart SHALL never make a line's quantity exceed the product's stock at the moment of adding, even if the stock fell after the page opened. The confirmation SHALL state the number actually added, and the page SHALL then show the current stock and limits.

#### Scenario: Stock fell while the page was open
- **GIVEN** the Buyer opened a product page when 12 were in stock and the cart held none
- **AND** the stock has since fallen to 2
- **WHEN** they add 3
- **THEN** the cart line holds 2, the line says "Added 2 × <name> to your cart.", and [Add to cart] is now disabled with "All 2 are already in your cart"

### Requirement: Only listed products can be added
Adding SHALL succeed only while the product is listed (Section 5). If it left the catalog after the page opened, nothing SHALL be added, a dialog SHALL say "This product is no longer in the catalog.", and the product page SHALL close and the catalog refresh.

#### Scenario: Product hidden while the page was open
- **GIVEN** the Buyer is on a product page
- **AND** its Seller hides the product
- **WHEN** the Buyer clicks [Add to cart]
- **THEN** "This product is no longer in the catalog." shows, nothing is added, and after closing it the product page closes and the product is gone from the catalog

### Requirement: A failed add says so and adds nothing
If the database can't be reached when adding, the line under [Add to cart] SHALL say "Couldn't add to your cart. Try again." in red, and nothing SHALL be added.

#### Scenario: Database unavailable on add
- **GIVEN** the database can't be reached
- **WHEN** the Buyer clicks [Add to cart]
- **THEN** "Couldn't add to your cart. Try again." shows in red and the cart is unchanged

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

### Requirement: The cart opens in one click and lists lines by brand
[Cart (n)] SHALL open the cart window, titled "Your cart", with 1 click (NFR-08). It SHALL list the Buyer's own lines only, grouped by brand. Brands SHALL appear in the order their first line was added, and lines within a brand in the order added. The columns SHALL be Product · Brand · Unit price · Quantity · Line total, with the product's current price as the unit price.

#### Scenario: Lines grouped by brand
- **GIVEN** the Buyer added a Habi Co. product, then a Luntian product, then another Habi Co. product
- **WHEN** they click [Cart (3)]
- **THEN** both Habi Co. lines show first and the Luntian line after them, each with its unit price, quantity and line total

#### Scenario: Another Buyer's cart stays private
- **GIVEN** two Buyers each have items in their carts
- **WHEN** one of them opens the cart
- **THEN** only their own lines show

### Requirement: The cart shows the items total and defers shipping
Under the lines the cart SHALL show "Items: <total>", the sum of the line totals of every line that isn't Unavailable, and "Shipping: calculated at checkout" (Section 5).

#### Scenario: Totals
- **GIVEN** a cart with 2 × ₱1,200.00 and 1 × ₱80.00
- **WHEN** the Buyer opens it
- **THEN** it shows "Items: ₱2,480.00" and "Shipping: calculated at checkout"

### Requirement: Quantity edits are checked and saved at once
A Quantity cell SHALL accept a whole number from 1 to the product's current stock. A valid edit SHALL be saved at once, and the line total, the items total and the header count SHALL update live (FR-17).

#### Scenario: Valid edit
- **GIVEN** a cart line of 1 × ₱1,200.00 for a product with 5 in stock
- **WHEN** the Buyer changes its quantity to 2
- **THEN** its line total shows ₱2,400.00, the items total rises by ₱1,200.00, the header count rises by 1, and reopening the cart shows 2

### Requirement: A quantity above stock is refused with the stock left
A quantity above the product's stock SHALL be refused. The cell SHALL return to its previous value, the row SHALL show its error mark, and a red line under the grid SHALL say "Only <stock> left of <name>.". Nothing SHALL be saved. The check SHALL use the stock in the database at the moment of saving.

#### Scenario: Quantity above stock (US-04 criterion 3)
- **GIVEN** a cart line for a product with 3 in stock
- **WHEN** the Buyer types 5 in its quantity
- **THEN** the cell goes back to its previous value and "Only 3 left of <name>." shows

#### Scenario: Stock fell while the cart was open
- **GIVEN** the cart opened when the product had 5 in stock
- **AND** its stock has since fallen to 2
- **WHEN** the Buyer changes the quantity to 4
- **THEN** the change is refused with "Only 2 left of <name>." and the cart shows the current stock

### Requirement: A quantity below 1 is refused
A quantity of 0, a blank cell or text that isn't a whole number SHALL be refused, with the cell back at its previous value and "Quantity must be at least 1. Use Remove to take it out." under the grid. Nothing SHALL be saved.

#### Scenario: Zero
- **WHEN** the Buyer types 0 in a quantity
- **THEN** the cell goes back and "Quantity must be at least 1. Use Remove to take it out." shows

#### Scenario: Not a number
- **WHEN** the Buyer types "two" in a quantity
- **THEN** the cell goes back and "Quantity must be at least 1. Use Remove to take it out." shows

### Requirement: Remove takes a line out of the cart
[Remove] SHALL delete the selected line at once, with no confirmation. The totals and header count SHALL update. Removing the last line SHALL show the empty cart.

#### Scenario: Remove a line
- **GIVEN** a cart with two lines
- **WHEN** the Buyer selects one and clicks [Remove]
- **THEN** that line is gone, the items total drops by its line total, and the header count drops by its quantity

#### Scenario: Last line removed
- **GIVEN** a cart with one line
- **WHEN** the Buyer removes it
- **THEN** the cart shows "Your cart is empty." with [Browse products]

### Requirement: An empty cart offers to browse
An empty cart SHALL show "Your cart is empty." and a primary [Browse products] button that closes the cart and returns to the catalog as it was.

#### Scenario: Empty cart (US04-D1→S1)
- **GIVEN** the Buyer's cart is empty
- **WHEN** they open it
- **THEN** "Your cart is empty." shows with [Browse products]

### Requirement: Unlisted products show as Unavailable in the cart
A line whose product is no longer listed (Hidden, Admin-suspended, or its brand isn't Approved) SHALL stay in the cart, greyed, with "Unavailable" in its Quantity cell and "—" as its line total. Its quantity SHALL NOT be editable, it SHALL be left out of the items total, and [Remove] SHALL still work on it (Section 5 "Product visibility").

#### Scenario: Brand suspended after the item was added
- **GIVEN** the Buyer's cart holds an item whose brand has since been Suspended
- **WHEN** they open the cart
- **THEN** that line shows "Unavailable", its quantity can't be edited, and it isn't counted in "Items:"

#### Scenario: Product hidden after it was added
- **GIVEN** the Buyer's cart holds an item its Seller has since hidden
- **WHEN** they open the cart
- **THEN** that line shows "Unavailable"

### Requirement: Lines over the stock left are marked
A listed line whose quantity is now above the product's stock SHALL show "Only <stock> left" in red beside its quantity, or "Out of stock" in red when the stock is 0. Its quantity SHALL stay editable.

#### Scenario: Stock dropped below the cart quantity
- **GIVEN** the cart holds 5 of a product whose stock has since fallen to 3
- **WHEN** the Buyer opens the cart
- **THEN** that line shows "Only 3 left" in red, and lowering its quantity to 3 clears the mark

#### Scenario: Product sold out
- **GIVEN** the cart holds 1 of a product whose stock has since fallen to 0
- **WHEN** the Buyer opens the cart
- **THEN** that line shows "Out of stock" in red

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

### Requirement: A failed cart load or change says so
If the cart can't be read, the cart window SHALL say "Couldn't load your cart. Try again." in red. If a quantity change or removal can't be saved, it SHALL say "Couldn't update your cart. Try again." in red, and the cart SHALL show what is stored.

#### Scenario: Database unavailable on remove
- **GIVEN** the cart is open and the database becomes unreachable
- **WHEN** the Buyer clicks [Remove]
- **THEN** "Couldn't update your cart. Try again." shows in red and the line is still listed

### Requirement: Closing the cart returns to the catalog as it was
[Continue shopping], Esc and the close box SHALL close the cart. The catalog SHALL keep its filters, results and scroll position, and the header count SHALL show the cart's current total.

#### Scenario: Continue shopping
- **GIVEN** the Buyer filtered the catalog, then opened the cart and changed a quantity
- **WHEN** they click [Continue shopping]
- **THEN** the catalog shows the same filters and scroll position, and the header count matches the cart

### Requirement: Stock wording stays calm
Outside the cart's refusal and over-stock marks, no screen SHALL show "Only N left" or other urgency wording. Stock SHALL be stated as a fact (NFR-09).

#### Scenario: Product page stock line
- **GIVEN** a product with 2 in stock
- **WHEN** the Buyer opens its product page
- **THEN** the stock line reads "2 in stock", and no "Only 2 left" appears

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
