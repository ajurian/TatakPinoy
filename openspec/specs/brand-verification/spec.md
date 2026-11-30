# brand-verification Specification

## Purpose

Lets a Seller submit their Brand with ownership proof and lets the Admin approve or reject it, so that only Approved brands carry the "Verified Filipino-Owned" badge and can sell (FR-05 to FR-09, SRS Section 5 "Brand verification states").

## Requirements

### Requirement: A Seller has at most one Brand
Each Seller account SHALL have at most one Brand (SRS Section 3). The Brand tab SHALL offer to set up a brand only when the Seller has none.

#### Scenario: Second brand impossible
- **GIVEN** a Seller whose Brand exists
- **WHEN** they open the Brand tab
- **THEN** it offers to edit that Brand and never to set up another

### Requirement: A Seller with no Brand is told what to do first
When the Seller has no Brand, the Brand tab SHALL show the heading "You haven't submitted your brand yet", the text "Buyers only see brands the admin has verified. Send your brand's details and ownership proof to start selling." and the primary button [Set up my brand], which opens the brand profile form.

#### Scenario: New Seller's Brand tab
- **GIVEN** a Seller who just signed up
- **WHEN** they log in
- **THEN** SellerMainForm opens on the Brand tab showing that heading, that text and [Set up my brand]

### Requirement: The brand profile holds the FR-05 fields
The brand profile SHALL hold brand name, owner name, province, story, an optional logo, DTI business name no., BIR COR no., a proof image and a sample owner-ID image (FR-05). Province SHALL be picked from the 85 Appendix A entries, A to Z. The owner-ID field SHALL carry the label "Demo only — upload a sample image, never a real ID".

#### Scenario: Form fields
- **WHEN** a Seller opens [Set up my brand]
- **THEN** the form is titled "Set up your brand" and shows every FR-05 field, the province list holds 85 entries in A to Z order, and the owner-ID field shows "Demo only — upload a sample image, never a real ID"

### Requirement: The region is filled in from the province
The Brand region SHALL never be typed. The form SHALL show it read-only as "Region: <code>" beside the province as soon as one is picked, and the saved Brand SHALL store the region that the Appendix A map gives for its province (SRS Section 9).

#### Scenario: Benguet gives CAR
- **WHEN** the Seller picks "Benguet"
- **THEN** "Region: CAR" shows beside the province, and the saved Brand's region is "CAR"

#### Scenario: Negros Occidental gives NIR
- **WHEN** the Seller picks "Negros Occidental" and submits
- **THEN** the saved Brand's region is "NIR"

### Requirement: Brand profile fields are checked before saving
On Submit, the form SHALL trim every text field and check the fields below. Each failure SHALL show its message beside the field, keep every entry, move focus to the first failing field and save nothing (NFR-06). Only the logo is optional. A text field over its limit SHALL show "Use at most N characters." with N its limit.

#### Scenario: Each field has its message and limit
- **WHEN** a field is blank, missing or over its limit on Submit
- **THEN** the matching message shows beside that field:

| Field | Message when blank or missing | Most characters |
| --- | --- | --- |
| Brand name | "Enter the brand name." | 100 |
| Owner name | "Enter the owner's name." | 100 |
| Province | "Pick a province." | — |
| Story | "Write your brand's story." | 2000 |
| DTI business name no. | "Enter the DTI business name no." | 30 |
| BIR COR no. | "Enter the BIR COR no." | 30 |
| Proof image | "Choose a proof image." | — |
| Owner-ID image | "Choose a sample owner-ID image." | — |

#### Scenario: Missing proof image
- **GIVEN** the Seller is on the brand profile form with every field filled except the proof image
- **WHEN** they click [Submit for verification]
- **THEN** "Choose a proof image." shows beside the proof field, the other entries are kept and nothing is saved

#### Scenario: Several fields blank
- **WHEN** Submit is clicked with the brand name and province blank
- **THEN** "Enter the brand name." and "Pick a province." both show, and focus moves to the brand name

