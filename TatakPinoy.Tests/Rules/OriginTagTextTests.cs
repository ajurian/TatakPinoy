using TatakPinoy.Models;

namespace TatakPinoy.Tests.Rules;

public class OriginTagTextTests
{
    [Theory]
    [InlineData(OriginTag.PhMade, "PH-Made")]
    [InlineData(OriginTag.PhDesigned, "PH-Designed")]
    [InlineData(OriginTag.DisclosedImport, "Disclosed Import")]
    public void Each_tag_has_one_text_both_ways(OriginTag tag, string text)
    {
        Assert.Equal(text, OriginTagText.ToText(tag));
        Assert.Equal(tag, OriginTagText.Parse(text));
    }

    [Theory]
    [InlineData("PH Made")]
    [InlineData("ph-made")]
    [InlineData("PhMade")]
    [InlineData("")]
    public void Wrong_spelling_is_refused(string text) =>
        Assert.Throws<ArgumentException>(() => OriginTagText.Parse(text));

    [Fact]
    public void All_texts_are_the_three_appendix_a_tags() =>
        Assert.Equal(["PH-Made", "PH-Designed", "Disclosed Import"], OriginTagText.All);
}
