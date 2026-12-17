namespace Encounter_runner;

class CliOptions
{
    public bool Help { get; private set; }
    public bool Man { get; private set; }
    public bool Verbose { get; private set; }
    public bool Plan { get; private set; }
    public bool ListEnemies { get; private set; }
    public int Players { get; private set; }
    public List<int> Levels { get; } = [];
    public Difficulty? Difficulty { get; private set; }
    public string? DatabasePath { get; private set; }
    public bool RandomSelection { get; private set; }
    public string? RandomType { get; private set; }
    public string? RandomSubtype { get; private set; }
    public string? RandomCategory { get; private set; }
    public double? MinChallengeRating { get; private set; }
    public double? MaxChallengeRating { get; private set; }
    public int? Count { get; private set; }
    public bool SameRandom { get; private set; }
    public List<string> EnemyJsonPaths { get; } = [];
    public List<EnemyRequest> Enemies { get; } = [];
    public List<string> PlayerNames { get; } = [];
    public List<int> PlayerHitPoints { get; } = [];

    public static CliOptions Parse(string[] args)
    {
        var options = new CliOptions();
        for (var index = 0; index < args.Length; index++)
        {
            var argument = args[index];
            string Value()
            {
                if (++index >= args.Length)
                {
                    throw new ArgumentException($"L'option « {argument} » exige une valeur.");
                }

                return args[index];
            }

            switch (argument)
            {
                case "-h":
                case "--help":
                    options.Help = true;
                    break;
                case "--man":
                    options.Man = true;
                    break;
                case "--verbose":
                    options.Verbose = true;
                    break;
                case "--plan":
                    options.Plan = true;
                    break;
                case "--list-enemies":
                    options.ListEnemies = true;
                    break;
                case "--players":
                    options.Players = Program.PositiveInt(Value(), "players");
                    break;
                case "--level":
                    options.Levels.Add(Program.Level(Value()));
                    break;
                case "--levels":
                    options.Levels.AddRange(Value().Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
                        .Select(Program.Level));
                    break;
                case "--difficulty":
                    options.Difficulty = Program.ParseDifficulty(Value());
                    break;
                case "--enemy":
                    options.Enemies.Add(Program.ParseEnemyRequest(Value()));
                    break;
                case "-r":
                case "--random":
                    options.RandomSelection = true;
                    if (index + 1 < args.Length && !args[index + 1].StartsWith("-", StringComparison.Ordinal))
                    {
                        var type = args[++index];
                        options.RandomType = type.Equals("any", StringComparison.OrdinalIgnoreCase) ? null : type;
                    }
                    break;
                case "-c":
                case "--count":
                    options.Count = Program.PositiveInt(Value(), "count");
                    break;
                case "--subtype":
                    options.RandomSubtype = Value();
                    break;
                case "--category":
                    options.RandomCategory = Value();
                    break;
                case "--cr-min":
                    options.MinChallengeRating = Program.ParseChallengeRating(Value(), "minimum CR");
                    break;
                case "--cr-max":
                    options.MaxChallengeRating = Program.ParseChallengeRating(Value(), "maximum CR");
                    break;
                case "--same":
                    options.SameRandom = true;
                    break;
                case "--enemy-json":
                    options.EnemyJsonPaths.Add(Value());
                    break;
                case "--database":
                    options.DatabasePath = Value();
                    break;
                case "--player-name":
                    options.PlayerNames.AddRange(Value().Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries));
                    break;
                case "--player-hp":
                    options.PlayerHitPoints.AddRange(Value().Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
                        .Select(value => Program.PositiveInt(value, "player HP")));
                    break;
                default:
                    throw new ArgumentException($"Option inconnue : « {argument} ».");
            }
        }

        if (!options.RandomSelection && (options.Count is not null || options.SameRandom))
        {
            throw new ArgumentException("--count et --same ne s'utilisent qu'avec --random.");
        }
        if (!options.RandomSelection &&
            (options.RandomSubtype is not null || options.RandomCategory is not null ||
             options.MinChallengeRating is not null || options.MaxChallengeRating is not null))
        {
            throw new ArgumentException("--subtype, --category, --cr-min et --cr-max ne s'utilisent qu'avec --random.");
        }
        if (options.MinChallengeRating is not null && options.MaxChallengeRating is not null &&
            options.MinChallengeRating > options.MaxChallengeRating)
        {
            throw new ArgumentException("Le FP minimal ne peut pas dépasser le FP maximal.");
        }

        return options;
    }
}