#### Scenario: DTI no. too long
- **WHEN** the DTI business name no. is 31 characters long
- **THEN** "Use at most 30 characters." shows beside it

### Requirement: Only readable PNG or JPG images are accepted
The logo, proof and owner-ID pickers SHALL offer PNG and JPG files only. A chosen file that can't be read as an image SHALL show "Choose a PNG or JPG image." beside its field and leave that field unchanged. A readable file SHALL show as a preview.

#### Scenario: Unreadable file
- **WHEN** the Seller picks a file named "proof.png" that is not really an image
- **THEN** "Choose a PNG or JPG image." shows beside the proof field and no preview appears

### Requirement: Chosen images are copied into the app's Images folder
On save, each newly chosen logo, proof or owner-ID image SHALL be copied into the app's Images folder and the Brand SHALL store only its relative path (NFR-12). An image the Seller didn't change SHALL keep its stored path.

#### Scenario: Proof copied on submit
- **WHEN** the Seller submits with a proof image chosen from their Pictures folder
- **THEN** the Brand's proof image path is a relative path under the Images folder, and the file there is a copy of the chosen one

### Requirement: A first submission makes the Brand Pending
Submitting a new Brand SHALL save it as Pending with `SubmittedAt` set to now and no `StatusReason` (US-01 criterion 1, SRS Section 5).

#### Scenario: Submit a new brand (US-01 criterion 1)
- **GIVEN** a Seller with no Brand
- **WHEN** they fill every required field, choose a proof image and a sample owner-ID image, and click [Submit for verification]
- **THEN** the form closes and the Brand tab shows "Pending verification" with "Submitted" and the current date and time

### Requirement: A Pending Brand can be edited and resubmitted
A Pending Brand SHALL be editable through [Edit brand]. Submitting it, with or without changes, SHALL keep it Pending and update `SubmittedAt` (FR-09, SRS Section 5).

#### Scenario: Pending resubmission
- **GIVEN** a Pending Brand submitted yesterday
- **WHEN** the Seller opens [Edit brand], changes the story and submits
- **THEN** the Brand stays Pending, its story is updated and `SubmittedAt` is now

#### Scenario: Pending resubmitted with no changes
- **GIVEN** a Pending Brand
- **WHEN** the Seller submits it without changing anything
- **THEN** it stays Pending and `SubmittedAt` is updated

### Requirement: A Rejected Seller sees the reason and can resubmit
For a Rejected Brand, the Brand tab SHALL show "Rejected", the review date and "Reason from the admin: <reason>", with the primary button [Edit and resubmit]. The form SHALL show "Rejected: <reason>" under its title. Submitting SHALL make the Brand Pending, update `SubmittedAt` and clear the reason (FR-09).

#### Scenario: Rejected and resubmitted (US-01 criterion 3)
- **GIVEN** the Admin rejected the Brand with the reason "Proof image is unreadable"
- **WHEN** the Seller logs in
- **THEN** the Brand tab shows "Rejected" and "Reason from the admin: Proof image is unreadable", and after [Edit and resubmit] and [Submit for verification] it shows "Pending verification"

#### Scenario: Resubmitted with no changes
- **GIVEN** a Rejected Brand
- **WHEN** the Seller resubmits without changing anything
- **THEN** the Brand is Pending

### Requirement: Editing a Verified field of an Approved Brand asks first and sends it back to Pending
When an Approved Brand's save changes a Verified field (brand name, owner name, province, DTI no., BIR COR no., proof image or owner-ID image), a dialog "Send your brand back for verification?" SHALL name the changed fields. [Submit for verification] SHALL save the Brand as Pending with `SubmittedAt` set to now and the reason cleared. [Cancel], Esc or Enter SHALL return to the form with the edits kept and save nothing.

#### Scenario: Re-verification after a Verified field edit
- **GIVEN** an Approved Brand
- **WHEN** the Seller changes the province and clicks [Save changes], then [Submit for verification] in the dialog
- **THEN** the Brand tab shows "Pending verification"

