# philippine-regions Specification

## Purpose

Gives the app the fixed Philippine geography from SRS Appendix A: the 18 regions with their island groups and the 85-entry province list mapped to regions. Brand regions, the delivery-province dropdown and the Shipping zones all depend on it.

## Requirements

### Requirement: The app holds the 18 regions with their island groups
The app SHALL hold the 18 Appendix A regions by code (NCR, CAR, I, II, III, IV-A, MIMAROPA, V, VI, VII, VIII, NIR, IX, X, XI, XII, XIII, BARMM) with their names. Each SHALL belong to exactly one Island group: Luzon, Visayas or Mindanao, as Appendix A lists.

#### Scenario: Region count
- **WHEN** the region list is read
- **THEN** it holds exactly 18 regions in the Appendix A order

#### Scenario: MIMAROPA is Luzon
- **WHEN** the Island group of MIMAROPA is looked up
- **THEN** it is Luzon

#### Scenario: NIR is Visayas
- **WHEN** the Island group of NIR is looked up
- **THEN** it is Visayas

#### Scenario: BARMM is Mindanao
- **WHEN** the Island group of BARMM is looked up
- **THEN** it is Mindanao

### Requirement: The app maps 85 provinces to regions
The app SHALL hold the 85 entries of the main table in `docs/research/psgc-province-to-region.md`: the 82 PSGC provinces, "Metro Manila" mapped to NCR, "City of Isabela" mapped to IX and "Special Geographic Area" mapped to BARMM. Names SHALL be copied exactly. The list order SHALL be by region in Appendix A order, then by name.

#### Scenario: Entry count
- **WHEN** the province list is read
- **THEN** it holds exactly 85 entries, with no duplicates

#### Scenario: Recent changes applied
- **WHEN** Negros Occidental, Negros Oriental and Siquijor are looked up
- **THEN** each maps to NIR

#### Scenario: Sulu left BARMM
- **WHEN** Sulu is looked up
- **THEN** it maps to IX

#### Scenario: Metro Manila
- **WHEN** Metro Manila is looked up
- **THEN** it maps to NCR

#### Scenario: Isabela and City of Isabela differ
- **WHEN** "Isabela" and "City of Isabela" are looked up
- **THEN** Isabela maps to II and City of Isabela maps to IX

#### Scenario: Every region has a province
- **WHEN** the map is read
- **THEN** every one of the 18 regions has at least one entry

### Requirement: Unknown provinces are refused
Looking up a name that is not in the province list SHALL fail rather than guess a region. Old names such as "Compostela Valley" are unknown.

#### Scenario: Old name
- **WHEN** "Compostela Valley" is looked up
- **THEN** the lookup fails
