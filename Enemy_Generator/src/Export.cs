using System.Globalization;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Enemy_Generator;

static class EnemyExporter
{
    public static string Export(string filePath)
    {
        return Path.GetExtension(filePath).ToLowerInvariant() switch
        {
            ".txt" => ConsoleTextExporter.Export(filePath),
            ".json" => JsonEnemyExporter.Export(filePath),
            ".pdf" => PdfEnemyExporter.Export(filePath),
            _ => throw new NotSupportedException(
                $"Export file extension '{Path.GetExtension(filePath)}' is not supported. Use .txt, .json, or .pdf.")
        };
    }

    public static string Export()
    {
        string filePath = Options.export_location;
        if (filePath == Path.Combine("exports", "Enemy.txt"))
        {
            filePath = Path.Combine("exports", $"{Output_Enemy.name}.txt");
        }

        return Export(filePath);
    }

    internal static string WriteFile(string filePath, string content)
    {
        string fullPath = Path.GetFullPath(filePath);
        string? directory = Path.GetDirectoryName(fullPath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        File.WriteAllText(fullPath, content);
        return fullPath;
    }
}

static class ConsoleTextExporter
{
    private const int Width = 78;
    private static readonly Regex DiceExpressionPattern = new(
        @"\b\d+d\d+\s*[+-]\s*\d+\b",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex DistancePattern = new(
        @"(?<value>\d+(?:,\d{3})*(?:\.\d+)?)\s*(?<unit>feet|foot|ft\.?|miles?|mile|inches?|inch|yards?|yard)(?![A-Za-z])",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public static void Display(int index = 1, int total = 1)
    {
        if (total > 1)
        {
            string separator = new('=', Width);
            Console.WriteLine();
            Console.WriteLine(separator);
            Console.WriteLine($"ENNEMI {index} SUR {total}");
            Console.WriteLine(separator);
        }

        Console.WriteLine(Render());
    }

    public static string Export(string filePath)
    {
        return EnemyExporter.WriteFile(filePath, Render());
    }

    internal static string Render()
    {
        List<string> lines = [];
        string border = new('=', Width);
        string divider = new('-', Width);
        lines.Add(border);
        lines.Add(CenterText(Output_Enemy.name.ToUpperInvariant()));
        lines.Add(CenterText($"{Output_Enemy.size} {Output_Enemy.type}{FormatOptional(Output_Enemy.subtype)} | {Output_Enemy.alignment}"));
        lines.Add(border);
        lines.Add($"Classe d'armure {Output_Enemy.base_Values.armorClass}{FormatArmorClassDetails(Output_Enemy.armorClassDetails)}");
        lines.Add($"Points de vie {Output_Enemy.base_Values.hitPoints} ({FormatDice(Output_Enemy.base_Values.hitDice)})");
        lines.Add($"Vitesse {FormatSpeed(Output_Enemy.base_Values.speed)}");
        lines.Add(divider);
        lines.AddRange(FormatAbilityScores());
        lines.Add(divider);
        lines.Add($"Facteur de puissance {Output_Enemy.challengeRating.ToString(CultureInfo.InvariantCulture)}  |  {Output_Enemy.experiencePoints} XP  |  Bonus de maîtrise +{Output_Enemy.proficiencyBonus}");

        AddSection(lines, "Jets de sauvegarde", Output_Enemy.savingThrows.SavingThrows);
        AddSection(lines, "Compétences", Output_Enemy.skills.skills);
        AddSection(lines, "Vulnérabilités aux dégâts", Output_Enemy.damageVulnerabilities.damageVulnerabilities);
        AddSection(lines, "Résistances aux dégâts", Output_Enemy.damageResistances.damageResistances);
        AddSection(lines, "Immunités aux dégâts", Output_Enemy.damageImmunities.damageImmunities);
        AddSection(lines, "Immunités aux états", Output_Enemy.conditionImmunities.conditionImmunities);

        string senses = FormatSenses();
        if (senses.Length > 0)
        {
            AddLabeledLine(lines, "Sens", senses);
        }

        if (Output_Enemy.languages.languages.Length > 0)
        {
            AddLabeledLine(lines, "Langues", string.Join(", ", Output_Enemy.languages.languages));
        }

        AddLabeledLine(lines, "Source", $"{Output_Enemy.source} | ID {Output_Enemy.id}");
        AddDescription(lines, "Description", Output_Enemy.description);
        AddDescription(lines, "Attaques multiples", Output_Enemy.multiattack.description);
        AddActions(lines, "Attaques", Output_Enemy.attacks);
        AddActions(lines, "Actions", Output_Enemy.actions);
        AddActions(lines, "Capacités", Output_Enemy.abilities);
        AddActions(lines, "Réactions", Output_Enemy.reactions);
        AddActions(lines, "Actions légendaires", Output_Enemy.legendaryActions);

        if (Output_Enemy.spellcastings.Length > 0)
        {
            lines.Add("");
            AddSectionHeading(lines, "Sorts");
            foreach (Spellcasting spellcasting in Output_Enemy.spellcastings)
            {
                string statistics = $"Incantation basée sur {spellcasting.ability}";
                if (spellcasting.saveDc > 0)
                {
                    statistics += $", DD de sauvegarde {spellcasting.saveDc}";
                }
                if (spellcasting.attackBonus != 0)
                {
                    statistics += $", {spellcasting.attackBonus:+#;-#} au toucher";
                }
                lines.Add($"  {statistics}");

                foreach (KeyValuePair<string, int> slot in spellcasting.slots)
                {
                    lines.Add($"    Niveau {slot.Key} : {slot.Value} emplacement(s) de sort");
                }

                foreach (IGrouping<int, Spell> spellGroup in spellcasting.spells.GroupBy(spell => spell.level).OrderBy(group => group.Key))
                {
                    string levelName = spellGroup.Key == 0 ? "Tours de magie" : $"Niveau {spellGroup.Key}";
                    lines.Add($"    {levelName}: {string.Join(", ", spellGroup.Select(spell => spell.name))}");
                }
            }
        }

        if (Output_Enemy.relatedForms.Length > 0)
        {
            AddLabeledLine(lines, "Formes associées", string.Join(", ", Output_Enemy.relatedForms));
        }

        IEnumerable<string> formattedLines = Options.UseImperialUnits
            ? lines
            : lines.Select(ConvertToMetric);
        return string.Join(Environment.NewLine, formattedLines.SelectMany(WrapConsoleLine));
    }

    private static string ConvertToMetric(string line)
    {
        return DistancePattern.Replace(line, match =>
        {
            double value = double.Parse(
                match.Groups["value"].Value.Replace(",", ""),
                CultureInfo.InvariantCulture);
            string unit = match.Groups["unit"].Value.ToLowerInvariant();

            (double factor, string metricUnit) = unit switch
            {
                "ft" or "ft." or "foot" or "feet" => (0.3048, "m"),
                "inch" or "inches" => (2.54, "cm"),
                "yd" or "yard" or "yards" => (0.9144, "m"),
                "mile" or "miles" => (1.609344, "km"),
                _ => throw new InvalidOperationException($"Unsupported distance unit '{unit}'.")
            };

            double converted = value * factor;
            string formattedValue = converted.ToString("0.#", CultureInfo.InvariantCulture);
            return $"{formattedValue} {metricUnit}";
        });
    }

    private static void AddActions<T>(List<string> lines, string title, IEnumerable<T> actions)
    {
        T[] items = actions.ToArray();
        if (items.Length == 0)
        {
            return;
        }

        AddSectionHeading(lines, title);
        foreach (T item in items)
        {
            string name = GetStringProperty(item, "name");
            string description = GetStringProperty(item, "description");
            lines.Add($"  {name}");
            if (!string.IsNullOrWhiteSpace(description))
            {
                if (item is Attack)
                {
                    AddAttackDescription(lines, description);
                }
                else
                {
                    AddIndentedParagraph(lines, description);
                }
            }

            foreach (string detail in FormatActionDetails(item))
            {
                lines.Add($"    {detail}");
            }
            lines.Add("");
        }
    }

    private static void AddAttackDescription(List<string> lines, string description)
    {
        string normalized = description.Replace("\r\n", "\n").Trim();
        int hitIndex = normalized.IndexOf("Hit:", StringComparison.OrdinalIgnoreCase);
        if (hitIndex < 0)
        {
            AddIndentedParagraph(lines, normalized);
            return;
        }

        string attackLine = normalized[..hitIndex].TrimEnd();
        string hitDescription = normalized[hitIndex..].Trim();
        if (attackLine.Length > 0)
        {
            AddIndentedParagraph(lines, attackLine);
        }

        foreach (string sentence in Regex.Split(hitDescription, @"(?<=\.)\s+(?=[A-Z])"))
        {
            AddIndentedParagraph(lines, sentence);
        }
    }

    private static void AddDescription(List<string> lines, string title, string description)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            return;
        }

        AddSectionHeading(lines, title);
        AddIndentedParagraph(lines, description);
    }

