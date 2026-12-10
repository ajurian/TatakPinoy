using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.Tests.Rules;

/// <summary>
/// Every field check and its exact message from the user-accounts and brand-verification specs.
/// Expected texts are copied from the specs, never from InputChecks itself.
/// </summary>
public class InputChecksTests
{
    // --- Messages: the user-accounts spec's exact text ---

    [Fact]
    public void Account_messages_match_the_spec()
    {
        Assert.Equal("Enter your full name.", InputChecks.EnterFullName);
        Assert.Equal("Enter your email.", InputChecks.EnterEmail);
        Assert.Equal("Enter an email like ana@example.com.", InputChecks.EmailFormat);
        Assert.Equal("An account with this email already exists.", InputChecks.EmailTaken);
        Assert.Equal("Use at least 8 characters.", InputChecks.PasswordTooShort);
        Assert.Equal("The passwords don't match.", InputChecks.PasswordsDiffer);
        Assert.Equal("Enter your mobile number.", InputChecks.EnterPhone);
        Assert.Equal("Enter a mobile number like 0917 123 4567.", InputChecks.PhoneFormat);
        Assert.Equal("Account created. Log in to continue.", InputChecks.AccountCreated);
    }

    [Fact]
    public void Login_messages_match_the_spec()
    {
        Assert.Equal("Enter your password.", InputChecks.EnterPassword);
        Assert.Equal("Wrong email or password.", InputChecks.WrongLogin);
    }

    // --- Messages: the brand-verification spec's exact text ---

    [Fact]
    public void Brand_field_messages_match_the_spec()
    {
        Assert.Equal("Enter the brand name.", InputChecks.EnterBrandName);
        Assert.Equal("Enter the owner's name.", InputChecks.EnterOwnerName);
        Assert.Equal("Pick a province.", InputChecks.PickProvince);
        Assert.Equal("Write your brand's story.", InputChecks.WriteStory);
        Assert.Equal("Enter the DTI business name no.", InputChecks.EnterDtiBnNo);
        Assert.Equal("Enter the BIR COR no.", InputChecks.EnterBirCorNo);
        Assert.Equal("Choose a proof image.", InputChecks.ChooseProof);
        Assert.Equal("Choose a sample owner-ID image.", InputChecks.ChooseOwnerId);
    }

    [Fact]
    public void Unreadable_image_message_matches_the_spec() =>
        Assert.Equal("Choose a PNG or JPG image.", InputChecks.ChooseImage);

    [Fact]
    public void DTI_no_of_31_characters_is_too_long() =>
        Assert.Equal("Use at most 30 characters.",
            InputChecks.Text(new string('1', 31), FieldLimits.DtiBnNo, InputChecks.EnterDtiBnNo));

    [Fact]
    public void Brand_save_outcome_messages_match_the_spec()
    {
        Assert.Equal("Your brand's status changed while you were editing. Nothing was saved.",
            InputChecks.BrandStatusChanged);
        Assert.Equal("Your brand couldn't be saved. Nothing was changed.", InputChecks.BrandSaveFailed);
    }

    [Fact]
    public void Database_failure_messages_match_the_specs()
    {
        Assert.Equal("Couldn't log in. Try again.", InputChecks.LogInFailed);
        Assert.Equal("Couldn't create your account. Try again.", InputChecks.SignUpFailed);
        Assert.Equal("Couldn't load your brand. Select the Brand tab again to retry.", InputChecks.BrandLoadFailed);
        Assert.Equal("Couldn't load the Pending brands. Select the Pending brands tab again to retry.",
            InputChecks.PendingLoadFailed);
    }

