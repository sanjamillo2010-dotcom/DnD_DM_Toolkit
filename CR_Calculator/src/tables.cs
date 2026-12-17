namespace CR_Calculator;

internal sealed record CreatureXp(string ChallengeRating, int Xp);

class Tables
{
    private static readonly int[,] XP_Budgets =
    {
        { 25, 50, 75, 100 },
        { 50, 100, 150, 200 },
        { 75, 150, 225, 400 },
        { 125, 250, 375, 500 },
        { 250, 500, 750, 1100 },
        { 300, 600, 900, 1400 },
        { 350, 750, 1100, 1700 },
        { 450, 900, 1400, 2100 },
        { 550, 1100, 1600, 2400 },
        { 600, 1200, 1900, 2800 },
        { 800, 1600, 2400, 3600 },
        { 1000, 2000, 3000, 4500 },
        { 1100, 2200, 3400, 5100 },
        { 1250, 2500, 3800, 5700 },
        { 1400, 2800, 4300, 6400 },
        { 1600, 3200, 4800, 7200 },
        { 2000, 3900, 5900, 8800 },
        { 2100, 4200, 6300, 9500 },
        { 2400, 4900, 7300, 10900 },
        { 2800, 5700, 8500, 12700 }
    };

    private static readonly IReadOnlyList<CreatureXp> CreatureXpByCr = Array.AsReadOnly(new CreatureXp[]
    {
        new("0", 10),
        new("1/8", 25),
        new("1/4", 50),
        new("1/2", 100),
        new("1", 200),
        new("2", 450),
        new("3", 700),
        new("4", 1100),
        new("5", 1800),
        new("6", 2300),
        new("7", 2900),
        new("8", 3900),
        new("9", 5000),
        new("10", 5900),
        new("11", 7200),
        new("12", 8400),
        new("13", 10000),
        new("14", 11400),
        new("15", 13000),
        new("16", 15000),
        new("17", 18000),
        new("18", 20000),
        new("19", 22000),
        new("20", 25000)
    });

    internal static IReadOnlyList<CreatureXp> Creature_XP => CreatureXpByCr;

    static public int Get_XP_Buget(int PC_level, int Difficulty)
    {
        if (PC_level < 1 || PC_level > XP_Budgets.GetLength(0))
        {
            throw new ArgumentOutOfRangeException(nameof(PC_level), "Level must be between 1 and 20.");
        }

        if (Difficulty < 1 || Difficulty > XP_Budgets.GetLength(1))
        {
            throw new ArgumentOutOfRangeException(nameof(Difficulty), "Difficulty must be between 1 and 4.");
        }

        return XP_Budgets[PC_level - 1, Difficulty - 1];
    }
}
