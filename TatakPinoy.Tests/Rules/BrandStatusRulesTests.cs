using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.Tests.Rules;

/// <summary>The ADR-0006 save table, the field diff and the Admin's decisions (SRS Section 5).</summary>
public class BrandStatusRulesTests
{
    private static readonly BrandProfile Before = new(
        "Habi Co.", "Liza Bautista", "Benguet", "Woven in La Trinidad.", "Images/logos/a.png",
        "DTI-BN-2024-118204", "BIR-COR-104-552-781-000", "Images/proofs/a.png", "Images/ids/a.png");

    // --- Save: the ADR-0006 table ---

    [Fact]
    public void New_brand_is_a_submission_to_Pending() =>
        Assert.Equal(new BrandSave(BrandStatus.Pending, IsSubmission: true), BrandStatusRules.Save(null, null, Before));

    [Theory]
    [InlineData(BrandStatus.Pending)]
    [InlineData(BrandStatus.Rejected)]
    public void Pending_or_Rejected_resubmits_to_Pending_even_unchanged(BrandStatus current) =>
        Assert.Equal(new BrandSave(BrandStatus.Pending, true), BrandStatusRules.Save(current, Before, Before));

    [Fact]
    public void Approved_with_a_Verified_field_changed_goes_back_to_Pending() =>
        Assert.Equal(new BrandSave(BrandStatus.Pending, true),
            BrandStatusRules.Save(BrandStatus.Approved, Before, Before with { Province = "Ifugao" }));

    [Theory]
    [InlineData(BrandStatus.Approved)]
    [InlineData(BrandStatus.Suspended)]
    public void Story_and_logo_edits_keep_Approved_and_Suspended(BrandStatus current)
    {
        var after = Before with { Story = "A new story.", LogoPath = @"C:\Pictures\new-logo.png" };

        Assert.Equal(new BrandSave(current, false), BrandStatusRules.Save(current, Before, after));
    }

    [Theory]
    [InlineData(BrandStatus.Approved)]
    [InlineData(BrandStatus.Suspended)]
    public void Approved_or_Suspended_unchanged_is_not_a_submission(BrandStatus current) =>
        Assert.Equal(new BrandSave(current, false), BrandStatusRules.Save(current, Before, Before));

    [Fact]
    public void Suspended_with_a_Verified_field_changed_throws() =>
        Assert.Throws<InvalidOperationException>(() =>
            BrandStatusRules.Save(BrandStatus.Suspended, Before, Before with { BrandName = "Habi" }));

    public static TheoryData<BrandProfile> EachVerifiedFieldChanged() =>
    [
        Before with { BrandName = "Habi Weaves" },
        Before with { OwnerName = "Liza B. Bautista" },
        Before with { Province = "Ifugao" },
        Before with { DtiBnNo = "DTI-BN-2024-999999" },
        Before with { BirCorNo = "BIR-COR-999-999-999-000" },
        Before with { ProofImagePath = @"C:\Pictures\proof.png" },
        Before with { OwnerIdImagePath = @"C:\Pictures\id.png" },
    ];

    [Theory]
    [MemberData(nameof(EachVerifiedFieldChanged))]
    public void Each_Verified_field_makes_an_Approved_brand_Pending(BrandProfile after) =>
        Assert.Equal(new BrandSave(BrandStatus.Pending, true), BrandStatusRules.Save(BrandStatus.Approved, Before, after));

    // --- ChangedFields, IsVerified, DescribeChanges ---

    [Fact]
    public void Surrounding_spaces_are_not_a_change() =>
        Assert.Empty(BrandStatusRules.ChangedFields(Before,
            Before with { BrandName = "  Habi Co. ", Story = "Woven in La Trinidad.  " }));

    [Fact]
    public void Missing_logo_and_blank_logo_are_the_same() =>
        Assert.Empty(BrandStatusRules.ChangedFields(Before with { LogoPath = null }, Before with { LogoPath = " " }));

    [Fact]
    public void A_new_image_path_is_a_change() =>
        Assert.Equal([BrandField.ProofImage],
            BrandStatusRules.ChangedFields(Before, Before with { ProofImagePath = @"C:\Pictures\same-picture.png" }));

    [Fact]
    public void Changed_fields_come_in_enum_order() =>
        Assert.Equal([BrandField.BrandName, BrandField.Province, BrandField.Story, BrandField.ProofImage],
            BrandStatusRules.ChangedFields(Before, Before with
            {
                ProofImagePath = "x.png", Story = "New.", Province = "Ifugao", BrandName = "Habi",
            }));

