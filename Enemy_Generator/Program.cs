using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace Enemy_Generator;

internal class Program
{
    private static readonly EnemySearchFilters SearchFilters = new();
    private static readonly List<KeyValuePair<string, string>> ImportEdits = [];
    private static readonly List<Abilitie> AbilitiesToAdd = [];
    private static bool RandomSelectionRequested;

    static int Main(string[] args)
    {
        if (args.Any(argument =>
            argument.Equals("-man", StringComparison.OrdinalIgnoreCase) ||
            argument.Equals("--manual", StringComparison.OrdinalIgnoreCase)))
        {
            UI.Display_Manual();
            return 0;
        }

        Get_Arguments(args);

        if (Options.needs_help)
        {
            UI.Display_Help();
            return 0;
        }

        if (Options.is_Search_of_enemy && !RandomSelectionRequested)
        {
            try
            {
                string directoryPath = DatabaseValidator.FindDefaultDirectory();
                Search.PrintSearchResults(Options.Search_Input, directoryPath, SearchFilters);
                return 0;
            }
            catch (Exception exception)
            {
                Console.Error.WriteLine($"Erreur ({exception.GetType().Name}) : {exception.Message}");
                return 2;
            }
        }

        if (Options.ValidateDatabase)
        {
            try
            {
                string directoryPath = Options.DatabaseDirectory is null
                    ? DatabaseValidator.FindDefaultDirectory()
                    : Path.GetFullPath(Options.DatabaseDirectory);
                return DatabaseValidator.ValidateDirectory(directoryPath);
            }
            catch (Exception exception)
            {
                Console.Error.WriteLine($"Erreur ({exception.GetType().Name}) : {exception.Message}");
                return 2;
            }
        }

        string[] filePaths;
        try
        {
            if (!string.IsNullOrWhiteSpace(Options.EnemyFilePath))
            {
                filePaths = Enumerable.Repeat(Options.EnemyFilePath, Options.Num_of_Enemy).ToArray();
            }
            else if (Options.is_Enemy_Name_Search)
            {
                string databaseDirectory = DatabaseValidator.FindDefaultDirectory();
                string selectedFile = FindEnemyByName(Options.Enemy_Name_Search, databaseDirectory);
                filePaths = Enumerable.Repeat(selectedFile, Options.Num_of_Enemy).ToArray();
            }
            else if (RandomSelectionRequested)
            {
                string databaseDirectory = DatabaseValidator.FindDefaultDirectory();
                filePaths = Options.RepeatSameRandomEnemy
                    ? Enumerable.Repeat(
                        SelectRandomEnemy(
                            Options.type_for_random,
                            databaseDirectory,
                            SearchFilters,
                            Options.Search_Input),
                        Options.Num_of_Enemy).ToArray()
                    : SelectRandomEnemies(
                        Options.type_for_random,
                        databaseDirectory,
                        SearchFilters,
                        Options.Search_Input,
                        Options.Num_of_Enemy);
            }
            else
            {
                string defaultFile = Path.Combine(DatabaseValidator.FindDefaultDirectory(), "aberrations", "aboleth.json");
                filePaths = Enumerable.Repeat(defaultFile, Options.Num_of_Enemy).ToArray();
            }
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine($"Erreur ({exception.GetType().Name}) : {exception.Message}");
            return 2;
        }

        try
        {
            for (int index = 0; index < filePaths.Length; index++)
            {
                ProcessEnemy(filePaths[index], index, filePaths.Length);
            }

            return 0;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine($"Erreur ({exception.GetType().Name}) : {exception.Message}");
            return 2;
        }
    }