#### Scenario: Back out of re-verification
- **GIVEN** the re-verification dialog is open
- **WHEN** the Seller clicks [Cancel]
- **THEN** they are back on the form with their edits, and the Brand is still Approved

#### Scenario: Enter means Cancel
- **GIVEN** the re-verification dialog has just opened
- **WHEN** the Seller presses Enter
- **THEN** the dialog closes as Cancel and nothing is saved

#### Scenario: Each Verified field triggers re-verification
- **GIVEN** an Approved Brand
- **WHEN** any one of the seven Verified fields is changed and saved through the dialog
- **THEN** the Brand is Pending

#### Scenario: A new image counts as a change
- **GIVEN** an Approved Brand
- **WHEN** the Seller chooses a new proof image, even a copy of the same picture
- **THEN** saving asks for re-verification

### Requirement: Story and logo edits keep the Brand status
Saving a change to only the story or the logo SHALL keep an Approved or Suspended Brand's status and `SubmittedAt`, with no dialog. Saving an Approved or Suspended Brand with no changes SHALL write nothing.

#### Scenario: Story edit keeps Approved
- **GIVEN** an Approved Brand
- **WHEN** the Seller changes only the story and saves
- **THEN** no dialog appears and the Brand tab still shows the "Verified Filipino-Owned" badge

#### Scenario: Approved saved with no changes
- **GIVEN** an Approved Brand
- **WHEN** the Seller opens [Edit brand] and clicks [Save changes] without changing anything
- **THEN** the form closes and nothing is written

### Requirement: A Suspended Brand's Verified fields are locked
For a Suspended Brand, the Brand tab SHALL show "Suspended", "Reason from the admin: <reason>" and the text "Your products are out of the catalog. You can still fulfil existing orders on the Orders tab. Only the admin can reinstate your brand.", with [Edit story or logo]. On the form, every Verified field SHALL be read-only with the note "Locked while your brand is suspended".

#### Scenario: Suspended brand's fields are locked
- **GIVEN** a Suspended Brand
- **WHEN** the Seller opens [Edit story or logo]
- **THEN** every Verified field is read-only with "Locked while your brand is suspended", and saving a new story leaves the status Suspended

### Requirement: The Brand tab shows the current status
The Brand tab SHALL reload the Seller's Brand when SellerMainForm opens, when the tab is selected and after the brand profile form closes. Pending SHALL show "Pending verification" in amber with "Submitted <yyyy-MM-dd HH:mm>" and the text "The admin is checking your proof. Your products can't be listed until your brand is approved." Approved SHALL show the badge with "Approved <yyyy-MM-dd HH:mm>". Every status SHALL show a read-only summary of the profile.

#### Scenario: Pending view
- **GIVEN** a Pending Brand
- **WHEN** the Brand tab loads
- **THEN** it shows "Pending verification", its submission time, that text and [Edit brand]

#### Scenario: Approved view
- **GIVEN** an Approved Brand
- **WHEN** the Brand tab loads
- **THEN** it shows "✔ Verified Filipino-Owned", its approval time and [Edit brand]

#### Scenario: An ampersand shows as typed
- **GIVEN** a Brand named "Habi & Co." rejected with the reason "Proof & ID unreadable"
- **WHEN** the Brand tab loads
- **THEN** both show with their "&", not as an underlined letter

#### Scenario: Database unreachable on load
- **GIVEN** the database stops responding after the Seller logged in
- **WHEN** the Brand tab reloads
- **THEN** a red line says "Couldn't load your brand. Select the Brand tab again to retry." and whatever the tab showed before stays

### Requirement: The owner-ID image is visible only to the Admin
After the owner-ID image is saved, the Seller SHALL never see it again. The Brand tab summary and the brand profile form SHALL show "Uploaded — only the admin can view it" in its place (NFR-05). Only the Admin's Pending brands tab SHALL display it.

#### Scenario: Seller edits a saved brand
- **GIVEN** a Brand with a saved owner-ID image
- **WHEN** the Seller opens the brand profile form
- **THEN** the owner-ID field shows "Uploaded — only the admin can view it" and no preview of the image