    private static void AddIndentedParagraph(List<string> lines, string text)
    {
        foreach (string paragraphLine in text.Replace("\r\n", "\n").Split('\n'))
        {
            lines.Add(string.IsNullOrWhiteSpace(paragraphLine)
                ? ""
                : $"    {paragraphLine.Trim()}");
        }
    }

    private static void AddSection(List<string> lines, string title, IEnumerable<string> values)
    {
        string[] items = values.ToArray();
        if (items.Length > 0)
        {
            AddLabeledLine(lines, title, string.Join(", ", items));
        }
    }

    private static void AddSectionHeading(List<string> lines, string title)
    {
        lines.Add("");
        string heading = title.ToUpperInvariant();
        lines.Add($"{heading} {new string('-', Math.Max(1, Width - heading.Length - 1))}");
    }

    private static string CenterText(string text) =>
        text.Length >= Width ? text : text.PadLeft((Width + text.Length) / 2).PadRight(Width);

    private static void AddLabeledLine(List<string> lines, string label, string value)
    {
        lines.Add($"{label} {value}");
    }

    private static string[] FormatAbilityScores()
    {
        carac scores = Output_Enemy.base_Values.carac;
        return
        [
            $"FOR {scores.strength} ({Modifier(scores.strength):+0;-0;0}) | " +
            $"DEX {scores.dexterity} ({Modifier(scores.dexterity):+0;-0;0}) | " +
            $"CON {scores.constitution} ({Modifier(scores.constitution):+0;-0;0})",
            $"INT {scores.intelligence} ({Modifier(scores.intelligence):+0;-0;0}) | " +
            $"SAG {scores.wisdom} ({Modifier(scores.wisdom):+0;-0;0}) | " +
            $"CHA {scores.charisma} ({Modifier(scores.charisma):+0;-0;0})"
        ];
    }

