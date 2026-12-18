using System.Text.Json;

namespace Enemy_Generator;

class Enemy
{
    public string id { get; set; } = "";
    public string name { get; set; } = "";
    public string source { get; set; } = "";
    public string type { get; set; } = "";
    public string subtype { get; set; } = "";
    public string size { get; set; } = "";
    public string alignment { get; set; } = "";
    public double challengeRating { get; set; }
    public string experiencePoints { get; set; } = "";
    public string proficiencyBonus { get; set; } = "";
    public baseValues BaseValues { get; set; } = new baseValues();
    public armorClassDetails[] armorClassDetails { get; set; } = [];
    public savingThrows savingThrows { get; set; } = new savingThrows();
    public Skills skills { get; set; } = new Skills();
    public DamageVulnerabilities damageVulnerabilities { get; set; } = new DamageVulnerabilities();
    public DamageResistances damageResistances { get; set; } = new DamageResistances();
    public DamageImmunities damageImmunities { get; set; } = new DamageImmunities();
    public ConditionImmunities conditionImmunities { get; set; } = new ConditionImmunities();
    public Senses senses { get; set; } = new Senses();
    public Languages languages { get; set; } = new Languages();
    public Multiattack multiattack { get; set; } = new Multiattack();
    public Attack[] attacks { get; set; } = [];
    public Action[] actions { get; set; } = [];
    public Abilitie[] abilities { get; set; } = [];
    public Spellcasting[] spellcastings { get; set; } = [];
    public Action[] reactions { get; set; } = [];
    public LegendaryAction[] legendaryActions { get; set; } = [];
    public string[] relatedForms { get; set; } = [];
    public string description { get; set; } = "";
}

class baseValues
{
    public Dice hitDice { get; set; } = new Dice();
    public int hitPoints { get; set; } = 0;
    public Dice hitPointsRoll { get; set; } = new Dice();
    public int armorClass { get; set; } = 0;
    public speed speed { get; set; } = new speed();
    public carac carac { get; set; } = new carac();
}

