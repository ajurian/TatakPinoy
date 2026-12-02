# Spec Delta

## ADDED Requirements

### Requirement: Seeded suspensions have their report
Every seeded Suspended Brand SHALL have an Actioned report with SuspendBrand, and every seeded Admin-suspended product of an Approved Brand an Actioned report with SuspendProduct, as if the Admin had suspended them in the app (FR-29). The seed SHALL hold at least one Open report on a product of an Approved Brand.

#### Scenario: Suspended brands
- **WHEN** the seed is loaded
- **THEN** Lakbay Shades and Sinag Skincare each have an Actioned report with SuspendBrand

#### Scenario: Open report to demo
- **WHEN** the seed is loaded
- **THEN** there is an Open report on a product of an Approved Brand
