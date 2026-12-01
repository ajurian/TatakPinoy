# database-schema Specification

## Purpose

Defines the SQL Server database the app runs on: its nine tables and their constraints, the one script that builds the demo database, and the separate database the integration tests use.

## Requirements

### Requirement: One script builds the demo database
One create-and-seed SQL script SHALL build the `TatakPinoy` database from nothing on `localhost`, dropping any existing copy first. Running it again SHALL give the same database (NFR-02).

#### Scenario: Fresh build
- **WHEN** the create-and-seed script is run with `sqlcmd -S localhost -E -C -i` on a server without a `TatakPinoy` database
- **THEN** the `TatakPinoy` database exists with all nine tables and the seed rows

#### Scenario: Rebuild over a used database
- **GIVEN** a `TatakPinoy` database holding extra test rows
- **WHEN** the create-and-seed script is run again
- **THEN** the database holds only the seed rows

### Requirement: The schema holds the nine SRS tables
The schema SHALL create the tables Users, Brands, Products, CartItems, Orders, OrderItems, OrderStatusHistory, Reviews and Reports, with the columns and foreign keys of SRS Section 9. IDs SHALL be INT IDENTITY, money DECIMAL(10,2) and dates DATETIME2.

#### Scenario: Tables and columns match Section 9
- **WHEN** the schema has been applied
- **THEN** each of the nine tables exists with exactly the Section 9 columns, its primary key first and its foreign keys in place

#### Scenario: Password columns hold the hash and salt
- **WHEN** the schema has been applied
- **THEN** `Users.PasswordHash` is VARBINARY(32) and `Users.Salt` is VARBINARY(16)

### Requirement: Listed-value columns accept only their listed values
Every column with listed values SHALL have a CHECK constraint holding exactly the SRS Section 9 values, spelled as written there, and SHALL refuse any other value.

#### Scenario: Each listed column has its values
- **WHEN** the schema has been applied
- **THEN** the CHECK constraints allow exactly: Users.Role (Buyer, Seller, Admin); Brands.Status (Pending, Approved, Rejected, Suspended); Products.OriginTag (PH-Made, PH-Designed, Disclosed Import); Orders.PaymentMethod (COD, GCash, Card); Orders.PaymentStatus (Unpaid, Paid); Orders.Status and OrderStatusHistory.Status (Placed, Packed, Shipped, Delivered, Completed, Cancelled); Reports.Status (Open, Dismissed, Actioned); Reports.AdminAction (SuspendProduct, SuspendBrand)

#### Scenario: Listed value accepted
- **WHEN** a Brands row is inserted with Status "Approved"
- **THEN** the insert succeeds

#### Scenario: Unlisted value refused
- **WHEN** a Brands row is inserted with Status "Verified"
- **THEN** the insert fails on the CHECK constraint

#### Scenario: Origin tag spelling enforced
- **WHEN** a Products row is inserted with OriginTag "PH Made"
- **THEN** the insert fails on the CHECK constraint

### Requirement: Ratings are limited to 1 to 5
Reviews.ProductRating and Reviews.DeliveryRating SHALL each accept only whole numbers from 1 to 5.

#### Scenario: Rating out of range
- **WHEN** a Reviews row is inserted with ProductRating 0 or 6
- **THEN** the insert fails

### Requirement: The database computes the Product code
`Products.ProductCode` SHALL be a persisted computed column: "TP-" followed by the ProductId padded to six digits. It SHALL be unique.

#### Scenario: Code from the ID
- **WHEN** a product is inserted and receives ProductId 123
- **THEN** its ProductCode reads "TP-000123"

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

### Requirement: Stock and prices cannot go negative
Products.Stock SHALL be 0 or more, Products.Price more than 0, and OrderItems.Quantity and CartItems.Quantity at least 1.

#### Scenario: Negative stock refused
- **WHEN** an UPDATE would set a product's Stock below 0
- **THEN** the statement fails and the stock is unchanged

### Requirement: The schema can be applied to any database
The schema part SHALL be runnable on its own against any empty database, apart from the seed rows and with no `CREATE DATABASE` or `USE` of its own, so the test database is built from the same definition (ADR-0005).

#### Scenario: Test database built from the schema
- **WHEN** the test run starts
- **THEN** `TatakPinoy_Test` is dropped and rebuilt from the schema part with no seed rows, and the demo database `TatakPinoy` is not touched
