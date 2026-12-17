using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Encounter_runner;

internal static class Program
{
    public static int Main(string[] args)
    {
        try
        {
            var options = CliOptions.Parse(args);
            if (options.Help)
            {
                UI.PrintHelp();
                return 0;
            }

            if (options.Man)
            {
                UI.PrintManual();
                return 0;
            }

            var databasePath = FindDatabase(options.DatabasePath);
            var enemies = EnemyLoader.LoadDatabase(databasePath);
            foreach (var path in options.EnemyJsonPaths)
            {
                enemies.AddRange(EnemyLoader.LoadJson(path));
            }

            if (options.Verbose)
            {
                Console.WriteLine($"Base de données des ennemis : {databasePath}");
                Console.WriteLine($"{enemies.Count} fiches d'ennemis chargées.");
            }

            if (options.ListEnemies)
            {
                foreach (var enemy in enemies.OrderBy(enemy => enemy.Name))
                {
                    Console.WriteLine($"{enemy.Name} (type : {enemy.Type}" +
                                      $"{(string.IsNullOrWhiteSpace(enemy.Category) ? "" : $", catégorie : {enemy.Category}")}, " +
                                      $"FP {enemy.ChallengeRating})");
                }

                return 0;
            }

            if (options.RandomSelection && options.Enemies.Count != 0)
            {
                throw new ArgumentException("Utilisez --enemy ou --random, mais pas les deux.");
            }

            if (options.Players <= 0 || options.Levels.Count == 0)
            {
                throw new ArgumentException("Indiquez --players et --level ou --levels.");
            }

            var levels = ExpandLevels(options);
            var thresholds = EncounterCalculator.CalculateThresholds(levels);

            if (options.Plan)
            {
                PrintPlan(enemies, thresholds, options.Difficulty ?? Difficulty.Medium, options.Verbose);
                return 0;
            }

            var encounter = options.RandomSelection
                ? SelectRandomEnemies(enemies, options.RandomType, options.Count ?? 1, options.SameRandom,
                    options.MinChallengeRating, options.MaxChallengeRating, options.RandomSubtype, options.RandomCategory)
                : options.Enemies.Count == 0
                    ? SelectEnemies(enemies)
                    : ResolveEnemies(enemies, options.Enemies);
            if (encounter.Count == 0)
            {
                throw new ArgumentException("An encounter must contain at least one enemy.");
            }

            var adjustedXp = EncounterCalculator.AdjustedXp(encounter, thresholds.PartySize);
            var actualDifficulty = EncounterCalculator.GetDifficulty(adjustedXp, thresholds);
            Console.WriteLine();
            Console.WriteLine(Combat.Colorize($"Groupe : {levels.Count} joueur(s), niveau(x) {string.Join(", ", levels)}",
                Combat.Cyan));
            Console.WriteLine($"Rencontre : {Combat.Colorize($"{encounter.Count} ennemi(s)", Combat.Magenta)}, " +
                              $"{Combat.Colorize($"{encounter.Sum(e => e.ExperiencePoints)} XP", Combat.Blue)} " +
                              $"(adjusted {Combat.Colorize($"{adjustedXp} XP", Combat.Yellow)}, " +
                              $"{Combat.Colorize(UI.DifficultyName(actualDifficulty), Combat.Bold + Combat.Green)})");
            if (options.Difficulty is not null && actualDifficulty != options.Difficulty)
            {
                Console.WriteLine($"Difficulté demandée : {UI.DifficultyName(options.Difficulty.Value)}; difficulté calculée : {UI.DifficultyName(actualDifficulty)}.");
            }

            if (options.Verbose)
            {
                PrintThresholds(thresholds);
            }

            Combat.Run(encounter, levels.Count, options.PlayerNames, options.PlayerHitPoints, options.Verbose);
            return 0;
        }
        catch (ArgumentException exception)
        {
            Console.Error.WriteLine($"Erreur : {exception.Message}");
            Console.Error.WriteLine("Utilisez --help pour afficher l'aide.");
            return 2;
        }
        catch (IOException exception)
        {
            Console.Error.WriteLine($"Erreur de fichier : {exception.Message}");
            return 2;
        }
        catch (JsonException exception)
        {
            Console.Error.WriteLine($"Fichier JSON d'ennemi invalide : {exception.Message}");
            return 2;
        }
    }