    private static void ProcessEnemy(string selectedFilePath, int index, int total)
    {
        string filePath = Path.GetFullPath(selectedFilePath);
        string? temporaryImportPath = null;
        _importedHitPoints = null;
        _explicitHitPointsOverride = null;
        _hitDiceChanged = false;
        try
        {
            if (IsAppExport(filePath))
            {
                temporaryImportPath = Path.Combine(Path.GetTempPath(), $"enemy-generator-import-{Guid.NewGuid():N}.json");
                File.WriteAllText(temporaryImportPath, NormalizeAppExport(filePath));
                filePath = temporaryImportPath;
            }

            Options.json_file_path = filePath;
            Enemy_Root_Data.Set_Root_Data();
            if (!string.IsNullOrWhiteSpace(Options.EnemyFilePath))
            {
                _importedHitPoints = Enemy_Root_Data.BaseValues.hitPoints;
            }
            ApplyImportEdits();
            Output_Enemy.Set_Output_Enemy();
            ApplyOutputEdits();
            HumanoidGenerator.Apply();
            ConsoleTextExporter.Display(index + 1, total);

            if (Options.is_export)
            {
                string exportedFilePath = total == 1
                    ? EnemyExporter.Export()
                    : EnemyExporter.Export(GetMultiExportPath(index + 1));
                Console.WriteLine($"Ennemi exporté ici : {exportedFilePath}");
            }
        }
        finally
        {
            if (temporaryImportPath is not null)
            {
                File.Delete(temporaryImportPath);
            }
        }
    }

    private static string GetMultiExportPath(int sequence)
    {
        string configuredPath = Options.export_location;
        string directory = Path.GetDirectoryName(configuredPath) ?? "";
        string fileName = configuredPath == Path.Combine("exports", "Enemy.txt")
            ? Output_Enemy.name
            : Path.GetFileNameWithoutExtension(configuredPath);
        string extension = configuredPath == Path.Combine("exports", "Enemy.txt")
            ? ".txt"
            : Path.GetExtension(configuredPath);
        foreach (char invalidCharacter in Path.GetInvalidFileNameChars())
        {
            fileName = fileName.Replace(invalidCharacter, '_');
        }

        return Path.Combine(directory, $"{fileName}-{sequence}{extension}");
    }

