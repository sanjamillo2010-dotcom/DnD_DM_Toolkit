using System.Globalization;
using System.Text.Json;

namespace Enemy_Generator;

public sealed class EnemySearchFilters
{
    private readonly Dictionary<string, List<NumericSearchFilter>> _numericFilters =
        new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, List<string>> _textFilters =
        new(StringComparer.OrdinalIgnoreCase);

    public bool HasFilters => _numericFilters.Count > 0 || _textFilters.Count > 0;

    public void AddNumericFilter(string field, string expression)
    {
        string comparison = new[] { ">=", "<=", ">", "<", "=" }
            .FirstOrDefault(candidate => expression.StartsWith(candidate, StringComparison.Ordinal))
            ?? "=";
        string valueText = comparison == "=" && !expression.StartsWith('=') ? expression : expression[comparison.Length..];

        if (!double.TryParse(valueText, NumberStyles.Float, CultureInfo.InvariantCulture, out double value) ||
            !double.IsFinite(value))
        {
            throw new ArgumentException(
                $"Invalid numeric filter '{expression}' for {field}. Use a value such as 15, >=15, or <2.5.");
        }

        if (!_numericFilters.TryGetValue(field, out List<NumericSearchFilter>? filters))
        {
            filters = [];
            _numericFilters[field] = filters;
        }

        filters.Add(new NumericSearchFilter(comparison, value));
    }

    public void AddTextFilter(string field, string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException($"Text filter for {field} cannot be empty.");
        }

        if (!_textFilters.TryGetValue(field, out List<string>? filters))
        {
            filters = [];
            _textFilters[field] = filters;
        }

        filters.Add(value);
    }

    internal bool Matches(JsonElement root)
    {
        foreach (KeyValuePair<string, List<NumericSearchFilter>> fieldFilters in _numericFilters)
        {
            if (!TryGetNumericValue(root, fieldFilters.Key, out double actualValue) ||
                fieldFilters.Value.Any(filter => !filter.Matches(actualValue)))
            {
                return false;
            }
        }

        foreach (KeyValuePair<string, List<string>> fieldFilters in _textFilters)
        {
            if (!TryGetProperty(root, fieldFilters.Key, out JsonElement fieldValue) ||
                fieldFilters.Value.Any(filter =>
                    fieldFilters.Key.Equals("senses", StringComparison.OrdinalIgnoreCase)
                        ? !ContainsSense(fieldValue, filter)
                        : !ContainsText(fieldValue, filter)))
            {
                return false;
            }
        }

        return true;
    }

    private static bool TryGetNumericValue(JsonElement root, string field, out double value)
    {
        value = 0;
        JsonElement property = default;
        if (field.Equals("walk", StringComparison.OrdinalIgnoreCase) ||
            field.Equals("armorClass", StringComparison.OrdinalIgnoreCase) ||
            field.Equals("hitPoints", StringComparison.OrdinalIgnoreCase))
        {
            if (!root.TryGetProperty("baseValues", out JsonElement baseValues))
            {
                return false;
            }

            if (field.Equals("walk", StringComparison.OrdinalIgnoreCase))
            {
                if (!baseValues.TryGetProperty("speed", out JsonElement speed) ||
                    !speed.TryGetProperty("walk", out property))
                {
                    return false;
                }
            }
            else if (!baseValues.TryGetProperty(field, out property))
            {
                return false;
            }
        }
        else if (!root.TryGetProperty(field, out property))
        {
            return false;
        }

        return property.ValueKind == JsonValueKind.Number &&
            property.TryGetDouble(out value);
    }

    private static bool TryGetProperty(JsonElement root, string field, out JsonElement value)
    {
        value = default;
        if (field is "armorClass" or "hitPoints")
        {
            return root.TryGetProperty("baseValues", out JsonElement baseValues) &&
                baseValues.TryGetProperty(field, out value);
        }

        return root.TryGetProperty(field, out value);
    }

    private static bool ContainsText(JsonElement value, string searchText)
    {
        switch (value.ValueKind)
        {
            case JsonValueKind.String:
                return value.GetString()?.Contains(searchText, StringComparison.OrdinalIgnoreCase) == true;
            case JsonValueKind.Number:
            case JsonValueKind.True:
            case JsonValueKind.False:
                return value.ToString().Contains(searchText, StringComparison.OrdinalIgnoreCase);
            case JsonValueKind.Object:
                return value.EnumerateObject().Any(property =>
                    property.Name.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                    ContainsText(property.Value, searchText));
            case JsonValueKind.Array:
                return value.EnumerateArray().Any(item => ContainsText(item, searchText));
            default:
                return false;
        }
    }

    private static bool ContainsSense(JsonElement senses, string searchText)
    {
        if (senses.ValueKind != JsonValueKind.Object)
        {
            return ContainsText(senses, searchText);
        }

        foreach (JsonProperty sense in senses.EnumerateObject())
        {
            bool isPresent = sense.Value.ValueKind switch
            {
                JsonValueKind.Number => sense.Value.TryGetDouble(out double amount) && amount > 0,
                JsonValueKind.True => true,
                JsonValueKind.String => !string.IsNullOrWhiteSpace(sense.Value.GetString()),
                _ => false
            };

            if (isPresent &&
                (sense.Name.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                 ContainsText(sense.Value, searchText)))
            {
                return true;
            }
        }

        return false;
    }

    private readonly record struct NumericSearchFilter(string Comparison, double Value)
    {
        public bool Matches(double actualValue) => Comparison switch
        {
            ">" => actualValue > Value,
            ">=" => actualValue >= Value,
            "<" => actualValue < Value,
            "<=" => actualValue <= Value,
            "=" => actualValue == Value,
            _ => false
        };
    }
}

