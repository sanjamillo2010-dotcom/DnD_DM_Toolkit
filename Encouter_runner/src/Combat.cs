using System.Globalization;

namespace Encounter_runner;

class Combat
{
    public const string Reset = "\u001b[0m";
    public const string Red = "\u001b[91m";
    public const string Green = "\u001b[92m";
    public const string DarkGreen = "\u001b[32m";
    public const string Orange = "\u001b[33m";
    public const string Yellow = "\u001b[93m";
    public const string Blue = "\u001b[94m";
    public const string Magenta = "\u001b[95m";
    public const string Cyan = "\u001b[96m";
    private const string Dim = "\u001b[2m";
    public const string Bold = "\u001b[1m";
    public static readonly bool UseColor = !Console.IsOutputRedirected && Environment.GetEnvironmentVariable("NO_COLOR") is null;

    public static void Run(List<Enemy> enemies, int playerCount, List<string> playerNames, List<int> playerHitPoints, bool verbose)
    {
        ClearScreen();

        if (playerNames.Count != 0 && playerNames.Count != playerCount)
        {
            throw new ArgumentException("Indiquez exactement un --player-name par joueur.");
        }

        if (playerHitPoints.Count != 0 && playerHitPoints.Count != playerCount)
        {
            throw new ArgumentException("Indiquez exactement un --player-hp par joueur.");
        }

        var combatants = new List<Combatant>();
        for (var i = 0; i < playerCount; i++)
        {
            var name = playerNames.Count == 0 ? $"Joueur {i + 1}" : playerNames[i];
            combatants.Add(new Combatant(name, true, playerHitPoints.Count == 0 ? null : playerHitPoints[i],
                playerHitPoints.Count == 0 ? null : playerHitPoints[i]));
        }

        var enemyIndex = 0;
        foreach (var enemy in enemies)
        {
            enemyIndex++;
            enemy.CombatName = $"{enemy.Name} {enemyIndex}";
            combatants.Add(new Combatant(enemy.CombatName, false, enemy.HitPoints, enemy.HitPoints, enemy));
        }

        ShowEnemyDetails(enemies, verbose);
        ClearScreen();
        Console.WriteLine();
        Console.WriteLine(Colorize("Initiative", Bold + Cyan));
        Console.WriteLine(Colorize(new string('─', 48), Dim));
        var initiativeEnemyIndex = 0;
        foreach (var combatant in combatants.Where(item => !item.IsPlayer))
        {
            var roll = Random.Shared.Next(1, 21);
            var modifier = combatant.Enemy!.DexterityModifier;
            combatant.Initiative = roll + modifier;
            Console.WriteLine($"{Colorize($"E{++initiativeEnemyIndex}", Magenta)} {combatant.Name}: " +
                              $"{Colorize(combatant.Initiative.ToString(CultureInfo.InvariantCulture), Yellow)} " +
                              $"{Colorize($"(d20 {roll} {modifier:+#;-#;0})", Dim)}");
        }

        var playerIndex = 0;
        foreach (var player in combatants.Where(item => item.IsPlayer))
        {
            var initiative = ReadInteger($"P{++playerIndex} {player.Name} initiative: ");
            if (initiative is null)
            {
                Console.WriteLine("Entrée interrompue; préparation de la rencontre annulée.");
                return;
            }

            player.Initiative = initiative.Value;
        }

        combatants = combatants.OrderByDescending(item => item.Initiative).ToList();
        var round = 1;
        while (combatants.Any(item => !item.IsPlayer && !item.Defeated) &&
               combatants.Any(item => item.IsPlayer && !item.Defeated && !item.Incapacitated))
        {
            ClearScreen();
            Console.WriteLine();
            Console.WriteLine(Colorize($"══ Round {round} ══", Bold + Cyan));
            foreach (var combatant in combatants)
            {
                if (combatant.Defeated || combatant.Incapacitated)
                {
                    continue;
                }

                ClearScreen();
                Console.WriteLine(Colorize($"══ Round {round} ══", Bold + Cyan));
                PrintStatus(combatants, combatant);
                if (combatant.IsPlayer)
                {
                    if (!PlayerTurn(combatants))
                    {
                        Console.WriteLine("Entrée interrompue; combat en pause.");
                        return;
                    }
                }
                else
                {
                    Console.WriteLine(Colorize($"Au tour de {combatant.Name}. Appuyez sur Entrée à la fin de son tour.", Bold + Magenta));
                    if (Console.ReadLine() is null)
                    {
                        Console.WriteLine("Entrée interrompue; combat en pause.");
                        return;
                    }
                }
            }

            round++;
        }

        ClearScreen();
        Console.WriteLine();
        Console.WriteLine(Colorize("Rencontre terminée.", Bold + Green));
        PrintStatus(combatants, null);
    }

    public static void ShowEnemyDetails(IEnumerable<Enemy> enemies, bool verbose)
    {
        Console.WriteLine();
        Console.WriteLine(Colorize("Détails des ennemis", Bold + Cyan));
        Console.WriteLine(Colorize(new string('─', 48), Dim));
        var enemyIndex = 0;
        foreach (var enemy in enemies)
        {
            Console.WriteLine($"{Colorize($"E{++enemyIndex} {enemy.CombatName}", Magenta)}: " +
                              $"{Colorize($"{enemy.HitPoints} HP", Green)} | " +
                              $"{Colorize($"AC {enemy.BaseValues.ArmorClass}", Blue)} | " +
                              $"{Colorize($"CR {enemy.ChallengeRating}", Yellow)}");
            PrintAbilities("Capacités", enemy.Abilities, verbose);
            PrintAbilities("Attaques", enemy.Attacks, verbose);
            PrintAbilities("Actions", enemy.Actions, verbose);
        }
    }

    public static void PrintAbilities(string category, IEnumerable<Ability> abilities, bool verbose)
    {
        var available = abilities.Where(ability => !string.IsNullOrWhiteSpace(ability.Name)).ToList();
        if (available.Count == 0) return;

        Console.WriteLine($"  {Colorize(category, Cyan)}: " +
                          $"{string.Join(", ", available.Select(ability => Colorize(ability.Name, Blue)))}");
        if (verbose)
        {
            foreach (var ability in available)
            {
                if (!string.IsNullOrWhiteSpace(ability.Description))
                {
                    Console.WriteLine($"  • {Colorize(ability.Name, Blue)}: {ability.Description}");
                }
            }
        }
    }

    public static bool PlayerTurn(List<Combatant> combatants)
    {
        Console.WriteLine($"Actions : {Colorize("d", Red)} <cible> <dégâts> | {Colorize("h", Green)} <cible> <nombre> | " +
                  $"{Colorize("i", Yellow)} <cible> | {Colorize("k", Magenta)} <cible> | " +
                  $"{Colorize("aide/help", Cyan)} | {Colorize("fin/end", Blue)}");
        while (true)
        {
            Console.Write(Colorize("> ", Cyan));
            var input = Console.ReadLine();
            if (input is null)
            {
                return false;
            }

            foreach (var action in input.Split(';', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
            {
                if (action.Equals("end", StringComparison.OrdinalIgnoreCase) ||
                    action.Equals("fin", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }

                var finishTurn = action.EndsWith(" end", StringComparison.OrdinalIgnoreCase) ||
                                 action.EndsWith(" fin", StringComparison.OrdinalIgnoreCase);
                var command = finishTurn ? action[..^4].TrimEnd() : action;
                if (!ApplyAction(combatants, command))
                {
                    return true;
                }

                if (finishTurn)
                {
                    return true;
                }

                if (!combatants.Any(item => !item.IsPlayer && !item.Defeated) ||
                    !combatants.Any(item => item.IsPlayer && !item.Defeated && !item.Incapacitated))
                {
                    return true;
                }
            }
        }
    }

    public static bool ApplyAction(List<Combatant> combatants, string input)
    {
        var parts = input.Split(' ', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0) return true;
        if (parts[0].Equals("help", StringComparison.OrdinalIgnoreCase) ||
            parts[0].Equals("aide", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine($"{Colorize("d", Red)} <cible> <nombre> | {Colorize("h", Green)} <cible> <nombre> | " +
                              $"{Colorize("i", Yellow)} <cible> | {Colorize("k", Magenta)} <cible> | " +
                              $"{Colorize("aide/help", Cyan)} | {Colorize("fin/end", Blue)}");
            Console.WriteLine("Exemple : d Sanglier 10. Un nom abrégé fonctionne s'il désigne un seul combattant.");
            Console.WriteLine("Utilisez J1/J2/etc. pour les joueurs et E1/E2/etc. pour les ennemis.");
            return true;
        }

        var command = parts[0].ToLowerInvariant() switch
        {
            "d" => "damage",
            "h" => "heal",
            "i" => "incapa",
            "k" => "kill",
            "degats" => "damage",
            "soin" => "heal",
            "neutraliser" => "incapa",
            "vaincre" => "kill",
            var value => value
        };
        if (command is not ("damage" or "heal" or "incapa" or "kill"))
        {
            Console.WriteLine(Colorize("Commande inconnue. Tapez « aide » pour afficher les commandes.", Red));
            return true;
        }

        var needsAmount = command is "damage" or "heal";
        if (parts.Length < (needsAmount ? 3 : 2))
        {
            Console.WriteLine(Colorize("Syntaxe : d <cible> <nombre>, h <cible> <nombre>, i <cible> ou k <cible>.", Yellow));
            return true;
        }

        var amount = 0;
        if (needsAmount && (!int.TryParse(parts[^1], out amount) || amount <= 0))
        {
            Console.WriteLine(Colorize("Le nombre doit être un entier positif.", Yellow));
            return true;
        }

        var targetNameParts = parts.Length - 1 - (needsAmount ? 1 : 0);
        var targetName = string.Join(' ', parts.Skip(1).Take(targetNameParts));
        var target = ResolveTarget(combatants, targetName);
        var targetMatches = target is null
            ? combatants.Where(item => item.Name.StartsWith(targetName, StringComparison.OrdinalIgnoreCase)).ToList()
            : [];

        if (target is null)
        {
            if (targetMatches.Count > 1)
            {
                Console.WriteLine(Colorize($"La cible « {targetName} » est ambiguë. Utilisez un nom affiché : " +
                                           $"{string.Join(", ", targetMatches.Select(item => item.Name))}.", Yellow));
            }
            else
            {
                Console.WriteLine(Colorize($"Cible « {targetName} » introuvable. Utilisez son nom ou un préfixe unique.", Red));
            }

            return true;
        }

        if (command == "damage" && target.MaxHitPoints is null)
        {
            Console.WriteLine(Colorize($"Les PV de {target.Name} ne sont pas suivis. Indiquez-les avec --player-hp.", Yellow));
            return true;
        }

        switch (command)
        {
            case "damage":
                target.CurrentHitPoints = Math.Max(0, target.CurrentHitPoints!.Value - amount);
                if (target.CurrentHitPoints == 0) target.Defeated = true;
                Console.WriteLine($"{target.Name}: {FormatHitPoints(target.CurrentHitPoints.Value, target.MaxHitPoints!.Value)}");
                break;
            case "heal":
                if (target.MaxHitPoints is null)
                {
                    target.Incapacitated = false;
                    Console.WriteLine(Colorize($"{target.Name} n'est plus neutralisé(e) (suivi des PV désactivé).", Green));
                    break;
                }

                target.CurrentHitPoints = Math.Min(target.MaxHitPoints!.Value, target.CurrentHitPoints!.Value + amount);
                if (target.CurrentHitPoints > 0) target.Defeated = false;
                target.Incapacitated = false;
                Console.WriteLine($"{target.Name}: {FormatHitPoints(target.CurrentHitPoints.Value, target.MaxHitPoints.Value)}");
                break;
            case "incapa":
                target.Incapacitated = true;
                Console.WriteLine(Colorize($"{target.Name} est neutralisé(e).", Yellow));
                break;
            case "kill":
                target.CurrentHitPoints = 0;
                target.Defeated = true;
                Console.WriteLine(Colorize($"{target.Name} est vaincu(e).", Red));
                break;
        }

        return true;
    }

    public static Combatant? ResolveTarget(List<Combatant> combatants, string targetName)
    {
        if (targetName.Length >= 2)
        {
            var type = char.ToUpperInvariant(targetName[0]);
            if ((type == 'P' || type == 'E') &&
                int.TryParse(targetName[1..], NumberStyles.Integer, CultureInfo.InvariantCulture, out var index))
            {
                var numberedCombatants = combatants
                    .Where(item => type == 'P' ? item.IsPlayer : !item.IsPlayer)
                    .ToList();

                return index > 0 && index <= numberedCombatants.Count
                    ? numberedCombatants[index - 1]
                    : null;
            }
        }

        var exact = combatants.FirstOrDefault(item =>
            item.Name.Equals(targetName, StringComparison.OrdinalIgnoreCase));
        if (exact is not null)
        {
            return exact;
        }

        var matches = combatants.Where(item =>
            item.Name.StartsWith(targetName, StringComparison.OrdinalIgnoreCase)).ToList();
        return matches.Count == 1 ? matches[0] : null;
    }

    public static void PrintStatus(List<Combatant> combatants, Combatant? active)
    {
        Console.WriteLine();
        Console.WriteLine(Colorize("Ordre d'initiative / état", Bold + Cyan));
        Console.WriteLine(Colorize(new string('─', 48), Dim));
        var playerIndex = 0;
        var enemyIndex = 0;
        foreach (var item in combatants)
        {
            var alias = item.IsPlayer ? $"P{++playerIndex}" : $"E{++enemyIndex}";
            var line = $"{(item == active ? "▶ " : "  ")}{item.Initiative,2}  {alias,-3} {item.Name,-22} ";
            var lineColor = item == active ? Bold + Yellow : "";
            Console.Write(Colorize(line, lineColor));
            if (item.Defeated)
            {
                Console.WriteLine(Colorize("VAINCU", Red));
            }
            else if (item.Incapacitated)
            {
                Console.WriteLine(Colorize("NEUTRALISÉ", Yellow));
            }
            else if (item.MaxHitPoints is int maximum && item.CurrentHitPoints is int current)
            {
                Console.WriteLine(FormatHitPoints(current, maximum));
            }
            else
            {
                Console.WriteLine(Colorize("prêt", Green));
            }
        }
    }

    public static string FormatHitPoints(int current, int maximum)
    {
        var percentage = maximum > 0 ? (double)current / maximum : 0;
        var currentColor = percentage >= 0.9 ? DarkGreen :
            percentage >= 0.7 ? Green :
            percentage >= 0.5 ? Orange : Red;
        return $"{Colorize(current.ToString(CultureInfo.InvariantCulture), currentColor)}/" +
               $"{Colorize(maximum.ToString(CultureInfo.InvariantCulture), DarkGreen)} PV";
    }

    public static int? ReadInteger(string prompt)
    {
        while (true)
        {
            Console.Write(Colorize(prompt, Cyan));
            var input = Console.ReadLine();
            if (input is null) return null;
            if (int.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value))
            {
                return value;
            }

            Console.WriteLine(Colorize("Saisissez un nombre entier.", Yellow));
        }
    }

    public static void ClearScreen()
    {
        if (Console.IsOutputRedirected)
        {
            return;
        }

        try
        {
            Console.Clear();
        }
        catch (IOException)
        {
        }
        catch (PlatformNotSupportedException)
        {
        }
    }

    public static string Colorize(string value, string color) => UseColor ? $"{color}{value}{Reset}" : value;

    public sealed class Combatant(string name, bool isPlayer, int? currentHitPoints, int? maxHitPoints, Enemy? enemy = null)
    {
        public string Name { get; } = name;
        public bool IsPlayer { get; } = isPlayer;
        public int? CurrentHitPoints { get; set; } = currentHitPoints;
        public int? MaxHitPoints { get; } = maxHitPoints;
        public Enemy? Enemy { get; } = enemy;
        public int Initiative { get; set; }
        public bool Incapacitated { get; set; }
        public bool Defeated { get; set; }
    }
}