    public static List<int> ExpandLevels(CliOptions options)
    {
        if (options.Levels.Count == 1)
        {
            return Enumerable.Repeat(options.Levels[0], options.Players).ToList();
        }

        if (options.Levels.Count != options.Players)
        {
            throw new ArgumentException("Indiquez un niveau commun avec --level ou exactement un niveau par joueur avec --levels.");
        }

        return options.Levels;
    }

    public static string FindDatabase(string? requestedPath)
    {
        if (requestedPath is not null)
        {
            var requested = Path.GetFullPath(requestedPath);
            if (!Directory.Exists(requested))
            {
                throw new ArgumentException($"Dossier de la base des ennemis introuvable : {requested}");
            }

            return requested;
        }

        var candidates = new[]
        {
            Path.Combine(Environment.CurrentDirectory, "conf", "Enemy_Database", "enemies"),
            Path.Combine(AppContext.BaseDirectory, "conf", "Enemy_Database", "enemies"),
            Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "conf", "Enemy_Database", "enemies")
        };
        var database = candidates.Select(Path.GetFullPath).FirstOrDefault(Directory.Exists);
        if (database is null)
        {
            throw new ArgumentException("Impossible de trouver conf/Enemy_Database/enemies. Utilisez --database <dossier>.");
        }

        return database;
    }

    public static List<Enemy> SelectEnemies(List<Enemy> enemies)
    {
        Console.WriteLine(Combat.Colorize("Choisissez la méthode de sélection :", Combat.Bold + Combat.Cyan));
        Console.WriteLine(Combat.Colorize("  1. Ennemi aléatoire", Combat.Blue));
        Console.WriteLine(Combat.Colorize("  2. Ennemi aléatoire par type", Combat.Blue));
        Console.WriteLine(Combat.Colorize("  3. Choisir par nom", Combat.Blue));
        Console.Write(Combat.Colorize("Choix [1-3] : ", Combat.Yellow));
        var selection = Console.ReadLine()?.Trim();
        if (selection == "1")
        {
            return SelectRandomInteractively(enemies, null);
        }

        if (selection == "2")
        {
            var type = SelectType(enemies);
            return type is null ? [] : SelectRandomInteractively(enemies, type);
        }

        if (selection == "3")
        {
            return SelectByName(enemies);
        }

        Console.WriteLine("Choisissez 1, 2 ou 3.");
        return [];
    }

    public static List<Enemy> SelectRandomInteractively(List<Enemy> enemies, string? type)
    {
        Console.WriteLine(Combat.Colorize("Choisissez le terrain :", Combat.Bold + Combat.Cyan));
        Console.WriteLine(Combat.Colorize("  1. Tous les terrains", Combat.Blue));
        Console.WriteLine(Combat.Colorize("  2. Lac / rivière", Combat.Blue));
        Console.WriteLine(Combat.Colorize("  3. Forêt", Combat.Blue));
        Console.WriteLine(Combat.Colorize("  4. Montagne", Combat.Blue));
        Console.WriteLine(Combat.Colorize("  5. Désert", Combat.Blue));
        Console.WriteLine(Combat.Colorize("  6. Marais", Combat.Blue));
        Console.WriteLine(Combat.Colorize("  7. Arctique", Combat.Blue));
        Console.WriteLine(Combat.Colorize("  8. Souterrain", Combat.Blue));
        Console.WriteLine(Combat.Colorize("  9. Urbain", Combat.Blue));
        Console.WriteLine(Combat.Colorize(" 10. Littoral", Combat.Blue));
        Console.Write(Combat.Colorize("Terrain [1] : ", Combat.Yellow));
        var terrainInput = Console.ReadLine()?.Trim();
        var terrain = terrainInput switch
        {
            null or "" or "1" => "Any",
            "2" => "Lake / river",
            "3" => "Forest / woods",
            "4" => "Mountain",
            "5" => "Desert",
            "6" => "Swamp",
            "7" => "Arctic",
            "8" => "Underground",
            "9" => "Urban",
            "10" => "Coastal",
            _ => throw new ArgumentException("Choose a terrain from 1 to 10.")
        };

        var candidates = FilterByTerrain(FilterByType(enemies, type), terrain).ToList();
        if (candidates.Count == 0)
        {
            Console.WriteLine($"Aucun ennemi ne correspond au type et au terrain choisis ({terrain}).");
            return [];
        }

        Console.WriteLine($"{candidates.Count} ennemis correspondent aux critères.");
        Console.Write(Combat.Colorize("Nombre d'ennemis à choisir [1] : ", Combat.Yellow));
        var countText = Console.ReadLine();
        var count = string.IsNullOrWhiteSpace(countText) ? 1 : ParsePositiveInteger(countText, "count");
        Console.Write(Combat.Colorize("Répéter le même ennemi aléatoire ? [o/N] : ", Combat.Yellow));
        var repeatAnswer = Console.ReadLine()?.Trim();
        var same = repeatAnswer?.Equals("o", StringComparison.OrdinalIgnoreCase) == true ||
               repeatAnswer?.Equals("y", StringComparison.OrdinalIgnoreCase) == true;
        if (!same && count > candidates.Count)
        {
            throw new ArgumentException($"Impossible de choisir {count} ennemis différents : seuls {candidates.Count} correspondent.");
        }

        var selected = SelectRandomEnemies(candidates, null, count, same);
        Console.WriteLine($"Terrain : {Combat.Colorize(terrain, Combat.Green)}");
        return selected;
    }

    public static string? SelectType(List<Enemy> enemies)
    {
        var types = enemies.Select(enemy => enemy.Type).Where(type => !string.IsNullOrWhiteSpace(type))
            .Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(type => type, StringComparer.OrdinalIgnoreCase).ToList();
        Console.WriteLine(Combat.Colorize("Types de créatures disponibles :", Combat.Bold + Combat.Cyan));
        for (var index = 0; index < types.Count; index++)
        {
            Console.WriteLine(Combat.Colorize($"  {index + 1}. {types[index]}", Combat.Blue));
        }

        Console.Write(Combat.Colorize("Nom ou numéro du type de créature : ", Combat.Yellow));
        var value = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        if (int.TryParse(value, out var typeIndex) && typeIndex >= 1 && typeIndex <= types.Count)
        {
            return types[typeIndex - 1];
        }

        var match = types.FirstOrDefault(type => type.Equals(value, StringComparison.OrdinalIgnoreCase));
        if (match is null)
        {
            Console.WriteLine($"Type d'ennemi inconnu : « {value} ».");
        }

        return match;
    }

    public static List<Enemy> SelectByName(List<Enemy> enemies)
    {
        Console.WriteLine(Combat.Colorize("Ennemis disponibles (saisissez un nom ou une partie; laissez vide pour terminer) :",
            Combat.Bold + Combat.Cyan));
        var selected = new List<Enemy>();
        while (true)
        {
            Console.Write(Combat.Colorize("Ennemi> ", Combat.Yellow));
            var query = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(query))
            {
                break;
            }

            var matches = enemies.Where(enemy => enemy.Name.Contains(query.Trim(), StringComparison.OrdinalIgnoreCase))
                .OrderBy(enemy => enemy.Name)
                .Take(12)
                .ToList();
            if (matches.Count == 0)
            {
                Console.WriteLine("Aucun ennemi correspondant.");
                continue;
            }

            for (var index = 0; index < matches.Count; index++)
            {
                Console.WriteLine($"{Combat.Colorize($"  {index + 1}. {matches[index].Name}", Combat.Blue)} " +
                                  $"(CR {matches[index].ChallengeRating}, {matches[index].ExperiencePoints} XP, " +
                                  $"{matches[index].HitPoints} HP)");
            }

            Console.Write(Combat.Colorize("Choisissez un numéro (ou saisissez une autre recherche) : ", Combat.Yellow));
            var choice = Console.ReadLine();
            if (int.TryParse(choice, out var selectedIndex) && selectedIndex >= 1 && selectedIndex <= matches.Count)
            {
                Console.Write(Combat.Colorize("Nombre [1] : ", Combat.Yellow));
                var countText = Console.ReadLine();
                var count = string.IsNullOrWhiteSpace(countText) ? 1 : ParsePositiveInteger(countText, "count");
                for (var i = 0; i < count; i++)
                {
                    selected.Add(matches[selectedIndex - 1].Copy());
                }
            }
            else if (!string.IsNullOrWhiteSpace(choice))
            {
                query = choice;
                var enemy = enemies.FirstOrDefault(e => e.Name.Equals(query, StringComparison.OrdinalIgnoreCase) ||
                                                        e.Id.Equals(query, StringComparison.OrdinalIgnoreCase));
                if (enemy is null)
                {
                    Console.WriteLine("Aucun nom ni identifiant exact ne correspond.");
                    continue;
                }

                Console.Write(Combat.Colorize("Nombre [1] : ", Combat.Yellow));
                var countText = Console.ReadLine();
                var count = string.IsNullOrWhiteSpace(countText) ? 1 : ParsePositiveInteger(countText, "count");
                for (var i = 0; i < count; i++)
                {
                    selected.Add(enemy.Copy());
                }
            }
        }

        return selected;
    }

    public static List<Enemy> SelectRandomEnemies(List<Enemy> enemies, string? type, int count, bool same,
        double? minChallengeRating = null, double? maxChallengeRating = null,
        string? subtype = null, string? category = null)
    {
        var candidates = FilterByType(enemies, type).ToList();
        if (!string.IsNullOrWhiteSpace(subtype))
        {
            candidates = candidates.Where(enemy =>
                !string.IsNullOrWhiteSpace(enemy.Subtype) &&
                enemy.Subtype.Contains(subtype, StringComparison.OrdinalIgnoreCase)).ToList();
        }
        if (!string.IsNullOrWhiteSpace(category))
        {
            candidates = candidates.Where(enemy =>
                enemy.Category.Contains(category, StringComparison.OrdinalIgnoreCase)).ToList();
        }
        candidates = FilterByChallengeRating(candidates, minChallengeRating, maxChallengeRating).ToList();
        if (candidates.Count == 0)
        {
            throw new ArgumentException("Aucun ennemi ne correspond aux filtres. Utilisez --list-enemies pour consulter la liste.");
        }

        if (!same && count > candidates.Count)
        {
            throw new ArgumentException($"Impossible de choisir {count} ennemis différents : seuls {candidates.Count} correspondent au type « {type ?? "tous"} ».");
        }

        var chosen = candidates[Random.Shared.Next(candidates.Count)];
        var selections = same
            ? Enumerable.Repeat(chosen, count)
            : candidates.OrderBy(_ => Random.Shared.Next()).Take(count);
        var result = selections.Select(enemy => enemy.Copy()).ToList();
        var filters = new List<string>();
        if (type is not null) filters.Add($"type {type}");
        if (subtype is not null) filters.Add($"sous-type {subtype}");
        if (category is not null) filters.Add($"catégorie {category}");
        if (minChallengeRating is not null) filters.Add($"FP >= {minChallengeRating}");
        if (maxChallengeRating is not null) filters.Add($"FP <= {maxChallengeRating}");
        Console.WriteLine($"Sélection aléatoire{(filters.Count == 0 ? "" : $" ({string.Join(", ", filters)})")} : " +
                          string.Join(", ", result.Select(enemy => enemy.Name)));
        return result;
    }

    public static IEnumerable<Enemy> FilterByType(IEnumerable<Enemy> enemies, string? type) =>
        type is null
            ? enemies
            : enemies.Where(enemy => GetEnemyTypes(enemy).Any(candidate =>
                candidate.Equals(type, StringComparison.OrdinalIgnoreCase)));

    public static IEnumerable<Enemy> FilterByTerrain(IEnumerable<Enemy> enemies, string terrain)
    {
        if (terrain.Equals("Any", StringComparison.OrdinalIgnoreCase))
        {
            return enemies;
        }

        var keywords = terrain switch
        {
            "Lake / river" => new[]
            {
                "aquatic", "water", "lake", "river", "fish", "shark", "octopus", "crab",
                "crocodile", "turtle", "eel", "whale", "sea horse", "merfolk", "sahuagin",
                "sea hag", "water elemental", "dragon turtle", "kraken", "quipper"
            },
            "Forest / woods" => new[]
            {
                "forest", "wood", "wolf", "bear", "boar", "deer", "elk", "owl", "fox",
                "spider", "dryad", "satyr", "unicorn", "blink dog", "treant", "owlbear",
                "giant wasp", "giant weasel"
            },
            "Mountain" => new[]
            {
                "mountain", "roc", "griffon", "wyvern", "eagle", "goat", "yeti",
                "behir", "gargoyle", "cliff", "pegasus"
            },
            "Desert" => new[]
            {
                "desert", "camel", "scorpion", "sand", "mummy", "sphinx", "lamia",
                "blue dragon", "brass dragon", "fire elemental", "efreeti", "dust mephit"
            },
            "Swamp" => new[]
            {
                "swamp", "bog", "marsh", "lizardfolk", "crocodile", "frog", "toad", "hag",
                "hydra", "ooze", "will-o'-wisp", "shambling mound", "otyugh", "bullywug"
            },
            "Arctic" => new[]
            {
                "arctic", "ice", "frost", "white dragon", "polar", "yeti", "remorhaz",
                "mammoth", "winter wolf", "frost giant", "ice devil", "ice mephit"
            },
            "Underground" => new[]
            {
                "underdark", "underground", "cave", "cavern", "dark", "deep", "drow",
                "duergar", "grimlock", "grick", "umber", "troglodyte", "ettercap", "myconid",
                "bulette", "xorn", "rust monster", "mimic", "kobold"
            },
            "Urban" => new[]
            {
                "urban", "city", "guard", "bandit", "assassin", "commoner", "noble",
                "spy", "thug", "knight", "animated armor", "flying sword", "homunculus",
                "golem", "mimic"
            },
            "Coastal" => new[]
            {
                "coast", "coastal", "shore", "beach", "sea", "ocean", "reef", "shark",
                "crab", "octopus", "whale", "dolphin", "sahuagin", "merfolk", "harpy",
                "sea hag", "dragon turtle", "kraken"
            },
            _ => throw new ArgumentException($"Terrain inconnu : « {terrain} ».")
        };

        return enemies.Where(enemy =>
            keywords.Any(keyword =>
                $"{enemy.Name} {enemy.Type} {enemy.Subtype}".Contains(keyword, StringComparison.OrdinalIgnoreCase)));
    }

    public static IEnumerable<Enemy> FilterByChallengeRating(IEnumerable<Enemy> enemies,
        double? minimum, double? maximum) =>
        enemies.Where(enemy =>
            (!minimum.HasValue || enemy.ChallengeRating >= minimum.Value) &&
            (!maximum.HasValue || enemy.ChallengeRating <= maximum.Value));

    public static IEnumerable<string> GetEnemyTypes(Enemy enemy)
    {
        if (!string.IsNullOrWhiteSpace(enemy.Type)) yield return enemy.Type;
        if (!string.IsNullOrWhiteSpace(enemy.Subtype)) yield return enemy.Subtype;
        if (!string.IsNullOrWhiteSpace(enemy.Category)) yield return enemy.Category;
    }

    public static List<Enemy> ResolveEnemies(List<Enemy> enemies, List<EnemyRequest> requests)
    {
        var encounter = new List<Enemy>();
        foreach (var request in requests)
        {
            var enemy = enemies.FirstOrDefault(candidate =>
                candidate.Name.Equals(request.Name, StringComparison.OrdinalIgnoreCase) ||
                candidate.Id.Equals(request.Name, StringComparison.OrdinalIgnoreCase));
            if (enemy is null)
            {
                throw new ArgumentException($"Ennemi « {request.Name} » introuvable. Utilisez --list-enemies pour consulter les noms disponibles.");
            }

            for (var i = 0; i < request.Count; i++)
            {
                encounter.Add(enemy.Copy());
            }
        }

        return encounter;
    }

    public static void PrintPlan(List<Enemy> enemies, Thresholds thresholds, Difficulty requested, bool verbose)
    {
        var target = thresholds.For(requested);
        var candidates = enemies.Where(enemy => enemy.ExperiencePoints > 0 && enemy.ExperiencePoints <= target)
            .OrderBy(enemy => enemy.ExperiencePoints)
            .ToList();
        if (candidates.Count == 0)
        {
            Console.WriteLine($"Aucun ennemi de la base ne respecte le seuil {UI.DifficultyName(requested)} ({target} XP).");
            return;
        }

        var plan = new List<Enemy>();
        var bestAdjustedXp = 0;
        var candidatesByXp = candidates.GroupBy(enemy => enemy.ExperiencePoints)
            .ToDictionary(group => group.Key, group => group.First());
        var xpValues = candidatesByXp.Keys.OrderDescending().ToList();
        for (var count = 1; count <= 6; count++)
        {
            var baseXpBudget = (int)(target / EncounterCalculator.Multiplier(count, thresholds.PartySize));
            var reachable = new HashSet<int> { 0 };
            var parents = new List<Dictionary<int, (int PreviousXp, int EnemyXp)>>();
            for (var slot = 0; slot < count; slot++)
            {
                var nextReachable = new HashSet<int>();
                var parent = new Dictionary<int, (int PreviousXp, int EnemyXp)>();
                foreach (var subtotal in reachable)
                {
                    foreach (var xp in xpValues)
                    {
                        var total = subtotal + xp;
                        if (total > baseXpBudget)
                        {
                            continue;
                        }

                        if (nextReachable.Add(total))
                        {
                            parent.Add(total, (subtotal, xp));
                        }
                    }
                }

                reachable = nextReachable;
                parents.Add(parent);
                if (reachable.Count == 0) break;
            }

            if (reachable.Count == 0)
            {
                continue;
            }

            var bestBaseXp = reachable.Max();
            var adjustedXp = (int)Math.Ceiling(bestBaseXp * EncounterCalculator.Multiplier(count, thresholds.PartySize));
            if (adjustedXp > bestAdjustedXp)
            {
                var suggestion = new List<Enemy>();
                var currentXp = bestBaseXp;
                for (var slot = count - 1; slot >= 0; slot--)
                {
                    var step = parents[slot][currentXp];
                    suggestion.Add(candidatesByXp[step.EnemyXp].Copy());
                    currentXp = step.PreviousXp;
                }

                plan = suggestion;
                bestAdjustedXp = adjustedXp;
            }

            if (bestAdjustedXp == target)
            {
                break;
            }
        }

        var actualDifficulty = EncounterCalculator.GetDifficulty(bestAdjustedXp, thresholds);
        var label = actualDifficulty == requested
            ? $"Proposition {UI.DifficultyName(requested)}"
            : $"Option {UI.DifficultyName(actualDifficulty)} la plus proche de la difficulté {UI.DifficultyName(requested)}";
        Console.WriteLine($"Rencontre : {label} (cible : {target} XP ajustés)");
        foreach (var group in plan.GroupBy(enemy => enemy.Name).OrderBy(group => group.Key))
        {
            Console.WriteLine($"  {group.Count()} x {group.Key} — FP {group.First().ChallengeRating}, " +
                              $"{group.First().ExperiencePoints} XP chacun");
        }

        Console.WriteLine($"Total : {plan.Sum(enemy => enemy.ExperiencePoints)} XP de base, {bestAdjustedXp} XP ajustés " +
                  $"({UI.DifficultyName(actualDifficulty)}).");
        if (verbose)
        {
            PrintThresholds(thresholds);
        }
    }

    public static void PrintThresholds(Thresholds thresholds)
    {
        Console.WriteLine($"Seuils : facile {thresholds.Easy}, moyenne {thresholds.Medium}, " +
                  $"difficile {thresholds.Hard}, mortelle {thresholds.Deadly} XP.");
    }

    public static int ParsePositiveInteger(string value, string label)
    {
        if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed) || parsed <= 0)
        {
            throw new ArgumentException($"{label} must be a positive whole number.");
        }

        return parsed;
    }

    public static int PositiveInt(string value, string label)
    {
        if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number) || number <= 0)
        {
            throw new ArgumentException($"{label} must be a positive whole number.");
        }

        return number;
    }

    public static double ParseChallengeRating(string value, string label)
    {
        if (!double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var rating) ||
            rating < 0)
        {
            throw new ArgumentException($"{label} must be a non-negative number.");
        }

        return rating;
    }

    public static int Level(string value)
    {
        var level = PositiveInt(value, "level");
        return level <= 20 ? level : throw new ArgumentException("Player level must be between 1 and 20.");
    }

    public static Difficulty ParseDifficulty(string value) =>
        value.ToLowerInvariant() switch
        {
            "easy" => Difficulty.Easy,
            "medium" => Difficulty.Medium,
            "hard" => Difficulty.Hard,
            "deadly" => Difficulty.Deadly,
            _ => throw new ArgumentException("Difficulty must be easy, medium, hard, or deadly.")
        };

    public static EnemyRequest ParseEnemyRequest(string value)
    {
        var separator = value.LastIndexOf(':');
        if (separator < 0)
        {
            return new EnemyRequest(value.Trim(), 1);
        }

        var name = value[..separator].Trim();
        if (name.Length == 0 || !int.TryParse(value[(separator + 1)..], out var count) || count <= 0)
        {
            throw new ArgumentException($"Invalid enemy value '{value}'. Use --enemy \"name:count\".");
        }

        return new EnemyRequest(name, count);
    }
}

internal sealed record EnemyRequest(string Name, int Count);