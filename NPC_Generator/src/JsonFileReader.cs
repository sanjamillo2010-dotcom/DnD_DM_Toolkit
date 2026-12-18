using System.Text.Json;
using System.Text.Json.Serialization;

namespace NPC_Generator;

internal static class JsonFileReader
{
    private static readonly Lazy<Dictionary<string, RaceProfile>> RaceProfiles = new(ReadRaceProfiles);

    public static string[] ReadOptions(string fileName)
    {
        var filePath = Path.Combine(AppContext.BaseDirectory, "conf", "NPC_Generator", fileName);
        var json = File.ReadAllText(filePath);

        return JsonSerializer.Deserialize<string[]>(json)
            ?? throw new JsonException($"The JSON file '{fileName}' did not contain an array of strings.");
    }

    public static WeightedOption[] ReadWeightedOptions(string fileName)
    {
        var filePath = Path.Combine(AppContext.BaseDirectory, "conf", "NPC_Generator", fileName);
        var json = File.ReadAllText(filePath);
        var options = JsonSerializer.Deserialize<WeightedOption[]>(json)
            ?? throw new JsonException($"The JSON file '{fileName}' did not contain an array of weighted options.");

        if (options.Any(option =>
                option is null ||
                string.IsNullOrWhiteSpace(option.Name) ||
                option.Probability <= 0))
        {
            throw new JsonException($"The JSON file '{fileName}' contains an invalid weighted option.");
        }

        if (options.Sum(option => (long)option.Probability) != 100)
        {
            throw new JsonException($"The probabilities in '{fileName}' must add up to 100.");
        }

        return options;
    }

    public static PdfTheme ReadPdfTheme()
    {
        var filePath = Path.Combine(AppContext.BaseDirectory, "conf", "NPC_Generator", "theme.json");
        var json = File.ReadAllText(filePath);
        var theme = JsonSerializer.Deserialize<PdfTheme>(json)
            ?? throw new JsonException("The theme configuration did not contain a valid object.");

        theme.Validate();
        return theme;
    }

    public static RaceProfile? ReadRaceProfile(string race)
    {
        RaceProfiles.Value.TryGetValue(race, out RaceProfile? profile);
        return profile;
    }

    private static Dictionary<string, RaceProfile> ReadRaceProfiles()
    {
        var filePath = Path.Combine(AppContext.BaseDirectory, "conf", "NPC_Generator", "race_profiles.json");
        var json = File.ReadAllText(filePath);
        var profiles = JsonSerializer.Deserialize<Dictionary<string, RaceProfile>>(json)
            ?? throw new JsonException("The race profile configuration did not contain a valid object.");

        foreach (var (race, profile) in profiles)
        {
            if (string.IsNullOrWhiteSpace(race) || profile is null)
            {
                throw new JsonException("The race profile configuration contains an invalid entry.");
            }

            profile.Validate(race);
        }

        return profiles;
    }
}

internal sealed class PdfTheme
{
    [JsonPropertyName("background")]
    public string? Background { get; set; } = "#F5E8C5";

    [JsonPropertyName("border")]
    public string? Border { get; set; } = "#451F12";

    [JsonPropertyName("text")]
    public string? Text { get; set; } = "#451F12";

    [JsonIgnore]
    public ThemeColor BackgroundColor => ThemeColor.Parse(Background, "background");

    [JsonIgnore]
    public ThemeColor BorderColor => ThemeColor.Parse(Border, "border");

    [JsonIgnore]
    public ThemeColor TextColor => ThemeColor.Parse(Text, "text");

    public void Validate()
    {
        _ = BackgroundColor;
        _ = BorderColor;
        _ = TextColor;
    }
}

internal readonly record struct ThemeColor(byte Red, byte Green, byte Blue)
{
    public static ThemeColor Parse(string? value, string propertyName)
    {
        if (value is null || value.Length != 7 || value[0] != '#' ||
            !byte.TryParse(value.AsSpan(1, 2), System.Globalization.NumberStyles.HexNumber, null, out byte red) ||
            !byte.TryParse(value.AsSpan(3, 2), System.Globalization.NumberStyles.HexNumber, null, out byte green) ||
            !byte.TryParse(value.AsSpan(5, 2), System.Globalization.NumberStyles.HexNumber, null, out byte blue))
        {
            throw new JsonException($"The theme color '{propertyName}' must be a #RRGGBB hex value.");
        }

        return new ThemeColor(red, green, blue);
    }
}

internal sealed class RaceProfile
{
    [JsonPropertyName("names")]
    public string[]? Names { get; set; }

    [JsonPropertyName("appearances")]
    public string[]? Appearances { get; set; }

    [JsonPropertyName("personalities")]
    public string[]? Personalities { get; set; }

    public void Validate(string race)
    {
        ValidateOptions(Names, race, "names");
        ValidateOptions(Appearances, race, "appearances");
        ValidateOptions(Personalities, race, "personalities");
    }

    private static void ValidateOptions(string[]? options, string race, string category)
    {
        if (options is not null && (options.Length == 0 || options.Any(string.IsNullOrWhiteSpace)))
        {
            throw new JsonException($"The {category} for race '{race}' must contain non-empty strings.");
        }
    }
}

internal sealed class WeightedOption
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = "";

    [JsonPropertyName("probability")]
    public int Probability { get; set; }
}
