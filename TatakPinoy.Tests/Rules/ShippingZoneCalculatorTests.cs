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

    // The fee of a zone already worked out, so Checkout's caption and fee come from one lookup (show-shipping-zone).
    [Theory]
    [InlineData(ShippingZone.SameRegion, 60)]
    [InlineData(ShippingZone.SameIslandGroup, 90)]
    [InlineData(ShippingZone.DifferentIslandGroup, 130)]
    public void Each_zone_has_its_fee(ShippingZone zone, int fee) =>
        Assert.Equal((decimal)fee, ShippingZoneCalculator.FeeFor(zone));

    [Fact]
    public void Unknown_province_is_refused() =>
        Assert.Throws<ArgumentException>(() => ShippingZoneCalculator.FeeFor("CAR", "Atlantis"));

    [Fact]
    public void Unknown_region_is_refused() =>
        Assert.Throws<ArgumentException>(() => ShippingZoneCalculator.FeeFor("XIV", "Benguet"));
}
