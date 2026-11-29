using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Text;
using TatakPinoy.Data;
using TatakPinoy.Models;

namespace TatakPinoy.SeedGenerator;

/// <summary>
/// Draws the placeholder seed images (NFR-11, design.md §5): product pictures, brand logos,
/// mock proof documents and owner-ID specimens marked "SAMPLE — NOT A REAL ID". Colors come from a
/// stable hash of the name, so a rerun gives the same files. The documents are generic demo
/// layouts and copy no real agency's design.
/// </summary>
public static class ImageDrawer
{
    public const string SampleMark = "SAMPLE — NOT A REAL ID";
    private const string FontName = "Segoe UI";

    // Calm, earthy palette (docs/ui-guidelines.md: a calm storefront).
    private static readonly Color[] Palette =
    [
        Color.FromArgb(0x8C, 0x5A, 0x3C), Color.FromArgb(0x3F, 0x6E, 0x5A), Color.FromArgb(0x2F, 0x5D, 0x7C),
        Color.FromArgb(0xA0, 0x6B, 0x2F), Color.FromArgb(0x6B, 0x4E, 0x7A), Color.FromArgb(0x9C, 0x3D, 0x4A),
        Color.FromArgb(0x4E, 0x6B, 0x2F), Color.FromArgb(0x3A, 0x55, 0x6B),
    ];

    private static readonly Dictionary<string, Color> CategoryColors = new()
    {
        ["Fashion"] = Color.FromArgb(0xE9, 0xDC, 0xCB),
        ["Bags & Accessories"] = Color.FromArgb(0xDD, 0xE5, 0xD6),
        ["Footwear"] = Color.FromArgb(0xD8, 0xE1, 0xEA),
        ["Beauty"] = Color.FromArgb(0xF0, 0xDD, 0xDF),
        ["Crafts & Home"] = Color.FromArgb(0xEC, 0xE3, 0xC9),
    };

    /// <summary>Deletes the old seed-* images and draws every image the seed references.</summary>
    public static int DrawAll(SeedData data, string appDirectory)
    {
        foreach (var kind in Enum.GetValues<ImageKind>())
        {
            var dir = Path.Combine(appDirectory, ImageStore.RootFolder, ImageStore.FolderFor(kind));
            Directory.CreateDirectory(dir);
            foreach (var old in Directory.EnumerateFiles(dir, "seed-*"))
                File.Delete(old);
        }

        var store = new ImageStore(appDirectory);
        var count = 0;
        void Write(string relative, byte[] png)
        {
            File.WriteAllBytes(store.Resolve(relative), png);
            count++;
        }

        foreach (var brand in data.Brands)
        {
            Write(brand.LogoPath!, Logo(brand));
            Write(brand.ProofImagePath, Proof(brand));
            Write(brand.OwnerIdImagePath, OwnerId(brand));
        }
        foreach (var product in data.Products)
            Write(product.ImagePath, Product(product, data.Brands[product.BrandId - 1].BrandName));

        return count;
    }

    // ---------- product ----------

    public static byte[] Product(Product product, string brandName) => Render(600, 600, g =>
    {
        var background = CategoryColors.GetValueOrDefault(product.Category, Color.Gainsboro);
        var accent = ColorFor(product.Name);
        g.Clear(background);

        using (var glyphBrush = new SolidBrush(accent))
            DrawCategoryGlyph(g, product.Category, glyphBrush, new RectangleF(170, 90, 260, 260));

        using var nameFont = new Font(FontName, 30, FontStyle.Bold, GraphicsUnit.Pixel);
        using var smallFont = new Font(FontName, 20, FontStyle.Regular, GraphicsUnit.Pixel);
        using var dark = new SolidBrush(Color.FromArgb(0x33, 0x2B, 0x25));
        using var muted = new SolidBrush(Color.FromArgb(0x6B, 0x60, 0x57));
        DrawCentered(g, product.Name, nameFont, dark, new RectangleF(40, 390, 520, 110));
        DrawCentered(g, brandName, smallFont, muted, new RectangleF(40, 500, 520, 36));
        DrawCentered(g, product.ProductCode, smallFont, muted, new RectangleF(40, 540, 520, 36));
    });