    [Fact]
    public void Decision_outcomes_name_the_brand()
    {
        Assert.Equal("Habi & Co. approved.", InputChecks.Decided(BrandDecision.Approve, "Habi & Co."));
        Assert.Equal("Habi & Co. rejected.", InputChecks.Decided(BrandDecision.Reject, "Habi & Co."));
        Assert.Equal("Couldn't approve Habi & Co. Try again.", InputChecks.DecisionFailed(BrandDecision.Approve, "Habi & Co."));
        Assert.Equal("Couldn't reject Habi & Co. Try again.", InputChecks.DecisionFailed(BrandDecision.Reject, "Habi & Co."));
        Assert.Equal("Couldn't approve Kalinaw. Try again.", InputChecks.DecisionFailed(BrandDecision.Approve, "Kalinaw"));
    }

    [Fact]
    public void Admin_decision_messages_match_the_spec()
    {
        Assert.Equal("Enter a reason for rejecting this brand.", InputChecks.EnterRejectReason);
        Assert.Equal("This brand is no longer Pending. The list has been refreshed.", InputChecks.NoLongerPending);
    }

    // --- Text ---

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Text_blank_or_spaces_only_gives_the_blank_message(string? value) =>
        Assert.Equal("Enter your full name.", InputChecks.Text(value, 100, InputChecks.EnterFullName));

    [Fact]
    public void Text_exactly_at_the_limit_passes() =>
        Assert.Null(InputChecks.Text(new string('a', 100), 100, InputChecks.EnterFullName));

    [Fact]
    public void Text_one_over_the_limit_names_the_limit() =>
        Assert.Equal("Use at most 100 characters.",
            InputChecks.Text(new string('a', 101), 100, InputChecks.EnterFullName));

    [Fact]
    public void Text_is_measured_after_trimming() =>
        Assert.Null(InputChecks.Text("  " + new string('a', 100) + "  ", 100, InputChecks.EnterFullName));

    // --- Email ---

    [Theory]
    [InlineData("ana.cruz@")]
    [InlineData("ana cruz@x.com")]
    [InlineData("ana.cruz@example")]
    [InlineData("Ana <ana@x.com>")]
    public void Email_in_a_bad_format_fails(string value) =>
        Assert.Equal("Enter an email like ana@example.com.", InputChecks.Email(value));

    [Theory]
    [InlineData("ana.cruz@example.com")]
    [InlineData("  ana.cruz@example.com  ")]
    public void Email_in_a_good_format_passes(string value) =>
        Assert.Null(InputChecks.Email(value));

    [Fact]
    public void Email_blank_asks_for_one() =>
        Assert.Equal("Enter your email.", InputChecks.Email("  "));

    [Fact]
    public void Email_of_254_characters_passes_and_255_fails()
    {
        string Of(int length) => new string('a', length - "@example.com".Length) + "@example.com";

        Assert.Null(InputChecks.Email(Of(254)));
        Assert.Equal("Enter an email like ana@example.com.", InputChecks.Email(Of(255)));
    }

    // --- Password ---

    [Fact]
    public void Password_of_7_characters_is_too_short_and_8_passes()
    {
        Assert.Equal("Use at least 8 characters.", InputChecks.Password("Demo12!"));
        Assert.Null(InputChecks.Password("Demo123!"));
    }

    [Fact]
    public void Blank_password_is_too_short() =>
        Assert.Equal("Use at least 8 characters.", InputChecks.Password(""));

    [Fact]
    public void Password_of_128_characters_passes_and_129_fails()
    {
        Assert.Null(InputChecks.Password(new string('a', 128)));
        Assert.Equal("Use at most 128 characters.", InputChecks.Password(new string('a', 129)));
    }

    [Fact]
    public void Password_is_not_trimmed() =>
        Assert.Null(InputChecks.Password("  Demo1  "));

    [Fact]
    public void Different_confirmation_does_not_match() =>
        Assert.Equal("The passwords don't match.", InputChecks.PasswordConfirm("Demo123!", "Demo123?"));

    [Fact]
    public void Same_confirmation_matches() =>
        Assert.Null(InputChecks.PasswordConfirm("Demo123!", "Demo123!"));

    // --- Phone ---