public class Search
{
    public static string[] SearchEnemies(
        string searchOption,
        string directoryPath,
        EnemySearchFilters? filters = null,
        string? additionalSearchOption = null)
    {
        if (string.IsNullOrWhiteSpace(searchOption) && filters?.HasFilters != true)
        {
            throw new ArgumentException("Search text or at least one stat filter is required.", nameof(searchOption));
        }

        string[] files = GetFileList(directoryPath);
        bool searchAll = string.IsNullOrWhiteSpace(searchOption) ||
            searchOption.Equals("all", StringComparison.OrdinalIgnoreCase);

        return files
            .Where(file => (searchAll || MatchesSearch(file, directoryPath, searchOption)) &&
                (string.IsNullOrWhiteSpace(additionalSearchOption) ||
                    additionalSearchOption.Equals("all", StringComparison.OrdinalIgnoreCase) ||
                    MatchesSearch(file, directoryPath, additionalSearchOption)) &&
                (filters?.HasFilters != true || MatchesFilters(file, directoryPath, filters)))
            .ToArray();
    }

    public static string[] GetFileList(string directoryPath)
    {
        if (!Directory.Exists(directoryPath))
        {
            throw new DirectoryNotFoundException($"Le dossier de la base des ennemis n'existe pas : {directoryPath}");
        }

        return Directory.GetFiles(directoryPath, "*.json", SearchOption.AllDirectories)
            .OrderBy(filePath => filePath, StringComparer.OrdinalIgnoreCase)
            .Select(filePath => Path.GetRelativePath(directoryPath, filePath).Replace('\\', '/'))
            .ToArray();
    }

    public static void PrintAllFiles(string directoryPath)
    {
        string[] files = SearchEnemies("all", directoryPath);
        foreach (string file in files)
        {
            Console.WriteLine(file);
        }

        Console.WriteLine($"{files.Length} fiches d'ennemis trouvées.");
    }

    public static string[] SaveAllFilesToList(string directoryPath)
    {
        return SearchEnemies("all", directoryPath);
    }

    public static void PrintSearchResults(
        string searchText,
        string directoryPath,
        EnemySearchFilters? filters = null)
    {
        string[] files = SearchEnemies(searchText, directoryPath, filters);
        foreach (string file in files)
        {
            Console.WriteLine(file);
        }

        if (files.Length == 0)
        {
            string query = string.IsNullOrWhiteSpace(searchText) ? "les filtres indiqués" : $"« {searchText} » et les filtres indiqués";
            Console.WriteLine($"Aucun ennemi ne correspond à {query}.");
            return;
        }

        Console.WriteLine($"{files.Length} fiche(s) d'ennemi correspondante(s).");
    }

    private static bool MatchesFilters(string relativePath, string directoryPath, EnemySearchFilters filters)
    {
        string fullPath = Path.Combine(directoryPath, relativePath);
        using JsonDocument document = JsonDocument.Parse(File.ReadAllText(fullPath));
        return filters.Matches(document.RootElement);
    }

    private static bool MatchesSearch(string relativePath, string directoryPath, string searchText)
    {
        if (relativePath.Contains(searchText, StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        string fullPath = Path.Combine(directoryPath, relativePath);
        using JsonDocument document = JsonDocument.Parse(File.ReadAllText(fullPath));
        JsonElement root = document.RootElement;
        return MatchesProperty(root, "name", searchText)
            || MatchesProperty(root, "id", searchText)
            || MatchesProperty(root, "type", searchText)
            || MatchesProperty(root, "subtype", searchText);
    }

    private static bool MatchesProperty(JsonElement json, string propertyName, string searchText) =>
        json.TryGetProperty(propertyName, out JsonElement value)
        && value.ValueKind == JsonValueKind.String
        && value.GetString()!.Contains(searchText, StringComparison.OrdinalIgnoreCase);
}
