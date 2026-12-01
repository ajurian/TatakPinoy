using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.Tests.Rules;

/// <summary>
/// The pure decisions around a review (review-posting and review-replies specs, design §1): the
/// Review cell, the discard question, the reply check and filter, and StarRating's value steps.
/// </summary>
public class ReviewRulesTests
{
    // --- CellFor: US-05 criterion 1 ---

    [Theory]
    [InlineData(false, ReviewCell.Review)]
    [InlineData(true, ReviewCell.Reviewed)]
    public void A_completed_order_item_offers_review_until_reviewed(bool reviewed, ReviewCell expected)
    {
        Assert.Equal(expected, ReviewRules.CellFor(OrderStatus.Completed, reviewed));
    }

    [Theory]
    [InlineData(OrderStatus.Placed, false)]
    [InlineData(OrderStatus.Placed, true)]
    [InlineData(OrderStatus.Packed, false)]
    [InlineData(OrderStatus.Packed, true)]
    [InlineData(OrderStatus.Shipped, false)]
    [InlineData(OrderStatus.Shipped, true)]
    [InlineData(OrderStatus.Delivered, false)]
    [InlineData(OrderStatus.Delivered, true)]
    [InlineData(OrderStatus.Cancelled, false)]
    [InlineData(OrderStatus.Cancelled, true)]
    public void No_other_status_shows_a_review_cell(OrderStatus status, bool reviewed)
    {
        Assert.Equal(ReviewCell.None, ReviewRules.CellFor(status, reviewed));
    }

    // --- HasEntries: whether cancelling asks "Discard this review?" ---

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void A_fresh_form_has_no_entries(string text)
    {
        Assert.False(ReviewRules.HasEntries(null, null, text));
    }

    [Theory]
    [InlineData(3, null, "")]
    [InlineData(null, 2, "")]
    [InlineData(null, null, "M")]
    [InlineData(5, 5, "Maganda")]
    public void Any_rating_or_text_counts_as_an_entry(int? product, int? delivery, string text)
    {
        Assert.True(ReviewRules.HasEntries(product, delivery, text));
    }

    // --- CheckReply and CanReply ---

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\r\n")]
    public void A_blank_reply_is_refused(string reply)
    {
        Assert.Equal("Write a reply before posting.", ReviewRules.CheckReply(reply));
    }

    [Fact]
    public void A_reply_with_text_passes()
    {
        Assert.Null(ReviewRules.CheckReply("Salamat po!"));
    }

    [Fact]
    public void Only_an_unanswered_review_can_be_replied_to()
    {
        Assert.True(ReviewRules.CanReply(Review(1, reply: null)));
        Assert.False(ReviewRules.CanReply(Review(1, reply: "Salamat po!")));
    }

    // --- Filter: "Only reviews without a reply" ---

    [Fact]
    public void Unticked_keeps_every_review_in_order()
    {
        var reviews = new[] { Review(3, "Salamat!"), Review(2, null), Review(1, null) };

        Assert.Equal([3, 2, 1], ReviewRules.Filter(reviews, onlyUnanswered: false).Select(r => r.ReviewId));
    }

    [Fact]
    public void Ticked_keeps_only_unanswered_reviews_in_order()
    {
        var reviews = new[] { Review(3, null), Review(2, "Salamat!"), Review(1, null) };

        Assert.Equal([3, 1], ReviewRules.Filter(reviews, onlyUnanswered: true).Select(r => r.ReviewId));
    }

    [Fact]
    public void Ticked_still_keeps_the_review_just_replied_to_in_its_place()
    {
        var reviews = new[] { Review(3, null), Review(2, "Salamat!"), Review(1, null) };

        Assert.Equal([3, 2, 1], ReviewRules.Filter(reviews, onlyUnanswered: true, keepId: 2).Select(r => r.ReviewId));
    }

    [Fact]
    public void Ticked_over_an_all_replied_list_is_empty()
    {
        var reviews = new[] { Review(2, "Salamat!"), Review(1, "Thank you!") };

        Assert.Empty(ReviewRules.Filter(reviews, onlyUnanswered: true));
    }

    // --- FirstLine: the grid's Text column ---

    [Theory]
    [InlineData("Line one\r\nLine two", "Line one")]
    [InlineData("Line one\nLine two", "Line one")]
    [InlineData("  Only line  ", "Only line")]
    [InlineData("", "")]
    public void First_line_stops_at_the_first_line_break_and_trims(string text, string expected)
    {
        Assert.Equal(expected, ReviewRules.FirstLine(text));
    }

    // --- Click and Step: StarRating's value logic ---

    [Theory]
    [InlineData(null, 3, 3)]
    [InlineData(3, 3, null)]
    [InlineData(3, 5, 5)]
    public void Clicking_the_chosen_star_again_clears_it(int? current, int star, int? expected)
    {
        Assert.Equal(expected, ReviewRules.Click(current, star));
    }

    [Theory]
    [InlineData(null, 1, 1)]
    [InlineData(null, -1, 1)]
    [InlineData(5, 1, 5)]
    [InlineData(1, -1, 1)]
    [InlineData(3, -1, 2)]
    [InlineData(3, 1, 4)]
    public void Arrows_step_within_one_to_five_and_never_clear(int? current, int delta, int? expected)
    {
        Assert.Equal(expected, ReviewRules.Step(current, delta));
    }

    // --- BrandReview: NFR-05 ---

    [Fact]
    public void A_brand_review_never_carries_the_buyer_email_or_phone()
    {
        Assert.DoesNotContain(typeof(BrandReview).GetProperties(),
            p => p.Name.Contains("Email") || p.Name.Contains("Phone"));
    }

    private static BrandReview Review(int id, string? reply) =>
        new(id, "Inabel Throw", "Ana Reyes", 5, 4, "Maganda ang tela, makapal at hindi kumukupas pagkalaba.",
            reply, new DateTime(2026, 11, 1).AddHours(id));
}