    [Theory]
    [InlineData("0917 123 4567")]
    [InlineData("+63-917-123-4567")]
    [InlineData("09171234567")]
    [InlineData(" +639171234567 ")]
    public void Mobile_numbers_normalize_to_09_and_nine_digits(string value)
    {
        Assert.Equal("09171234567", InputChecks.NormalizePhone(value));
        Assert.Null(InputChecks.Phone(value));
    }

    [Theory]
    [InlineData("(02) 8123 4567")]
    [InlineData("0917123456")]
    [InlineData("091712345678")]
    [InlineData("+63 2 8123 4567")]
    [InlineData("09１７１２３４５６７")] // full-width digits, as an IME types them
    [InlineData("09171234567\n")]
    public void Other_numbers_are_refused(string value)
    {
        Assert.Null(InputChecks.NormalizePhone(value));
        Assert.Equal("Enter a mobile number like 0917 123 4567.", InputChecks.Phone(value));
    }

    [Fact]
    public void Blank_phone_asks_for_one() =>
        Assert.Equal("Enter your mobile number.", InputChecks.Phone(" "));

    // --- Messages: the origin-card spec's exact text ---

    [Fact]
    public void Origin_card_messages_match_the_spec()
    {
        Assert.Equal("Enter a product code, for example TP-000123.", InputChecks.EnterProductCode);
        Assert.Equal("Couldn't check the code. Try again.", InputChecks.CodeCheckFailed);
        Assert.Equal("Check the code on the product page. It starts with TP- and has 6 digits.",
            InputChecks.CodeNotFoundHelp);
        Assert.Equal("This is the status today.", InputChecks.OriginCardTodayNote);
    }

    // --- Messages: the shopping-cart spec's exact text ---

    [Fact]
    public void Cart_messages_match_the_spec()
    {
        Assert.Equal("Quantity must be at least 1. Use Remove to take it out.", InputChecks.QuantityAtLeastOne);
        Assert.Equal("Only 3 left of Piña Barong.", InputChecks.OnlyLeftOf(3, "Piña Barong"));
        Assert.Equal("Only 3 left", InputChecks.OnlyLeft(3));
        Assert.Equal("Added 2 × Inabel Throw to your cart.", InputChecks.AddedToCart(2, "Inabel Throw"));
        Assert.Equal("All 12 are already in your cart", InputChecks.AllInCart(12));
        Assert.Equal("Couldn't add to your cart. Try again.", InputChecks.AddToCartFailed);
        Assert.Equal("Couldn't load your cart. Try again.", InputChecks.CartLoadFailed);
        Assert.Equal("Couldn't update your cart. Try again.", InputChecks.CartUpdateFailed);
        Assert.Equal("Your cart is empty.", InputChecks.CartEmpty);
        Assert.Equal("Shipping: calculated at checkout", InputChecks.ShippingAtCheckout);
        Assert.Equal("Remove unavailable items to check out: Inabel Throw, Abaca Tote.",
            InputChecks.RemoveUnavailable(["Inabel Throw", "Abaca Tote"]));
        Assert.Equal("Remove items that are out of stock: Coco Bowl.", InputChecks.RemoveOutOfStock(["Coco Bowl"]));
        Assert.Equal("Lower the quantity of: Piña Barong (only 3 left).",
            InputChecks.LowerQuantity([("Piña Barong", 3)]));
    }

    // --- Messages: the checkout spec's exact text ---

    [Fact]
    public void Checkout_form_texts_match_the_spec()
    {
        Assert.Equal("Pick a province", InputChecks.ProvincePlaceholder);
        Assert.Equal("In a city? Pick its province: Baguio → Benguet, Davao City → Davao del Sur. " +
                     "Every Metro Manila city → Metro Manila.", InputChecks.ProvinceHelp);
        Assert.Equal("Pay the courier when it arrives. The order stays Unpaid until it is Delivered.", InputChecks.CodNote);
        Assert.Equal("A simulated confirmation opens when you place the order. No real money moves.",
            InputChecks.SimulatedPaymentNote);
        Assert.Equal("Pick a delivery province first.", InputChecks.PickProvinceFirst);
        Assert.Equal("Pick a delivery province to see shipping and the total.", InputChecks.PickProvinceForTotals);
        Assert.Equal("Enter the street address.", InputChecks.EnterStreetAddress);
        Assert.Equal("Order 1 of 2 — Habi Co.", InputChecks.OrderHeading(1, 2, "Habi Co."));
    }

