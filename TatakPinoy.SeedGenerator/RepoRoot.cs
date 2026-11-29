namespace TatakPinoy.SeedGenerator;

/// <summary>Finds the repository root: the nearest folder holding TatakPinoy.slnx.</summary>
internal static class RepoRoot
{
    public static string Find()
    {
        foreach (var start in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
        {
            for (var dir = new DirectoryInfo(start); dir is not null; dir = dir.Parent)
            {
                if (File.Exists(Path.Combine(dir.FullName, "TatakPinoy.slnx")))
                    return dir.FullName;
            }
        }

        throw new InvalidOperationException(
            "Can't find TatakPinoy.slnx above the current folder. Run the generator from inside the repository.");
    }
}
