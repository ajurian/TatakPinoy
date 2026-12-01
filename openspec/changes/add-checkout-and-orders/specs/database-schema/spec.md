# Spec Delta

## MODIFIED Requirements

### Requirement: Uniqueness rules are enforced by the database
The schema SHALL enforce a unique Users.Email, a unique Brands.SellerUserId (one Brand per Seller), a unique Reviews.OrderItemId (one Review per product per order) and a unique CartItems (BuyerUserId, ProductId) (one cart line per product per Buyer).

#### Scenario: Second brand for one seller
- **GIVEN** a Seller who already has a Brand
- **WHEN** a second Brands row is inserted with the same SellerUserId
- **THEN** the insert fails

#### Scenario: Second review of one order item
- **GIVEN** a Review on an order item
- **WHEN** another Review is inserted for the same OrderItemId
- **THEN** the insert fails

#### Scenario: Duplicate email
- **WHEN** a second Users row is inserted with an existing Email
- **THEN** the insert fails

#### Scenario: Second cart line for one product
- **GIVEN** a Buyer's cart holds a line for a product
- **WHEN** another CartItems row is inserted for the same Buyer and product
- **THEN** the insert fails

#### Scenario: Two Buyers, same product
- **GIVEN** one Buyer's cart holds a line for a product
- **WHEN** a CartItems row is inserted for another Buyer and the same product
- **THEN** the insert succeeds