    private static void DrawCategoryGlyph(Graphics g, string category, Brush brush, RectangleF r)
    {
        float X(float f) => r.Left + r.Width * f;
        float Y(float f) => r.Top + r.Height * f;

        switch (category)
        {
            case "Fashion": // shirt
                g.FillPolygon(brush, new[]
                {
                    new PointF(X(0.30f), Y(0.05f)), new PointF(X(0.42f), Y(0.12f)), new PointF(X(0.58f), Y(0.12f)),
                    new PointF(X(0.70f), Y(0.05f)), new PointF(X(0.98f), Y(0.28f)), new PointF(X(0.85f), Y(0.45f)),
                    new PointF(X(0.75f), Y(0.38f)), new PointF(X(0.75f), Y(0.95f)), new PointF(X(0.25f), Y(0.95f)),
                    new PointF(X(0.25f), Y(0.38f)), new PointF(X(0.15f), Y(0.45f)), new PointF(X(0.02f), Y(0.28f)),
                });
                break;
            case "Bags & Accessories": // tote with handle
                using (var pen = new Pen(brush, r.Width * 0.06f))
                    g.DrawArc(pen, X(0.30f), Y(0.05f), r.Width * 0.40f, r.Height * 0.45f, 180, 180);
                g.FillPolygon(brush, new[]
                {
                    new PointF(X(0.12f), Y(0.30f)), new PointF(X(0.88f), Y(0.30f)),
                    new PointF(X(0.95f), Y(0.95f)), new PointF(X(0.05f), Y(0.95f)),
                });
                break;
            case "Footwear": // shoe in profile
                g.FillPolygon(brush, new[]
                {
                    new PointF(X(0.10f), Y(0.30f)), new PointF(X(0.35f), Y(0.30f)), new PointF(X(0.45f), Y(0.50f)),
                    new PointF(X(0.85f), Y(0.60f)), new PointF(X(0.98f), Y(0.75f)), new PointF(X(0.98f), Y(0.85f)),
                    new PointF(X(0.05f), Y(0.85f)),
                });
                break;
            case "Beauty": // bottle with cap
                g.FillRectangle(brush, X(0.40f), Y(0.05f), r.Width * 0.20f, r.Height * 0.15f);
                g.FillRectangle(brush, X(0.45f), Y(0.20f), r.Width * 0.10f, r.Height * 0.08f);
                FillRoundedRectangle(g, brush, new RectangleF(X(0.25f), Y(0.28f), r.Width * 0.50f, r.Height * 0.67f), r.Width * 0.08f);
                break;
            default: // Crafts & Home: woven basket
                g.FillPie(brush, X(0.05f), Y(0.05f), r.Width * 0.90f, r.Height * 1.20f, 0, 180);
                using (var weave = new Pen(Color.FromArgb(90, Color.White), r.Width * 0.02f))
                    for (var i = 1; i < 5; i++)
                        g.DrawLine(weave, X(0.08f), Y(0.62f) + i * r.Height * 0.07f, X(0.92f), Y(0.62f) + i * r.Height * 0.07f);
                break;
        }
    }

    // ---------- logo ----------

    public static byte[] Logo(Brand brand) => Render(300, 300, g =>
    {
        g.Clear(Color.White);
        using var fill = new SolidBrush(ColorFor(brand.BrandName));
        g.FillEllipse(fill, 20, 20, 260, 260);
        using var font = new Font(FontName, 96, FontStyle.Bold, GraphicsUnit.Pixel);
        DrawCentered(g, Initials(brand.BrandName), font, Brushes.White, new RectangleF(20, 20, 260, 260));
    });

    // ---------- proof document ----------

    public static byte[] Proof(Brand brand) => Render(800, 600, g =>
    {
        g.Clear(Color.FromArgb(0xFB, 0xF8, 0xF1));
        using var border = new Pen(Color.FromArgb(0x8C, 0x7A, 0x5B), 6);
        g.DrawRectangle(border, 20, 20, 760, 560);

        using var title = new Font(FontName, 30, FontStyle.Bold, GraphicsUnit.Pixel);
        using var label = new Font(FontName, 18, FontStyle.Regular, GraphicsUnit.Pixel);
        using var value = new Font(FontName, 24, FontStyle.Bold, GraphicsUnit.Pixel);
        using var note = new Font(FontName, 16, FontStyle.Italic, GraphicsUnit.Pixel);
        using var ink = new SolidBrush(Color.FromArgb(0x33, 0x2B, 0x25));
        using var muted = new SolidBrush(Color.FromArgb(0x6B, 0x60, 0x57));

        DrawCentered(g, "BUSINESS NAME REGISTRATION", title, ink, new RectangleF(40, 50, 720, 44));
        DrawCentered(g, "Sample ownership proof for the Tatak Pinoy demo", label, muted, new RectangleF(40, 96, 720, 28));

        var y = 160f;
        foreach (var (caption, text) in new[]
                 {
                     ("Business name", brand.BrandName), ("Owner", brand.OwnerName),
                     ("Province", brand.Province), ("DTI business name no.", brand.DtiBnNo),
                     ("BIR COR no.", brand.BirCorNo),
                 })
        {
            g.DrawString(caption, label, muted, 80, y);
            g.DrawString(text, value, ink, 80, y + 22);
            y += 66;
        }

        DrawCentered(g, "Demo document. Not issued by any government agency.", note, muted, new RectangleF(40, 530, 720, 30));
        DrawSampleBand(g, 800, 600, "SAMPLE");
    });