    private static int Modifier(int score) => (score - 10) / 2;

    private static string FormatDice(Dice dice)
    {
        string modifier = dice.Mod switch
        {
            "" or "0" => "",
            _ when dice.Mod.StartsWith('+') || dice.Mod.StartsWith('-') => dice.Mod,
            _ => $"+{dice.Mod}"
        };
        return $"{dice.NumOfDice}d{dice.DiceValue}{modifier}";
    }

    private static string FormatSpeed(speed value)
    {
        List<string> speeds = [];
        AddSpeed(speeds, "marche", value.walk);
        AddSpeed(speeds, "vol", value.fly);
        AddSpeed(speeds, "nage", value.swim);
        AddSpeed(speeds, "escalade", value.climb);
        AddSpeed(speeds, "fouissement", value.burrow);

        if (value.hover)
        {
            speeds.Add("vol stationnaire");
        }

        return speeds.Count == 0 ? "0 ft." : string.Join(", ", speeds);
    }

    private static void AddSpeed(List<string> speeds, string mode, int value)
    {
        if (value > 0)
        {
            speeds.Add($"{mode} {value} ft.");
        }
    }

    private static string FormatSenses()
    {
        List<string> values = [];
        AddSense(values, "vision dans le noir", Output_Enemy.senses.darkvision);
        AddSense(values, "perception aveugle", Output_Enemy.senses.blindsight);
        AddSense(values, "vision véritable", Output_Enemy.senses.truesight);
        AddSense(values, "perception des vibrations", Output_Enemy.senses.tremorsense);
        if (Output_Enemy.senses.passivePerception > 0)
        {
            values.Add($"Perception passive {Output_Enemy.senses.passivePerception}");
        }
        if (!string.IsNullOrWhiteSpace(Output_Enemy.senses.notes))
        {
            values.Add(Output_Enemy.senses.notes);
        }

        return string.Join(", ", values);
    }

