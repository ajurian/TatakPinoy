using TatakPinoy.Models;

namespace TatakPinoy.Tests.Rules;

/// <summary>Enum names must equal the database CHECK values exactly (ADR-0003, SRS Section 9).</summary>
public class FixedValuesTests
{
    [Fact]
    public void Role_names_match_the_check_values() =>
        Assert.Equal(["Buyer", "Seller", "Admin"], Enum.GetNames<Role>());

    [Fact]
    public void BrandStatus_names_match_the_check_values() =>
        Assert.Equal(["Pending", "Approved", "Rejected", "Suspended"], Enum.GetNames<BrandStatus>());

    [Fact]
    public void OrderStatus_names_match_the_check_values() =>
        Assert.Equal(["Placed", "Packed", "Shipped", "Delivered", "Completed", "Cancelled"], Enum.GetNames<OrderStatus>());

    [Fact]
    public void PaymentStatus_names_match_the_check_values() =>
        Assert.Equal(["Unpaid", "Paid"], Enum.GetNames<PaymentStatus>());

    [Fact]
    public void PaymentMethod_names_match_the_check_values() =>
        Assert.Equal(["COD", "GCash", "Card"], Enum.GetNames<PaymentMethod>());

    [Fact]
    public void ReportStatus_names_match_the_check_values() =>
        Assert.Equal(["Open", "Dismissed", "Actioned"], Enum.GetNames<ReportStatus>());

    [Fact]
    public void AdminAction_names_match_the_check_values() =>
        Assert.Equal(["SuspendProduct", "SuspendBrand"], Enum.GetNames<AdminAction>());

    [Theory]
    [InlineData(PaymentMethod.GCash, "GCash")]
    [InlineData(AdminAction.SuspendBrand, "SuspendBrand")]
    [InlineData(OrderStatus.Cancelled, "Cancelled")]
    public void Text_round_trips(Enum value, string text)
    {
        Assert.Equal(text, value.ToString());
        Assert.Equal(value, Enum.Parse(value.GetType(), text));
    }

    [Fact]
    public void Unknown_text_is_refused() =>
        Assert.Throws<ArgumentException>(() => Enum.Parse<BrandStatus>("Verified"));
}