### Requirement: A failed save changes nothing
If copying an image or writing the Brand fails, the form SHALL show "Your brand couldn't be saved. Nothing was changed." and stay open with every entry kept. The Brand row SHALL be as it was before the save.

#### Scenario: Database unreachable on save
- **GIVEN** the database stops responding while the form is open
- **WHEN** the Seller submits
- **THEN** that message shows, the form stays open with the entries kept, and the Brand is unchanged

### Requirement: A save from an out-of-date form changes nothing
A Seller's save SHALL apply only if the Brand status is still the one the form loaded, and a first submission only if the Seller still has no Brand. Otherwise it SHALL change nothing, keep no copied images, show "Your brand's status changed while you were editing. Nothing was saved.", close the form and reload the Brand tab.

#### Scenario: Admin decided while the Seller was editing
- **GIVEN** the Seller opened [Edit brand] on a Pending Brand
- **AND** the Admin approved it meanwhile, in another copy of the app
- **WHEN** the Seller clicks [Submit for verification]
- **THEN** that message shows, the Brand stays Approved and the Brand tab shows the badge

#### Scenario: First submission sent twice
- **GIVEN** the same new Seller has the set-up form open in two copies of the app
- **WHEN** they submit in one copy and then in the other
- **THEN** the second shows that message, and the Seller still has exactly one Brand

### Requirement: The Admin sees Pending brands oldest first
AdminMainForm SHALL open on the Pending brands tab. It SHALL list every Pending Brand by brand name, owner name, province and submission time (yyyy-MM-dd HH:mm), oldest submission first, with the first row selected. With none Pending, it SHALL show "No brands are waiting for verification."

#### Scenario: Oldest first
- **GIVEN** three Pending brands submitted on different days
- **WHEN** the Admin logs in
- **THEN** the list shows them oldest first and the oldest is selected

#### Scenario: Nothing to review
- **GIVEN** no Brand is Pending
- **WHEN** the Admin opens the Pending brands tab
- **THEN** it shows "No brands are waiting for verification."

### Requirement: The Admin can inspect the proof and owner-ID images
Selecting a Pending Brand SHALL show its logo, profile fields, region, DTI no. and BIR COR no., and its proof and owner-ID images side by side (FR-07). [View full size] SHALL open either image large enough to read, and [Close] or Esc SHALL return to the same Brand. A missing image file SHALL show "Image file not found" in its place.

#### Scenario: Read the proof
- **GIVEN** a Pending Brand is selected
- **WHEN** the Admin clicks [View full size] on the proof image
- **THEN** the image opens large enough to read, and [Close] returns to the same Brand

#### Scenario: Missing image file
- **GIVEN** a Pending Brand whose proof image file was deleted from the Images folder
- **WHEN** the Admin selects it
- **THEN** the proof slot shows "Image file not found" and the owner-ID image still shows

### Requirement: The Admin approves a Pending Brand
The approve button SHALL read "Approve <brand name>". Approving SHALL set the Brand to Approved, clear its reason, set `ReviewedAt` to now, reload the list and show "<brand name> approved." in the status line (FR-07). Any text in the reason box SHALL be ignored and cleared.

#### Scenario: Approve a brand (US-02 criterion 1)
- **GIVEN** a Pending Brand "Habi Co."
- **WHEN** the Admin selects it and clicks [Approve Habi Co.]
- **THEN** it leaves the Pending list, the status line says "Habi Co. approved.", and its Seller's Brand tab shows Approved with the "✔ Verified Filipino-Owned" badge

### Requirement: Rejecting a Brand needs a reason
Rejecting SHALL require a reason of at most 500 characters that is not blank after trimming. A blank reason SHALL show "Enter a reason for rejecting this brand." beside the reason box, move focus there and change nothing. With a reason, the Brand SHALL become Rejected, store the trimmed reason, set `ReviewedAt` to now and show "<brand name> rejected." in the status line.

