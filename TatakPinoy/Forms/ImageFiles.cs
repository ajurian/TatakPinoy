using System.Runtime.InteropServices;

namespace TatakPinoy.Forms;

/// <summary>Loads images for display without locking the file (docs/ui-guidelines.md Section 9.5).</summary>
internal static class ImageFiles
{
    public const string NotFoundText = "Image file not found";

    /// <summary>
    /// A copy of the image at <paramref name="fullPath"/>, or null when the file is missing or is not
    /// a readable image. The file is closed again before this returns, so it can be copied or deleted.
    /// </summary>
    public static Bitmap? TryLoad(string? fullPath)
    {
        if (string.IsNullOrWhiteSpace(fullPath) || !File.Exists(fullPath))
            return null;

        try
        {
            using var source = Image.FromFile(fullPath);
            return new Bitmap(source);
        }
        catch (Exception ex) when (ex is OutOfMemoryException or ArgumentException or IOException
                                       or UnauthorizedAccessException or ExternalException)
        {
            // GDI+ reports a file that isn't an image as OutOfMemoryException.
            return null;
        }
    }

    /// <summary>
    /// Shows the image at <paramref name="fullPath"/> in <paramref name="slot"/>, or "Image file not found"
    /// in <paramref name="missing"/> when it can't be loaded. Disposes the image the slot showed before.
    /// Returns whether the image loaded.
    /// </summary>
    public static bool ShowIn(PictureBox slot, Label missing, string? fullPath)
    {
        var image = TryLoad(fullPath);
        Replace(slot, image);
        missing.Text = NotFoundText;
        missing.Visible = image is null;
        return image is not null;
    }

    /// <summary>Puts <paramref name="image"/> in the slot and disposes the one it replaces.</summary>
    public static void Replace(PictureBox slot, Image? image)
    {
        var old = slot.Image;
        slot.Image = image;
        old?.Dispose();
    }
}
