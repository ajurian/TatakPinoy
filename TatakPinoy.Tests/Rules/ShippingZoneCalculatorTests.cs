using TatakPinoy.Rules;

namespace TatakPinoy.Tests.Rules;

public class ShippingZoneCalculatorTests
{
    [Fact]
    public void Section_5_example_benguet_and_davao_del_sur_brands_delivered_to_benguet()
    {
        var benguetBrand = Regions.RegionOf("Benguet");       // CAR, Luzon
        var davaoBrand = Regions.RegionOf("Davao del Sur");   // XI, Mindanao

        Assert.Equal(60m, ShippingZoneCalculator.FeeFor(benguetBrand, "Benguet"));
        Assert.Equal(130m, ShippingZoneCalculator.FeeFor(davaoBrand, "Benguet"));
    }

    [Theory]
    [InlineData("CAR", "Benguet", ShippingZone.SameRegion, 60)]
    [InlineData("CAR", "Laguna", ShippingZone.SameIslandGroup, 90)]
    [InlineData("XI", "Benguet", ShippingZone.DifferentIslandGroup, 130)]
    [InlineData("NCR", "Palawan", ShippingZone.SameIslandGroup, 90)]
    [InlineData("VII", "Negros Occidental", ShippingZone.SameIslandGroup, 90)]
    [InlineData("NCR", "Metro Manila", ShippingZone.SameRegion, 60)]
    [InlineData("BARMM", "Sulu", ShippingZone.SameIslandGroup, 90)]
    [InlineData("NIR", "Cebu", ShippingZone.SameIslandGroup, 90)]
    [InlineData("VI", "Davao del Sur", ShippingZone.DifferentIslandGroup, 130)]
    public void Zone_and_fee(string brandRegion, string deliveryProvince, ShippingZone zone, int fee)
    {
        Assert.Equal(zone, ShippingZoneCalculator.ZoneFor(brandRegion, deliveryProvince));
        Assert.Equal((decimal)fee, ShippingZoneCalculator.FeeFor(brandRegion, deliveryProvince));
    }

    [Fact]
    public void Flat_fee_is_60() => Assert.Equal(60m, ShippingZoneCalculator.FlatFee);

    [Fact]
    public void Unknown_province_is_refused() =>
        Assert.Throws<ArgumentException>(() => ShippingZoneCalculator.FeeFor("CAR", "Atlantis"));

    [Fact]
    public void Unknown_region_is_refused() =>
        Assert.Throws<ArgumentException>(() => ShippingZoneCalculator.FeeFor("XIV", "Benguet"));
}
