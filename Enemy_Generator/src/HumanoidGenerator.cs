using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Enemy_Generator;

internal static class HumanoidGenerator
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private static readonly Regex DicePattern = new(
        @"^(?<count>\d+)d(?<die>\d+)$",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static Configuration? _configuration;

    public static void Apply()
    {
        if (!Output_Enemy.type.Equals("Humanoid", StringComparison.OrdinalIgnoreCase) ||
            !Output_Enemy.subtype.Equals("Any Race", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        Configuration configuration = _configuration ??= LoadConfiguration();
        RaceOption race = ChooseRace(configuration.Races);
        string characterName = Choose(configuration.Names);
        string characterClass = Choose(configuration.Classes);
        List<string> weapons = ApplyWeapons(configuration.Weapons);

        Output_Enemy.subtype = race.name;
        string characterDetails = string.Join(
            Environment.NewLine,
            $"Nom : {characterName}",
            $"Race : {race.name}",
            $"Classe : {characterClass}",
            $"Apparence : {Choose(configuration.Appearances)}",
            $"Personnalité : {Choose(configuration.Personalities)}",
            $"Motivation : {Choose(configuration.Motivations)}",
            $"Armes : {(weapons.Count == 0 ? "aucune" : string.Join(", ", weapons.Distinct(StringComparer.OrdinalIgnoreCase)))}");

        Output_Enemy.description = string.IsNullOrWhiteSpace(Output_Enemy.description)
            ? characterDetails
            : $"{Output_Enemy.description.TrimEnd()}{Environment.NewLine}{Environment.NewLine}{characterDetails}";
    }

    private static Configuration LoadConfiguration()
    {
        string databaseDirectory = DatabaseValidator.FindDefaultDirectory();
        string configurationDirectory = Path.GetFullPath(Path.Combine(databaseDirectory, "..", ".."));

        string[] names = LoadList<string>(configurationDirectory, "names.json");
        RaceOption[] races = LoadList<RaceOption>(configurationDirectory, "race.json");
        string[] classes = LoadList<string>(configurationDirectory, "class.json");
        string[] appearances = LoadList<string>(configurationDirectory, "apparence.json");
        string[] motivations = LoadList<string>(configurationDirectory, "motivtion.json");
        string[] personalities = LoadList<string>(configurationDirectory, "perssonnality.json");
        WeaponOption[] weapons = LoadList<WeaponOption>(configurationDirectory, "weapons.json");

        if (names.Any(string.IsNullOrWhiteSpace) ||
            classes.Any(string.IsNullOrWhiteSpace) ||
            appearances.Any(string.IsNullOrWhiteSpace) ||
            motivations.Any(string.IsNullOrWhiteSpace) ||
            personalities.Any(string.IsNullOrWhiteSpace))
        {
            throw new InvalidDataException("Humanoid character configuration lists cannot contain empty entries.");
        }

        foreach (RaceOption race in races)
        {
            if (string.IsNullOrWhiteSpace(race.name) || race.probability <= 0)
            {
                throw new InvalidDataException("Each race in conf/race.json must have a name and a positive probability.");
            }
        }

        if (races.Sum(race => (long)race.probability) > int.MaxValue)
        {
            throw new InvalidDataException("The total race probability in conf/race.json is too large.");
        }

        foreach (WeaponOption weapon in weapons)
        {
            ValidateWeapon(weapon);
        }

        return new Configuration(names, races, classes, appearances, motivations, personalities, weapons);
    }

    private static T[] LoadList<T>(string directory, string fileName)
    {
        string filePath = Path.Combine(directory, fileName);
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Required humanoid configuration file '{fileName}' was not found.", filePath);
        }

        try
        {
            T[]? values = JsonSerializer.Deserialize<T[]>(File.ReadAllText(filePath), JsonOptions);
            return values is { Length: > 0 }
                ? values
                : throw new InvalidDataException($"Humanoid configuration file '{fileName}' must contain a non-empty JSON array.");
        }
        catch (JsonException exception)
        {
            throw new InvalidDataException(
                $"Humanoid configuration file '{fileName}' contains invalid JSON: {exception.Message}",
                exception);
        }
    }

    private static void ValidateWeapon(WeaponOption weapon)
    {
        Match damageDice = DicePattern.Match(weapon.damageDice);
        if (string.IsNullOrWhiteSpace(weapon.name) ||
            string.IsNullOrWhiteSpace(weapon.damageType) ||
            !damageDice.Success ||
            !int.TryParse(damageDice.Groups["count"].Value, NumberStyles.None, CultureInfo.InvariantCulture, out int diceCount) ||
            !int.TryParse(damageDice.Groups["die"].Value, NumberStyles.None, CultureInfo.InvariantCulture, out int dieValue) ||
            diceCount <= 0 ||
            dieValue <= 0)
        {
            throw new InvalidDataException("Each weapon in conf/weapons.json needs a name, damage type, and valid damage dice.");
        }

        if (weapon.attackType is not ("melee" or "ranged" or "melee_or_ranged") ||
            weapon.ability is not ("strength" or "dexterity" or "finesse") ||
            weapon.reach < 0 ||
            weapon.rangeNormal < 0 ||
            weapon.rangeLong < 0)
        {
            throw new InvalidDataException($"Weapon '{weapon.name}' has invalid attack type, ability, or range values.");
        }

        if (weapon.attackType is "melee" or "melee_or_ranged" && weapon.reach <= 0)
        {
            throw new InvalidDataException($"Melee weapon '{weapon.name}' must have a positive reach.");
        }

        if (weapon.attackType is "ranged" or "melee_or_ranged" &&
            (weapon.rangeNormal <= 0 || weapon.rangeLong < weapon.rangeNormal))
        {
            throw new InvalidDataException($"Ranged weapon '{weapon.name}' must have valid normal and long ranges.");
        }
    }

    private static RaceOption ChooseRace(IReadOnlyList<RaceOption> races)
    {
        int totalProbability = races.Sum(race => race.probability);
        int selection = Random.Shared.Next(totalProbability);
        foreach (RaceOption race in races)
        {
            selection -= race.probability;
            if (selection < 0)
            {
                return race;
            }
        }

        throw new InvalidOperationException("Could not choose a humanoid race from conf/race.json.");
    }

    private static string Choose(IReadOnlyList<string> values) =>
        values[Random.Shared.Next(values.Count)];

    private static List<string> ApplyWeapons(IReadOnlyList<WeaponOption> weaponOptions)
    {
        List<(string OriginalName, string NewName)> renamedAttacks = [];
        List<string> selectedWeapons = [];

        foreach (Attack attack in Output_Enemy.attacks)
        {
            if (!attack.attackKind.Equals("weapon", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            WeaponOption weapon = ChooseWeapon(attack, weaponOptions);
            string originalName = attack.name;
            ApplyWeapon(attack, weapon);
            renamedAttacks.Add((originalName, weapon.name));
            selectedWeapons.Add(weapon.name);
        }

        UpdateMultiattackNames(renamedAttacks);
        return selectedWeapons;
    }

    private static WeaponOption ChooseWeapon(Attack attack, IReadOnlyList<WeaponOption> weaponOptions)
    {
        WeaponOption[] compatibleWeapons = weaponOptions
            .Where(weapon => IsCompatible(attack.attackType, weapon.attackType))
            .ToArray();
        if (compatibleWeapons.Length == 0)
        {
            throw new InvalidDataException(
                $"No configured weapon in conf/weapons.json can replace the '{attack.attackType}' attack '{attack.name}'.");
        }

        double? originalDamage = GetExpectedDamage(attack.damage.Concat(attack.damageOptions));
        if (originalDamage.HasValue)
        {
            double closestDifference = compatibleWeapons
                .Min(weapon => Math.Abs(GetExpectedDamage(weapon) - originalDamage.Value));
            compatibleWeapons = compatibleWeapons
                .Where(weapon => Math.Abs(GetExpectedDamage(weapon) - originalDamage.Value) <= closestDifference + 0.001)
                .ToArray();
        }

        return compatibleWeapons[Random.Shared.Next(compatibleWeapons.Length)];
    }

    private static bool IsCompatible(string attackType, string weaponType) =>
        attackType switch
        {
            "melee" => weaponType is "melee" or "melee_or_ranged",
            "ranged" => weaponType is "ranged" or "melee_or_ranged",
            "melee_or_ranged" => true,
            _ => false
        };

    private static double? GetExpectedDamage(IEnumerable<Damage> damages)
    {
        double[] averages = damages
            .Select(damage => GetExpectedDamage(damage.dice))
            .Where(average => average.HasValue)
            .Select(average => average!.Value)
            .ToArray();

        return averages.Length == 0 ? null : averages.Max();
    }

    private static double? GetExpectedDamage(Dice dice)
    {
        if (!int.TryParse(dice.NumOfDice, NumberStyles.Integer, CultureInfo.InvariantCulture, out int count) ||
            !int.TryParse(dice.DiceValue, NumberStyles.Integer, CultureInfo.InvariantCulture, out int dieValue) ||
            !int.TryParse(dice.Mod, NumberStyles.Integer, CultureInfo.InvariantCulture, out int modifier))
        {
            return null;
        }

        return count * (dieValue + 1) / 2d + modifier;
    }

    private static double GetExpectedDamage(WeaponOption weapon)
    {
        Match match = DicePattern.Match(weapon.damageDice);
        int count = int.Parse(match.Groups["count"].Value, CultureInfo.InvariantCulture);
        int dieValue = int.Parse(match.Groups["die"].Value, CultureInfo.InvariantCulture);
        int abilityModifier = GetAbilityModifier(weapon.ability);
        return count * (dieValue + 1) / 2d + abilityModifier;
    }

    private static void ApplyWeapon(Attack attack, WeaponOption weapon)
    {
        int abilityModifier = GetAbilityModifier(weapon.ability);
        int proficiencyBonus = int.Parse(Output_Enemy.proficiencyBonus, CultureInfo.InvariantCulture);
        int attackBonus = proficiencyBonus + abilityModifier;
        Match damageDice = DicePattern.Match(weapon.damageDice);

        attack.name = weapon.name;
        attack.attackType = weapon.attackType;
        attack.attackBonus = attackBonus;
        attack.reach = weapon.reach;
        attack.rangeNormal = weapon.rangeNormal;
        attack.rangeLong = weapon.rangeLong;
        attack.damage =
        [
            new Damage
            {
                dice = new Dice
                {
                    NumOfDice = damageDice.Groups["count"].Value,
                    DiceValue = damageDice.Groups["die"].Value,
                    Mod = abilityModifier.ToString("+0;-0;0", CultureInfo.InvariantCulture)
                },
                type = weapon.damageType
            }
        ];
        attack.damageOptions = [];
        attack.variants = [];
        attack.description = BuildAttackDescription(weapon, attackBonus, attack.damage[0].dice);
    }

    private static int GetAbilityModifier(string ability)
    {
        carac scores = Output_Enemy.base_Values.carac;
        int strengthModifier = AbilityModifier(scores.strength);
        int dexterityModifier = AbilityModifier(scores.dexterity);

        return ability switch
        {
            "strength" => strengthModifier,
            "dexterity" => dexterityModifier,
            "finesse" => Math.Max(strengthModifier, dexterityModifier),
            _ => throw new InvalidDataException($"Unsupported weapon ability '{ability}'.")
        };
    }

    private static int AbilityModifier(int score) =>
        (int)Math.Floor((score - 10) / 2d);

    private static string BuildAttackDescription(WeaponOption weapon, int attackBonus, Dice damage)
    {
        string attackDescription = weapon.attackType switch
        {
            "melee" => $"Attaque d'arme au corps à corps : {FormatBonus(attackBonus)} au toucher, allonge {weapon.reach} ft., une cible.",
            "ranged" => $"Attaque d'arme à distance : {FormatBonus(attackBonus)} au toucher, portée {weapon.rangeNormal}/{weapon.rangeLong} ft., une cible.",
            "melee_or_ranged" =>
                $"Attaque d'arme au corps à corps ou à distance : {FormatBonus(attackBonus)} au toucher, allonge {weapon.reach} ft. ou portée {weapon.rangeNormal}/{weapon.rangeLong} ft., une cible.",
            _ => throw new InvalidDataException($"Unsupported weapon attack type '{weapon.attackType}'.")
        };

        string modifier = damage.Mod switch
        {
            "" or "0" => "",
            _ when damage.Mod.StartsWith('+') || damage.Mod.StartsWith('-') => damage.Mod,
            _ => $"+{damage.Mod}"
        };
        return $"{attackDescription} Touché : {damage.NumOfDice}d{damage.DiceValue}{modifier} dégâts {weapon.damageType}.";
    }

    private static string FormatBonus(int bonus) =>
        bonus >= 0 ? $"+{bonus}" : bonus.ToString(CultureInfo.InvariantCulture);

    private static void UpdateMultiattackNames(IReadOnlyList<(string OriginalName, string NewName)> renamedAttacks)
    {
        if (renamedAttacks.Count == 0)
        {
            return;
        }

        Dictionary<string, string> replacements = renamedAttacks
            .Where(attack => !string.IsNullOrWhiteSpace(attack.OriginalName))
            .GroupBy(attack => attack.OriginalName, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(group => group.Key, group => group.Last().NewName, StringComparer.OrdinalIgnoreCase);
        if (replacements.Count == 0)
        {
            return;
        }

        string pattern = string.Join("|", replacements.Keys.OrderByDescending(name => name.Length).Select(Regex.Escape));
        Output_Enemy.multiattack.description = Regex.Replace(
            Output_Enemy.multiattack.description,
            pattern,
            match => replacements[match.Value],
            RegexOptions.IgnoreCase);

        foreach (Sequence sequence in Output_Enemy.multiattack.sequences.SelectMany(group => group))
        {
            if (replacements.TryGetValue(sequence.name, out string? newName))
            {
                sequence.name = newName;
            }
        }
    }

    private sealed record Configuration(
        string[] Names,
        RaceOption[] Races,
        string[] Classes,
        string[] Appearances,
        string[] Motivations,
        string[] Personalities,
        WeaponOption[] Weapons);

    private sealed class RaceOption
    {
        public string name { get; set; } = "";
        public int probability { get; set; }
    }

    private sealed class WeaponOption
    {
        public string name { get; set; } = "";
        public string attackType { get; set; } = "";
        public string ability { get; set; } = "";
        public string damageDice { get; set; } = "";
        public string damageType { get; set; } = "";
        public int reach { get; set; }
        public int rangeNormal { get; set; }
        public int rangeLong { get; set; }
    }
}
