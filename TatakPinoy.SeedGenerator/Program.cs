using TatakPinoy.SeedGenerator;

const string Usage = """
    Tatak Pinoy seed generator

    Usage:
      dotnet run --project TatakPinoy.SeedGenerator -- [command]

    Commands:
      generate   Read seed/*.csv, draw the seed images and write database/create-and-seed.sql (default)
      --help     Show this message
    """;

var command = args.Length == 0 ? "generate" : args[0].ToLowerInvariant();

switch (command)
{
    case "--help" or "-h" or "help":
        Console.WriteLine(Usage);
        return 0;

    case "generate":
        return Generate.Run(RepoRoot.Find());

    default:
        Console.Error.WriteLine($"Unknown command '{args[0]}'.");
        Console.Error.WriteLine(Usage);
        return 1;
}