    // ---------- owner-ID specimen ----------

    public static byte[] OwnerId(Brand brand) => Render(640, 400, g =>
    {
        g.Clear(Color.FromArgb(0xEE, 0xF1, 0xF4));
        using (var header = new SolidBrush(Color.FromArgb(0x3A, 0x55, 0x6B)))
            g.FillRectangle(header, 0, 0, 640, 70);

        using var titleFont = new Font(FontName, 26, FontStyle.Bold, GraphicsUnit.Pixel);
        using var label = new Font(FontName, 15, FontStyle.Regular, GraphicsUnit.Pixel);
        using var value = new Font(FontName, 22, FontStyle.Bold, GraphicsUnit.Pixel);
        using var ink = new SolidBrush(Color.FromArgb(0x22, 0x2A, 0x33));
        using var muted = new SolidBrush(Color.FromArgb(0x5A, 0x65, 0x70));
        g.DrawString("OWNER ID — DEMO SPECIMEN", titleFont, Brushes.White, 24, 18);

        // Photo placeholder: a plain silhouette, never a real face.
        using (var photoBg = new SolidBrush(Color.FromArgb(0xC9, 0xD1, 0xD9)))
            g.FillRectangle(photoBg, 30, 100, 160, 200);
        using (var silhouette = new SolidBrush(Color.FromArgb(0x8A, 0x96, 0xA3)))
        {
            g.FillEllipse(silhouette, 75, 125, 70, 70);
            g.FillPie(silhouette, 50, 200, 120, 140, 180, 180);
        }

        var y = 100f;
        foreach (var (caption, text) in new[]
                 {
                     ("Name", brand.OwnerName), ("Brand", brand.BrandName), ("Province", brand.Province),
                     ("Specimen no.", $"DEMO-{brand.BrandId:D4}"),
                 })
        {
            g.DrawString(caption, label, muted, 215, y);
            g.DrawString(text, value, ink, 215, y + 17);
            y += 52;
        }

        DrawSampleBand(g, 640, 400, SampleMark);
    });

    // ---------- helpers ----------

    private static void DrawSampleBand(Graphics g, int width, int height, string text)
    {
        var state = g.Save();
        g.TranslateTransform(width / 2f, height / 2f);
        g.RotateTransform(-24);
        using var band = new SolidBrush(Color.FromArgb(200, 0xC0, 0x28, 0x28));
        var bandWidth = width * 1.4f;
        g.FillRectangle(band, -bandWidth / 2, -32, bandWidth, 64);
        using var font = new Font(FontName, 34, FontStyle.Bold, GraphicsUnit.Pixel);
        DrawCentered(g, text, font, Brushes.White, new RectangleF(-bandWidth / 2, -32, bandWidth, 64));
        g.Restore(state);
    }

    private static byte[] Render(int width, int height, Action<Graphics> draw)
    {
        using var bitmap = new Bitmap(width, height, PixelFormat.Format24bppRgb);
        using (var g = Graphics.FromImage(bitmap))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            draw(g);
        }
        using var stream = new MemoryStream();
        bitmap.Save(stream, ImageFormat.Png);
        return stream.ToArray();
    }

    private static void DrawCentered(Graphics g, string text, Font font, Brush brush, RectangleF box)
    {
        using var format = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center,
            Trimming = StringTrimming.EllipsisWord,
        };
        g.DrawString(text, font, brush, box, format);
    }

    private static void FillRoundedRectangle(Graphics g, Brush brush, RectangleF r, float radius)
    {
        using var path = new GraphicsPath();
        var d = radius * 2;
        path.AddArc(r.Left, r.Top, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Top, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.Left, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        g.FillPath(brush, path);
    }

    private static string Initials(string name)
    {
        var words = name.Split([' ', '-', '.', '&'], StringSplitOptions.RemoveEmptyEntries)
            .Where(w => char.IsLetter(w[0])).ToList();
        return words.Count switch
        {
            0 => "?",
            1 => words[0][..Math.Min(2, words[0].Length)].ToUpperInvariant(),
            _ => $"{char.ToUpperInvariant(words[0][0])}{char.ToUpperInvariant(words[1][0])}",
        };
    }

    /// <summary>A palette color from a stable FNV-1a hash (string.GetHashCode is randomized per run).</summary>
    private static Color ColorFor(string name)
    {
        var hash = 2166136261u;
        foreach (var b in Encoding.UTF8.GetBytes(name))
            hash = (hash ^ b) * 16777619u;
        return Palette[hash % (uint)Palette.Length];
    }
}
