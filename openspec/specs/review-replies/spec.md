# review-replies Specification

## Purpose

Lets a Seller read every review of their own Brand's products and post one public reply under each, while no one can edit or delete a buyer's review or a posted reply (FR-26, NFR-05, US-05 criterion 3).

## Requirements

### Requirement: The Seller's Reviews tab lists the Brand's reviews
The Seller's Reviews tab SHALL list every review of the Seller's own Brand's products, whatever the product's catalog state, with the columns Date (yyyy-MM-dd) · Product · Buyer · Product rating · Delivery rating · Text (first line) · Reply ("—" or "Replied"), newest first, with the top row selected. It SHALL open with 1 click from SellerMainForm (NFR-08).

#### Scenario: Brand's reviews only
- **GIVEN** two Brands each have reviews
- **WHEN** one Brand's Seller opens the Reviews tab
- **THEN** only reviews of that Brand's products show, newest first, and the top row is selected

#### Scenario: Hidden product's reviews stay
- **GIVEN** a reviewed product that its Seller has Hidden
- **WHEN** the Seller opens the Reviews tab
- **THEN** that product's reviews are listed

### Requirement: The tab shows the buyer's name only
The Reviews tab SHALL show the reviewer's full name and SHALL never show their email or phone (NFR-05).

#### Scenario: Buyer privacy
- **WHEN** the Seller selects a review
- **THEN** the buyer's name shows, and their email and phone don't appear anywhere on the tab

### Requirement: The selected review shows in full
Beside the list, the tab SHALL show the selected review's product, buyer name, date, Product rating, Delivery rating and full text, and its reply, if any, under it labeled "Reply from <brand name>".

#### Scenario: Review with a reply
- **GIVEN** a review that Habi Co. replied to with "Salamat, Ana! We're making the inner pocket deeper in the next batch."
- **WHEN** the Seller selects it
- **THEN** the full review shows with that text under it, labeled "Reply from Habi Co."

### Requirement: The list can show only unanswered reviews
The tab SHALL have the check box "Only reviews without a reply", unticked on open. Ticking it SHALL list only reviews with no reply; unticking it SHALL list every review again.

#### Scenario: Filter on
- **GIVEN** the Brand has three reviews, one of them replied to
- **WHEN** the Seller ticks "Only reviews without a reply"
- **THEN** only the two reviews without a reply are listed

#### Scenario: Every review answered
- **GIVEN** every review of the Brand has a reply
- **WHEN** the Seller ticks "Only reviews without a reply"
- **THEN** the list is empty and "Every review has a reply." shows

### Requirement: A Seller with no reviews sees an empty tab
When the Seller's Brand has no reviews, or the Seller has no Brand yet, the Reviews tab SHALL show "No reviews yet." with "Reviews of your products show here."

#### Scenario: New Seller
- **GIVEN** a Seller whose Brand has no reviews
- **WHEN** they open the Reviews tab
- **THEN** "No reviews yet." shows with "Reviews of your products show here."

### Requirement: [Reply] is available only while a review has no reply
[Reply] SHALL be enabled only when the selected review has no reply, whatever the Brand status. For a review that has one, [Reply] SHALL be disabled with "Already replied" beside it (FR-26, US05-S7).

#### Scenario: Unanswered review
- **WHEN** the Seller selects a review with no reply
- **THEN** [Reply] is enabled

#### Scenario: Answered review
- **WHEN** the Seller selects a review that has a reply
- **THEN** [Reply] is disabled with "Already replied" beside it

#### Scenario: Suspended Brand still replies
- **GIVEN** the Seller's Brand is Suspended
- **WHEN** they select a review with no reply
- **THEN** [Reply] is enabled and the reply can be posted

### Requirement: The reply box takes one reply
[Reply] SHALL open a reply box under the selected review that accepts at most 500 characters, with the note "Replies are public and can't be changed after posting." and the buttons [Cancel] and [Post reply]. While the box is open, the review list and "Only reviews without a reply" SHALL be disabled, and leaving the tab and coming back SHALL keep the box and its text. [Cancel] SHALL close the box and save nothing.

