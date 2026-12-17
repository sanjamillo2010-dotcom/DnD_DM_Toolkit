namespace Loot_Generator;

internal sealed record Options(
    string? Location,
    int Count,
    int? Seed,
    string? ExportPath,
    bool Help,
    bool ListLocations)
{
    public static Options Parse(string[] args)
    {
        string? location = null;
        string? exportPath = null;
        int count = 5;
        int? seed = null;
        bool help = false;
        bool listLocations = false;

        for (var index = 0; index < args.Length; index++)
        {
            switch (args[index])
            {
                case "-h":
                case "--help":
                    help = true;
                    break;
                case "--list-locations":
                case "--liste-lieux":
                    listLocations = true;
                    break;
                case "-l":
                case "--location":
                case "--lieu":
                    location = ReadValue(args, ref index, "--location");
                    break;
                case "-c":
                case "--count":
                case "--nombre":
                    var countValue = ReadValue(args, ref index, "--count");
                    if (!int.TryParse(countValue, out count) || count < 1 || count > 100)
                    {
                        throw new ArgumentException("--count must be a whole number from 1 to 100.");
                    }
                    break;
                case "--seed":
                    var seedValue = ReadValue(args, ref index, "--seed");
                    if (!int.TryParse(seedValue, out var parsedSeed))
                    {
                        throw new ArgumentException("--seed must be an integer.");
                    }
                    seed = parsedSeed;
                    break;
                case "-e":
                case "--export":
                    exportPath = ReadValue(args, ref index, "--export");
                    break;
                default:
                    throw new ArgumentException($"Unknown option '{args[index]}'.");
            }
        }

        return new Options(location, count, seed, exportPath, help, listLocations);
    }

    private static string ReadValue(string[] args, ref int index, string option)
    {
        if (index + 1 >= args.Length || args[index + 1].StartsWith('-'))
        {
            throw new ArgumentException($"{option} requires a value.");
        }

        return args[++index];
    }
} 