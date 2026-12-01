# image-storage Specification

## Purpose

Keeps every uploaded and seeded image inside the app's own Images folder and stores only a relative path in the database, so the database never points at files elsewhere on the machine (NFR-12).

## Requirements

### Requirement: Chosen images are copied into the Images folder
Saving a chosen image SHALL copy the file into the app's Images folder, under a subfolder for its kind (products, logos, proofs or owner IDs). It SHALL give the copy a new unique file name that keeps the original extension. The original file SHALL be left untouched.

#### Scenario: Copy an upload
- **WHEN** a Seller's chosen file `C:\Users\me\Pictures\bag.jpg` is saved as a product image
- **THEN** a copy exists under the Images folder's products subfolder with a new unique name ending in `.jpg`, and the original still exists

#### Scenario: Same file chosen twice
- **WHEN** the same file is saved twice
- **THEN** two copies exist with different names, and neither overwrites the other

### Requirement: Only a relative path is stored
Saving an image SHALL return a path relative to the app folder, starting with `Images`, which is what the database stores. Opening an image SHALL resolve that relative path against the app folder.

#### Scenario: Relative path returned
- **WHEN** an image is saved
- **THEN** the returned path starts with `Images` and contains no drive letter

#### Scenario: Stored path opens
- **WHEN** a stored relative path is resolved
- **THEN** it points at the copied file inside the app's Images folder

### Requirement: Only image files are accepted
Saving SHALL accept only PNG and JPG files (`.png`, `.jpg` and `.jpeg`, ignoring case), and SHALL refuse a missing file (NFR-12).

#### Scenario: Not an image
- **WHEN** a `.pdf` file is saved as an image
- **THEN** saving is refused and nothing is copied

#### Scenario: Not PNG or JPG
- **WHEN** a `.bmp` file is saved as an image
- **THEN** saving is refused and nothing is copied

### Requirement: Seeded images ship with the app
The seeded images SHALL be part of the app's Images folder in every build output, so a freshly built app shows them with no extra copying.

#### Scenario: After a clean build
- **WHEN** the app is built from a clean checkout after the seed generator has run
- **THEN** every seeded image path in the database resolves to an existing file in the build output's Images folder
