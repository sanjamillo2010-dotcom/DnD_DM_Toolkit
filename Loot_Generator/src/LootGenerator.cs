using System.Text.Json;

namespace Loot_Generator;

internal sealed record LootItem(string Name, string Description, string Value);

internal sealed record LootReport(string Location, IReadOnlyList<LootItem> Items);

internal sealed record LootData(List<LootLocationData>? Locations);

internal sealed record LootLocationData(string? Id, string? Name, string[]? Aliases, List<LootItem>? Items);

internal static class LootGenerator
{
    private static readonly Lazy<Dictionary<string, LootLocationData>> Tables = new(LoadTables);

    public static IEnumerable<string> Locations => Tables.Value.Values
        .Select(table => table.Name!)
        .OrderBy(name => name, StringComparer.OrdinalIgnoreCase);

    public static LootReport Generate(string location, int count, int? seed)
    {
        if (!Tables.Value.TryGetValue(location.Trim(), out var table))
        {
            throw new ArgumentException($"Lieu inconnu « {location} ». Utilisez --liste-lieux pour afficher les lieux disponibles.");
        }

        if (count < 1 || count > 100)
        {
            throw new ArgumentException("Le nombre d'objets doit être compris entre 1 et 100.");
        }

        var random = seed.HasValue ? new Random(seed.Value) : Random.Shared;
        var items = Enumerable.Range(0, count)
            .Select(_ => table.Items![random.Next(table.Items.Count)])
            .ToArray();

        return new LootReport(table.Name!, items);
    }

    private static Dictionary<string, LootLocationData> LoadTables()
    {
        var dataPath = FindDataFile();
        var data = JsonSerializer.Deserialize<LootData>(File.ReadAllText(dataPath),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        if (data?.Locations is null || data.Locations.Count == 0)
        {
            throw new JsonException("Loot data must contain at least one location.");
        }

        var tables = new Dictionary<string, LootLocationData>(StringComparer.OrdinalIgnoreCase);
        foreach (var location in data.Locations)
        {
            if (string.IsNullOrWhiteSpace(location.Id) || string.IsNullOrWhiteSpace(location.Name) ||
                location.Items is null || location.Items.Count == 0)
            {
                throw new JsonException("Each loot location needs an id, name, and at least one item.");
            }

            if (location.Items.Any(item => string.IsNullOrWhiteSpace(item.Name) ||
                                           string.IsNullOrWhiteSpace(item.Description) ||
                                           string.IsNullOrWhiteSpace(item.Value)))
            {
                throw new JsonException($"Every item in '{location.Name}' needs a name, description, and value.");
            }

            AddLocationKey(tables, location.Id, location);
            AddLocationKey(tables, location.Name, location);
            foreach (var alias in location.Aliases ?? [])
            {
                AddLocationKey(tables, alias, location);
            }
        }

        return tables;
    }

    private static void AddLocationKey(Dictionary<string, LootLocationData> tables, string key,
        LootLocationData location)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            throw new JsonException("Location keys cannot be empty.");
        }

        var normalizedKey = key.Trim();
        if (tables.TryGetValue(normalizedKey, out var existing))
        {
            if (!ReferenceEquals(existing, location))
            {
                throw new JsonException($"Location key '{key}' is assigned to more than one location.");
            }

            return;
        }

        tables.Add(normalizedKey, location);
    }

    private static string FindDataFile()
    {
        var candidates = new[]
        {
            Path.Combine(AppContext.BaseDirectory, "conf", "loot-tables.json"),
            Path.Combine(Environment.CurrentDirectory, "conf", "loot-tables.json"),
            Path.Combine(Environment.CurrentDirectory, "Loot_Generator", "conf", "loot-tables.json")
        };

        var path = candidates.FirstOrDefault(File.Exists);
        return path ?? throw new FileNotFoundException(
            "Cannot find conf/loot-tables.json. Keep the conf folder beside the executable or project.");
    }

    public static void Export(LootReport report, string path)
    {
        var fullPath = Path.GetFullPath(path);
        var extension = Path.GetExtension(fullPath);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

        var content = extension.Equals(".json", StringComparison.OrdinalIgnoreCase)
            ? JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true })
            : extension.Equals(".txt", StringComparison.OrdinalIgnoreCase)
                ? UI.FormatReport(report)
                : throw new ArgumentException("Le chemin d'export doit se terminer par .txt ou .json.");

        File.WriteAllText(fullPath, content);
    }
}