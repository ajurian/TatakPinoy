# shipping-zones Specification

## Purpose

Works out the Shipping zone and the Shipping fee for one order from the Brand region and the delivery province (SRS Section 5, Shipping zones). The seed uses it now, and checkout uses it once FR-36 is built.

## Requirements

### Requirement: The Shipping zone compares the Brand region with the delivery region
The Shipping zone SHALL be Same region when the Brand region equals the delivery province's region, Same island group when the regions differ but share an Island group, and Different island group otherwise.

#### Scenario: Same region
- **WHEN** a CAR brand ships to Benguet
- **THEN** the zone is Same region

#### Scenario: Same island group
- **WHEN** a CAR brand ships to Laguna (IV-A)
- **THEN** the zone is Same island group

#### Scenario: Different island group
- **WHEN** an XI brand ships to Benguet
- **THEN** the zone is Different island group

### Requirement: Each zone has a fixed Shipping fee
The Shipping fee per order SHALL be ₱60 for Same region, ₱90 for Same island group and ₱130 for Different island group. These placeholder rates SHALL be kept in one place in the code. The flat fee without FR-36 SHALL be ₱60.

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

#### Scenario: Flat fee
- **WHEN** the flat Shipping fee is read
- **THEN** it is ₱60

### Requirement: Unknown places are refused
Working out a fee for a province or region not in the Appendix A lists SHALL fail. Only a bug can cause this, because the province always comes from the dropdown and the Brand region from the map.

#### Scenario: Unknown province
- **WHEN** the fee is asked for a CAR brand and the province "Atlantis"
- **THEN** the call fails

#### Scenario: Unknown region
- **WHEN** the fee is asked for the region "XIV" and the province Benguet
- **THEN** the call fails
