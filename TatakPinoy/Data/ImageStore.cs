namespace TatakPinoy.Data;

/// <summary>
/// Keeps every uploaded and seeded image inside the app's own Images folder and hands back the
/// relative path the database stores (NFR-12). Paths always use "/", so the stored value doesn't
/// depend on the OS. The app passes AppContext.BaseDirectory; tests pass a temp folder.
/// </summary>
public sealed class ImageStore(string baseDirectory)
{
    public const string RootFolder = "Images";

    private static readonly HashSet<string> AllowedExtensions =
        new([".png", ".jpg", ".jpeg", ".bmp"], StringComparer.OrdinalIgnoreCase);

    /// <summary>The Images subfolder name for a kind: products, logos, proofs or ids.</summary>
    public static string FolderFor(ImageKind kind) => kind switch
    {
        ImageKind.Product => "products",
        ImageKind.Logo => "logos",
        ImageKind.Proof => "proofs",
        ImageKind.OwnerId => "ids",
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown image kind."),
    };

    /// <summary>
    /// Copies <paramref name="sourcePath"/> to Images/&lt;kind&gt;/&lt;new guid&gt;&lt;ext&gt; and returns that
    /// relative path. The original is left untouched. Throws <see cref="ArgumentException"/> for a
    /// missing file or a type other than PNG, JPEG or BMP; the form's file dialog filter makes
    /// either one a bug.
    /// </summary>
    public string Save(string sourcePath, ImageKind kind)
    {
        var extension = Path.GetExtension(sourcePath);
        if (!AllowedExtensions.Contains(extension))
            throw new ArgumentException($"'{Path.GetFileName(sourcePath)}' is not a PNG, JPEG or BMP image.", nameof(sourcePath));
        if (!File.Exists(sourcePath))
            throw new ArgumentException($"The file '{sourcePath}' doesn't exist.", nameof(sourcePath));

        var relative = $"{RootFolder}/{FolderFor(kind)}/{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        var target = Resolve(relative);
        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
        File.Copy(sourcePath, target);
        return relative;
    }

    /// <summary>The full path of a stored relative path, inside the app folder.</summary>
    public string Resolve(string relativePath) =>
        Path.GetFullPath(Path.Combine(baseDirectory, relativePath.Replace('/', Path.DirectorySeparatorChar)));
}