    // The zone names of SRS Section 5's Shipping zones table (show-shipping-zone).
    [Theory]
    [InlineData(ShippingZone.SameRegion, "Same region")]
    [InlineData(ShippingZone.SameIslandGroup, "Same island group")]
    [InlineData(ShippingZone.DifferentIslandGroup, "Different island group")]
    public void Zone_names_match_the_Section_5_table(ShippingZone zone, string name) =>
        Assert.Equal(name, InputChecks.ZoneName(zone));

    // Each Order's Shipping caption at Checkout: plain until a province is picked, then naming the zone.
    [Theory]
    [InlineData(null, "Shipping")]
    [InlineData(ShippingZone.SameRegion, "Shipping (Same region)")]
    [InlineData(ShippingZone.SameIslandGroup, "Shipping (Same island group)")]
    [InlineData(ShippingZone.DifferentIslandGroup, "Shipping (Different island group)")]
    public void Shipping_caption_names_the_zone_once_there_is_one(ShippingZone? zone, string caption) =>
        Assert.Equal(caption, InputChecks.ShippingCaption(zone));

    [Fact]
    public void Payment_dialog_texts_match_the_spec()
    {
        Assert.Equal("GCash payment (simulated)", InputChecks.PaymentTitle(PaymentMethod.GCash));
        Assert.Equal("Card payment (simulated)", InputChecks.PaymentTitle(PaymentMethod.Card));
        Assert.Throws<ArgumentException>(() => InputChecks.PaymentTitle(PaymentMethod.COD));
        Assert.Equal("Pay ₱2,750.00 to Tatak Pinoy for 2 orders.", InputChecks.PayFor(2750m, 2));
        Assert.Equal("Pay ₱1,260.00 to Tatak Pinoy for 1 order.", InputChecks.PayFor(1260m, 1));
        Assert.Equal("This is a demo. No real money moves.", InputChecks.DemoNoMoney);
    }

    [Fact]
    public void Orders_placed_texts_match_the_spec()
    {
        Assert.Equal("Orders placed", InputChecks.OrdersPlaced);
        Assert.Equal("Your Checkout made 2 orders:", InputChecks.CheckoutMade(2));
        Assert.Equal("Your Checkout made 1 order:", InputChecks.CheckoutMade(1));
        Assert.Equal("Order #1042 — Habi Co. — ₱1,260.00 — Paid",
            InputChecks.PlacedLine(1042, "Habi Co.", 1260m, PaymentStatus.Paid));
        Assert.Equal("Order #1043 — Luntian — ₱1,490.00 — Unpaid (pay the courier on delivery)",
            InputChecks.PlacedLine(1043, "Luntian", 1490m, PaymentStatus.Unpaid));
        Assert.Equal("Checkout total ₱2,750.00", InputChecks.CheckoutTotalLine(2750m));
        Assert.Equal("Checkout total —", InputChecks.CheckoutTotalLine(null));
        Assert.Equal("Each brand ships its own order. Track them in My Orders.", InputChecks.EachBrandShips);
    }

    [Fact]
    public void Order_not_placed_texts_match_the_spec()
    {
        Assert.Equal("Your order wasn't placed", InputChecks.NotPlaced);
        Assert.Equal("These items are no longer available: Inabel Throw, Abaca Tote. " +
                     "Remove them from your cart and try again.",
            InputChecks.NoLongerAvailable(["Inabel Throw", "Abaca Tote"]));
        Assert.Equal("Only 3 of Piña Barong are left. Change the quantity and try again.",
            InputChecks.OnlyLeftAtCheckout(3, "Piña Barong"));
        Assert.Equal("Coco Bowl is out of stock. Remove it from your cart and try again.",
            InputChecks.OnlyLeftAtCheckout(0, "Coco Bowl"));
        Assert.Equal("No payment was taken.", InputChecks.NoPaymentTaken);
        Assert.Equal("Couldn't place your order. Nothing was saved. Try again.", InputChecks.PlaceOrderFailed);
    }

