using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.Tests.Rules;

/// <summary>What a Rebrand report needs and allows (rebrand-reports and report-resolution specs).</summary>
public class ReportRulesTests
{
    // --- The Buyer's note ---

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(" \r\n ")]
    public void A_blank_note_is_refused(string? note) =>
        Assert.Equal("Tell the admin what you noticed.", ReportRules.CheckNote(note));

    [Fact]
    public void A_note_may_have_1000_characters_after_trimming()
    {
        Assert.Null(ReportRules.CheckNote("Sole says Made in Vietnam."));
        Assert.Null(ReportRules.CheckNote("  " + new string('x', 1000) + "  "));
        Assert.Equal("Use at most 1000 characters.", ReportRules.CheckNote(new string('x', 1001)));
    }

    // --- What an Open report allows ---

    // Every report status, Brand status and product state (null is a brand report).
    private static IEnumerable<ReportFacts> AllFacts() =>
        from status in Enum.GetValues<ReportStatus>()
        from brand in Enum.GetValues<BrandStatus>()
        from product in new bool?[] { null, false, true }
        select new ReportFacts(status, brand, product);

    [Fact]
    public void A_resolved_report_allows_nothing() =>
        Assert.All(AllFacts().Where(f => f.Status != ReportStatus.Open), facts =>
            Assert.All(Enum.GetValues<ReportDecision>(), d => Assert.False(ReportRules.Allows(facts, d))));

    [Fact]
    public void Dismiss_is_allowed_on_every_Open_report() =>
        Assert.All(AllFacts().Where(f => f.Status == ReportStatus.Open),
            facts => Assert.True(ReportRules.Allows(facts, ReportDecision.Dismiss)));

    [Theory]
    [InlineData(null, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public void SuspendProduct_needs_a_product_that_is_not_suspended(bool? productSuspended, bool allowed) =>
        Assert.All(Enum.GetValues<BrandStatus>(), brand => Assert.Equal(allowed,
            ReportRules.Allows(new ReportFacts(ReportStatus.Open, brand, productSuspended), ReportDecision.SuspendProduct)));

    [Theory]
    [InlineData(BrandStatus.Approved, true)]
    [InlineData(BrandStatus.Pending, false)]
    [InlineData(BrandStatus.Rejected, false)]
    [InlineData(BrandStatus.Suspended, false)]
    public void SuspendBrand_needs_an_Approved_brand(BrandStatus brand, bool allowed) =>
        Assert.All(new bool?[] { null, false, true }, product => Assert.Equal(allowed,
            ReportRules.Allows(new ReportFacts(ReportStatus.Open, brand, product), ReportDecision.SuspendBrand)));

    [Fact]
    public void A_blocked_choice_says_why_and_an_allowed_one_says_nothing()
    {
        var suspendedProduct = new ReportFacts(ReportStatus.Open, BrandStatus.Approved, true);
        var pendingBrand = new ReportFacts(ReportStatus.Open, BrandStatus.Pending, false);

        Assert.Equal("Already suspended by admin", ReportRules.BlockedNote(suspendedProduct, ReportDecision.SuspendProduct));
        Assert.Equal("Only an Approved brand can be suspended",
            ReportRules.BlockedNote(pendingBrand, ReportDecision.SuspendBrand));
        Assert.Null(ReportRules.BlockedNote(suspendedProduct, ReportDecision.SuspendBrand));
        Assert.Null(ReportRules.BlockedNote(pendingBrand, ReportDecision.SuspendProduct));
        Assert.Null(ReportRules.BlockedNote(pendingBrand, ReportDecision.Dismiss));
    }

    [Theory]
    [InlineData(ReportDecision.Dismiss, false, null)]
    [InlineData(ReportDecision.SuspendProduct, false, AdminAction.SuspendProduct)]
    [InlineData(ReportDecision.SuspendBrand, true, AdminAction.SuspendBrand)]
    public void Only_suspending_a_brand_needs_a_reason_and_Dismiss_has_no_action(
        ReportDecision decision, bool needsReason, AdminAction? action)
    {
        Assert.Equal(needsReason, ReportRules.RequiresReason(decision));
        Assert.Equal(action, ReportRules.ActionFor(decision));
    }

    // --- Reinstating ---

    [Fact]
    public void Only_a_resolved_report_of_a_Suspended_brand_can_reinstate_it() =>
        Assert.All(AllFacts(), facts => Assert.Equal(
            facts is { Status: ReportStatus.Dismissed or ReportStatus.Actioned, Brand: BrandStatus.Suspended },
            ReportRules.CanReinstate(facts)));

    // The form disables a choice by its note, so on every Open report the note and Allows must agree.
    [Fact]
    public void On_an_Open_report_every_refused_choice_has_a_note_except_the_hidden_one() =>
        Assert.All(AllFacts().Where(f => f.Status == ReportStatus.Open), facts =>
            Assert.All(Enum.GetValues<ReportDecision>(), decision =>
            {
                var hidden = decision == ReportDecision.SuspendProduct && facts.ProductSuspended is null;
                Assert.Equal(ReportRules.Allows(facts, decision) || hidden, ReportRules.BlockedNote(facts, decision) is null);
            }));
}
