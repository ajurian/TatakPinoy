namespace TatakPinoy.Rules;

/// <summary>
/// The review-posting and review-replies specs' messages, exactly as written there and in the US-05 flow.
/// The four quality-check hints stay in <see cref="ReviewQualityCheck"/>, their one owner.
/// </summary>
public static partial class InputChecks
{
    private const int ReviewMinLength = 40;

    // --- My Orders' Review column (FR-23) ---
    public const string ReviewButton = "Review";
    public const string Reviewed = "Reviewed";

    // --- ReviewForm (FR-24, FR-25, US05-S4) ---

    /// <summary>"Review Inabel Throw": the ReviewForm's title.</summary>
    public static string ReviewTitle(string productName) => $"Review {productName}";

    /// <summary>"From order #1042 — Habi Co."</summary>
    public static string ReviewFrom(int orderId, string brandName) => $"From order #{orderId} — {brandName}";

    public const string ProductRatingLabel = "Product rating";
    public const string ProductRatingHelp = "How good is the product itself?";
    public const string DeliveryRatingLabel = "Delivery rating";
    public const string DeliveryRatingHelp = "Delivery and packaging. This doesn't change the product's rating.";
    /// <summary>The review box's label: a placeholder never replaces one (ui-guidelines Section 8).</summary>
    public const string ReviewTextLabel = "Your review";
    public const string ReviewPlaceholder = "What's the fit, material or quality like?";

    /// <summary>"23 characters (40 minimum)", or "1 character (40 minimum)": the live count of the trimmed text.</summary>
    public static string ReviewLength(int trimmedLength) =>
        $"{trimmedLength} {(trimmedLength == 1 ? "character" : "characters")} ({ReviewMinLength} minimum)";

    public const string ReadyToPost = "Ready to post.";
    public const string ReviewPermanent = "Reviews are public and can't be edited or deleted after posting.";

    // --- The discard question ([Keep writing] is the default) ---
    public const string DiscardReview = "Discard this review?";
    public const string KeepWriting = "Keep writing";
    public const string Discard = "Discard";

    // --- Post outcomes ---
    public const string ReviewPosted = "Review posted. It's on the product page now.";
    public const string AlreadyReviewed = "You've already reviewed this item from this order.";
    public const string ReviewPostFailed = "Couldn't post your review. Try again.";

    // --- The Seller's Reviews tab (FR-26) ---

    /// <summary>"Reply from Habi Co.": the label over a Seller reply, here and on the product page.</summary>
    public static string ReplyFrom(string brandName) => $"Reply from {brandName}";

    public const string OnlyUnanswered = "Only reviews without a reply";
    public const string SellerNoReviews = "No reviews yet.";
    public const string SellerNoReviewsHelp = "Reviews of your products show here.";
    public const string EveryReviewReplied = "Every review has a reply.";
    public const string Replied = "Replied";
    public const string AlreadyReplied = "Already replied";
    public const string ReviewsLoadFailed = "Couldn't load your reviews. Try again.";

    // --- The Seller's reply box ---
    /// <summary>The reply box's label, as "Your review" labels the review box.</summary>
    public const string ReplyTextLabel = "Your reply";
    public const string ReplyPermanent = "Replies are public and can't be changed after posting.";
    public const string WriteAReply = "Write a reply before posting.";
    public const string ReplyPosted = "Reply posted.";
    public const string ReviewAlreadyHasReply = "This review already has a reply.";
    public const string ReplyPostFailed = "Couldn't post your reply. Try again.";
}
