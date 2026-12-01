using TatakPinoy.Data;

namespace TatakPinoy.Tests.Data;

public sealed class ImageStoreTests : IDisposable
{
    private readonly string _appDir = Directory.CreateTempSubdirectory("tp-app-").FullName;
    private readonly string _sourceDir = Directory.CreateTempSubdirectory("tp-src-").FullName;
    private readonly ImageStore _store;

    public ImageStoreTests() => _store = new ImageStore(_appDir);

    public void Dispose()
    {
        Directory.Delete(_appDir, recursive: true);
        Directory.Delete(_sourceDir, recursive: true);
    }

    private string SourceFile(string name, string content = "image bytes")
    {
        var path = Path.Combine(_sourceDir, name);
        File.WriteAllText(path, content);
        return path;
    }

    [Theory]
    [InlineData(ImageKind.Product, "products")]
    [InlineData(ImageKind.Logo, "logos")]
    [InlineData(ImageKind.Proof, "proofs")]
    [InlineData(ImageKind.OwnerId, "ids")]
    public void Save_copies_into_the_kinds_subfolder_with_a_new_name(ImageKind kind, string folder)
    {
        var source = SourceFile("bag.jpg");

        var relative = _store.Save(source, kind);

        Assert.StartsWith($"Images/{folder}/", relative);
        Assert.EndsWith(".jpg", relative);
        Assert.NotEqual($"Images/{folder}/bag.jpg", relative);
        Assert.Equal("image bytes", File.ReadAllText(_store.Resolve(relative)));
        Assert.True(File.Exists(source));
    }

    [Fact]
    public void Same_file_saved_twice_gives_two_copies()
    {
        var source = SourceFile("bag.png");

        var first = _store.Save(source, ImageKind.Product);
        var second = _store.Save(source, ImageKind.Product);

        Assert.NotEqual(first, second);
        Assert.True(File.Exists(_store.Resolve(first)));
        Assert.True(File.Exists(_store.Resolve(second)));
    }

    [Fact]
    public void Returned_path_is_relative_with_no_drive_letter()
    {
        var relative = _store.Save(SourceFile("logo.PNG"), ImageKind.Logo);

        Assert.StartsWith("Images/", relative);
        Assert.False(Path.IsPathRooted(relative));
        Assert.DoesNotContain(':', relative);
        Assert.DoesNotContain('\\', relative);
    }

    [Fact]
    public void Resolve_points_inside_the_app_images_folder()
    {
        var relative = _store.Save(SourceFile("proof.jpeg"), ImageKind.Proof);

        var full = _store.Resolve(relative);

        Assert.StartsWith(Path.Combine(_appDir, "Images"), full);
        Assert.True(File.Exists(full));
    }

    [Theory]
    [InlineData("id.png")]
    [InlineData("id.JPG")]
    public void Accepts_png_and_jpg_ignoring_case(string name) =>
        Assert.True(File.Exists(_store.Resolve(_store.Save(SourceFile(name), ImageKind.OwnerId))));

    [Theory]
    [InlineData("proof.pdf")]
    [InlineData("proof.bmp")]
    public void Non_png_or_jpg_is_refused_and_nothing_is_copied(string name)
    {
        Assert.Throws<ArgumentException>(() => _store.Save(SourceFile(name), ImageKind.Proof));

        Assert.False(Directory.Exists(Path.Combine(_appDir, "Images", "proofs"))
                     && Directory.EnumerateFiles(Path.Combine(_appDir, "Images", "proofs")).Any());
    }

    [Fact]
    public void Missing_file_is_refused() =>
        Assert.Throws<ArgumentException>(() => _store.Save(Path.Combine(_sourceDir, "nope.png"), ImageKind.Product));
}
