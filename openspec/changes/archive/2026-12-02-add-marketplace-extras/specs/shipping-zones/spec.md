# Spec Delta

## REMOVED Requirements

### Requirement: Each zone has a fixed Shipping fee
**Reason**: It also fixed the flat ₱60 fee for an app without FR-36. FR-36 is built, so no flat fee is left (Section 5 "Shipping zones").
**Migration**: "Each Shipping zone has its own Shipping fee" below keeps the three zone rates and their scenarios unchanged.

## ADDED Requirements

### Requirement: Each Shipping zone has its own Shipping fee
The Shipping fee per order SHALL be ₱60 for Same region, ₱90 for Same island group and ₱130 for Different island group. These placeholder rates SHALL be kept in one place in the code.

#### Scenario: Section 5 example
- **GIVEN** a cart with items from a Benguet brand (CAR, Luzon) and a Davao del Sur brand (XI, Mindanao)
- **WHEN** the delivery province is Benguet
- **THEN** the first order's Shipping fee is ₱60 and the second order's is ₱130

#### Scenario: Same island group fee
- **WHEN** a CAR brand ships to Laguna
- **THEN** the Shipping fee is ₱90

#### Scenario: MIMAROPA counts as Luzon
- **WHEN** an NCR brand ships to Palawan (MIMAROPA)
- **THEN** the Shipping fee is ₱90

#### Scenario: NIR counts as Visayas
- **WHEN** a VII brand ships to Negros Occidental (NIR)
- **THEN** the Shipping fee is ₱90

#### Scenario: Metro Manila
- **WHEN** an NCR brand ships to Metro Manila
- **THEN** the Shipping fee is ₱60