#### Scenario: Reject with an empty reason (US-02 criterion 2)
- **GIVEN** a Pending Brand is selected and the reason box is empty
- **WHEN** the Admin clicks [Reject]
- **THEN** the Brand stays Pending, "Enter a reason for rejecting this brand." shows beside the reason box, and focus moves to it

#### Scenario: Spaces only
- **WHEN** the reason is only spaces and the Admin clicks [Reject]
- **THEN** the same message shows and nothing changes

#### Scenario: Reject with a reason
- **GIVEN** a Pending Brand "Habi Co." is selected
- **WHEN** the Admin types "Proof image is unreadable" and clicks [Reject]
- **THEN** the Brand leaves the list, the status line says "Habi Co. rejected.", and its Seller sees "Rejected" with that reason

#### Scenario: Selecting another brand clears the reason
- **GIVEN** the reason box shows text and an error
- **WHEN** the Admin selects another Brand
- **THEN** the reason box and its error are cleared

### Requirement: A decision applies only to a Brand that is still Pending
Approve and Reject SHALL change the Brand only if it is still Pending at the moment of saving. Otherwise they SHALL change nothing, show "This brand is no longer Pending. The list has been refreshed." and reload the list.

#### Scenario: Brand changed underneath
- **GIVEN** the Admin's list shows a Brand that is no longer Pending in the database
- **WHEN** the Admin clicks Approve
- **THEN** that message shows, the Brand is unchanged and the list reloads

### Requirement: A database failure on the Pending brands tab keeps the Admin's place
If the Pending list can't be read, the tab SHALL keep its last rows and show "Couldn't load the Pending brands. Select the Pending brands tab again to retry." in red. If a decision can't be stored, the Brand SHALL stay selected with the reason kept, and the status line SHALL say "Couldn't approve <brand name>. Try again." or "Couldn't reject <brand name>. Try again." in red (ui-guidelines Section 11.3).

#### Scenario: Database unreachable on approve
- **GIVEN** a Pending Brand "Kalinaw" is selected and the database stops responding
- **WHEN** the Admin clicks [Approve Kalinaw]
- **THEN** "Couldn't approve Kalinaw. Try again." shows in red, the Brand stays selected and nothing changes

### Requirement: Brand status changes follow the Section 5 rules
Only these Brand status changes SHALL be allowed (SRS Section 5): a Seller's Submission takes a new, Pending or Rejected Brand, or an Approved Brand with a changed Verified field, to Pending. The Admin takes Pending to Approved or Rejected, Approved to Suspended and Suspended to Approved. Rejecting, suspending and reinstating SHALL each require a reason. Approving SHALL clear the reason.

#### Scenario: Approve allowed only from Pending
- **WHEN** an approval is attempted on an Approved, Rejected or Suspended Brand
- **THEN** it is not allowed

#### Scenario: Suspend and reinstate
- **WHEN** an Approved Brand is suspended with the reason "Rebrand report confirmed" and later reinstated with the reason "Proof re-checked"
- **THEN** it goes to Suspended and then back to Approved, with each reason stored in turn

#### Scenario: Suspend needs a reason
- **WHEN** an Approved Brand is suspended with a blank reason
- **THEN** it is not allowed

#### Scenario: Suspended can't be resubmitted through Verified fields
- **WHEN** a save of a Suspended Brand changes a Verified field
- **THEN** it is not allowed and the Brand stays Suspended

### Requirement: The badge shows exactly when the Brand is Approved
The "✔ Verified Filipino-Owned" badge SHALL show for a Brand exactly when its status is Approved, and never for Pending, Rejected or Suspended (FR-08). Other statuses SHALL show their own word: "Pending verification", "Rejected" or "Suspended".

#### Scenario: Badge after approval
- **GIVEN** a Pending Brand
- **WHEN** the Admin approves it
- **THEN** its Seller's Brand tab shows "✔ Verified Filipino-Owned"

#### Scenario: Badge gone after re-verification
- **GIVEN** an Approved Brand
- **WHEN** the Seller saves a new province through the re-verification dialog
- **THEN** the Brand tab shows "Pending verification" and no badge