/// <summary>Parses one enemy JSON file into an <see cref="Enemy"/> instance.</summary>
static class EnemyReader
{
    public static Enemy Load(string filePath)
    {
        Enemy enemy = new();
        using JsonDocument document = JsonDocument.Parse(File.ReadAllText(filePath));
        JsonElement root = document.RootElement;

        enemy.id = ReadString(root, "id", "$");
        enemy.name = ReadString(root, "name", "$");
        enemy.source = ReadString(root, "source", "$");
        enemy.type = ReadString(root, "type", "$");
        enemy.subtype = ReadString(root, "subtype", "$");
        enemy.size = ReadString(root, "size", "$");
        enemy.alignment = ReadString(root, "alignment", "$");
        enemy.challengeRating = GetProperty(root, "challengeRating", "$").GetDouble();
        enemy.experiencePoints = GetProperty(root, "experiencePoints", "$").ToString();
        enemy.proficiencyBonus = GetProperty(root, "proficiencyBonus", "$").ToString();
        enemy.description = ReadString(root, "description", "$");

        JsonElement baseJson = GetProperty(root, "baseValues", "$");
        JsonElement speedJson = GetProperty(baseJson, "speed", "$.baseValues");
        enemy.BaseValues = new baseValues
        {
            hitDice = ParseDice(ReadString(baseJson, "hitDice", "$.baseValues")),
            hitPoints = GetProperty(baseJson, "hitPoints", "$.baseValues").GetInt32(),
            hitPointsRoll = ParseDice(ReadString(baseJson, "hitPointsRoll", "$.baseValues")),
            armorClass = GetProperty(baseJson, "armorClass", "$.baseValues").GetInt32(),
            speed = new speed
            {
                walk = ReadInt32(speedJson, "walk", "$.baseValues.speed"),
                fly = ReadInt32(speedJson, "fly", "$.baseValues.speed"),
                swim = ReadInt32(speedJson, "swim", "$.baseValues.speed"),
                climb = ReadInt32(speedJson, "climb", "$.baseValues.speed"),
                burrow = ReadInt32(speedJson, "burrow", "$.baseValues.speed"),
                hover = GetProperty(speedJson, "hover", "$.baseValues.speed").GetBoolean()
            },
            carac = new carac
            {
                strength = ReadInt32(baseJson, "strength", "$.baseValues"),
                dexterity = ReadInt32(baseJson, "dexterity", "$.baseValues"),
                constitution = ReadInt32(baseJson, "constitution", "$.baseValues"),
                intelligence = ReadInt32(baseJson, "intelligence", "$.baseValues"),
                wisdom = ReadInt32(baseJson, "wisdom", "$.baseValues"),
                charisma = ReadInt32(baseJson, "charisma", "$.baseValues")
            }
        };

        // La moyenne JSON est remplacée par le lancer effectif des PV.
        enemy.BaseValues.hitPoints = RollHitPoints(enemy.BaseValues.hitPointsRoll);

        enemy.armorClassDetails = ReadArray(root, "armorClassDetails", "$")
            .Select((item, index) => new armorClassDetails
            {
                type = ReadString(item, "type", $"$.armorClassDetails[{index}]"),
                value = ReadInt32(item, "value", $"$.armorClassDetails[{index}]"),
                source = ReadString(item, "source", $"$.armorClassDetails[{index}]")
            })
            .ToArray();

        enemy.savingThrows.SavingThrows = ReadObjectProperties(root, "savingThrows", "$");
        enemy.skills.skills = ReadObjectProperties(root, "skills", "$");
        enemy.damageVulnerabilities.damageVulnerabilities = ReadStringArray(root, "damageVulnerabilities", "$");
        enemy.damageResistances.damageResistances = ReadStringArray(root, "damageResistances", "$");
        enemy.damageImmunities.damageImmunities = ReadStringArray(root, "damageImmunities", "$");
        enemy.conditionImmunities.conditionImmunities = ReadStringArray(root, "conditionImmunities", "$");

        JsonElement sensesJson = GetProperty(root, "senses", "$");
        enemy.senses = new Senses
        {
            darkvision = ReadInt32(sensesJson, "darkvision", "$.senses"),
            blindsight = ReadInt32(sensesJson, "blindsight", "$.senses"),
            truesight = ReadInt32(sensesJson, "truesight", "$.senses"),
            tremorsense = ReadInt32(sensesJson, "tremorsense", "$.senses"),
            passivePerception = ReadInt32(sensesJson, "passivePerception", "$.senses"),
            blindBeyondRadius = GetProperty(sensesJson, "blindBeyondRadius", "$.senses").GetBoolean(),
            notes = ReadString(sensesJson, "notes", "$.senses")
        };
        enemy.languages.languages = ReadStringArray(root, "languages", "$");

        JsonElement multiattackJson = GetProperty(root, "multiattack", "$");
        enemy.multiattack = new Multiattack
        {
            description = ReadString(multiattackJson, "description", "$.multiattack"),
            sequences = ReadArray(multiattackJson, "sequences", "$.multiattack")
                .Select((group, groupIndex) => ReadArray(group, $"$.multiattack.sequences[{groupIndex}]")
                    .Select((sequence, sequenceIndex) => new Sequence
                    {
                        name = ReadString(sequence, "name", $"$.multiattack.sequences[{groupIndex}][{sequenceIndex}]"),
                        count = ReadInt32(sequence, "count", $"$.multiattack.sequences[{groupIndex}][{sequenceIndex}]"),
                        countExpression = ReadString(sequence, "countExpression", $"$.multiattack.sequences[{groupIndex}][{sequenceIndex}]"),
                        type = ReadString(sequence, "type", $"$.multiattack.sequences[{groupIndex}][{sequenceIndex}]")
                    })
                    .ToList())
                .ToList()
        };

        enemy.attacks = ReadArray(root, "attacks", "$")
            .Select((item, index) => ReadAttack(item, $"$.attacks[{index}]"))
            .ToArray();
        enemy.actions = ReadArray(root, "actions", "$")
            .Select((item, index) => ReadAction(item, $"$.actions[{index}]"))
            .ToArray();
        enemy.abilities = ReadArray(root, "abilities", "$")
            .Select((item, index) => ReadAbility(item, $"$.abilities[{index}]"))
            .ToArray();
        enemy.reactions = ReadArray(root, "reactions", "$")
            .Select((item, index) => ReadAction(item, $"$.reactions[{index}]", hasVariants: false))
            .ToArray();
        enemy.legendaryActions = ReadArray(root, "legendaryActions", "$")
            .Select((item, index) => ReadLegendaryAction(item, $"$.legendaryActions[{index}]"))
            .ToArray();
        enemy.relatedForms = ReadStringArray(root, "relatedForms", "$");
        enemy.spellcastings = enemy.abilities
            .Select(ability => ability.spellcasting)
            .Where(spellcasting => spellcasting.spells.Length > 0)
            .ToArray();

        return enemy;
    }

