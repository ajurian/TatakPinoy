# password-hashing Specification

## Purpose

Stores passwords only as salted PBKDF2 hashes and checks a typed password against them, so no password is ever kept as plain text (FR-03, NFR-04).

## Requirements

### Requirement: Passwords are hashed with a per-user salt
Hashing a password SHALL produce a 32-byte hash and a fresh random 16-byte salt, using PBKDF2 with SHA-256 and 600,000 iterations. The plain password SHALL never be stored.

#### Scenario: Hash and salt lengths
- **WHEN** a password is hashed
- **THEN** the hash is 32 bytes and the salt is 16 bytes

#### Scenario: Same password, different hashes
- **WHEN** the same password is hashed twice
- **THEN** the two salts differ and the two hashes differ

### Requirement: Stored hashes verify only the right password
Verifying SHALL return true only when the typed password, hashed with the stored salt, equals the stored hash. The comparison SHALL take the same time wherever the bytes differ.

#### Scenario: Right password
- **GIVEN** a stored hash of "Demo123!"
- **WHEN** "Demo123!" is verified against it
- **THEN** verification succeeds

#### Scenario: Wrong password
- **GIVEN** a stored hash of "Demo123!"
- **WHEN** "demo123!" is verified against it
- **THEN** verification fails