    // --- Messages: the order-tracking spec's exact text ---

    [Theory]
    [InlineData(OrderStatus.Placed, "You can cancel until the brand packs it.")]
    [InlineData(OrderStatus.Packed, "Confirm received once it's Delivered.")]
    [InlineData(OrderStatus.Shipped, "Confirm received once it's Delivered.")]
    [InlineData(OrderStatus.Delivered, "Got everything? Confirm to complete the order and review it.")]
    [InlineData(OrderStatus.Completed, null)]
    [InlineData(OrderStatus.Cancelled, null)]
    public void The_buyer_order_note_follows_the_status(OrderStatus status, string? note)
    {
        Assert.Equal(note, InputChecks.BuyerOrderNote(status));
    }

    [Theory]
    [InlineData(OrderStatus.Packed, "Mark as Packed")]
    [InlineData(OrderStatus.Shipped, "Mark as Shipped")]
    [InlineData(OrderStatus.Delivered, "Mark as Delivered")]
    public void The_next_status_button_is_named_for_the_next_step(OrderStatus next, string text)
    {
        Assert.Equal(text, InputChecks.MarkAs(next));
    }

    [Theory]
    [InlineData(OrderStatus.Placed)]
    [InlineData(OrderStatus.Completed)]
    [InlineData(OrderStatus.Cancelled)]
    public void A_seller_never_marks_an_order_as_a_status_they_cannot_reach(OrderStatus next)
    {
        Assert.Throws<ArgumentException>(() => InputChecks.MarkAs(next));
    }

    [Theory]
    [InlineData(OrderStatus.Placed, null)]
    [InlineData(OrderStatus.Packed, null)]
    [InlineData(OrderStatus.Shipped, null)]
    [InlineData(OrderStatus.Delivered, "Waiting for the buyer to confirm receipt.")]
    [InlineData(OrderStatus.Completed, "Order completed.")]
    [InlineData(OrderStatus.Cancelled, "Order cancelled.")]
    public void The_seller_wait_note_explains_why_the_order_cannot_advance(OrderStatus status, string? note)
    {
        Assert.Equal(note, InputChecks.SellerWaitNote(status));
    }

    [Fact]
    public void Order_list_and_status_line_texts_match_the_spec()
    {
        Assert.Equal("You haven't placed any orders yet.", InputChecks.NoOrdersYet);
        Assert.Equal("No orders yet.", InputChecks.SellerNoOrders);
        Assert.Equal("Orders for your products show here.", InputChecks.SellerNoOrdersHelp);
        Assert.Equal("Next status", InputChecks.NextStatusIdle);
        Assert.Equal("This order is now Packed.", InputChecks.OrderNowIs(OrderStatus.Packed));
        Assert.Equal("This order is now Cancelled.", InputChecks.OrderNowIs(OrderStatus.Cancelled));
        Assert.Equal("Order #1042 cancelled.", InputChecks.OrderCancelled(1042));
        Assert.Equal("Order #1042 completed.", InputChecks.OrderCompleted(1042));
        Assert.Equal("Order #1042 marked as Packed.", InputChecks.OrderMarked(1042, OrderStatus.Packed));
        Assert.Equal("Couldn't load your orders. Try again.", InputChecks.OrdersLoadFailed);
        Assert.Equal("Couldn't update the order. Try again.", InputChecks.OrderUpdateFailed);
    }

