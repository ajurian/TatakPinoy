using TatakPinoy.Rules;

namespace TatakPinoy.Tests.Rules;

public class CategoriesTests
{
    [Fact]
    public void Category_list_is_appendix_a_in_order() =>
        Assert.Equal(["Fashion", "Bags & Accessories", "Footwear", "Beauty", "Crafts & Home"], Categories.All);

    [Theory]
    [InlineData("Bags & Accessories", true)]
    [InlineData("Accessories", false)]
    [InlineData("fashion", false)]
    public void IsCategory_matches_exactly(string name, bool expected) =>
        Assert.Equal(expected, Categories.IsCategory(name));
}