    private static void Get_Arguments(string[] args)
    {
        bool nameSearchRequested = false;
        bool randomSelectionRequested = false;
        string? pendingAbilityName = null;

        for (int x = 0 ; x < args.Length ; x++)
        {
            if (args[x] == "--verbose")
            {
                Options.is_verbose = true;
                Console.WriteLine("Mode détaillé activé");
            }
        }
        for (int i = 0 ; i < args.Length ; i++)
        {
            switch(args[i])
            {
                case "-h":
                case "--help":
                    Options.needs_help = true;
                    break;
                case "--verbose": break;
                case "--imperial":
                case "--us-units":
                    Options.UseImperialUnits = true;
                    break;
                case "--validate-database":
                    Options.ValidateDatabase = true;
                    if (i + 1 < args.Length && !args[i + 1].StartsWith("-", StringComparison.Ordinal))
                    {
                        Options.DatabaseDirectory = args[i + 1];
                    }
                    else
                    {
                        Options.DatabaseDirectory = DatabaseValidator.FindDefaultDirectory();
                    }
                    i++;
                    try
                    {
                        var fullPath = Path.GetFullPath(Options.DatabaseDirectory);
                        var directory = Path.GetDirectoryName(fullPath);

                        if (string.IsNullOrEmpty(directory) || !Directory.Exists(directory))
                        {
                            Console.WriteLine($"Erreur : le dossier « {Options.DatabaseDirectory} » n'existe pas.");
                            Options.needs_help = true;
                            return;
                        }
                    }
                    catch (ArgumentException)
                    {
                        Console.WriteLine("Erreur : le chemin du fichier est invalide.");
                        Options.needs_help = true;
                        return;
                    }
                    catch (NotSupportedException)
                    {
                        Console.WriteLine("Erreur : le format du chemin n'est pas pris en charge.");
                        Options.needs_help = true;
                        return;
                    }
                    catch (PathTooLongException)
                    {
                        Console.WriteLine("Erreur : le chemin du fichier est trop long.");
                        Options.needs_help = true;
                        return;
                    }
                    catch (UnauthorizedAccessException)
                    {
                        Console.WriteLine("Erreur : vous n'avez pas la permission d'écrire à cet emplacement.");
                        Options.needs_help = true;
                        return;
                    }
                    catch (IOException ex)
                    {
                        Console.WriteLine($"Erreur : impossible d'écrire le fichier : {ex.Message}");
                        Options.needs_help = true;
                        return;
                    }
                    if (Options.is_verbose)
                    {
                        Console.WriteLine("Validation de la base activée; aucun problème de dossier détecté.");
                    }
                    break;
                case "-n":
                    if (i + 1 >= args.Length || args[i + 1].StartsWith("-", StringComparison.Ordinal))
                    {
                        Console.WriteLine("Erreur : le nom de l'ennemi est manquant.");
                        Options.needs_help = true;
                        break;
                    }
                    nameSearchRequested = true;
                    Options.is_Enemy_Name_Search = true;
                    Options.Enemy_Name_Search = args[i + 1];
                    i++;
                    if (Options.is_verbose)
                    {
                        Console.WriteLine("Recherche de l'ennemi : " + Options.Enemy_Name_Search);
                    }
                    break;
                case "-r":
                    randomSelectionRequested = true;
                    RandomSelectionRequested = true;
                    Options.is_Enemy_Name_Random = true;
                    if (i + 1 < args.Length && !args[i + 1].StartsWith("-", StringComparison.Ordinal))
                    {
                        Options.type_for_random = args[++i];
                    }
                    if (Options.is_verbose)
                    {
                        Console.WriteLine("Sélection aléatoire d'un ennemi");
                    }
                    break;
                case "--count":
                case "-c":
                    if (TryReadArgument(args, ref i, "enemy count", out string countText))
                    {
                        if (!int.TryParse(countText, out int count) || count < 1)
                        {
                            Console.Error.WriteLine("Erreur : le nombre d'ennemis doit être un entier positif.");
                            Options.needs_help = true;
                        }
                        else
                        {
                            Options.Num_of_Enemy = count;
                        }
                    }
                    break;
                case "--same":
                    Options.RepeatSameRandomEnemy = true;
                    break;
                case "-s":
                case "--search":
                    Options.is_Search_of_enemy = true;
                    if (i + 1 >= args.Length || args[i + 1].StartsWith("-", StringComparison.Ordinal))
                    {
                        Console.WriteLine("Erreur : le texte de recherche est manquant.");
                        Options.needs_help = true;
                        break;
                    }
                    Options.Search_Input = args[i + 1];
                    i++;
                    if (Options.is_verbose == true)
                    {
                        Console.WriteLine("Recherche d'ennemis contenant : " + Options.Search_Input);
                    }
                    break;
                case "--ac":
                case "--armor-class":
                    TryAddSearchFilter(args, ref i, "armorClass", numeric: true);
                    break;
                case "--hp":
                case "--hit-points":
                    TryAddSearchFilter(args, ref i, "hitPoints", numeric: true);
                    break;
                case "--walk":
                case "--speed-walk":
                    TryAddSearchFilter(args, ref i, "walk", numeric: true);
                    break;
                case "--cr":
                case "--challenge":
                    TryAddSearchFilter(args, ref i, "challengeRating", numeric: true);
                    break;
                case "--skill":
                    TryAddSearchFilter(args, ref i, "skills", numeric: false);
                    break;
                case "--sense":
                case "--senses":
                    TryAddSearchFilter(args, ref i, "senses", numeric: false);
                    break;
                case "--language":
                case "--languages":
                    TryAddSearchFilter(args, ref i, "languages", numeric: false);
                    break;
                case "--source":
                    TryAddSearchFilter(args, ref i, "source", numeric: false);
                    break;
                case "--multiattack":
                    TryAddSearchFilter(args, ref i, "multiattack", numeric: false);
                    break;
                case "--attack":
                case "--attacks":
                    TryAddSearchFilter(args, ref i, "attacks", numeric: false);
                    break;
                case "--action":
                case "--actions":
                    TryAddSearchFilter(args, ref i, "actions", numeric: false);
                    break;
                case "--ability":
                case "--abilities":
                    TryAddSearchFilter(args, ref i, "abilities", numeric: false);
                    break;
                case "-in":
                case "--inport":
                case "--import":
                    if (TryReadArgument(args, ref i, "import file path", out string importPath))
                    {
                        Options.EnemyFilePath = importPath;
                    }
                    break;
                case "--set":
                    if (TryReadArgument(args, ref i, "path=value", out string edit))
                    {
                        int separator = edit.IndexOf('=');
                        if (separator <= 0 || separator == edit.Length - 1)
                        {
                            Console.Error.WriteLine("Erreur : --set exige chemin=valeur, par exemple baseValues.hitDice=4d10.");
                            Options.needs_help = true;
                        }
                        else
                        {
                            ImportEdits.Add(new KeyValuePair<string, string>(
                                edit[..separator],
                                edit[(separator + 1)..]));
                        }
                    }
                    break;
                case "--add-ability":
                    if (pendingAbilityName is not null)
                    {
                        Console.Error.WriteLine($"Erreur : indiquez --ability-description pour « {pendingAbilityName} » avant d'ajouter une autre capacité.");
                        Options.needs_help = true;
                        break;
                    }
                    if (TryReadArgument(args, ref i, "ability name", out string abilityName))
                    {
                        pendingAbilityName = abilityName;
                    }
                    break;
                case "--ability-description":
                    if (pendingAbilityName is null)
                    {
                        Console.Error.WriteLine("Erreur : --ability-description doit suivre --add-ability.");
                        Options.needs_help = true;
                    }
                    else if (TryReadArgument(args, ref i, "ability description", out string abilityDescription))
                    {
                        AbilitiesToAdd.Add(new Abilitie
                        {
                            name = pendingAbilityName,
                            description = abilityDescription
                        });
                        pendingAbilityName = null;
                    }
                    break;
                case "-e":
                case "--export":
                    Options.is_export = true;
                    if (i + 1 < args.Length && !args[i + 1].StartsWith("-", StringComparison.Ordinal))
                    {
                        Options.export_location = args[++i];
                    }
                    else
                    {
                        Options.export_location = Path.Combine("exports", "Enemy.txt");
                    }
                    if (Options.is_verbose == true)
                    {
                        Console.WriteLine("Export activé vers : " + Options.export_location);
                    }
                    break;
            }
        }

        if (pendingAbilityName is not null)
        {
            Console.Error.WriteLine($"Erreur : --add-ability « {pendingAbilityName} » exige --ability-description.");
            Options.needs_help = true;
        }

        if ((ImportEdits.Count > 0 || AbilitiesToAdd.Count > 0) && Options.EnemyFilePath is null &&
            !Options.is_Enemy_Name_Search && !randomSelectionRequested)
        {
            Console.Error.WriteLine("Erreur : --set et --add-ability exigent --import, -n ou -r pour choisir un ennemi.");
            Options.needs_help = true;
        }

        if (nameSearchRequested && randomSelectionRequested)
        {
            Console.Error.WriteLine("Erreur : -n et -r ne peuvent pas être utilisés ensemble.");
            Options.needs_help = true;
            return;
        }

        if (nameSearchRequested)
        {
            Options.is_Enemy_Name_Random = false;
        }
    }