    [Fact]
    public void The_cancel_question_matches_the_spec()
    {
        Assert.Equal("Cancel order", InputChecks.CancelOrder);
        Assert.Equal("Keep order", InputChecks.KeepOrder);
        Assert.Equal("Cancel order #1042 from Habi Co.?", InputChecks.CancelOrderQuestion(1042, "Habi Co."));
        Assert.Equal("The brand won't ship it, and its items go back on sale. This can't be undone.",
            InputChecks.CancelOrderDetail(PaymentStatus.Unpaid));
        Assert.Equal("The brand won't ship it, and its items go back on sale. This can't be undone. " +
                     "Refunds happen outside the app.",
            InputChecks.CancelOrderDetail(PaymentStatus.Paid));
    }

    // --- Messages: the review-posting spec's exact text ---

    [Fact]
    public void Review_form_texts_match_the_spec()
    {
        Assert.Equal("Review Inabel Throw", InputChecks.ReviewTitle("Inabel Throw"));
        Assert.Equal("From order #1042 — Habi Co.", InputChecks.ReviewFrom(1042, "Habi Co."));
        Assert.Equal("Product rating", InputChecks.ProductRatingLabel);
        Assert.Equal("How good is the product itself?", InputChecks.ProductRatingHelp);
        Assert.Equal("Delivery rating", InputChecks.DeliveryRatingLabel);
        Assert.Equal("Delivery and packaging. This doesn't change the product's rating.", InputChecks.DeliveryRatingHelp);
        Assert.Equal("Your review", InputChecks.ReviewTextLabel);
        Assert.Equal("What's the fit, material or quality like?", InputChecks.ReviewPlaceholder);
        Assert.Equal("Ready to post.", InputChecks.ReadyToPost);
        Assert.Equal("Reviews are public and can't be edited or deleted after posting.", InputChecks.ReviewPermanent);
    }

    [Theory]
    [InlineData(17, "17 characters (40 minimum)")]
    [InlineData(1, "1 character (40 minimum)")]
    [InlineData(0, "0 characters (40 minimum)")]
    [InlineData(1000, "1000 characters (40 minimum)")]
    public void The_live_count_names_the_trimmed_length(int length, string expected)
    {
        Assert.Equal(expected, InputChecks.ReviewLength(length));
    }

    [Fact]
    public void The_discard_question_matches_the_spec()
    {
        Assert.Equal("Discard this review?", InputChecks.DiscardReview);
        Assert.Equal("Keep writing", InputChecks.KeepWriting);
        Assert.Equal("Discard", InputChecks.Discard);
    }

    [Fact]
    public void Review_column_and_post_outcome_texts_match_the_spec()
    {
        Assert.Equal("Review", InputChecks.ReviewButton);
        Assert.Equal("Reviewed", InputChecks.Reviewed);
        Assert.Equal("Review posted. It's on the product page now.", InputChecks.ReviewPosted);
        Assert.Equal("You've already reviewed this item from this order.", InputChecks.AlreadyReviewed);
        Assert.Equal("Couldn't post your review. Try again.", InputChecks.ReviewPostFailed);
    }

    // --- Messages: the review-replies spec's exact text ---

    [Fact]
    public void Reviews_tab_texts_match_the_spec()
    {
        Assert.Equal("Reply from Habi Co.", InputChecks.ReplyFrom("Habi Co."));
        Assert.Equal("Only reviews without a reply", InputChecks.OnlyUnanswered);
        Assert.Equal("No reviews yet.", InputChecks.SellerNoReviews);
        Assert.Equal("Reviews of your products show here.", InputChecks.SellerNoReviewsHelp);
        Assert.Equal("Every review has a reply.", InputChecks.EveryReviewReplied);
        Assert.Equal("Replied", InputChecks.Replied);
        Assert.Equal("Already replied", InputChecks.AlreadyReplied);
        Assert.Equal("Couldn't load your reviews. Try again.", InputChecks.ReviewsLoadFailed);
    }

