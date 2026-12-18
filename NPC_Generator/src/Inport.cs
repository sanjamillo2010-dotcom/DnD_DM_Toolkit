using System.Text.Json;
using System.Text.Json.Serialization;

namespace NPC_Generator;

/// <summary>
/// The shape of an exported NPC file. Field names mirror <see cref="Npc"/> so the
/// app's own exports round-trip; blank fields are optional so a partial export
/// can be re-imported and completed with random values.
/// </summary>
public sealed class ImportedNpc
{
    [JsonPropertyName("Name")]
    public string? Name { get; set; }

    [JsonPropertyName("Race")]
    public string? Race { get; set; }

    [JsonPropertyName("Classe")]
    public string? Classe { get; set; }

    [JsonPropertyName("Apparence")]
    public string? Apparence { get; set; }

    [JsonPropertyName("Perssonnality")]
    public string? Perssonnality { get; set; }

    [JsonPropertyName("Motivtion")]
    public string? Motivtion { get; set; }

    [JsonPropertyName("Intro")]
    public string? Intro { get; set; }
}

/// <summary>Pure NPC import: reads an exported .json file into an <see cref="Npc"/>. No console.</summary>
public static class Inport
{
    /// <summary>
    /// Read the NPC exported at <paramref name="filePath"/>. Blank fields are filled
    /// with random values so the result is a complete <see cref="Npc"/>.
    /// </summary>
    public static Npc ImportNpc(string filePath)
    {
        var json = File.ReadAllText(Path.GetFullPath(filePath));
        var imported = JsonSerializer.Deserialize<ImportedNpc>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
        }) ?? throw new JsonException($"The JSON file '{filePath}' did not contain a valid NPC object.");

        var race = string.IsNullOrWhiteSpace(imported.Race) ? NpcGenerator.RandomRace() : imported.Race;

        return new Npc(
            string.IsNullOrWhiteSpace(imported.Name) ? NpcGenerator.RandomName(race) : imported.Name,
            race,
            string.IsNullOrWhiteSpace(imported.Classe) ? NpcGenerator.RandomClasse() : imported.Classe,
            string.IsNullOrWhiteSpace(imported.Apparence) ? NpcGenerator.RandomApparence(race) : imported.Apparence,
            string.IsNullOrWhiteSpace(imported.Perssonnality) ? NpcGenerator.RandomPerssonnality(race) : imported.Perssonnality,
            string.IsNullOrWhiteSpace(imported.Motivtion) ? NpcGenerator.RandomMotivtion() : imported.Motivtion,
            string.IsNullOrWhiteSpace(imported.Intro) ? NpcGenerator.RandomIntro() : imported.Intro);
    }
}
