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
}
