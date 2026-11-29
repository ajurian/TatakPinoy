using TatakPinoy.Rules;

namespace TatakPinoy.Tests.Rules;

public class ReviewQualityCheckTests
{
    private const string RateBoth = "Rate both the product and the delivery.";
    private const string Stretched = "Avoid stretched words like 'gandaaaaa'.";
    private const string TellOthers = "Tell others about the fit, material or quality.";

    // 40 characters of real description; every check passes.
    private const string Forty = "Makapal ang tela at maayos ang tahi nito";

    private static ReviewQualityResult Check(string text, int? product = 5, int? delivery = 4) =>
        ReviewQualityCheck.Evaluate(product, delivery, text);

    private static void AssertHint(string expected, ReviewQualityResult result)
    {
        Assert.False(result.Passed);
        Assert.Equal(expected, result.Hint);
    }

    // --- Order of checks ---

    [Fact]
    public void First_failing_check_wins() =>
        AssertHint(RateBoth, Check("ok", product: null, delivery: null));

    [Fact]
    public void Good_review_passes_with_no_hint()
    {
        var result = Check("Maayos ang tahi at makapal ang tela, sakto ang sukat sa akin.");

        Assert.True(result.Passed);
        Assert.Null(result.Hint);
    }

    // --- Check 1: both ratings ---

    [Theory]
    [InlineData(5, null)]
    [InlineData(null, 3)]
    [InlineData(6, 3)]
    [InlineData(5, 0)]
    public void Both_ratings_must_be_chosen_from_1_to_5(int? product, int? delivery) =>
        AssertHint(RateBoth, Check(Forty, product, delivery));

    // --- Check 2: at least 40 characters after trimming ---

    [Fact]
    public void Thirty_nine_characters_needs_one_more()
    {
        var text = Forty[..39];
        Assert.Equal(39, text.Length);

        AssertHint("Write at least 40 characters (1 more).", Check(text));
    }

    [Fact]
    public void Forty_characters_passes()
    {
        Assert.Equal(40, Forty.Length);

        Assert.True(Check(Forty).Passed);
    }

    [Fact]
    public void Surrounding_spaces_do_not_count()
    {
        var thirty = "Makapal ang tela at maayos ang";
        Assert.Equal(30, thirty.Length);

        AssertHint("Write at least 40 characters (10 more).", Check(thirty + new string(' ', 20)));
        AssertHint("Write at least 40 characters (10 more).", Check("   " + thirty));
    }

    // --- Check 3: no letter 5 or more times in a row ---

    [Fact]
    public void Five_repeated_letters_fail() =>
        AssertHint(Stretched, Check("Sobrang gandaaaaa ng tela, makapal at maayos ang tahi nito."));

    [Fact]
    public void Four_repeated_letters_pass() =>
        Assert.True(Check("Sobrang gandaaaa ng tela, makapal at maayos ang tahi nito.").Passed);

    [Fact]
    public void Mixed_case_run_still_counts() =>
        AssertHint(Stretched, Check("Sobrang GandaAaAa ng tela, makapal at maayos ang tahi nito."));

    [Fact]
    public void Digits_and_punctuation_runs_are_allowed() =>
        Assert.True(Check("Nabili ko ng ₱100000 ang lima..... pero sulit, makapal ang tela at maayos ang tahi.").Passed);

    // --- Check 4: something left after the filler phrases ---

    [Fact]
    public void Us_05_filler_only_review_fails()
    {
        const string text = "mabilis dumating, maayos packaging, salamat rider!";
        Assert.Equal(50, text.Length);

        AssertHint(TellOthers, Check(text));
    }

    [Fact]
    public void Whole_phrases_only_so_maayos_ang_tahi_stays()
    {
        // After the two filler phrases go, "maayos ang tahi ng damit" leaves exactly 20 letters.
        // Removing single words such as "maayos" would drop it below 20.
        Assert.True(Check("Salamat po, thank you seller, maayos ang tahi ng damit.").Passed);
    }

    [Fact]
    public void Phrase_inside_a_longer_word_is_not_removed()
    {
        // "quality seller ito talaga" leaves 22 letters; eating "ty seller" from it would leave 14.
        Assert.True(Check("Salamat po, thank you seller, quality seller ito talaga.").Passed);
    }

    [Fact]
    public void Capitals_and_punctuation_are_ignored_when_matching()
    {
        // Both phrases must be removed, leaving "makapal ang tela": 14 letters, under 20.
        AssertHint(TellOthers, Check("SALAMAT PO!!! Thank-you seller, makapal ang tela."));
    }

    [Fact]
    public void Enough_real_text_remains_after_filler() =>
        Assert.True(Check("Salamat po! Makapal ang tela at hindi kumukupas ang kulay.").Passed);

    [Theory]
    [InlineData("mabilis dumating")]
    [InlineData("mabilis ang delivery")]
    [InlineData("fast delivery")]
    [InlineData("fast shipping")]
    [InlineData("maayos packaging")]
    [InlineData("maayos ang packaging")]
    [InlineData("well packed")]
    [InlineData("thank you seller")]
    [InlineData("thank u seller")]
    [InlineData("ty seller")]
    [InlineData("salamat seller")]
    [InlineData("salamat po")]
    [InlineData("salamat rider")]
    [InlineData("thank you rider")]
    [InlineData("di pa nagagamit")]
    [InlineData("hindi pa nagagamit")]
    [InlineData("order received")]
    [InlineData("item received")]
    [InlineData("will order again")]
    [InlineData("highly recommended")]
    [InlineData("legit seller")]
    public void Each_appendix_a_phrase_is_filler(string phrase)
    {
        var text = phrase;
        while (text.Length < 40)
            text += ", " + phrase;

        AssertHint(TellOthers, Check(text));
    }
}