    private static int RollHitPoints(Dice hitPointsRoll)
    {
        int numberOfDice = int.Parse(hitPointsRoll.NumOfDice);
        int dieValue = int.Parse(hitPointsRoll.DiceValue);
        int hitPoints = int.Parse(hitPointsRoll.Mod);

        for (int i = 0; i < numberOfDice; i++)
        {
            hitPoints += Random.Shared.Next(1, dieValue + 1);
        }

        return hitPoints;
    }

    private static Attack ReadAttack(JsonElement json, string path) => new()
    {
        name = ReadString(json, "name", path),
        description = ReadString(json, "description", path),
        attackType = ReadString(json, "attackType", path),
        attackKind = ReadString(json, "attackKind", path),
        attackBonus = ReadInt32(json, "attackBonus", path),
        reach = ReadInt32(json, "reach", path),
        rangeNormal = ReadInt32(json, "rangeNormal", path),
        rangeLong = GetProperty(json, "rangeLong", path).GetInt64(),
        damage = ReadDamageArray(json, "damage", path),
        damageOptions = ReadDamageArray(json, "damageOptions", path),
        savingThrow = ReadSavingThrow(GetProperty(json, "savingThrow", path), $"{path}.savingThrow"),
        usage = ReadUsage(GetProperty(json, "usage", path), $"{path}.usage"),
        variants = ReadArray(json, "variants", path)
            .Select((item, index) => ReadAttackVariant(item, $"{path}.variants[{index}]"))
            .ToArray()
    };

    private static Action ReadAction(JsonElement json, string path, bool hasVariants = true) => new()
    {
        name = ReadString(json, "name", path),
        description = ReadString(json, "description", path),
        usage = ReadUsage(GetProperty(json, "usage", path), $"{path}.usage"),
        savingThrow = ReadSavingThrow(GetProperty(json, "savingThrow", path), $"{path}.savingThrow"),
        damage = ReadDamageArray(json, "damage", path),
        damageOptions = ReadDamageArray(json, "damageOptions", path),
        variants = hasVariants
            ? ReadArray(json, "variants", path)
                .Select((item, index) => ReadActionVariant(item, $"{path}.variants[{index}]"))
                .ToArray()
            : []
    };

    private static Abilitie ReadAbility(JsonElement json, string path) => new()
    {
        name = ReadString(json, "name", path),
        description = ReadString(json, "description", path),
        usage = ReadUsage(GetProperty(json, "usage", path), $"{path}.usage"),
        savingThrow = ReadSavingThrow(GetProperty(json, "savingThrow", path), $"{path}.savingThrow"),
        damage = ReadDamageArray(json, "damage", path),
        damageOptions = ReadDamageArray(json, "damageOptions", path),
        spellcasting = ReadSpellcasting(GetProperty(json, "spellcasting", path), $"{path}.spellcasting")
    };