    private static void AddSense(List<string> values, string name, int distance)
    {
        if (distance > 0)
        {
            values.Add($"{name} {distance} ft.");
        }
    }

    private static List<string> FormatActionDetails<T>(T value)
    {
        if (value is null)
        {
            return [];
        }

        List<string> details = [];
        Type type = value.GetType();

        if (type.GetProperty("attackBonus")?.GetValue(value) is int bonus && bonus != 0)
        {
            details.Add($"{bonus:+#;-#} au toucher");
        }
        if (type.GetProperty("reach")?.GetValue(value) is int reach && reach > 0)
        {
            details.Add($"allonge {reach} ft.");
        }
        if (type.GetProperty("rangeNormal")?.GetValue(value) is int normalRange && normalRange > 0)
        {
            string longRange = type.GetProperty("rangeLong")?.GetValue(value) is long maxRange && maxRange > normalRange
                ? $"/{maxRange}"
                : "";
            details.Add($"portée {normalRange}{longRange} ft.");
        }

        if (type.GetProperty("damage")?.GetValue(value) is IEnumerable<Damage> damage)
        {
            details.AddRange(damage.Select(FormatDamage));
        }
        if (type.GetProperty("damageOptions")?.GetValue(value) is IEnumerable<Damage> damageOptions)
        {
            details.AddRange(damageOptions.Select(FormatDamage));
        }

        if (type.GetProperty("variants")?.GetValue(value) is IEnumerable<AttackVariant> variants)
        {
            foreach (AttackVariant variant in variants)
            {
                string variantDetails = string.Join(", ", variant.damage.Select(FormatDamage));
                details.Add(string.IsNullOrWhiteSpace(variantDetails)
                    ? $"Variante : {variant.name}"
                    : $"{variant.name} : {variantDetails}");
            }
        }

        return details.Where(detail => !string.IsNullOrWhiteSpace(detail)).ToList();
    }

    private static string FormatDamage(Damage damage)
    {
        string value = FormatDice(damage.dice);
        if (!string.IsNullOrWhiteSpace(damage.type))
        {
            value += $" dégâts {damage.type}";
        }
        if (!string.IsNullOrWhiteSpace(damage.notes))
        {
            value += $" ({damage.notes})";
        }
        return value;
    }

    private static string FormatArmorClassDetails(IEnumerable<armorClassDetails> details)
    {
        armorClassDetails[] entries = details.ToArray();
        return entries.Length == 0
            ? ""
            : $" ({string.Join(", ", entries.Select(entry => string.IsNullOrWhiteSpace(entry.source) ? entry.type : $"{entry.type} {entry.source}"))})";
    }

    private static IEnumerable<string> WrapConsoleLine(string line)
    {
        string[] paragraphs = line.Replace("\r\n", "\n").Split('\n');
        if (paragraphs.Length > 1)
        {
            return paragraphs.SelectMany(WrapConsoleLine);
        }

        if (line.Length <= Width)
        {
            return [line];
        }

        List<string> wrapped = [];
        int indentation = line.Length - line.TrimStart().Length;
        string continuationIndent = new(' ', indentation);
        while (line.Length > Width)
        {
            int split = FindSafeWrapPoint(line, Width);
            if (split <= 0)
            {
                split = Width;
            }
            wrapped.Add(line[..split]);
            line = continuationIndent + line[split..].TrimStart();
        }
        wrapped.Add(line);
        return wrapped;
    }

    private static int FindSafeWrapPoint(string line, int maxWidth)
    {
        int split = line.LastIndexOf(' ', maxWidth);
        while (split > 0)
        {
            bool insideDiceExpression = DiceExpressionPattern.Matches(line)
                .Cast<Match>()
                .Any(match => split >= match.Index && split < match.Index + match.Length);
            if (!insideDiceExpression)
            {
                return split;
            }

            split = line.LastIndexOf(' ', split - 1);
        }

        return split;
    }

