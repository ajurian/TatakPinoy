using System.Text.RegularExpressions;

namespace TatakPinoy.Rules;

/// <summary>
/// Every field check and its message (NFR-06). Each check returns the message to show beside the
/// field, or null when the value is fine. Every message in the user-accounts and brand-verification
/// specs is a constant here, so forms never type one themselves.
/// </summary>
public static partial class InputChecks
{
    // --- Sign-up (user-accounts spec) ---
    public const string EnterFullName = "Enter your full name.";
    public const string EnterEmail = "Enter your email.";
    public const string EmailFormat = "Enter an email like ana@example.com.";
    public const string EmailTaken = "An account with this email already exists.";
    public const string PasswordTooShort = "Use at least 8 characters.";
    public const string PasswordsDiffer = "The passwords don't match.";
    public const string EnterPhone = "Enter your mobile number.";
    public const string PhoneFormat = "Enter a mobile number like 0917 123 4567.";
    public const string AccountCreated = "Account created. Log in to continue.";

    // --- Login (user-accounts spec) ---
    public const string EnterPassword = "Enter your password.";
    public const string WrongLogin = "Wrong email or password.";

    // --- Brand profile (brand-verification spec) ---
    public const string EnterBrandName = "Enter the brand name.";
    public const string EnterOwnerName = "Enter the owner's name.";
    public const string PickProvince = "Pick a province.";
    public const string WriteStory = "Write your brand's story.";
    public const string EnterDtiBnNo = "Enter the DTI business name no.";
    public const string EnterBirCorNo = "Enter the BIR COR no.";
    public const string ChooseProof = "Choose a proof image.";
    public const string ChooseOwnerId = "Choose a sample owner-ID image.";
    public const string ChooseImage = "Choose a PNG or JPG image.";
    public const string BrandStatusChanged = "Your brand's status changed while you were editing. Nothing was saved.";
    public const string BrandSaveFailed = "Your brand couldn't be saved. Nothing was changed.";

    // --- Admin decisions (brand-verification spec) ---
    public const string EnterRejectReason = "Enter a reason for rejecting this brand.";
    public const string NoLongerPending = "This brand is no longer Pending. The list has been refreshed.";

    // --- Database failures that leave the user on the same screen (ui-guidelines Section 11.3) ---
    public const string LogInFailed = "Couldn't log in. Try again.";
    public const string SignUpFailed = "Couldn't create your account. Try again.";
    public const string BrandLoadFailed = "Couldn't load your brand. Select the Brand tab again to retry.";
    public const string PendingLoadFailed =
        "Couldn't load the Pending brands. Select the Pending brands tab again to retry.";

    /// <summary>"Habi Co. approved.", "… rejected.", "… suspended." or "… reinstated.": the status line after a decision.</summary>
    public static string Decided(BrandDecision decision, string brandName) => $"{brandName} " + decision switch
    {
        BrandDecision.Approve => "approved.",
        BrandDecision.Reject => "rejected.",
        BrandDecision.Suspend => "suspended.",
        BrandDecision.Reinstate => "reinstated.",
        _ => throw new ArgumentOutOfRangeException(nameof(decision), decision, "Unknown decision."),
    };

    /// <summary>"Couldn't approve Habi Co. Try again." when the decision couldn't be stored.</summary>
    public static string DecisionFailed(BrandDecision decision, string brandName)
    {
        var verb = decision switch
        {
            BrandDecision.Approve => "approve",
            BrandDecision.Reject => "reject",
            BrandDecision.Suspend => "suspend",
            BrandDecision.Reinstate => "reinstate",
            _ => throw new ArgumentOutOfRangeException(nameof(decision), decision, "Unknown decision."),
        };
        return $"Couldn't {verb} {EndSentence(brandName)} Try again.";
    }

    // A name that closes a sentence; "Habi Co." already brings the period.
    private static string EndSentence(string name) => name.EndsWith('.') ? name : name + ".";

    /// <summary>"Use at most N characters."</summary>
    public static string TooLong(int maxLength) => $"Use at most {maxLength} characters.";

    /// <summary>
    /// A required text field: <paramref name="whenBlank"/> when it is blank after trimming, the
    /// too-long message when the trimmed text is over <paramref name="maxLength"/>.
    /// </summary>
    public static string? Text(string? value, int maxLength, string whenBlank)
    {
        var trimmed = value?.Trim() ?? "";
        if (trimmed.Length == 0)
            return whenBlank;
        return trimmed.Length > maxLength ? TooLong(maxLength) : null;
    }

    /// <summary>The trimmed email must look like name@domain.tld and fit Users.Email.</summary>
    public static string? Email(string? value)
    {
        var trimmed = value?.Trim() ?? "";
        if (trimmed.Length == 0)
            return EnterEmail;
        return trimmed.Length > FieldLimits.Email || !EmailPattern().IsMatch(trimmed) ? EmailFormat : null;
    }

    /// <summary>8 to 128 characters, counted as typed (passwords are never trimmed).</summary>
    public static string? Password(string? value)
    {
        var length = value?.Length ?? 0;
        if (length < FieldLimits.PasswordMin)
            return PasswordTooShort;
        return length > FieldLimits.PasswordMax ? TooLong(FieldLimits.PasswordMax) : null;
    }

    /// <summary>The confirmation must equal the password exactly.</summary>
    public static string? PasswordConfirm(string? password, string? confirm) =>
        string.Equals(password ?? "", confirm ?? "", StringComparison.Ordinal) ? null : PasswordsDiffer;

    /// <summary>A Philippine mobile number in a form <see cref="NormalizePhone"/> accepts.</summary>
    public static string? Phone(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return EnterPhone;
        return NormalizePhone(value) is null ? PhoneFormat : null;
    }

    /// <summary>
    /// "09" plus 9 digits, from "09…" or "+639…" with any spaces or dashes; null for anything else.
    /// </summary>
    public static string? NormalizePhone(string? value)
    {
        if (value is null)
            return null;

        var compact = value.Replace(" ", "").Replace("-", "");
        if (LocalMobile().IsMatch(compact))
            return compact;
        if (InternationalMobile().IsMatch(compact))
            return "0" + compact[3..];
        return null;
    }

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex EmailPattern();

    // [0-9], not \d: \d also matches full-width and other Unicode digits. \z, not $: $ allows a trailing \n.
    [GeneratedRegex(@"^09[0-9]{9}\z")]
    private static partial Regex LocalMobile();

    [GeneratedRegex(@"^\+639[0-9]{9}\z")]
    private static partial Regex InternationalMobile();
}
