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

    // − is the minus sign, not the hyphen a keyboard types.
    [Theory]
    [InlineData(-25, "−₱25.00")]
    [InlineData(-1250, "−₱1,250.00")]
    [InlineData(0, "₱0.00")]
    public void Money_below_zero_puts_the_minus_sign_before_the_peso_sign(int amount, string expected) =>
        Assert.Equal(expected, DisplayFormat.Money(amount));

    [Fact]
    public void MoneyOrDash_shows_an_em_dash_while_unknown() =>
        Assert.Equal("—", DisplayFormat.MoneyOrDash(null));

    [Fact]
    public void MoneyOrDash_shows_money_when_known() =>
        Assert.Equal("₱60.00", DisplayFormat.MoneyOrDash(60m));

    [Theory]
    [InlineData("43.8", "43.8%")]
    [InlineData("18.45", "18.5%")]
    [InlineData("-25", "−25.0%")]
    [InlineData("0", "0.0%")]
    [InlineData("-0.04", "0.0%")]
    public void Percent_has_one_decimal_and_the_sign_of_the_rounded_value(string percent, string expected) =>
        Assert.Equal(expected, DisplayFormat.Percent(decimal.Parse(percent, CultureInfo.InvariantCulture)));

    [Fact]
    public void Percent_shows_an_em_dash_while_unknown() =>
        Assert.Equal("—", DisplayFormat.Percent(null));

    [Fact]
    public void Percent_ignores_the_current_culture()
    {
        var saved = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("de-DE");
            Assert.Equal("43.8%", DisplayFormat.Percent(43.8m));
        }
        finally
        {
            CultureInfo.CurrentCulture = saved;
        }
    }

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

    [Theory]
    [InlineData(4.5, 12, "4.5 stars from 12 buyers")]
    [InlineData(5.0, 1, "5.0 stars from 1 buyer")]
    public void RatingSpoken_reads_the_average_and_buyers(double average, int buyers, string expected) =>
        Assert.Equal(expected, DisplayFormat.RatingSpoken((decimal)average, buyers));

    [Fact]
    public void RatingSpoken_without_reviews() =>
        Assert.Equal("No reviews yet", DisplayFormat.RatingSpoken(null, 0));

    [Fact]
    public void Rating_rounds_to_one_decimal() =>
        Assert.Equal("4.3 ★ (3 buyers)", DisplayFormat.Rating(13m / 3m, 3));

    [Theory]
    [InlineData(12, "12 in stock")]
    [InlineData(1, "1 in stock")]
    [InlineData(0, "Out of stock")]
    [InlineData(1250, "1,250 in stock")]
    public void Stock_states_the_count_or_Out_of_stock(int stock, string expected) =>
        Assert.Equal(expected, DisplayFormat.Stock(stock));

    [Theory]
    [InlineData(24, "24 products")]
    [InlineData(1, "1 product")]
    [InlineData(0, "0 products")]
    public void Count_uses_the_singular_for_one(int count, string expected) =>
        Assert.Equal(expected, DisplayFormat.Count(count, "product", "products"));

    [Fact]
    public void RegionLabel_is_name_then_code() =>
        Assert.Equal("Cordillera Administrative Region (CAR)",
            DisplayFormat.RegionLabel(Regions.All.Single(r => r.Code == "CAR")));

    [Fact]
    public void BasedIn_names_the_province_and_region() =>
        Assert.Equal("Based in Benguet, Cordillera Administrative Region (CAR)",
            DisplayFormat.BasedIn("Benguet", "CAR"));
}
