namespace Dice_Roller;

/// <summary>One roll of <c>Rolls.Length</c> identical dice plus a flat modifier.</summary>
/// <param name="Sides">Die size ("d20" → 20).</param>
/// <param name="Rolls">Each individual die result.</param>
/// <param name="Modifier">Flat bonus added once to the sum.</param>
/// <param name="Total">Sum of all rolls plus the modifier.</param>
public sealed record DiceRoll(int Sides, int[] Rolls, int Modifier, int Total);

/// <summary>Six ability scores, each 4d6 keep-best-3 plus a flat modifier, sorted high to low.</summary>
/// <param name="Scores">The six final scores.</param>
/// <param name="KeptRolls">The three best dice kept for each score (parallel to <see cref="Scores"/>).</param>
public sealed record AbilityScoreSet(int[] Scores, int[][] KeptRolls);

/// <summary>
/// Pure dice-rolling logic (data in, data out) for the GUI. The old console
/// front-end printed here; the app now renders <see cref="DiceRoll"/> and
/// <see cref="AbilityScoreSet"/> itself.
/// </summary>
public static class Dice
{
    /// <summary>Roll <paramref name="count"/> dice of <paramref name="sides"/> sides, then add <paramref name="modifier"/>.</summary>
    public static DiceRoll RollDice(int sides, int count, int modifier)
    {
        var rolls = new int[Math.Max(1, count)];
        for (var i = 0; i < rolls.Length; i++)
        {
            rolls[i] = Random.Shared.Next(1, sides + 1);
        }
        return new DiceRoll(sides, rolls, modifier, rolls.Sum() + modifier);
    }

    /// <summary>Roll six ability scores: 4d6, keep the best 3, add <paramref name="modifier"/>.</summary>
    public static AbilityScoreSet RollAbilityScores(int modifier)
    {
        var scores = new int[6];
        var kept = new int[6][];
        for (var i = 0; i < scores.Length; i++)
        {
            var rolls = new int[4];
            for (var j = 0; j < rolls.Length; j++)
            {
                rolls[j] = Random.Shared.Next(1, 7);
            }
            Array.Sort(rolls);
            Array.Reverse(rolls);
            kept[i] = [rolls[0], rolls[1], rolls[2]];
            scores[i] = rolls[0] + rolls[1] + rolls[2] + modifier;
        }
        Array.Sort(scores, kept);
        Array.Reverse(scores);
        Array.Reverse(kept);
        return new AbilityScoreSet(scores, kept);
    }
}
