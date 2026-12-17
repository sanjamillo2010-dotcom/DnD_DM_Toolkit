namespace Encounter_runner;

class EncounterCalculator
{
    public static readonly int[,] ThresholdTable =
    {
        { 25, 50, 75, 100 }, { 50, 100, 150, 200 }, { 75, 150, 225, 400 },
        { 125, 250, 375, 500 }, { 250, 500, 750, 1100 }, { 300, 600, 900, 1400 },
        { 350, 750, 1100, 1700 }, { 450, 900, 1400, 2100 }, { 550, 1100, 1600, 2400 },
        { 600, 1200, 1900, 2800 }, { 800, 1600, 2400, 3600 }, { 1000, 2000, 3000, 4500 },
        { 1100, 2200, 3400, 5100 }, { 1250, 2500, 3800, 5700 }, { 1400, 2800, 4300, 6400 },
        { 1600, 3200, 4800, 7200 }, { 2000, 3900, 5900, 8800 }, { 2100, 4200, 6300, 9500 },
        { 2400, 4900, 7300, 10900 }, { 2800, 5700, 8500, 12700 }
    };

    public static Thresholds CalculateThresholds(IReadOnlyList<int> levels)
    {
        var totals = new int[4];
        foreach (var level in levels)
        {
            for (var index = 0; index < totals.Length; index++)
            {
                totals[index] += ThresholdTable[level - 1, index];
            }
        }

        return new Thresholds(levels.Count, totals[0], totals[1], totals[2], totals[3]);
    }

    public static int AdjustedXp(IReadOnlyCollection<Enemy> enemies, int partySize)
    {
        var baseXp = enemies.Sum(enemy => enemy.ExperiencePoints);
        return (int)Math.Ceiling(baseXp * Multiplier(enemies.Count, partySize));
    }

    public static double Multiplier(int enemyCount, int partySize)
    {
        var multiplier = enemyCount switch
        {
            <= 1 => 1.0,
            2 => 1.5,
            <= 6 => 2.0,
            <= 10 => 2.5,
            <= 14 => 3.0,
            _ => 4.0
        };
        if (partySize is > 0 and <= 2)
        {
            multiplier = IncreaseMultiplier(multiplier);
        }
        else if (partySize >= 6)
        {
            multiplier = DecreaseMultiplier(multiplier);
        }

        return multiplier;
    }

    public static Difficulty GetDifficulty(int adjustedXp, Thresholds thresholds)
    {
        if (adjustedXp >= thresholds.Deadly) return Difficulty.Deadly;
        if (adjustedXp >= thresholds.Hard) return Difficulty.Hard;
        if (adjustedXp >= thresholds.Medium) return Difficulty.Medium;
        return adjustedXp >= thresholds.Easy ? Difficulty.Easy : Difficulty.Trivial;
    }

    public static double IncreaseMultiplier(double multiplier) => multiplier switch
    {
        1.0 => 1.5,
        1.5 => 2,
        2 => 2.5,
        2.5 => 3,
        3 => 4,
        _ => 5
    };

    public static double DecreaseMultiplier(double multiplier) => multiplier switch
    {
        1.5 => 1,
        2 => 1.5,
        2.5 => 2,
        3 => 2.5,
        4 => 3,
        _ => 1
    };
}