    private static LegendaryAction ReadLegendaryAction(JsonElement json, string path) => new()
    {
        name = ReadString(json, "name", path),
        description = ReadString(json, "description", path),
        cost = ReadInt32(json, "cost", path),
        attackBonus = ReadInt32(json, "attackBonus", path),
        savingThrow = ReadSavingThrow(GetProperty(json, "savingThrow", path), $"{path}.savingThrow"),
        damage = ReadDamageArray(json, "damage", path),
        damageOptions = ReadDamageArray(json, "damageOptions", path)
    };

    private static AttackVariant ReadAttackVariant(JsonElement json, string path) => new()
    {
        name = ReadString(json, "name", path),
        damage = ReadDamageArray(json, "damage", path),
        damageOptions = ReadDamageArray(json, "damageOptions", path),
        savingThrow = ReadSavingThrow(GetProperty(json, "savingThrow", path), $"{path}.savingThrow")
    };

    private static ActionVariant ReadActionVariant(JsonElement json, string path) => new()
    {
        name = ReadString(json, "name", path),
        damage = ReadDamageArray(json, "damage", path),
        damageOptions = ReadDamageArray(json, "damageOptions", path),
        savingThrow = ReadSavingThrow(GetProperty(json, "savingThrow", path), $"{path}.savingThrow")
    };

    private static Damage[] ReadDamageArray(JsonElement json, string name, string path) =>
        ReadArray(json, name, path)
            .Select((item, index) => new Damage
            {
                dice = ParseDice(ReadString(item, "dice", $"{path}.{name}[{index}]")),
                type = ReadString(item, "type", $"{path}.{name}[{index}]"),
                notes = ReadString(item, "notes", $"{path}.{name}[{index}]"),
                savingThrow = ReadSavingThrow(
                    GetProperty(item, "savingThrow", $"{path}.{name}[{index}]"),
                    $"{path}.{name}[{index}].savingThrow")
            })
            .ToArray();

    private static SavingThrow ReadSavingThrow(JsonElement json, string path) => new()
    {
        ability = TryGetProperty(json, "ability", out JsonElement ability) ? ability.GetString() ?? "" : "",
        dc = TryGetProperty(json, "dc", out JsonElement dc) ? dc.GetInt32() : 0,
        onSuccess = TryGetProperty(json, "onSuccess", out JsonElement onSuccess) ? onSuccess.GetString() ?? "" : ""
    };

    private static Usage ReadUsage(JsonElement json, string path)
    {
        if (json.ValueKind != JsonValueKind.Object)
        {
            throw new InvalidDataException($"{path} must be a JSON object.");
        }

        return new Usage
        {
            type = TryGetProperty(json, "type", out JsonElement type) ? type.GetString() ?? "" : "",
            times = TryGetProperty(json, "times", out JsonElement times) ? times.GetInt32() : 0,
            dice = TryGetProperty(json, "dice", out JsonElement dice) ? ParseDice(dice.GetString() ?? "") : new Dice(),
            minValue = TryGetProperty(json, "minValue", out JsonElement minValue) ? minValue.GetInt32() : 0,
            restTypes = TryGetProperty(json, "restTypes", out JsonElement restTypes)
                ? ReadStringArray(restTypes, $"{path}.restTypes")
                : []
        };
    }

