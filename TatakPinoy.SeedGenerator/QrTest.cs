using System.Text;
using QRCoder;

namespace TatakPinoy.SeedGenerator;

/// <summary>
/// Day 1 risk check (SRS Section 12): renders the SRS Section 5 example origin card in three
/// UTF-8 variants so each can be scanned with two phones. The passing settings go into ADR-0007
/// for change 4 to copy.
/// </summary>
internal static class QrTest
{
    // SRS Section 5 example, verbatim. Lines are joined with "\n" (ADR-0006, OriginCardFormatter).
    private static readonly string[] CardLines =
    [
        "TATAK PINOY ORIGIN CARD",
        "Code: TP-000123",
        "Brand: Habi Co. — Verified Filipino-Owned",
        "Origin: PH-Made — Benguet",
        "Brand region: CAR",
        "Status as of: 2026-12-03",
        "Check this code in the Tatak Pinoy app for the current status.",
    ];

    private const int PixelsPerModule = 10;

    private sealed record Variant(string FileName, string Description, bool Utf8Bom, QRCodeGenerator.EciMode Eci);

    private static readonly Variant[] Variants =
    [
        new("utf8-eci.png", "UTF-8 with the ECI header", Utf8Bom: false, QRCodeGenerator.EciMode.Utf8),
        new("utf8-plain.png", "UTF-8, no ECI, no BOM", Utf8Bom: false, QRCodeGenerator.EciMode.Default),
        new("utf8-bom.png", "UTF-8 with a byte-order mark", Utf8Bom: true, QRCodeGenerator.EciMode.Default),
    ];

    public static int Run(string repoRoot)
    {
        var outDir = Path.Combine(repoRoot, "artifacts", "qr-test");
        Directory.CreateDirectory(outDir);

        var card = string.Join("\n", CardLines);
        File.WriteAllText(Path.Combine(outDir, "card.txt"), card, new UTF8Encoding(false));

        using var generator = new QRCodeGenerator();
        foreach (var v in Variants)
        {
            using var data = generator.CreateQrCode(card, QRCodeGenerator.ECCLevel.M,
                forceUtf8: true, utf8BOM: v.Utf8Bom, eciMode: v.Eci);
            var png = new PngByteQRCode(data).GetGraphic(PixelsPerModule);
            var path = Path.Combine(outDir, v.FileName);
            File.WriteAllBytes(path, png);
            Console.WriteLine($"{v.FileName,-15} {v.Description,-30} QR version {data.Version}, {png.Length:N0} bytes");
        }

        Console.WriteLine();
        Console.WriteLine($"Wrote {Variants.Length} QR images and card.txt to {outDir}");
        Console.WriteLine("Scan each with two phones' stock camera apps and check the seven lines, the line breaks and the \"—\".");
        return 0;
    }
}