#### Scenario: Open the reply box (US05-S7→S8)
- **GIVEN** the Seller selected a review with no reply
- **WHEN** they click [Reply]
- **THEN** the reply box opens with "Replies are public and can't be changed after posting.", [Cancel] and [Post reply]

#### Scenario: 500 characters at most
- **WHEN** the Seller types or pastes a reply longer than 500 characters
- **THEN** the box keeps only the first 500

#### Scenario: Cancel the reply
- **GIVEN** the reply box is open with text
- **WHEN** the Seller clicks [Cancel]
- **THEN** the box closes, nothing is saved, [Reply] is still enabled, and the list and the filter can be used again

#### Scenario: The list is locked while replying
- **GIVEN** the reply box is open with text
- **WHEN** the Seller tries to click another review or tick "Only reviews without a reply"
- **THEN** nothing changes: the list and the filter are disabled, and the box keeps its text under the same review

#### Scenario: Switching tabs keeps the reply
- **GIVEN** the reply box is open with text
- **WHEN** the Seller opens the Orders tab and then the Reviews tab again
- **THEN** the box is still open under the same review with the same text

### Requirement: A blank reply is refused
[Post reply] with a reply that is blank after trimming SHALL show "Write a reply before posting." beside the box, keep the box open and save nothing.

#### Scenario: Blank reply (US05-D3)
- **GIVEN** the reply box is open and empty
- **WHEN** the Seller clicks [Post reply]
- **THEN** "Write a reply before posting." shows beside the box

### Requirement: Posting a reply saves it once
[Post reply] SHALL save the trimmed reply and its date and time on the review, only if the review is of the Seller's own Brand's product and has no reply yet. The reply SHALL then show under the review on the Reviews tab and on the product page, labeled "Reply from <brand name>", [Reply] SHALL be disabled for that review, and the status line SHALL show "Reply posted." in green (US05-P4, X2).

#### Scenario: Seller replies, cannot edit or delete (US-05 criterion 3)
- **GIVEN** a posted review on the Seller's product
- **WHEN** the Seller opens the Reviews tab
- **THEN** the review has [Reply] but no edit or delete option, and after posting a reply it shows under the review and [Reply] is disabled

#### Scenario: Reply posted while the filter is ticked
- **GIVEN** "Only reviews without a reply" is ticked
- **WHEN** the Seller posts a reply to the selected review
- **THEN** that review stays listed and selected with its reply under it and [Reply] disabled, until the filter is next changed

#### Scenario: Reply on the product page (US05-X2)
- **GIVEN** Habi Co. posted a reply to a review of the Inabel Throw
- **WHEN** a Buyer opens the Inabel Throw's product page
- **THEN** the reply shows under that review, labeled "Reply from Habi Co."

#### Scenario: Another Brand's review
- **WHEN** a reply is posted for a review of another Brand's product
- **THEN** nothing is saved

### Requirement: A second reply is refused
If the review got a reply after the tab was loaded, [Post reply] SHALL save nothing, show "This review already has a reply." in red and refresh the tab, keeping the first reply.

#### Scenario: Replied from another copy of the app
- **GIVEN** the Seller has the same review's reply box open in two copies of the app and posts from the first
- **WHEN** they click [Post reply] in the second
- **THEN** "This review already has a reply." shows, the tab refreshes, and the review shows the first reply

### Requirement: No one edits or deletes a review or a reply
No screen in the app SHALL offer a way to edit or delete a buyer's review or a posted reply, for any role (FR-26).

#### Scenario: No edit or delete on the Reviews tab
- **WHEN** the Seller views the Reviews tab
- **THEN** no edit or delete control exists for any review or reply

### Requirement: A failed review load or reply says so
If reviews can't be read, the tab SHALL say "Couldn't load your reviews. Try again." in red. If a reply can't be saved, it SHALL say "Couldn't post your reply. Try again." in red, keep the reply box open with its text, and save nothing.

#### Scenario: Database unavailable on reply
- **GIVEN** the reply box holds text and the database becomes unreachable
- **WHEN** the Seller clicks [Post reply]
- **THEN** "Couldn't post your reply. Try again." shows in red and the text is kept