    private static bool TryReadArgument(string[] args, ref int index, string description, out string value)
    {
        if (index + 1 >= args.Length || args[index + 1].StartsWith("-", StringComparison.Ordinal))
        {
            Console.Error.WriteLine($"Erreur : valeur manquante pour {description}.");
            Options.needs_help = true;
            value = "";
            return false;
        }

        value = args[++index];
        return true;
    }

    private static bool IsAppExport(string filePath)
    {
        using JsonDocument document = JsonDocument.Parse(File.ReadAllText(filePath));
        return document.RootElement.ValueKind == JsonValueKind.Object &&
            document.RootElement.TryGetProperty("base_Values", out _);
    }

    private static string NormalizeAppExport(string filePath)
    {
        JsonObject root = JsonNode.Parse(File.ReadAllText(filePath))?.AsObject()
            ?? throw new InvalidDataException("Le fichier JSON importé doit contenir un objet JSON.");

        JsonObject exportedBase = root["base_Values"]?.AsObject()
            ?? throw new InvalidDataException("L'export de l'application ne contient pas base_Values.");
        JsonObject exportedCarac = exportedBase["carac"]?.AsObject() ?? [];
        JsonObject baseValues = new()
        {
            ["hitDice"] = DiceNodeToExpression(exportedBase["hitDice"]),
            ["hitPoints"] = exportedBase["hitPoints"]?.DeepClone(),
            ["hitPointsRoll"] = exportedBase["hitPoints"]?.ToString(),
            ["armorClass"] = exportedBase["armorClass"]?.DeepClone(),
            ["speed"] = exportedBase["speed"]?.DeepClone(),
            ["strength"] = exportedCarac["strength"]?.DeepClone(),
            ["dexterity"] = exportedCarac["dexterity"]?.DeepClone(),
            ["constitution"] = exportedCarac["constitution"]?.DeepClone(),
            ["intelligence"] = exportedCarac["intelligence"]?.DeepClone(),
            ["wisdom"] = exportedCarac["wisdom"]?.DeepClone(),
            ["charisma"] = exportedCarac["charisma"]?.DeepClone()
        };
        root.Remove("base_Values");
        root["baseValues"] = baseValues;

        NormalizeWrappedObject(root, "savingThrows", "SavingThrows");
        NormalizeWrappedObject(root, "skills", "skills");
        NormalizeWrappedArray(root, "damageVulnerabilities", "damageVulnerabilities");
        NormalizeWrappedArray(root, "damageResistances", "damageResistances");
        NormalizeWrappedArray(root, "damageImmunities", "damageImmunities");
        NormalizeWrappedArray(root, "conditionImmunities", "conditionImmunities");
        NormalizeWrappedArray(root, "languages", "languages");
        NormalizeDiceNodes(root);

        return root.ToJsonString(new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
    }

    private static string DiceNodeToExpression(JsonNode? node)
    {
        if (node is JsonValue value && value.TryGetValue(out string? expression))
        {
            return expression ?? "";
        }

        JsonObject dice = node?.AsObject()
            ?? throw new InvalidDataException("Exported hitDice must be a dice object.");
        string numberOfDice = dice["NumOfDice"]?.ToString() ?? "0";
        string dieValue = dice["DiceValue"]?.ToString() ?? "0";
        string modifier = dice["Mod"]?.ToString() ?? "0";
        string expressionText = $"{numberOfDice}d{dieValue}";
        if (modifier is not ("" or "0"))
        {
            expressionText += modifier.StartsWith('+') || modifier.StartsWith('-') ? modifier : $"+{modifier}";
        }
        return expressionText;
    }

    private static void NormalizeWrappedObject(JsonObject root, string propertyName, string wrappedPropertyName)
    {
        if (root[propertyName] is not JsonObject wrapper ||
            wrapper[wrappedPropertyName] is not JsonArray entries)
        {
            return;
        }

        JsonObject normalized = [];
        foreach (JsonNode? entry in entries)
        {
            string[] parts = (entry?.ToString() ?? "").Split(':', 2);
            if (parts.Length == 2 && int.TryParse(parts[1].Trim(), out int value))
            {
                normalized[parts[0].Trim()] = value;
            }
        }
        root[propertyName] = normalized;
    }

    private static void NormalizeWrappedArray(JsonObject root, string propertyName, string wrappedPropertyName)
    {
        if (root[propertyName] is JsonObject wrapper &&
            wrapper[wrappedPropertyName] is JsonArray values)
        {
            root[propertyName] = values.DeepClone();
        }
    }

    private static void NormalizeDiceNodes(JsonNode? node)
    {
        if (node is JsonObject jsonObject)
        {
            if (jsonObject["dice"] is JsonObject diceObject)
            {
                jsonObject["dice"] = DiceNodeToExpression(diceObject);
            }

            foreach (JsonNode? child in jsonObject.ToArray().Select(property => property.Value))
            {
                NormalizeDiceNodes(child);
            }
        }
        else if (node is JsonArray jsonArray)
        {
            foreach (JsonNode? child in jsonArray)
            {
                NormalizeDiceNodes(child);
            }
        }
    }

    private static void ApplyImportEdits()
    {
        foreach (KeyValuePair<string, string> edit in ImportEdits)
        {
            string path = edit.Key.Replace("base_Values.", "baseValues.", StringComparison.OrdinalIgnoreCase);
            string value = edit.Value;
            switch (path.ToLowerInvariant())
            {
                case "name": Enemy_Root_Data.name = value; break;
                case "source": Enemy_Root_Data.source = value; break;
                case "type": Enemy_Root_Data.type = value; break;
                case "subtype": Enemy_Root_Data.subtype = value; break;
                case "size": Enemy_Root_Data.size = value; break;
                case "alignment": Enemy_Root_Data.alignment = value; break;
                case "description": Enemy_Root_Data.description = value; break;
                case "basevalues.hitdice":
                case "hitdice":
                    SetHitDice(value);
                    break;
                case "basevalues.hitpoints":
                case "hitpoints":
                    SetHitPointsOverride(value);
                    break;
                case "basevalues.armorclass":
                case "armorclass":
                    Enemy_Root_Data.BaseValues.armorClass = ParseInt(value, edit.Key);
                    break;
                case "challengeRating":
                    if (!double.TryParse(value, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double challengeRating) ||
                        !double.IsFinite(challengeRating) || challengeRating < 0)
                    {
                        throw new ArgumentException($"Invalid challenge rating '{value}'.");
                    }
                    Enemy_Root_Data.challengeRating = challengeRating;
                    break;
                case "basevalues.speed.walk": Enemy_Root_Data.BaseValues.speed.walk = ParseInt(value, edit.Key); break;
                case "basevalues.speed.fly": Enemy_Root_Data.BaseValues.speed.fly = ParseInt(value, edit.Key); break;
                case "basevalues.speed.swim": Enemy_Root_Data.BaseValues.speed.swim = ParseInt(value, edit.Key); break;
                case "basevalues.speed.climb": Enemy_Root_Data.BaseValues.speed.climb = ParseInt(value, edit.Key); break;
                case "basevalues.speed.burrow": Enemy_Root_Data.BaseValues.speed.burrow = ParseInt(value, edit.Key); break;
                case "basevalues.carac.strength":
                case "basevalues.strength": Enemy_Root_Data.BaseValues.carac.strength = ParseInt(value, edit.Key); break;
                case "basevalues.carac.dexterity":
                case "basevalues.dexterity": Enemy_Root_Data.BaseValues.carac.dexterity = ParseInt(value, edit.Key); break;
                case "basevalues.carac.constitution":
                case "basevalues.constitution": Enemy_Root_Data.BaseValues.carac.constitution = ParseInt(value, edit.Key); break;
                case "basevalues.carac.intelligence":
                case "basevalues.intelligence": Enemy_Root_Data.BaseValues.carac.intelligence = ParseInt(value, edit.Key); break;
                case "basevalues.carac.wisdom":
                case "basevalues.wisdom": Enemy_Root_Data.BaseValues.carac.wisdom = ParseInt(value, edit.Key); break;
                case "basevalues.carac.charisma":
                case "basevalues.charisma": Enemy_Root_Data.BaseValues.carac.charisma = ParseInt(value, edit.Key); break;
                default:
                    throw new ArgumentException($"Unsupported edit path '{edit.Key}'.");
            }
        }
    }

    private static void SetHitDice(string expression)
    {
        Match match = Regex.Match(expression, @"^(?<count>\d+)d(?<die>\d+)(?<modifier>[+-]\d+)?$", RegexOptions.IgnoreCase);
        if (!match.Success ||
            !int.TryParse(match.Groups["count"].Value, out int numberOfDice) ||
            !int.TryParse(match.Groups["die"].Value, out int dieValue) ||
            numberOfDice <= 0 || dieValue <= 0)
        {
            throw new ArgumentException($"Invalid hit dice '{expression}'. Use a value such as 4d10.");
        }

        Enemy_Root_Data.BaseValues.hitDice = new Dice
        {
            NumOfDice = numberOfDice.ToString(),
            DiceValue = dieValue.ToString(),
            Mod = match.Groups["modifier"].Success ? match.Groups["modifier"].Value : "0"
        };
        Enemy_Root_Data.BaseValues.hitPointsRoll.NumOfDice = numberOfDice.ToString();
        Enemy_Root_Data.BaseValues.hitPointsRoll.DiceValue = dieValue.ToString();
        int constitutionModifier = (Enemy_Root_Data.BaseValues.carac.constitution - 10) / 2;
        Enemy_Root_Data.BaseValues.hitPointsRoll.Mod =
            match.Groups["modifier"].Success
                ? match.Groups["modifier"].Value
                : (constitutionModifier * numberOfDice).ToString();
        _hitDiceChanged = true;
    }

    private static void SetHitPointsOverride(string value)
    {
        _explicitHitPointsOverride = ParseInt(value, "hitPoints");
    }

    private static int ParseInt(string value, string field)
    {
        if (!int.TryParse(value, out int result) || result < 0)
        {
            throw new ArgumentException($"Valeur invalide « {value} » pour {field} : un entier positif ou nul est attendu.");
        }
        return result;
    }

    private static void ApplyOutputEdits()
    {
        if (_explicitHitPointsOverride.HasValue)
        {
            Output_Enemy.base_Values.hitPoints = _explicitHitPointsOverride.Value;
        }
        else if (_importedHitPoints.HasValue && !_hitDiceChanged)
        {
            Output_Enemy.base_Values.hitPoints = _importedHitPoints.Value;
        }

        if (AbilitiesToAdd.Count > 0)
        {
            Output_Enemy.abilities = Output_Enemy.abilities.Concat(AbilitiesToAdd).ToArray();
        }
    }

    private static int? _importedHitPoints;
    private static int? _explicitHitPointsOverride;
    private static bool _hitDiceChanged;

    private static bool TryAddSearchFilter(string[] args, ref int index, string field, bool numeric)
    {
        if (index + 1 >= args.Length || (!numeric && args[index + 1].StartsWith("-", StringComparison.Ordinal)))
        {
            Console.Error.WriteLine($"Erreur : une {(numeric ? "valeur numérique" : "valeur de recherche")} est requise pour --{field}.");
            Options.needs_help = true;
            return false;
        }

        string value = args[++index];
        try
        {
            if (numeric)
            {
                SearchFilters.AddNumericFilter(field, value);
            }
            else
            {
                SearchFilters.AddTextFilter(field, value);
            }

            Options.is_Search_of_enemy = true;
            return true;
        }
        catch (ArgumentException exception)
        {
            Console.Error.WriteLine($"Erreur : {exception.Message}");
            Options.needs_help = true;
            return false;
        }
    }

    private static string FindEnemyByName(string searchName, string databaseDirectory)
    {
        string[] files = Search.GetFileList(databaseDirectory);
        var matches = files
            .Select(relativePath => Path.Combine(databaseDirectory, relativePath))
            .Select(filePath => new
            {
                FilePath = filePath,
                Name = ReadEnemyName(filePath),
                Id = Path.GetFileNameWithoutExtension(filePath)
            })
            .ToArray();

        var exactMatches = matches
            .Where(enemy =>
                enemy.Name.Equals(searchName, StringComparison.OrdinalIgnoreCase) ||
                enemy.Id.Equals(searchName, StringComparison.OrdinalIgnoreCase))
            .ToArray();

        var results = exactMatches.Length > 0
            ? exactMatches
            : matches.Where(enemy => enemy.Name.Contains(searchName, StringComparison.OrdinalIgnoreCase)).ToArray();

        if (results.Length == 0)
        {
            throw new FileNotFoundException($"No enemy matched '{searchName}'.");
        }

        if (results.Length > 1)
        {
            string choices = string.Join(", ", results.Select(enemy => enemy.Name));
            throw new InvalidOperationException($"'{searchName}' matched multiple enemies: {choices}. Use a more specific name.");
        }

        return results[0].FilePath;
    }

    private static string SelectRandomEnemy(
        string enemyType,
        string databaseDirectory,
        EnemySearchFilters filters,
        string searchText)
    {
        string[] matchingFiles = GetRandomCandidates(enemyType, databaseDirectory, filters, searchText);
        return SelectRandomFile(matchingFiles, enemyType, databaseDirectory);
    }

    private static string[] SelectRandomEnemies(
        string enemyType,
        string databaseDirectory,
        EnemySearchFilters filters,
        string searchText,
        int count)
    {
        string[] candidates = GetRandomCandidates(enemyType, databaseDirectory, filters, searchText);
        if (candidates.Length < count)
        {
            throw new InvalidOperationException(
                $"Only {candidates.Length} distinct enemies matched; cannot select {count} different enemies.");
        }

        List<string> remainingFiles = [.. candidates];
        List<string> selectedFiles = new(count);
        for (int index = 0; index < count; index++)
        {
            int selectedIndex = Random.Shared.Next(remainingFiles.Count);
            selectedFiles.Add(Path.GetFullPath(Path.Combine(databaseDirectory, remainingFiles[selectedIndex])));
            remainingFiles.RemoveAt(selectedIndex);
        }

        return selectedFiles.ToArray();
    }

    private static string[] GetRandomCandidates(
        string enemyType,
        string databaseDirectory,
        EnemySearchFilters filters,
        string searchText)
    {
        bool hasFilters = filters.HasFilters;
        bool hasSearchText = !string.IsNullOrWhiteSpace(searchText);
        bool hasEnemyType = !string.IsNullOrWhiteSpace(enemyType);
        if (hasFilters || hasSearchText)
        {
            string[] files = Search.SearchEnemies(
                hasEnemyType ? enemyType : searchText,
                databaseDirectory,
                filters,
                hasEnemyType && hasSearchText ? searchText : null);
            return files;
        }

        return hasEnemyType
            ? Search.SearchEnemies(enemyType, databaseDirectory)
            : Search.GetFileList(databaseDirectory);
    }

    private static string SelectRandomFile(string[] files, string enemyType, string databaseDirectory)
    {
        if (files.Length == 0)
        {
            string message = string.IsNullOrWhiteSpace(enemyType)
                ? "No enemies matched the supplied search/filter criteria."
                : $"No enemies matched type '{enemyType}' and the supplied filters.";
            throw new FileNotFoundException(message);
        }

        string selectedFile = files[Random.Shared.Next(files.Length)];
        return Path.GetFullPath(Path.Combine(databaseDirectory, selectedFile));
    }

    private static string ReadEnemyName(string filePath)
    {
        using JsonDocument document = JsonDocument.Parse(File.ReadAllText(filePath));
        if (!document.RootElement.TryGetProperty("name", out JsonElement name))
        {
            throw new InvalidDataException($"Enemy file '{filePath}' does not contain a name.");
        }

        return name.GetString() ?? "";
    }
}