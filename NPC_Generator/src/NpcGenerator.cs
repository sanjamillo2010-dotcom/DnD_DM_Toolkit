namespace NPC_Generator;

/// <summary>
/// One fully specified NPC. Field names keep the tool's original French
/// spellings (classe, apparence, perssonnality, motivtion) so exported JSON
/// files stay compatible with <see cref="NpcImport"/>.
/// </summary>
public sealed record Npc(
    string Name,
    string Race,
    string Classe,
    string Apparence,
    string Perssonnality,
    string Motivtion,
    string Intro);

/// <summary>Pure NPC generation: rolls come from conf/NPC_Generator data, no console.</summary>
public static class NpcGenerator
{
    /// <summary>A fully random NPC. Its name, appearance and personality honour the rolled race.</summary>
    public static Npc GenerateRandom()
    {
        var race = RandomRace();
        return new Npc(
            RandomName(race),
            race,
            RandomClasse(),
            RandomApparence(race),
            RandomPerssonnality(race),
            RandomMotivtion(),
            RandomIntro());
    }

    /// <summary>Weighted race roll (conf/NPC_Generator/race.json).</summary>
    public static string RandomRace()
    {
        var races = JsonFileReader.ReadWeightedOptions("race.json");
        var roll = Random.Shared.Next(100);
        var cumulative = 0;
        foreach (var option in races)
        {
            cumulative += option.Probability;
            if (roll < cumulative)
            {
                return option.Name;
            }
        }
        throw new InvalidOperationException("The race probabilities did not select an option.");
    }

    /// <summary>A random name, preferring the race profile (conf/NPC_Generator/race_profiles.json) when present.</summary>
    public static string RandomName(string race) =>
        PickRandom(JsonFileReader.ReadRaceProfile(race)?.Names ?? JsonFileReader.ReadOptions("names.json"));

    /// <summary>A random class (conf/NPC_Generator/class.json).</summary>
    public static string RandomClasse()
    {
        var classes = JsonFileReader.ReadOptions("class.json");
        return classes[Random.Shared.Next(classes.Length)];
    }

    /// <summary>A random appearance, preferring the race profile when present.</summary>
    public static string RandomApparence(string race) =>
        PickRandom(JsonFileReader.ReadRaceProfile(race)?.Appearances ?? JsonFileReader.ReadOptions("apparence.json"));

    /// <summary>A random personality, preferring the race profile when present.</summary>
    public static string RandomPerssonnality(string race) =>
        PickRandom(JsonFileReader.ReadRaceProfile(race)?.Personalities ?? JsonFileReader.ReadOptions("perssonnality.json"));

    /// <summary>A random motivation (conf/NPC_Generator/motivtion.json).</summary>
    public static string RandomMotivtion()
    {
        var motivations = JsonFileReader.ReadOptions("motivtion.json");
        return motivations[Random.Shared.Next(motivations.Length)];
    }

    /// <summary>A random one-line introduction (conf/NPC_Generator/intro.json).</summary>
    public static string RandomIntro()
    {
        var intros = JsonFileReader.ReadOptions("intro.json");
        return intros[Random.Shared.Next(intros.Length)];
    }

    private static string PickRandom(string[] options)
    {
        if (options.Length == 0)
        {
            throw new InvalidOperationException("Cannot choose a random value from an empty option list.");
        }
        return options[Random.Shared.Next(options.Length)];
    }
}
