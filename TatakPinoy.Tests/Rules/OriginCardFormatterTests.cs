using System.Globalization;
using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.Tests.Rules;

/// <summary>The origin card text of SRS Section 5, exactly as the origin-card spec writes it.</summary>
public class OriginCardFormatterTests
{
    private static readonly DateOnly Dec3 = new(2026, 12, 3);

    private static readonly OriginCardFacts HabiCo =
        new("TP-000123", "Habi Co.", BrandStatus.Approved, OriginTag.PhMade, "Benguet", "CAR");

    private static string[] Lines(string card) => card.Split('\n');

    [Fact]
    public void Format_gives_the_Section_5_example_exactly()
    {
        const string expected =
            "TATAK PINOY ORIGIN CARD\n" +
            "Code: TP-000123\n" +
            "Brand: Habi Co. — Verified Filipino-Owned\n" +
            "Origin: PH-Made — Benguet\n" +
            "Brand region: CAR\n" +
            "Status as of: 2026-12-03\n" +
            "Check this code in the Tatak Pinoy app for the current status.";

        Assert.Equal(expected, OriginCardFormatter.Format(HabiCo, Dec3));
    }

    [Fact]
    public void Format_has_seven_lines_and_no_carriage_returns()
    {
        var card = OriginCardFormatter.Format(HabiCo, Dec3);

        Assert.Equal(7, Lines(card).Length);
        Assert.DoesNotContain('\r', card);
    }

    [Theory]
    [InlineData(OriginTag.PhDesigned, "Vietnam", "Origin: PH-Designed — Made in Vietnam")]
    [InlineData(OriginTag.DisclosedImport, "China", "Origin: Disclosed Import — Made in China")]
    [InlineData(OriginTag.PhMade, "Benguet", "Origin: PH-Made — Benguet")]
    public void Origin_line_states_where_it_was_made(OriginTag tag, string madeIn, string expected)
    {
        var card = OriginCardFormatter.Format(HabiCo with { OriginTag = tag, MadeIn = madeIn }, Dec3);

        Assert.Equal(expected, Lines(card)[3]);
    }

    [Theory]
    [InlineData(BrandStatus.Approved, "Brand: Habi Co. — Verified Filipino-Owned")]
    [InlineData(BrandStatus.Pending, "Brand: Habi Co. — Pending verification")]
    [InlineData(BrandStatus.Rejected, "Brand: Habi Co. — Rejected")]
    [InlineData(BrandStatus.Suspended, "Brand: Habi Co. — Suspended")]
    public void Brand_line_shows_the_brand_status(BrandStatus status, string expected)
    {
        var card = OriginCardFormatter.Format(HabiCo with { BrandStatus = status }, Dec3);

        Assert.Equal(expected, Lines(card)[2]);
    }

    [Theory]
    [InlineData("de-DE")]
    [InlineData("ar-SA")]
    [InlineData("th-TH")]
    public void Date_ignores_the_PCs_regional_settings(string culture)
    {
        var saved = (CultureInfo.CurrentCulture, CultureInfo.CurrentUICulture);
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = new CultureInfo(culture);

            Assert.Equal("Status as of: 2026-12-03", Lines(OriginCardFormatter.Format(HabiCo, Dec3))[5]);
        }
        finally
        {
            (CultureInfo.CurrentCulture, CultureInfo.CurrentUICulture) = saved;
        }
    }

    [Fact]
    public void NotFound_names_the_code_as_entered()
    {
        Assert.Equal("No product has the code TP-000999.", OriginCardFormatter.NotFound("TP-000999"));
        Assert.Equal("No product has the code TP-123.", OriginCardFormatter.NotFound("TP-123"));
    }
}
