using System.Windows.Forms.Automation;
using Microsoft.Data.SqlClient;
using TatakPinoy.Data;
using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.Forms;

/// <summary>
/// SellerMainForm's Reviews tab (FR-26, NFR-05, US05-E2 to X2): every review of the Seller's own Brand's products
/// newest first, the "Only reviews without a reply" filter, the selected review in full with its reply, and [Reply],
/// enabled only while the review has no reply. [Reply] opens a reply box under the review; while it is open the list
/// and the filter are locked and <see cref="LoadReviews"/> doesn't reload, so the box always belongs to the selected
/// review and a tab switch keeps its text. The tab shows the buyer's name only, and has no edit or delete control.
/// </summary>
public partial class ReviewsTab : UserControl
{
    private const int MaxLineWidth = 640;

    private int _sellerUserId;
    private BrandRepository? _brands;
    private ReviewRepository? _reviews;
    private Brand? _brand;
    private IReadOnlyList<BrandReview> _all = [];
    private bool _replying;
    private int? _justReplied; // stays listed under the ticked filter until the filter changes

    public ReviewsTab()
    {
        InitializeComponent();
        Theme.StyleSurface(this);
        Theme.StyleGrid(dgvReviews);
        colText.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
        // The two rating headers stay on one line inside the 36 px header row.
        dgvReviews.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
        Theme.StyleHeading(lblEmpty);
        Theme.StyleMuted(lblEmptyHelp);
        Theme.StyleHeading(lblFilterEmpty);
        Theme.StyleHeading(lblDetailHeading);
        foreach (var caption in new[] { lblBuyerCaption, lblDateCaption, lblProductRatingCaption, lblDeliveryRatingCaption })
            Theme.StyleMuted(caption);
        lblReplyCaption.Font = Theme.BodyBold;
        Theme.StyleHelp(lblReplyPermanent);
        Theme.StylePrimary(btnReply);
        Theme.StylePrimary(btnPostReply);
        Theme.StyleSecondary(btnCancelReply);
        lblEmpty.Text = InputChecks.SellerNoReviews;
        lblEmptyHelp.Text = InputChecks.SellerNoReviewsHelp;
        lblFilterEmpty.Text = InputChecks.EveryReviewReplied;
        chkUnanswered.Text = InputChecks.OnlyUnanswered;
        lblReplyPermanent.Text = InputChecks.ReplyPermanent;
        lblReplyLabel.Text = txtReply.AccessibleName = InputChecks.ReplyTextLabel;
        lblReplyLabel.Font = Theme.BodyBold;
        txtReply.MaxLength = FieldLimits.SellerReply;
        lblStatus.Text = "";
        Theme.ShowFieldError(lblReplyError, txtReply, null);
    }

    /// <summary>Connects the tab to the database. SellerMainForm calls it once.</summary>
    public void Initialize(int sellerUserId, AppConfig config)
    {
        _sellerUserId = sellerUserId;
        _brands = new BrandRepository(config.ConnectionString);
        _reviews = new ReviewRepository(config.ConnectionString);
    }

    private bool Replying => _replying;

    private BrandReview? Selected =>
        dgvReviews.SelectedRows.Count == 1 ? dgvReviews.SelectedRows[0].Tag as BrandReview : null;

    /// <summary>
    /// US05-E2: reloads the Brand's reviews, keeping the selected review selected, else the top row. With no Brand or
    /// no reviews it shows "No reviews yet.". While the reply box is open it returns at once, so the box, its text and
    /// its review survive a tab switch. A failure keeps the last rows, says so in red and returns false.
    /// </summary>
    public bool LoadReviews()
    {
        if (Replying || _brands is null || _reviews is null)
            return false;

        try
        {
            _brand = _brands.FindBySeller(_sellerUserId);
            _all = _brand is null ? [] : _reviews.ListForBrand(_brand.BrandId);
        }
        catch (SqlException)
        {
            Theme.ShowStatus(lblStatus, InputChecks.ReviewsLoadFailed, failed: true);
            return false;
        }
        if (lblStatus.Text == InputChecks.ReviewsLoadFailed)
            lblStatus.Text = "";

        var empty = _all.Count == 0;
        layoutEmpty.Visible = empty;
        layoutMaster.Visible = !empty;
        ShowList(Selected?.ReviewId);
        return true;
    }

    // The loaded reviews through the filter, re-selecting keepId or the top row. Ticking the box needs no query.
    private void ShowList(int? keepId)
    {
        var reviews = ReviewRules.Filter(_all, chkUnanswered.Checked, _justReplied);
        dgvReviews.SelectionChanged -= dgvReviews_SelectionChanged;
        dgvReviews.Rows.Clear();
        foreach (var review in reviews)
        {
            var row = dgvReviews.Rows[dgvReviews.Rows.Add(
                Theme.DateText(DateOnly.FromDateTime(review.CreatedAt)), review.ProductName, review.BuyerName,
                Stars(review.ProductRating), Stars(review.DeliveryRating), ReviewRules.FirstLine(review.Text),
                review.SellerReply is null ? "—" : InputChecks.Replied)];
            row.Tag = review;
        }
        var select = dgvReviews.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => ((BrandReview)r.Tag!).ReviewId == keepId)
                     ?? (dgvReviews.Rows.Count > 0 ? dgvReviews.Rows[0] : null);
        dgvReviews.ClearSelection();
        if (select is not null)
        {
            dgvReviews.CurrentCell = select.Cells[0];
            select.Selected = true;
        }
        dgvReviews.SelectionChanged += dgvReviews_SelectionChanged;

