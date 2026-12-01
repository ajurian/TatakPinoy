# review-quality-check Specification

## Purpose

Checks a Review's ratings and text against the four ordered Review quality checks and gives the hint for the first one that fails (FR-25, SRS Section 5). It is a nudge against padded reviews, not a detector. The seed generator uses it to refuse padded seed reviews, and ReviewForm uses it to enable Submit.

## Requirements

### Requirement: The checks run in order and the first failure's hint shows
The check SHALL run the four checks in Section 5 order and return the hint of the first check that fails. It SHALL pass, with no hint, only when all four pass.

#### Scenario: Several checks fail
- **WHEN** no rating is chosen and the text is "ok"
- **THEN** the hint is "Rate both the product and the delivery."

#### Scenario: All pass
- **WHEN** both ratings are chosen and the text is "Maayos ang tahi at makapal ang tela, sakto ang sukat sa akin."
- **THEN** the check passes and there is no hint

### Requirement: Check 1 — both ratings chosen
The Product rating and the Delivery rating SHALL both be chosen, each from 1 to 5. Otherwise the hint SHALL be "Rate both the product and the delivery."

#### Scenario: Delivery rating missing
- **WHEN** the Product rating is 5 and the Delivery rating is not chosen
- **THEN** the hint is "Rate both the product and the delivery."

#### Scenario: Rating out of range
- **WHEN** the Product rating is 6
- **THEN** the hint is "Rate both the product and the delivery."

### Requirement: Check 2 — at least 40 characters
The text SHALL be at least 40 characters after trimming spaces. Otherwise the hint SHALL be "Write at least 40 characters (N more).", where N is 40 minus the trimmed length.

#### Scenario: 39 characters
- **WHEN** both ratings are chosen and the trimmed text is 39 characters
- **THEN** the hint is "Write at least 40 characters (1 more)."

#### Scenario: 40 characters
- **WHEN** both ratings are chosen and the trimmed text is 40 characters of real description
- **THEN** check 2 passes

#### Scenario: Spaces do not count
- **WHEN** both ratings are chosen and the text is 30 characters followed by 20 spaces
- **THEN** the hint is "Write at least 40 characters (10 more)."

### Requirement: Check 3 — no stretched words
No letter SHALL repeat 5 or more times in a row, ignoring case. Digits and punctuation SHALL NOT count. Otherwise the hint SHALL be "Avoid stretched words like 'gandaaaaa'."

#### Scenario: Five repeated letters
- **WHEN** the text contains "sobrang gandaaaaa" and is otherwise long and descriptive
- **THEN** the hint is "Avoid stretched words like 'gandaaaaa'."

#### Scenario: Four repeated letters
- **WHEN** the text contains "gandaaaa" (four a's) and is otherwise long and descriptive
- **THEN** check 3 passes

#### Scenario: Mixed case still counts
- **WHEN** the text contains "GandaAaAa" and is otherwise long and descriptive
- **THEN** the hint is "Avoid stretched words like 'gandaaaaa'."

#### Scenario: Digits and punctuation allowed
- **WHEN** the text contains "₱100000" and "....." and is otherwise long and descriptive
- **THEN** check 3 passes

### Requirement: Check 4 — something left after the filler phrases
Every Appendix A filler phrase SHALL be removed from the text, ignoring capital letters and punctuation and matching whole phrases only. At least 20 letters or digits SHALL remain. Otherwise the hint SHALL be "Tell others about the fit, material or quality."

#### Scenario: US-05 filler-only review
- **WHEN** both ratings are chosen and the text is "mabilis dumating, maayos packaging, salamat rider!" (50 characters)
- **THEN** the check fails and the hint is "Tell others about the fit, material or quality."

#### Scenario: Whole phrases only
- **WHEN** the text includes "maayos ang tahi"
- **THEN** "maayos ang tahi" is not removed, because the filler list holds "maayos ang packaging" and "maayos packaging" but not single words

#### Scenario: Phrase inside a longer word is not removed
- **WHEN** the text includes "quality seller"
- **THEN** "ty seller" is not removed from it

#### Scenario: Capitals and punctuation ignored
- **WHEN** the text includes "SALAMAT PO!!!" and "Thank-you seller"
- **THEN** both are removed as the filler phrases "salamat po" and "thank you seller"

#### Scenario: Enough real text remains
- **WHEN** the text is "Salamat po! Makapal ang tela at hindi kumukupas ang kulay."
- **THEN** check 4 passes

### Requirement: The filler list is the Appendix A starter list
The filler phrases SHALL be exactly the 21 phrases of the Appendix A starter list.

#### Scenario: Each phrase is filler
- **WHEN** a text made only of any one Appendix A phrase, repeated to 40 characters, is checked with both ratings chosen
- **THEN** the hint is "Tell others about the fit, material or quality."
