using System.Globalization;
using TatakPinoy.Rules;

namespace TatakPinoy.Tests.Rules;

public class DisplayFormatTests
{
    [Fact]
    public void Money_has_the_peso_sign_thousands_comma_and_two_decimals() =>
        Assert.Equal("₱1,250.00", DisplayFormat.Money(1250m));

    [Fact]
    public void Money_ignores_the_current_culture()
    {
        var saved = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("de-DE");
            Assert.Equal("₱1,250.00", DisplayFormat.Money(1250m));
        }
        finally
        {
            CultureInfo.CurrentCulture = saved;
        }
    }

    [Fact]
    public void MoneyOrDash_shows_an_em_dash_while_unknown() =>
        Assert.Equal("—", DisplayFormat.MoneyOrDash(null));

    [Fact]
    public void MoneyOrDash_shows_money_when_known() =>
        Assert.Equal("₱60.00", DisplayFormat.MoneyOrDash(60m));

    [Fact]
    public void DateTimeText_is_24_hour_iso_to_the_minute() =>
        Assert.Equal("2026-12-03 14:05", DisplayFormat.DateTimeText(new DateTime(2026, 12, 3, 14, 5, 59)));

    [Fact]
    public void DateText_is_iso() =>
        Assert.Equal("2026-12-03", DisplayFormat.DateText(new DateOnly(2026, 12, 3)));

    [Theory]
    [InlineData(4.5, 12, "4.5 ★ (12 buyers)")]
    [InlineData(5.0, 1, "5.0 ★ (1 buyer)")]
    public void Rating_shows_one_decimal_the_star_and_the_buyer_count(double average, int buyers, string expected) =>
        Assert.Equal(expected, DisplayFormat.Rating((decimal)average, buyers));

    [Fact]
    public void Rating_without_reviews() =>
        Assert.Equal("No reviews yet", DisplayFormat.Rating(null, 0));
}
