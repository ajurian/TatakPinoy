using QRCoder;

namespace TatakPinoy.Rules;

/// <summary>A QR as PNG bytes, square, <see cref="SidePixels"/> wide including the quiet zone.</summary>
public sealed record QrPng(byte[] Png, int SidePixels);

/// <summary>
/// Draws the origin card as a QR with ADR-0007's settings: plain UTF-8 with no byte-order mark and no
/// ECI header, at error correction level M, black on white with a 4-module quiet zone. Every module is a
/// whole number of pixels (ui-guidelines Section 9.3), so the picture is never stretched. The product
/// page (FR-32) and the Seller's PNG save (FR-33) both draw through here.
/// </summary>
public static class OriginCardQr
{
    /// <summary>The QR of <paramref name="cardText"/>, at least <paramref name="minSidePixels"/> wide.</summary>
    public static QrPng Draw(string cardText, int minSidePixels)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(minSidePixels, 1);

        using var generator = new QRCodeGenerator();
        using var data = generator.CreateQrCode(cardText, QRCodeGenerator.ECCLevel.M,
            forceUtf8: true, utf8BOM: false, eciMode: QRCodeGenerator.EciMode.Default);

        // ModuleMatrix includes the quiet zone: the QR's modules + 8.
        var modules = data.ModuleMatrix.Count;
        var pixelsPerModule = (minSidePixels + modules - 1) / modules;
        var png = new PngByteQRCode(data).GetGraphic(pixelsPerModule);
        return new QrPng(png, modules * pixelsPerModule);
    }
}