    [Theory]
    [InlineData(BrandField.BrandName, true)]
    [InlineData(BrandField.OwnerName, true)]
    [InlineData(BrandField.Province, true)]
    [InlineData(BrandField.Story, false)]
    [InlineData(BrandField.Logo, false)]
    [InlineData(BrandField.DtiBnNo, true)]
    [InlineData(BrandField.BirCorNo, true)]
    [InlineData(BrandField.ProofImage, true)]
    [InlineData(BrandField.OwnerIdImage, true)]
    public void Verified_fields_are_the_seven_the_admin_checks(BrandField field, bool verified) =>
        Assert.Equal(verified, BrandStatusRules.IsVerified(field));

    [Fact]
    public void DescribeChanges_one_field() =>
        Assert.Equal("province", BrandStatusRules.DescribeChanges([BrandField.Province]));

    [Fact]
    public void DescribeChanges_two_fields() =>
        Assert.Equal("province and proof image",
            BrandStatusRules.DescribeChanges([BrandField.Province, BrandField.ProofImage]));

    [Fact]
    public void DescribeChanges_three_fields() =>
        Assert.Equal("brand name, province and proof image",
            BrandStatusRules.DescribeChanges([BrandField.BrandName, BrandField.Province, BrandField.ProofImage]));

    [Fact]
    public void DescribeChanges_names_every_Verified_field() =>
        Assert.Equal("brand name, owner name, province, DTI no., BIR COR no., proof image and owner-ID image",
            BrandStatusRules.DescribeChanges(Enum.GetValues<BrandField>().Where(BrandStatusRules.IsVerified)));

    // --- Locking and decisions ---

    [Theory]
    [InlineData(BrandStatus.Pending, true)]
    [InlineData(BrandStatus.Approved, true)]
    [InlineData(BrandStatus.Rejected, true)]
    [InlineData(BrandStatus.Suspended, false)]
    public void Verified_fields_lock_only_while_Suspended(BrandStatus current, bool editable) =>
        Assert.Equal(editable, BrandStatusRules.CanEditVerifiedFields(current));

    public static TheoryData<BrandStatus, BrandDecision> AllowedDecisions() => new()
    {
        { BrandStatus.Pending, BrandDecision.Approve },
        { BrandStatus.Pending, BrandDecision.Reject },
        { BrandStatus.Approved, BrandDecision.Suspend },
        { BrandStatus.Suspended, BrandDecision.Reinstate },
    };

    [Fact]
    public void Allows_exactly_the_four_section_5_decisions()
    {
        var allowed = AllowedDecisions().Select(row => ((BrandStatus)row[0], (BrandDecision)row[1])).ToHashSet();

        foreach (var status in Enum.GetValues<BrandStatus>())
            foreach (var decision in Enum.GetValues<BrandDecision>())
                Assert.Equal(allowed.Contains((status, decision)), BrandStatusRules.Allows(status, decision));
    }

    [Theory]
    [InlineData(BrandDecision.Approve, false)]
    [InlineData(BrandDecision.Reject, true)]
    [InlineData(BrandDecision.Suspend, true)]
    [InlineData(BrandDecision.Reinstate, true)]
    public void Every_decision_but_Approve_requires_a_reason(BrandDecision decision, bool required) =>
        Assert.Equal(required, BrandStatusRules.RequiresReason(decision));

    [Fact]
    public void Approve_gives_Approved_and_clears_the_reason() =>
        Assert.Equal(new BrandStatusChange(BrandStatus.Approved, null),
            BrandStatusRules.Decide(BrandStatus.Pending, BrandDecision.Approve, "ignored text"));

    [Theory]
    [InlineData(BrandStatus.Pending, BrandDecision.Reject, BrandStatus.Rejected)]
    [InlineData(BrandStatus.Approved, BrandDecision.Suspend, BrandStatus.Suspended)]
    [InlineData(BrandStatus.Suspended, BrandDecision.Reinstate, BrandStatus.Approved)]
    public void Decisions_with_a_reason_store_it_trimmed(BrandStatus current, BrandDecision decision, BrandStatus next) =>
        Assert.Equal(new BrandStatusChange(next, "Proof image is unreadable"),
            BrandStatusRules.Decide(current, decision, "  Proof image is unreadable "));

    [Theory]
    [InlineData(BrandDecision.Reject, BrandStatus.Pending)]
    [InlineData(BrandDecision.Suspend, BrandStatus.Approved)]
    [InlineData(BrandDecision.Reinstate, BrandStatus.Suspended)]
    public void A_blank_reason_throws(BrandDecision decision, BrandStatus current)
    {
        Assert.Throws<ArgumentException>(() => BrandStatusRules.Decide(current, decision, null));
        Assert.Throws<ArgumentException>(() => BrandStatusRules.Decide(current, decision, "   "));
    }

    [Theory]
    [InlineData(BrandStatus.Approved)]
    [InlineData(BrandStatus.Rejected)]
    [InlineData(BrandStatus.Suspended)]
    public void Approve_is_refused_unless_Pending(BrandStatus current) =>
        Assert.Throws<InvalidOperationException>(() => BrandStatusRules.Decide(current, BrandDecision.Approve, null));
}
