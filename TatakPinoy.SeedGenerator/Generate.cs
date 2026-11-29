using System.Diagnostics;
using TatakPinoy.Rules;

namespace TatakPinoy.SeedGenerator;

/// <summary>
/// The default command: read seed/*.csv, validate and build the seed with the real PasswordHasher,
/// then draw the images into TatakPinoy/Images and write database/create-and-seed.sql. Any CSV
/// error is listed and nothing is written.
/// </summary>
internal static class Generate
{
    public static int Run(string repoRoot)
    {
        var seedDir = Path.Combine(repoRoot, "seed");
        var schemaPath = Path.Combine(repoRoot, "database", "schema.sql");
        var scriptPath = Path.Combine(repoRoot, "database", "create-and-seed.sql");
        var appDir = Path.Combine(repoRoot, "TatakPinoy");

        var files = new Dictionary<string, string>();
        foreach (var name in SeedBuilder.Files.Keys)
        {
            var path = Path.Combine(seedDir, name);
            if (File.Exists(path))
                files[name] = File.ReadAllText(path);
        }

        Console.WriteLine($"Reading {seedDir} and hashing the demo password for each account (about 0.25 s each)...");
        var clock = Stopwatch.StartNew();
        var result = SeedBuilder.Build(files, PasswordHasher.Hash);
        if (!result.Succeeded)
        {
            Console.Error.WriteLine($"{result.Errors.Count} problem(s) in seed/. Nothing was written.");
            foreach (var error in result.Errors)
                Console.Error.WriteLine("  " + error);
            return 1;
        }

        var data = result.Data!;
        var images = ImageDrawer.DrawAll(data, appDir);
        SqlScriptWriter.WriteFile(scriptPath, data, File.ReadAllText(schemaPath));

        Console.WriteLine($"""
            Done in {clock.Elapsed.TotalSeconds:0.0} s.
              Users               {data.Users.Count,4}
              Brands              {data.Brands.Count,4}
              Products            {data.Products.Count,4}
              Orders              {data.Orders.Count,4}
              OrderItems          {data.OrderItems.Count,4}
              OrderStatusHistory  {data.History.Count,4}
              Reviews             {data.Reviews.Count,4}
              CartItems           {data.CartItems.Count,4}
              Reports             {data.Reports.Count,4}
              Images drawn        {images,4}  -> {Path.Combine(appDir, "Images")}
            Wrote {scriptPath}
            Rebuild the database: sqlcmd -S localhost -E -C -i database/create-and-seed.sql
            """);
        return 0;
    }
}
