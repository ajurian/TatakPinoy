# fixed-values Specification

## Purpose

Keeps the app's listed values (statuses, roles, payment methods, Origin tags and categories) written the same way in code, in the database and in the seed, so no value needs translating between layers.

## Requirements

### Requirement: Status-like values are spelled as in the database
The app SHALL define Role, BrandStatus, OrderStatus, PaymentStatus, PaymentMethod, ReportStatus and AdminAction with names equal to their database values (ADR-0003). Converting a value to text and back SHALL give the same value.

#### Scenario: Enum names match the CHECK values
- **WHEN** each value of these seven lists is turned to text
- **THEN** the texts are exactly the values the database CHECK constraints allow, for example "GCash", "SuspendBrand" and "Cancelled"

#### Scenario: Unknown text refused
- **WHEN** the text "Verified" is read as a BrandStatus
- **THEN** reading fails rather than returning a value

### Requirement: Origin tags have one display text each
The app SHALL map each Origin tag to exactly "PH-Made", "PH-Designed" or "Disclosed Import". The mapping SHALL work both ways and SHALL be the only place the code name and the display text differ.

#### Scenario: Tag to text
- **WHEN** the Disclosed Import tag is turned to text
- **THEN** the text is "Disclosed Import"

#### Scenario: Text to tag
- **WHEN** the text "PH-Designed" is read as an Origin tag
- **THEN** the result is the PH-Designed tag

#### Scenario: Wrong spelling refused
- **WHEN** the text "PH Made" is read as an Origin tag
- **THEN** reading fails

### Requirement: Categories are the Appendix A list
The app SHALL hold exactly five categories, in this order: Fashion, Bags & Accessories, Footwear, Beauty, Crafts & Home.

#### Scenario: Category list
- **WHEN** the category list is read
- **THEN** it is exactly "Fashion", "Bags & Accessories", "Footwear", "Beauty", "Crafts & Home"
