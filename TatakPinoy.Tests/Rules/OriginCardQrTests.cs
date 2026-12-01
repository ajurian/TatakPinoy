using System.Buffers.Binary;
using QRCoder;
using TatakPinoy.Models;
using TatakPinoy.Rules;

namespace TatakPinoy.Tests.Rules;

/// <summary>OriginCardQr draws the card with ADR-0007's settings, at whole pixels per module.</summary>
public class OriginCardQrTests
{
    private static readonly byte[] PngSignature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

    private static readonly string Card = OriginCardFormatter.Format(
        new OriginCardFacts("TP-000123", "Habi Co.", BrandStatus.Approved, OriginTag.PhMade, "Benguet", "CAR"),
        new DateOnly(2026, 12, 3));

    // The PNG header's IHDR width, bytes 16 to 19, big-endian.
    private static int PngWidth(byte[] png) => BinaryPrimitives.ReadInt32BigEndian(png.AsSpan(16, 4));

    [Fact]
    public void Draw_returns_a_PNG()
    {
        var qr = OriginCardQr.Draw(Card, 240);

        Assert.Equal(PngSignature, qr.Png[..8]);
    }

    [Theory]
    [InlineData(240)]
    [InlineData(300)]
    public void Side_is_at_least_the_requested_minimum_and_matches_the_PNG(int minSide)
    {
        var qr = OriginCardQr.Draw(Card, minSide);

        Assert.True(qr.SidePixels >= minSide, $"{qr.SidePixels} < {minSide}");
        Assert.Equal(qr.SidePixels, PngWidth(qr.Png));
    }

    [Fact]
    public void The_Section_5_card_at_125_percent_is_5_pixels_per_module()
    {
        // Version 11: 61 modules + 8 quiet = 69; ⌈300 ÷ 69⌉ = 5 (design.md Risks).
        Assert.Equal(345, OriginCardQr.Draw(Card, 300).SidePixels);
    }

    [Fact]
    public void Same_text_gives_the_same_bytes()
    {
        Assert.Equal(OriginCardQr.Draw(Card, 240).Png, OriginCardQr.Draw(Card, 240).Png);
    }

    [Fact]
    public void Bytes_equal_QRCoder_with_the_ADR_0007_settings()
    {
        var qr = OriginCardQr.Draw(Card, 240);

        using var generator = new QRCodeGenerator();
        using var data = generator.CreateQrCode(Card, QRCodeGenerator.ECCLevel.M,
            forceUtf8: true, utf8BOM: false, eciMode: QRCodeGenerator.EciMode.Default);
        var pixelsPerModule = qr.SidePixels / data.ModuleMatrix.Count;
        var expected = new PngByteQRCode(data).GetGraphic(pixelsPerModule);

        Assert.Equal(0, qr.SidePixels % data.ModuleMatrix.Count);
        Assert.Equal(expected, qr.Png);
    }

    [Fact]
    public void A_card_with_long_names_still_draws()
    {
        var card = OriginCardFormatter.Format(
            new OriginCardFacts("TP-000123", new string('B', 100), BrandStatus.Approved, OriginTag.PhDesigned,
                new string('M', 60), "CAR"),
            new DateOnly(2026, 12, 3));

        var qr = OriginCardQr.Draw(card, 240);

        Assert.Equal(PngSignature, qr.Png[..8]);
        Assert.True(qr.SidePixels >= 240);
    }
}