    [Fact]
    public void Reply_box_texts_match_the_spec()
    {
        Assert.Equal("Your reply", InputChecks.ReplyTextLabel);
        Assert.Equal("Replies are public and can't be changed after posting.", InputChecks.ReplyPermanent);
        Assert.Equal("Write a reply before posting.", InputChecks.WriteAReply);
        Assert.Equal("Reply posted.", InputChecks.ReplyPosted);
        Assert.Equal("This review already has a reply.", InputChecks.ReviewAlreadyHasReply);
        Assert.Equal("Couldn't post your reply. Try again.", InputChecks.ReplyPostFailed);
    }

    // --- Messages: the margin-calculator spec's exact text ---

    [Fact]
    public void Margin_calculator_texts_match_the_spec()
    {
        Assert.Equal("Enter an amount like 1,250.00.", InputChecks.AmountFormat);
        Assert.Equal("Enter ₱100,000.00 or less.", InputChecks.AmountTooHigh);
        Assert.Equal("Loss at this price", InputChecks.LossAtThisPrice);
        Assert.Equal("Fill in all three amounts. Type 0 if there's no cost.", InputChecks.MarginHelp);
    }

    // --- Messages: the seller-dashboard spec's exact text ---

    [Fact]
    public void Dashboard_sales_texts_match_the_spec()
    {
        Assert.Equal("Every order except Cancelled, paid or not.", InputChecks.SalesHelp);
        Assert.Equal("Passed on to the courier, not part of your earnings.", InputChecks.ShippingHelp);
        Assert.Equal("Couldn't load your sales. Select the Dashboard tab again to retry.", InputChecks.SalesLoadFailed);
    }

    // --- Messages: the rebrand-reports spec's exact text ---

    [Fact]
    public void Report_dialog_texts_match_the_spec()
    {
        Assert.Equal("Report…", InputChecks.ReportButton);
        Assert.Equal("Report a suspected rebrand", InputChecks.ReportTitle);
        Assert.Equal("What's false?", InputChecks.ReportClaimGroup);
        Assert.Equal("The origin tag of Salt & Shell Soap", InputChecks.ReportOriginTag("Salt & Shell Soap"));
        Assert.Equal("Bakya Lab being Filipino-owned", InputChecks.ReportOwnership("Bakya Lab"));
        Assert.Equal("Tagged: PH-Made — Laguna", InputChecks.ReportTagged(OriginTag.PhMade, "Laguna"));
        Assert.Equal("Tagged: Disclosed Import — Made in China",
            InputChecks.ReportTagged(OriginTag.DisclosedImport, "China"));
        Assert.Equal("An honestly tagged Disclosed Import is allowed. Report a tag only if it's false.",
            InputChecks.ReportTagHelp);
        Assert.Equal("Note", InputChecks.ReportNoteLabel);
        Assert.Equal("Only the admin sees your report.", InputChecks.ReportPrivate);
        Assert.Equal("Send report", InputChecks.SendReport);
    }

    [Fact]
    public void Report_outcome_texts_match_the_spec()
    {
        Assert.Equal("Tell the admin what you noticed.", InputChecks.EnterReportNote);
        Assert.Equal("Report sent. The admin will check it.", InputChecks.ReportSent);
        Assert.Equal("You already reported Espadrille Flats. The admin hasn't decided yet.",
            InputChecks.AlreadyReported("Espadrille Flats"));
        Assert.Equal("You already reported Habi Co. The admin hasn't decided yet.",
            InputChecks.AlreadyReported("Habi Co."));
        Assert.Equal("Couldn't send your report. Try again.", InputChecks.SendReportFailed);
    }

    // --- Messages: the report-resolution spec's exact text ---

    [Fact]
    public void Suspend_and_reinstate_outcomes_name_the_brand()
    {
        Assert.Equal("Habi Co. suspended.", InputChecks.Decided(BrandDecision.Suspend, "Habi Co."));
        Assert.Equal("Habi Co. reinstated.", InputChecks.Decided(BrandDecision.Reinstate, "Habi Co."));
        Assert.Equal("Couldn't suspend Habi Co. Try again.", InputChecks.DecisionFailed(BrandDecision.Suspend, "Habi Co."));
        Assert.Equal("Couldn't reinstate Habi Co. Try again.",
            InputChecks.DecisionFailed(BrandDecision.Reinstate, "Habi Co."));
        Assert.Equal("Couldn't reinstate Lakbay Shades. Try again.",
            InputChecks.DecisionFailed(BrandDecision.Reinstate, "Lakbay Shades"));
    }