    private static string GetStringProperty<T>(T value, string name)
    {
        return value?.GetType().GetProperty(name)?.GetValue(value)?.ToString() ?? "";
    }

    private static string FormatOptional(string value) =>
        string.IsNullOrWhiteSpace(value) ? "" : $" ({value})";
}

static class JsonEnemyExporter
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true
    };

    public static string Export(string filePath)
    {
        Dictionary<string, object?> data = typeof(Output_Enemy)
            .GetProperties(BindingFlags.Public | BindingFlags.Static)
            .ToDictionary(property => property.Name, property => property.GetValue(null));

        string json = JsonSerializer.Serialize(data, Options);
        return EnemyExporter.WriteFile(filePath, json);
    }
}

static class PdfEnemyExporter
{
    private const int PageWidth = 595;
    private const int PageHeight = 842;
    private const float PageTop = 782;
    private const float PageBottom = 54;
    private const float TextWidth = 500;
    private static readonly HashSet<string> SectionHeadings =
    [
        "DESCRIPTION",
        "ATTAQUES MULTIPLES",
        "ATTAQUES",
        "ACTIONS",
        "CAPACITÉS",
        "RÉACTIONS",
        "ACTIONS LÉGENDAIRES",
        "SORTS"
    ];

    public static string Export(string filePath)
    {
        string pdf = CreatePdf(ConsoleTextExporter.Render());
        return EnemyExporter.WriteFile(filePath, pdf);
    }

    private static string CreatePdf(string text)
    {
        string[] lines = text
            .Split(Environment.NewLine)
            .SelectMany(WrapLine)
            .ToArray();
        List<string[]> pages = Paginate(lines);

        List<string> objects = [];
        objects.Add("<< /Type /Catalog /Pages 2 0 R >>");
        objects.Add("");
        objects.Add("<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>");
        objects.Add("<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica-Bold >>");
        objects.Add("<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica-Oblique >>");

        List<int> pageReferences = [];
        for (int pageIndex = 0; pageIndex < pages.Count; pageIndex++)
        {
            int pageObjectId = objects.Count + 1;
            int contentObjectId = pageObjectId + 1;
            pageReferences.Add(pageObjectId);
            objects.Add(
                $"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 {PageWidth} {PageHeight}] " +
                $"/Resources << /Font << /F1 3 0 R /F2 4 0 R /F3 5 0 R >> >> /Contents {contentObjectId} 0 R >>");
            string content = CreatePageContent(pages[pageIndex], pageIndex + 1, pages.Count);
            objects.Add($"<< /Length {Encoding.ASCII.GetByteCount(content)} >>\nstream\n{content}endstream");
        }

        objects[1] = $"<< /Type /Pages /Kids [{string.Join(" ", pageReferences.Select(id => $"{id} 0 R"))}] /Count {pages.Count} >>";

        StringBuilder output = new("%PDF-1.4\n");
        List<int> offsets = [0];
        foreach (string pdfObject in objects)
        {
            offsets.Add(Encoding.ASCII.GetByteCount(output.ToString()));
            output.Append(offsets.Count - 1).Append(" 0 obj\n").Append(pdfObject).Append("\nendobj\n");
        }

        int xrefOffset = Encoding.ASCII.GetByteCount(output.ToString());
        output.Append("xref\n0 ").Append(objects.Count + 1).Append("\n");
        output.Append("0000000000 65535 f \n");
        foreach (int offset in offsets.Skip(1))
        {
            output.Append(offset.ToString("D10", CultureInfo.InvariantCulture)).Append(" 00000 n \n");
        }
        output.Append("trailer\n<< /Size ").Append(objects.Count + 1).Append(" /Root 1 0 R >>\n");
        output.Append("startxref\n").Append(xrefOffset).Append("\n%%EOF");
        return output.ToString();
    }

