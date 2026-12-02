using System.Globalization;
using TatakPinoy.Rules;

namespace TatakPinoy.Tests.Rules;

/// <summary>
/// The margin calculator's three boxes: how an amount may be typed, each box's error, and when a result shows
/// (FR-31). Expected texts and amounts are copied from the margin-calculator spec.
/// </summary>
public class MarginChecksTests
{
    private const string FormatError = "Enter an amount like 1,250.00.";
    private const string LimitError = "Enter ₱100,000.00 or less.";

    // Price 1250, product cost 600, packaging cost 40.
    private static readonly MarginResult Profit = new(62.50m, 547.50m, 43.8m);

    [Theory]
    [InlineData("1250")]
    [InlineData("1,250")]
    [InlineData(" 1250.00 ")]
    [InlineData("₱1,250.00")]
    [InlineData("₱ 1 250")]
    public void The_same_amount_typed_different_ways_gives_the_same_result(string price) =>
        Assert.Equal(new MarginCheck(null, null, null, Profit), MarginChecks.Check(price, "600", "40"));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("₱")]
    public void A_blank_box_has_no_error_and_waits(string? blank)
    {
        var waiting = new MarginCheck(null, null, null, null);

        Assert.Equal(waiting, MarginChecks.Check(blank, "600", "40"));
        Assert.Equal(waiting, MarginChecks.Check("1250", blank, "40"));
        Assert.Equal(waiting, MarginChecks.Check("1250", "600", blank));
    }

    [Fact]
    public void A_cost_of_0_is_filled_in() =>
        Assert.Equal(new MarginCheck(null, null, null, new MarginResult(62.50m, 587.50m, 47m)),
            MarginChecks.Check("1250", "600", "0"));

    [Theory]
    [InlineData("abc")]
    [InlineData("-50")]
    [InlineData("10.555")]
    [InlineData("1e3")]
    [InlineData(".")]
    public void Text_that_is_no_amount_gives_the_error_on_its_own_box_only(string bad)
    {
        Assert.Equal(new MarginCheck(FormatError, null, null, null), MarginChecks.Check(bad, "600", "40"));
        Assert.Equal(new MarginCheck(null, FormatError, null, null), MarginChecks.Check("1250", bad, "40"));
        Assert.Equal(new MarginCheck(null, null, FormatError, null), MarginChecks.Check("1250", "600", bad));
    }

    [Fact]
    public void A_trailing_zero_is_not_a_third_decimal()
    {
        var check = MarginChecks.Check("10.500", "0", "0");

        Assert.Null(check.PriceError);
        Assert.Equal(9.97m, check.Result?.NetProfit);
    }

    [Fact]
    public void Two_bad_boxes_show_two_errors() =>
        Assert.Equal(new MarginCheck(FormatError, null, FormatError, null), MarginChecks.Check("abc", "600", "-1"));

    [Fact]
    public void The_highest_amount_is_accepted() =>
        Assert.Equal(new MarginCheck(null, null, null, new MarginResult(5000m, 95000m, 95m)),
            MarginChecks.Check("100000", "0", "0"));

    [Theory]
    [InlineData("100000.01")]
    [InlineData("12345678901234567890")]
    public void An_amount_above_the_limit_gives_the_limit_error(string tooHigh)
    {
        Assert.Equal(new MarginCheck(LimitError, null, null, null), MarginChecks.Check(tooHigh, "600", "40"));
        Assert.Equal(new MarginCheck(null, LimitError, null, null), MarginChecks.Check("1250", tooHigh, "40"));
        Assert.Equal(new MarginCheck(null, null, LimitError, null), MarginChecks.Check("1250", "600", tooHigh));
    }

    [Fact]
    public void Amounts_read_the_same_under_another_culture()
    {
        var saved = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("de-DE");
            Assert.Equal(new MarginCheck(null, null, null, Profit), MarginChecks.Check("1,250.00", "600.00", "40.00"));
        }
        finally
        {
            CultureInfo.CurrentCulture = saved;
        }
    }
}
