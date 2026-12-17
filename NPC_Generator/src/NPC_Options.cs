namespace NPC_Generator;

class NPC_Options
{
    public static bool is_name_random { get; set; } = true;
    public static string name { get; set; } = "";

    public static bool is_race_random { get; set; } = true;
    public static string race { get; set; } = "";

    public static bool is_classe_random { get; set; } = true;
    public static string classe { get; set; } = "";

    public static bool is_apparence_random { get; set; } = true;
    public static string apparence { get; set; } = "";

    public static bool is_perssonnality_random { get; set; } = true;
    public static string perssonnality { get; set; } = "";

    public static bool is_motivtion_random { get; set; } = true;
    public static string motivtion { get; set; } = "";

    public static bool is_intro_random { get; set; } = true;
    public static string intro { get; set; } = "";

    static public void Get_rand_name()
    {
        string[]? names = JsonFileReader.ReadRaceProfile(race)?.Names;
        names ??= JsonFileReader.ReadOptions("names.json");
        name = PickRandom(names);
    }

    static public void Get_rand_race()
    {
        WeightedOption[] races = JsonFileReader.ReadWeightedOptions("race.json");
        int roll = Random.Shared.Next(100);
        int cumulativeProbability = 0;

        foreach (WeightedOption option in races)
        {
            cumulativeProbability += option.Probability;
            if (roll < cumulativeProbability)
            {
                race = option.Name;
                return;
            }
        }

        throw new InvalidOperationException("The race probabilities did not select an option.");
    }

    static public void Get_rand_classe()
    {
        string[] classes = JsonFileReader.ReadOptions("class.json");
        classe = classes[Random.Shared.Next(classes.Length)];
    }

    static public void Get_rand_apparence()
    {
        string[]? apparences = JsonFileReader.ReadRaceProfile(race)?.Appearances;
        apparences ??= JsonFileReader.ReadOptions("apparence.json");
        apparence = PickRandom(apparences);
    }

    static public void Get_rand_perssonnality()
    {
        string[]? perssonnalities = JsonFileReader.ReadRaceProfile(race)?.Personalities;
        perssonnalities ??= JsonFileReader.ReadOptions("perssonnality.json");
        perssonnality = PickRandom(perssonnalities);
    }

    static public void Get_rand_motivtion()
    {
        string[] motivtions = JsonFileReader.ReadOptions("motivtion.json");
        motivtion = motivtions[Random.Shared.Next(motivtions.Length)];
    }

    static public void Get_rand_intro()
    {
        string[] intros = JsonFileReader.ReadOptions("intro.json");
        intro = intros[Random.Shared.Next(intros.Length)];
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