        // "Every review has a reply." takes the list's place, while the filter stays usable to untick.
        lblFilterEmpty.Visible = reviews.Count == 0;
        dgvReviews.Visible = reviews.Count > 0;
        ShowDetail(Selected);
    }

    private static string Stars(int rating) => $"{rating} ★";

    private void chkUnanswered_CheckedChanged(object? sender, EventArgs e)
    {
        _justReplied = null;
        ShowList(Selected?.ReviewId);
    }

    private void dgvReviews_SelectionChanged(object? sender, EventArgs e) => ShowDetail(Selected);

    // The review in full, its reply under it labeled "Reply from <brand name>", and [Reply] or "Already replied".
    private void ShowDetail(BrandReview? review)
    {
        pnlDetail.Visible = review is not null;
        if (review is null)
            return;

        lblDetailHeading.Text = review.ProductName;
        lblBuyer.Text = review.BuyerName;
        lblDate.Text = Theme.DateTimeText(review.CreatedAt);
        lblProductRating.Text = Stars(review.ProductRating);
        lblDeliveryRating.Text = Stars(review.DeliveryRating);
        lblText.Text = review.Text;
        var replied = review.SellerReply is not null;
        lblReplyCaption.Text = InputChecks.ReplyFrom(_brand?.BrandName ?? "");
        lblReply.Text = review.SellerReply ?? "";
        lblReplyCaption.Visible = lblReply.Visible = replied;
        Theme.ShowDisabledReason(btnReply, lblReplyNote, ReviewRules.CanReply(review) ? null : InputChecks.AlreadyReplied);
        pnlDetail.AutoScrollPosition = Point.Empty;
    }

    // Labels wrap to the detail's width, which follows the tab's.
    private void pnlDetail_Resize(object? sender, EventArgs e)
    {
        var width = Math.Max(0, pnlDetail.ClientSize.Width - SystemInformation.VerticalScrollBarWidth);
        layoutDetail.MinimumSize = layoutDetail.MaximumSize = new Size(width, 0);
        // Long text wraps at 640 at most (ui-guidelines 5), and narrower when the detail is narrower.
        var text = Math.Min(width, LogicalToDeviceUnits(MaxLineWidth));
        lblText.MaximumSize = new Size(text, 0);
        lblReply.MaximumSize = new Size(Math.Max(0, text - LogicalToDeviceUnits(Theme.Space4)), 0);
    }

    // --- The reply box (US05-S8) ---

    private void btnReply_Click(object? sender, EventArgs e)
    {
        if (Selected is not { } review || !ReviewRules.CanReply(review))
            return;
        lblStatus.Text = "";
        txtReply.Clear();
        Theme.ShowFieldError(lblReplyError, txtReply, null);
        SetReplying(true);
        txtReply.Focus();
    }

    private void btnCancelReply_Click(object? sender, EventArgs e)
    {
        SetReplying(false);
        btnReply.Focus();
    }

    // Open: the list and the filter lock, [Post reply] becomes the tab's primary and [Reply] hides. Closed: the reverse.
    private void SetReplying(bool replying)
    {
        if (!replying)
        {
            txtReply.Clear();
            Theme.ShowFieldError(lblReplyError, txtReply, null);
        }
        _replying = replying;
        layoutReplyBox.Visible = replying;
        flowReply.Visible = !replying;
        dgvReviews.Enabled = !replying;
        chkUnanswered.Enabled = !replying;
    }

    // Esc in the box cancels it, as [Cancel] does; the main form has no CancelButton (ui-guidelines 12).
    private void txtReply_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Escape || e.Modifiers != Keys.None)
            return;
        e.Handled = e.SuppressKeyPress = true;
        btnCancelReply_Click(sender, e);
    }

    // A field's error clears as soon as its value changes (ui-guidelines 11.1).
    private void txtReply_TextChanged(object? sender, EventArgs e)
    {
        if (lblReplyError.Text.Length > 0)
            Theme.ShowFieldError(lblReplyError, txtReply, null);
    }

    // US05-D3 → P4: a blank reply stays in the box with its error; otherwise one guarded UPDATE.
    private void btnPostReply_Click(object? sender, EventArgs e)
    {
        if (Selected is not { } review || _brand is null || _reviews is null)
            return;
        if (ReviewRules.CheckReply(txtReply.Text) is { } error)
        {
            Theme.ShowFieldError(lblReplyError, txtReply, error);
            txtReply.Focus();
            return;
        }

        lblStatus.Text = "";
        btnPostReply.Enabled = false;
        UseWaitCursor = true;
        ReplyResult? result = null;
        try
        {
            result = _reviews.Reply(review.ReviewId, _brand.BrandId, txtReply.Text, DateTime.Now);
        }
        catch (SqlException)
        {
            // Nothing was saved: keep the box and its text.
            Theme.ShowStatus(lblStatus, InputChecks.ReplyPostFailed, failed: true);
        }
        finally
        {
            btnPostReply.Enabled = true;
            UseWaitCursor = false;
        }
        if (result is null)
        {
            // Disabling [Post reply] moved focus out of the box; put it back, and say why.
            txtReply.Focus();
            lblStatus.AccessibilityObject.RaiseAutomationNotification(AutomationNotificationKind.Other,
                AutomationNotificationProcessing.MostRecent, InputChecks.ReplyPostFailed);
            return;
        }

        // Either way the review now has a reply: close the box and show it; a reload failure is the more urgent message.
        SetReplying(false);
        _justReplied = review.ReviewId;
        if (LoadReviews())
            Theme.ShowStatus(lblStatus, result == ReplyResult.Replied ? InputChecks.ReplyPosted : InputChecks.ReviewAlreadyHasReply,
                failed: result != ReplyResult.Replied);
        if (btnReply.CanFocus)
            btnReply.Focus();
        else
            dgvReviews.Focus();
    }
}
