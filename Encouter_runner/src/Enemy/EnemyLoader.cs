using System.Text.Json;

namespace Encounter_runner;

class EnemyLoader
{
    public static List<Enemy> LoadDatabase(string path)
    {
        var files = Directory.EnumerateFiles(path, "*.json", SearchOption.AllDirectories).OrderBy(file => file).ToList();
        if (files.Count == 0)
        {
            throw new ArgumentException($"No enemy JSON files found in {path}.");
        }

        return files.Select(LoadEnemy).ToList();
    }

    public static List<Enemy> LoadJson(string path)
    {
        var fullPath = Path.GetFullPath(path);
        if (!File.Exists(fullPath))
        {
            throw new FileNotFoundException($"Enemy JSON file not found: {fullPath}", fullPath);
        }

        using var document = JsonDocument.Parse(File.ReadAllText(fullPath));
        if (document.RootElement.ValueKind == JsonValueKind.Array)
        {
            var records = JsonSerializer.Deserialize<List<Enemy>>(document.RootElement.GetRawText(), Options()) ?? [];
            foreach (var enemy in records)
            {
                ValidateAndInitialize(enemy, fullPath);
            }

            return records;
        }

        return [LoadEnemy(fullPath)];
    }

    public static Enemy LoadEnemy(string path)
    {
        using var document = JsonDocument.Parse(File.ReadAllText(path));
        var enemy = JsonSerializer.Deserialize<Enemy>(document.RootElement.GetRawText(), Options())
                    ?? throw new JsonException($"Could not read enemy record in {path}.");
        ValidateAndInitialize(enemy, path);
        enemy.Category = Path.GetFileName(Path.GetDirectoryName(path)) ?? "";
        return enemy;
    }

    public static void ValidateAndInitialize(Enemy enemy, string path)
    {
        if (string.IsNullOrWhiteSpace(enemy.Name) || enemy.BaseValues is null ||
            enemy.BaseValues.HitPoints <= 0 || enemy.BaseValues.ArmorClass <= 0 ||
            enemy.ExperiencePoints < 0 || enemy.ChallengeRating < 0)
        {
            throw new JsonException($"Enemy in {path} must have a name, non-negative CR/XP, and positive baseValues.hitPoints and baseValues.armorClass.");
        }

        enemy.Abilities ??= [];
        enemy.Attacks ??= [];
        enemy.Actions ??= [];
        enemy.Id = string.IsNullOrWhiteSpace(enemy.Id) ? enemy.Name : enemy.Id;
        enemy.HitPoints = enemy.BaseValues.HitPoints;
        enemy.CurrentHitPoints = enemy.HitPoints;
    }

    public static JsonSerializerOptions Options() => new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };
}