    [Fact]
    public void Reports_tab_list_and_detail_texts_match_the_spec()
    {
        Assert.Equal("No reports yet.", InputChecks.NoReports);
        Assert.Equal("Couldn't load the reports. Select the Reports tab again to retry.", InputChecks.ReportsLoadFailed);
        Assert.Equal("The origin tag is false", InputChecks.ReportClaim(isProductReport: true));
        Assert.Equal("The brand isn't Filipino-owned", InputChecks.ReportClaim(isProductReport: false));
    }

    [Fact]
    public void Report_decision_texts_match_the_spec()
    {
        Assert.Equal("Dismiss", InputChecks.DismissReport);
        Assert.Equal("Suspend the product", InputChecks.SuspendTheProduct);
        Assert.Equal("Suspend the brand", InputChecks.SuspendTheBrand);
        Assert.Equal("Resolve report", InputChecks.ResolveReport);
        Assert.Equal("Reason (required to suspend the brand; the seller sees it)", InputChecks.SuspendReasonLabel);
        Assert.Equal("Enter a reason for suspending this brand.", InputChecks.EnterSuspendReason);
        Assert.Equal("Reason (required to reinstate)", InputChecks.ReinstateReasonLabel);
        Assert.Equal("Enter a reason for reinstating this brand.", InputChecks.EnterReinstateReason);
        Assert.Equal("Reinstate Lakbay Shades", InputChecks.ReinstateButton("Lakbay Shades"));
    }

    [Fact]
    public void The_suspension_questions_match_the_spec()
    {
        Assert.Equal("Suspend Espadrille Flats?", InputChecks.SuspendQuestion("Espadrille Flats"));
        Assert.Equal("Buyers won't see it any more. This can't be undone in the app. Existing orders continue.",
            InputChecks.SuspendProductEffect);
        Assert.Equal("Suspend product", InputChecks.SuspendProductButton);
        Assert.Equal("Its products leave the catalog and its badge disappears. Existing orders continue. "
                     + "You can reinstate it later.", InputChecks.SuspendBrandEffect);
        Assert.Equal("Suspend brand", InputChecks.SuspendBrandButton);
        Assert.Equal("Cancel", InputChecks.CancelSuspend);
    }

    [Fact]
    public void Report_resolution_outcomes_match_the_spec()
    {
        Assert.Equal("Report dismissed.", InputChecks.ReportDismissed);
        Assert.Equal("Espadrille Flats suspended. 2 reports resolved.", InputChecks.SuspendedAndResolved("Espadrille Flats", 2));
        Assert.Equal("Habi Co. suspended. 1 report resolved.", InputChecks.SuspendedAndResolved("Habi Co.", 1));
        Assert.Equal("This report or its brand has changed. The list has been refreshed.", InputChecks.ReportChanged);
        Assert.Equal("This brand is no longer Suspended. The list has been refreshed.", InputChecks.NoLongerSuspended);
        Assert.Equal("Couldn't resolve the report. Try again.", InputChecks.ResolveFailed);
    }

    [Fact]
    public void A_resolved_report_says_its_outcome_and_time()
    {
        var resolved = new DateTime(2026, 12, 2, 14, 5, 59);

        Assert.Equal("Dismissed 2026-12-02 14:05", InputChecks.ReportOutcome(null, resolved));
        Assert.Equal("Product suspended 2026-12-02 14:05",
            InputChecks.ReportOutcome(AdminAction.SuspendProduct, resolved));
        Assert.Equal("Brand suspended 2026-12-02 14:05", InputChecks.ReportOutcome(AdminAction.SuspendBrand, resolved));
    }
}
