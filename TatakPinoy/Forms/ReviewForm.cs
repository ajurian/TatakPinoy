using System.Windows.Forms.Automation;
using Microsoft.Data.SqlClient;
using TatakPinoy.Data;
using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.Forms;

/// <summary>How the ReviewForm ended, for My Orders to act on.</summary>
public enum ReviewOutcome
{
    /// <summary>Closed without posting; nothing was saved.</summary>
    Cancelled,

    /// <summary>The review was saved.</summary>
    Posted,

    /// <summary>The order item already had its review (from another copy of the app); nothing was saved.</summary>
    AlreadyReviewed,
}

/// <summary>
/// ReviewForm (US05-S4 to S6; FR-24, FR-25): a Product rating and a Delivery rating, the review text with its live
/// count, and the live Review quality check. One <see cref="ValidateReview"/> runs on load and on every text or
/// rating change; [Submit] is enabled only while every check passes. Cancelling with entries asks
/// "Discard this review?" first. [Submit] posts through <see cref="ReviewRepository.Post"/>.
/// </summary>
public partial class ReviewForm : Form
{
    private readonly User _buyer;
    private readonly OrderLine _line;
    private readonly ReviewRepository _reviews;
    private string? _announcedHint;

    public ReviewForm(User buyer, AppConfig config, OrderListItem order, OrderLine line)
    {
        InitializeComponent();
        _buyer = buyer;
        _line = line;
        _reviews = new ReviewRepository(config.ConnectionString);

        Text = lblTitle.Text = InputChecks.ReviewTitle(line.ProductName);
        lblFrom.Text = InputChecks.ReviewFrom(order.OrderId, order.BrandName);
        lblProductRating.Text = ratingProduct.AccessibleName = InputChecks.ProductRatingLabel;
        lblProductHelp.Text = InputChecks.ProductRatingHelp;
        lblDeliveryRating.Text = ratingDelivery.AccessibleName = InputChecks.DeliveryRatingLabel;
        lblDeliveryHelp.Text = InputChecks.DeliveryRatingHelp;
        lblReview.Text = txtReview.AccessibleName = InputChecks.ReviewTextLabel;
        txtReview.PlaceholderText = InputChecks.ReviewPlaceholder;
        txtReview.MaxLength = FieldLimits.ReviewText;
        lblNote.Text = InputChecks.ReviewPermanent;
        picImage.AccessibleName = line.ProductName;
        lblStatus.Text = "";

        Theme.StyleSurface(this);
        Theme.StyleTitle(lblTitle);
        Theme.StyleMuted(lblFrom);
        Theme.StyleImageSlot(picImage);
        Theme.StyleMuted(lblImageMissing);
        lblProductRating.Font = lblDeliveryRating.Font = lblReview.Font = Theme.BodyBold;
        Theme.StyleHelp(lblProductHelp);
        Theme.StyleHelp(lblDeliveryHelp);
        Theme.StyleHelp(lblCount);
        Theme.StyleHelp(lblNote);
        Theme.StylePrimary(btnSubmit);
        Theme.StyleSecondary(btnCancel);

        ImageFiles.ShowIn(picImage, lblImageMissing, new ImageStore(AppContext.BaseDirectory).Resolve(line.ImagePath));
    }

    /// <summary>How the form ended: Cancelled until a post is saved or refused.</summary>
    public ReviewOutcome Outcome { get; private set; } = ReviewOutcome.Cancelled;

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        ValidateReview();
        ActiveControl = ratingProduct;
    }

    private void Review_Changed(object? sender, EventArgs e) => ValidateReview();

    /// <summary>
    /// US05-P2 (SRS Section 8): the count of the trimmed text, then the Review quality check. The hint shows the first
    /// failing check in red, or "Ready to post." in green, and [Submit] follows it. The hint is announced only when it
    /// changes, so typing within one state doesn't repeat it.
    /// </summary>
    private void ValidateReview()
    {
        lblCount.Text = InputChecks.ReviewLength(txtReview.Text.Trim().Length);
        var result = ReviewQualityCheck.Evaluate(ratingProduct.Value, ratingDelivery.Value, txtReview.Text);
        var hint = result.Hint ?? InputChecks.ReadyToPost;
        Theme.ShowStatus(lblHint, hint, failed: !result.Passed);
        btnSubmit.Enabled = result.Passed;

        if (hint == _announcedHint)
            return;
        _announcedHint = hint;
        if (IsHandleCreated)
            lblHint.AccessibilityObject.RaiseAutomationNotification(AutomationNotificationKind.Other,
                AutomationNotificationProcessing.MostRecent, hint);
    }

    // US05-P3: the repository runs the check again as a backstop, then the one guarded insert.
    private void btnSubmit_Click(object? sender, EventArgs e)
    {
        if (ratingProduct.Value is not { } product || ratingDelivery.Value is not { } delivery)
            return;
        lblStatus.Text = "";
        btnSubmit.Enabled = false;
        UseWaitCursor = true;
        try
        {
            switch (_reviews.Post(new ReviewDraft(_line.OrderItemId, _buyer.UserId, product, delivery, txtReview.Text),
                                  DateTime.Now))
            {
                case PostReviewResult.Posted:
                    Outcome = ReviewOutcome.Posted;
                    DialogResult = DialogResult.OK;
                    break;
                case PostReviewResult.AlreadyReviewed:
                    Outcome = ReviewOutcome.AlreadyReviewed;
                    DialogResult = DialogResult.Cancel;
                    break;
                default:
                    throw new InvalidOperationException("Unknown post result.");
            }
        }
        catch (SqlException)
        {
            // Nothing was saved: keep the ratings and text, and let the Buyer try again.
            Theme.ShowStatus(lblStatus, InputChecks.ReviewPostFailed, failed: true);
            ValidateReview();
            // Disabling [Submit] moved focus away; put it back so a stray key can't change a rating, and say why.
            btnSubmit.Focus();
            lblStatus.AccessibilityObject.RaiseAutomationNotification(AutomationNotificationKind.Other,
                AutomationNotificationProcessing.MostRecent, InputChecks.ReviewPostFailed);
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    // [Cancel], Esc and the close box share this path. With anything entered it asks first, with [Keep writing] as
    // the default (ui-guidelines 11.4); anything but [Discard] keeps the form open with its entries.
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        if (e.Cancel || DialogResult == DialogResult.OK || Outcome != ReviewOutcome.Cancelled
            || e.CloseReason is not (CloseReason.UserClosing or CloseReason.None)
            || !ReviewRules.HasEntries(ratingProduct.Value, ratingDelivery.Value, txtReview.Text))
            return;

        var keep = new TaskDialogButton(InputChecks.KeepWriting);
        var discard = new TaskDialogButton(InputChecks.Discard);
        var page = new TaskDialogPage
        {
            Caption = Text,
            Heading = InputChecks.DiscardReview,
            Buttons = { keep, discard },
            DefaultButton = keep,
            AllowCancel = true,
        };
        if (TaskDialog.ShowDialog(this, page) != discard)
            e.Cancel = true;
    }
}