    private static List<string[]> Paginate(string[] lines)
    {
        List<string[]> pages = [];
        List<string> page = [];
        float remainingHeight = PageTop - PageBottom;

        foreach (string line in lines)
        {
            float lineHeight = GetLineHeight(line);
            if (page.Count > 0 && lineHeight > remainingHeight)
            {
                pages.Add(page.ToArray());
                page.Clear();
                remainingHeight = PageTop - PageBottom;
            }

            page.Add(line);
            remainingHeight -= lineHeight;
        }

        if (page.Count > 0)
        {
            pages.Add(page.ToArray());
        }

        return pages;
    }

    private static float GetLineHeight(string line)
    {
        if (line.Length == 0)
        {
            return 8;
        }
        if (IsTitle(line))
        {
            return 32;
        }
        if (IsSubtitle(line))
        {
            return 20;
        }
        if (IsRule(line))
        {
            return 9;
        }
        if (IsSectionHeading(line))
        {
            return 22;
        }

        return 14;
    }

    private static string CreatePageContent(string[] lines, int pageNumber, int pageCount)
    {
        StringBuilder content = new();
        content.Append("0.36 0.13 0.15 rg\n");
        content.Append("40 808 515 4 re f\n");
        content.Append("BT /F1 8 Tf 0.38 0.13 0.15 rg 42 795 Td (")
            .Append(EscapePdfText(ToAscii(Output_Enemy.name))).Append("  |  ")
            .Append(EscapePdfText(ToAscii(Output_Enemy.type))).Append(") Tj ET\n");
        float y = PageTop;
        foreach (string line in lines)
        {
            float lineHeight = GetLineHeight(line);
            y -= lineHeight;

            if (IsRule(line))
            {
                bool majorRule = line[0] == '=';
                content.Append(majorRule ? "0.36 0.13 0.15 rg\n" : "0.72 0.67 0.64 rg\n");
                content.Append("42 ").Append(y.ToString(CultureInfo.InvariantCulture)).Append(' ')
                    .Append(TextWidth.ToString(CultureInfo.InvariantCulture)).Append(majorRule ? " 1.8 re f\n" : " 0.6 re f\n");
                y -= 3;
                continue;
            }

            if (line.Length == 0)
            {
                continue;
            }

            if (IsTitle(line))
            {
                DrawCenteredText(content, ToAscii(line), y, 23, "F2", "0.20 0.08 0.08 rg");
            }
            else if (IsSubtitle(line))
            {
                DrawCenteredText(content, ToAscii(line), y, 10, "F3", "0.32 0.28 0.27 rg");
            }
            else if (IsSectionHeading(line))
            {
                content.Append("0.96 0.92 0.89 rg 42 ").Append((y - 4).ToString(CultureInfo.InvariantCulture))
                    .Append(' ').Append(TextWidth.ToString(CultureInfo.InvariantCulture)).Append(" 17 re f\n");
                content.Append("BT /F2 10 Tf 0.36 0.13 0.15 rg 48 ")
                    .Append(y.ToString(CultureInfo.InvariantCulture)).Append(" Td (")
                    .Append(EscapePdfText(ToAscii(line))).Append(") Tj ET\n");
            }
            else if (IsAbilityScores(line))
            {
                content.Append("0.97 0.96 0.92 rg 42 ").Append((y - 5).ToString(CultureInfo.InvariantCulture))
                    .Append(' ').Append(TextWidth.ToString(CultureInfo.InvariantCulture)).Append(" 18 re f\n");
                DrawText(content, line, y, 9, "F2", "0.20 0.17 0.13 rg", 49);
            }
            else if (IsCoreStat(line))
            {
                DrawLabeledText(content, line, y);
            }
            else if (line.StartsWith("  ", StringComparison.Ordinal) &&
                     !line.StartsWith("    ", StringComparison.Ordinal))
            {
                DrawText(content, line.TrimStart(), y, 10, "F2", "0.16 0.14 0.13 rg", 49);
            }
            else
            {
                DrawText(content, line.TrimStart(), y, 9, "F1", "0.12 0.12 0.12 rg", 49);
            }
        }

        content.Append("BT /F1 8 Tf 0.3 0.3 0.3 rg 500 24 Td (")
            .Append(pageNumber).Append(" / ").Append(pageCount).Append(") Tj ET\n");
        return content.ToString();
    }

