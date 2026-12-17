using System.Text.Json;

namespace Enemy_Generator;

class JsonReader : IDisposable
{
    private JsonDocument? _json;

    public JsonElement Root =>
        _json?.RootElement ?? throw new InvalidOperationException("Load a JSON file before reading options.");

    public void load_Json(string filePath)
    {
        using FileStream file = File.OpenRead(filePath);
        JsonDocument loadedJson = JsonDocument.Parse(file);

        JsonDocument? previousJson = _json;
        _json = loadedJson;
        previousJson?.Dispose();
    }

    public JsonElement get_Option_Value(string optionName)
    {
        return get_Option_Value(Root, optionName);
    }

    public JsonElement get_Option_Value(JsonElement jsonObject, string optionName)
    {
        EnsureObject(jsonObject);

        if (!jsonObject.TryGetProperty(optionName, out JsonElement value))
        {
            throw new KeyNotFoundException($"The JSON object does not contain an option named '{optionName}'.");
        }

        return value;
    }

    public bool try_Get_Option_Value(JsonElement jsonObject, string optionName, out JsonElement value)
    {
        EnsureObject(jsonObject);
        return jsonObject.TryGetProperty(optionName, out value);
    }

    public string get_Option_Name(JsonElement jsonObject, int optionIndex)
    {
        EnsureObject(jsonObject);

        if (optionIndex < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(optionIndex), "Option index cannot be negative.");
        }

        int currentIndex = 0;
        foreach (JsonProperty property in jsonObject.EnumerateObject())
        {
            if (currentIndex == optionIndex)
            {
                return property.Name;
            }

            currentIndex++;
        }

        throw new ArgumentOutOfRangeException(
            nameof(optionIndex),
            optionIndex,
            $"Option index must be less than the number of options ({currentIndex}).");
    }

    public IReadOnlyList<string> get_Option_Names(JsonElement jsonObject)
    {
        EnsureObject(jsonObject);
        return jsonObject.EnumerateObject().Select(property => property.Name).ToArray();
    }

    public void Dispose()
    {
        _json?.Dispose();
        _json = null;
    }

    private static void EnsureObject(JsonElement jsonElement)
    {
        if (jsonElement.ValueKind != JsonValueKind.Object)
        {
            throw new ArgumentException("The selected JSON value must be an object.", nameof(jsonElement));
        }
    }
}