using System.Text.Json;

namespace CR_Calculator;

public sealed record CreatureSelection(string ChallengeRating, int XpEach, int Quantity);

public sealed record EncounterSuggestion(
    int CreatureCount,
    int TotalXp,
    int RemainingXp,
    IReadOnlyList<CreatureSelection> Creatures);

public sealed record EncounterReport(
    int XpBudget,
    int MaxMonsters,
    IReadOnlyList<EncounterSuggestion> Suggestions);

public static class Calculator
{
    /// <summary>Party XP budget: per-character budget × number of characters.</summary>
    /// <exception cref="ArgumentOutOfRangeException">Fewer than one PC.</exception>
    public static int Get_Party_XP_Buget(int numOfPc, int pcLevel, int difficulty)
    {
        if (numOfPc < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(numOfPc), "Le groupe doit compter au moins un personnage.");
        }

        var budget = 0;
        for (var i = 0; i < numOfPc; i++)
        {
            budget += Tables.Get_XP_Buget(pcLevel, difficulty);
        }
        return budget;
    }

    public static EncounterReport Generate_Encounter_Report(int xpBudget, int maxMonsters = 10)
    {
        if (xpBudget < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(xpBudget), "Le budget d'XP doit être supérieur à zéro.");
        }

        if (maxMonsters < 1 || maxMonsters > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(maxMonsters), "Le nombre maximal de monstres doit être compris entre 1 et 100.");
        }

        var creatureOptions = Tables.Creature_XP
            .Select((creature, index) => (Creature: creature, Index: index))
            .OrderByDescending(option => option.Creature.Xp)
            .ToArray();
        var previousLayer = new List<int> { 0 };
        var predecessors = new Dictionary<(int Count, int Xp), (int PreviousXp, int CreatureIndex)>();
        var suggestions = new List<EncounterSuggestion>();

        for (int creatureCount = 1; creatureCount <= maxMonsters; creatureCount++)
        {
            var currentLayer = new List<int>();
            var currentLayerSet = new HashSet<int>();

            foreach (int previousXp in previousLayer)
            {
                foreach (var option in creatureOptions)
                {
                    int xp = previousXp + option.Creature.Xp;
                    if (xp <= xpBudget && currentLayerSet.Add(xp))
                    {
                        currentLayer.Add(xp);
                        predecessors[(creatureCount, xp)] = (previousXp, option.Index);
                    }
                }
            }

            if (currentLayer.Count == 0)
            {
                break;
            }

            int totalXp = currentLayer.Max();
            var quantities = new int[Tables.Creature_XP.Count];
            int remainingXp = totalXp;

            for (int count = creatureCount; count > 0; count--)
            {
                var previous = predecessors[(count, remainingXp)];
                quantities[previous.CreatureIndex]++;
                remainingXp = previous.PreviousXp;
            }

            var creatures = Tables.Creature_XP
                .Select((creature, index) => new CreatureSelection(
                    creature.ChallengeRating,
                    creature.Xp,
                    quantities[index]))
                .Where(creature => creature.Quantity > 0)
                .OrderByDescending(creature => creature.XpEach)
                .ToArray();

            suggestions.Add(new EncounterSuggestion(
                creatureCount,
                totalXp,
                xpBudget - totalXp,
                creatures));
            previousLayer = currentLayer;
        }

        return new EncounterReport(xpBudget, maxMonsters, suggestions);
    }

    public static void Write_Encounter_Report(string filePath, EncounterReport report)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        ArgumentNullException.ThrowIfNull(report);

        var jsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web)
        {
            WriteIndented = true
        };
        File.WriteAllText(filePath, JsonSerializer.Serialize(report, jsonOptions));
    }
}