    private static void DrawLabeledText(StringBuilder content, string line, float y)
    {
        int separator = line.IndexOf(' ');
        string label = separator < 0 ? line : line[..separator];
        string value = separator < 0 ? "" : line[(separator + 1)..];
        DrawText(content, label, y, 9, "F2", "0.36 0.13 0.15 rg", 48);
        float valueX = 48 + label.Length * 5.2f + 5;
        DrawText(content, value, y, 9, "F1", "0.12 0.12 0.12 rg", valueX);
    }

    private static void DrawCenteredText(
        StringBuilder content,
        string text,
        float y,
        int fontSize,
        string font,
        string color)
    {
        float estimatedWidth = text.Length * fontSize * (fontSize > 15 ? 0.55f : 0.5f);
        float x = Math.Max(42, (PageWidth - estimatedWidth) / 2);
        DrawText(content, text, y, fontSize, font, color, x);
    }

    private static void DrawText(
        StringBuilder content,
        string text,
        float y,
        int fontSize,
        string font,
        string color,
        float x)
    {
        content.Append("BT /").Append(font).Append(' ').Append(fontSize).Append(" Tf ")
            .Append(color).Append(' ')
            .Append(x.ToString("0.##", CultureInfo.InvariantCulture)).Append(' ')
            .Append(y.ToString(CultureInfo.InvariantCulture)).Append(" Td (")
            .Append(EscapePdfText(ToAscii(text))).Append(") Tj ET\n");
    }

    private static bool IsTitle(string line) =>
        line == Output_Enemy.name.ToUpperInvariant();

    private static bool IsSubtitle(string line) =>
        line.StartsWith(Output_Enemy.size + " ", StringComparison.Ordinal);

    private static bool IsRule(string line) =>
        line.Length > 0 && line.All(character => character is '=' or '-');

    private static bool IsSectionHeading(string line) =>
        SectionHeadings.Contains(line);

    private static bool IsAbilityScores(string line) =>
        line.StartsWith("FOR ", StringComparison.Ordinal) ||
        line.StartsWith("INT ", StringComparison.Ordinal);

    private static bool IsCoreStat(string line) =>
        line.StartsWith("Classe d'armure ", StringComparison.Ordinal) ||
        line.StartsWith("Points de vie ", StringComparison.Ordinal) ||
        line.StartsWith("Vitesse ", StringComparison.Ordinal) ||
        line.StartsWith("Facteur de puissance ", StringComparison.Ordinal) ||
        line.StartsWith("Jets de sauvegarde ", StringComparison.Ordinal) ||
        line.StartsWith("Compétences ", StringComparison.Ordinal) ||
        line.StartsWith("Dégâts ", StringComparison.Ordinal) ||
        line.StartsWith("Immunités aux états ", StringComparison.Ordinal) ||
        line.StartsWith("Sens ", StringComparison.Ordinal) ||
        line.StartsWith("Langues ", StringComparison.Ordinal) ||
        line.StartsWith("Source ", StringComparison.Ordinal) ||
        line.StartsWith("Formes associées ", StringComparison.Ordinal);

    private static IEnumerable<string> WrapLine(string line)
    {
        const int maxLength = 95;
        if (line.Length <= maxLength)
        {
            return [line];
        }

        List<string> wrapped = [];
        while (line.Length > maxLength)
        {
            int split = line.LastIndexOf(' ', maxLength);
            if (split <= 0)
            {
                split = maxLength;
            }
            wrapped.Add(line[..split]);
            line = line[split..].TrimStart();
        }
        wrapped.Add(line);
        return wrapped;
    }

    private static string ToAscii(string value)
    {
        string normalized = value.Normalize(NormalizationForm.FormD);
        StringBuilder ascii = new(normalized.Length);
        foreach (char character in normalized)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character) == UnicodeCategory.NonSpacingMark)
            {
                continue;
            }

            ascii.Append(character is >= ' ' and <= '~' ? character : '?');
        }
        return ascii.ToString();
    }

    private static string EscapePdfText(string value)
    {
        return Regex.Replace(value, @"([\\()])", @"\$1");
    }
}
