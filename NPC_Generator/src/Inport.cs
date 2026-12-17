using System.Text.Json;
using System.Text.Json.Serialization;

namespace NPC_Generator;

internal sealed class ImportedNpc
{
    [JsonPropertyName("Name")]
    public string? Name { get; set; }

    [JsonPropertyName("Race")]
    public string? Race { get; set; }

    [JsonPropertyName("Class")]
    public string? Class { get; set; }

    [JsonPropertyName("Apparence")]
    public string? Apparence { get; set; }

    [JsonPropertyName("Perssonnality")]
    public string? Perssonnality { get; set; }

    [JsonPropertyName("Motivtion")]
    public string? Motivtion { get; set; }

    [JsonPropertyName("Intro")]
    public string? Intro { get; set; }
}

class Inport
{
    public static void Inport_json()
    {
        string filePath = Options.inport_file_path;
        string fullPath = Path.GetFullPath(filePath);

        var json = File.ReadAllText(fullPath);
        var importedNpc = JsonSerializer.Deserialize<ImportedNpc>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ?? throw new JsonException($"The JSON file '{filePath}' did not contain a valid NPC object.");

        if (NPC_Options.is_name_random && !string.IsNullOrWhiteSpace(importedNpc.Name))
        {
            NPC_Options.name = importedNpc.Name;
            NPC_Options.is_name_random = false;
        }

        if (NPC_Options.is_race_random && !string.IsNullOrWhiteSpace(importedNpc.Race))
        {
            NPC_Options.race = importedNpc.Race;
            NPC_Options.is_race_random = false;
        }

        if (NPC_Options.is_classe_random && !string.IsNullOrWhiteSpace(importedNpc.Class))
        {
            NPC_Options.classe = importedNpc.Class;
            NPC_Options.is_classe_random = false;
        }

        if (NPC_Options.is_apparence_random && !string.IsNullOrWhiteSpace(importedNpc.Apparence))
        {
            NPC_Options.apparence = importedNpc.Apparence;
            NPC_Options.is_apparence_random = false;
        }

        if (NPC_Options.is_perssonnality_random && !string.IsNullOrWhiteSpace(importedNpc.Perssonnality))
        {
            NPC_Options.perssonnality = importedNpc.Perssonnality;
            NPC_Options.is_perssonnality_random = false;
        }

        if (NPC_Options.is_motivtion_random && !string.IsNullOrWhiteSpace(importedNpc.Motivtion))
        {
            NPC_Options.motivtion = importedNpc.Motivtion;
            NPC_Options.is_motivtion_random = false;
        }

        if (NPC_Options.is_intro_random && !string.IsNullOrWhiteSpace(importedNpc.Intro))
        {
            NPC_Options.intro = importedNpc.Intro;
            NPC_Options.is_intro_random = false;
        }
    }
}