    private static Spellcasting ReadSpellcasting(JsonElement json, string path)
    {
        if (json.ValueKind != JsonValueKind.Object)
        {
            throw new InvalidDataException($"{path} must be a JSON object.");
        }

        if (!json.EnumerateObject().Any())
        {
            return new Spellcasting();
        }

        JsonElement slotsJson = GetProperty(json, "slots", path);
        if (slotsJson.ValueKind != JsonValueKind.Object)
        {
            throw new InvalidDataException($"{path}.slots must be a JSON object.");
        }

        return new Spellcasting
        {
            level = ReadInt32(json, "level", path),
            ability = ReadString(json, "ability", path),
            saveDc = ReadInt32(json, "saveDc", path),
            attackBonus = ReadInt32(json, "attackBonus", path),
            spellList = ReadString(json, "spellList", path),
            slots = slotsJson.EnumerateObject().ToDictionary(property => property.Name, property => property.Value.GetInt32()),
            componentsRequired = ReadStringArray(json, "componentsRequired", path),
            spells = ReadArray(json, "spells", path)
                .Select((spell, index) => new Spell
                {
                    name = ReadString(spell, "name", $"{path}.spells[{index}]"),
                    level = ReadInt32(spell, "level", $"{path}.spells[{index}]"),
                    usage = ReadUsage(
                        GetProperty(spell, "usage", $"{path}.spells[{index}]"),
                        $"{path}.spells[{index}].usage"),
                    notes = ReadString(spell, "notes", $"{path}.spells[{index}]")
                })
                .ToArray()
        };
    }

    private static JsonElement GetProperty(JsonElement json, string name, string path)
    {
        if (json.ValueKind != JsonValueKind.Object || !json.TryGetProperty(name, out JsonElement value))
        {
            throw new InvalidDataException($"{path}.{name} is missing or is not inside a JSON object.");
        }

        return value;
    }

    private static bool TryGetProperty(JsonElement json, string name, out JsonElement value)
    {
        if (json.ValueKind == JsonValueKind.Object)
        {
            return json.TryGetProperty(name, out value);
        }

        value = default;
        return false;
    }

    private static string ReadString(JsonElement json, string name, string path) =>
        GetProperty(json, name, path).GetString() ?? "";

    private static int ReadInt32(JsonElement json, string name, string path) =>
        GetProperty(json, name, path).GetInt32();

    private static string[] ReadStringArray(JsonElement json, string name, string path) =>
        ReadStringArray(GetProperty(json, name, path), $"{path}.{name}");

    private static string[] ReadStringArray(JsonElement json, string path)
    {
        if (json.ValueKind != JsonValueKind.Array)
        {
            throw new InvalidDataException($"{path} must be a JSON array.");
        }

        return json.EnumerateArray().Select(value => value.GetString() ?? "").ToArray();
    }

    private static JsonElement[] ReadArray(JsonElement json, string name, string path) =>
        ReadArray(GetProperty(json, name, path), $"{path}.{name}");

    private static JsonElement[] ReadArray(JsonElement json, string path)
    {
        if (json.ValueKind != JsonValueKind.Array)
        {
            throw new InvalidDataException($"{path} must be a JSON array.");
        }

        return json.EnumerateArray().ToArray();
    }

    private static string[] ReadObjectProperties(JsonElement json, string name, string path)
    {
        JsonElement value = GetProperty(json, name, path);
        if (value.ValueKind != JsonValueKind.Object)
        {
            throw new InvalidDataException($"{path}.{name} must be a JSON object.");
        }

        return value.EnumerateObject()
            .Select(property => $"{property.Name}: {property.Value}")
            .ToArray();
    }

    private static Dice ParseDice(string expression)
    {
        if (string.IsNullOrWhiteSpace(expression))
        {
            return new Dice();
        }

        if (int.TryParse(expression, out int flatValue))
        {
            return new Dice { Mod = flatValue.ToString() };
        }

        string[] diceAndModifier = expression.Split(new[] { '+', '-' }, 2);
        string[] diceParts = diceAndModifier[0].Split('d', 2);
        if (diceParts.Length != 2 ||
            !int.TryParse(diceParts[0], out int numberOfDice) ||
            !int.TryParse(diceParts[1], out int diceValue))
        {
            throw new FormatException($"Invalid dice expression: '{expression}'.");
        }

        string modifier = diceAndModifier.Length == 1
            ? "0"
            : expression[diceAndModifier[0].Length..];

        return new Dice
        {
            NumOfDice = numberOfDice.ToString(),
            DiceValue = diceValue.ToString(),
            Mod = modifier
        };
    }
}
