using Microsoft.Xna.Framework;
using NPC_Generator;
using Toolkit.Core;
using Toolkit.Ui;

namespace Toolkit.Screens;

/// <summary>
/// NPC generator screen: roll a fully random NPC, or switch individual fields
/// to a fixed value. The pure logic lives in <see cref="NpcGenerator"/>; the
/// sheet can be exported/imported as JSON next to the app.
/// </summary>
public sealed class NpcScreen : IScreen
{
    private static readonly string NpcFile = Path.Combine(AppContext.BaseDirectory, "PJ.json");

    private sealed record Field(string Label, string Value, bool Random);

    private readonly Core.ScreenManager _manager;
    private readonly List<Field> _fields =
    [
        new Field("Nom", "", true),
        new Field("Race", "", true),
        new Field("Classe", "", true),
        new Field("Apparence", "", true),
        new Field("Personnalité", "", true),
        new Field("Motivation", "", true),
        new Field("Introduction", "", true),
    ];
    private Npc? _npc;

    public NpcScreen(Core.ScreenManager manager) => _manager = manager;

    public void Update(InputState input)
    {
        // Widget hit-testing happens in Draw (see Ui/Widgets.cs); nothing per-frame here.
    }

    public void Draw(UiCanvas canvas)
    {
        canvas.DrawTitle("Générateur de PNJ");

        // ---------------- Settings panel ----------------
        canvas.DrawFrame(new Rectangle(80, 90, 380, 540), "Réglages");
        canvas.DrawText("Aléatoire ou fixé par champ", 100, 118, 1, Theme.InkSoft);

        for (var i = 0; i < _fields.Count; i++)
        {
            var y = 140 + i * 58;
            if (canvas.Widgets.DrawCheckbox(_fields[i].Label, 100, y, _fields[i].Random, _fields[i].Random))
            {
                _fields[i] = _fields[i] with { Random = !_fields[i].Random };
            }
            if (!_fields[i].Random)
            {
                _fields[i] = _fields[i] with
                {
                    Value = canvas.Widgets.DrawTextField(
                        _fields[i].Label,
                        new Rectangle(180, y - 4, 260, 22),
                        _fields[i].Value,
                        false),
                };
            }
        }

        if (canvas.Widgets.DrawButton("Générer un PNJ", new Rectangle(100, 560, 340, 40), false))
        {
            _npc = BuildNpc();
            canvas.ShowToast("PNJ généré");
        }

        // ---------------- Result panel ----------------
        canvas.DrawFrame(new Rectangle(500, 90, 700, 540), "Fiche du PNJ");

        if (_npc is null)
        {
            canvas.DrawText("Générez un PNJ pour voir sa fiche", 850, 340, 2, TextAlignment.Center, Theme.InkSoft);
            return;
        }

        var sheetY = 120;
        canvas.DrawText("Nom : " + _npc.Name, 530, sheetY, 2);
        sheetY += 36;
        canvas.DrawText("Race : " + _npc.Race + "    Classe : " + _npc.Classe, 530, sheetY, 2);
        sheetY += 28;
        foreach (var line in SplitLines(_npc.Apparence, 60))
        {
            canvas.DrawText(line, 530, sheetY, 1);
            sheetY += 18;
        }
        sheetY += 12;
        foreach (var line in SplitLines(_npc.Perssonnality, 60))
        {
            canvas.DrawText(line, 530, sheetY, 1);
            sheetY += 18;
        }
        sheetY += 12;
        foreach (var line in SplitLines(_npc.Motivtion, 60))
        {
            canvas.DrawText(line, 530, sheetY, 1);
            sheetY += 18;
        }
        sheetY += 12;
        canvas.DrawText("Introduction :", 530, sheetY, 1, Theme.InkSoft);
        sheetY += 18;
        foreach (var line in SplitLines(_npc.Intro, 60))
        {
            canvas.DrawText(line, 530, sheetY, 1);
            sheetY += 18;
        }

        if (canvas.Widgets.DrawButton("Exporter JSON", new Rectangle(530, 580, 160, 34), false))
        {
            try
            {
                Export.ExportNpc(NpcFile, _npc);
                canvas.ShowToast("Fiche exportée");
            }
            catch (System.Exception ex)
            {
                canvas.ShowToast("Export impossible : " + ex.Message);
            }
        }
        if (canvas.Widgets.DrawButton("Importer JSON", new Rectangle(710, 580, 160, 34), false))
        {
            try
            {
                _npc = Inport.ImportNpc(NpcFile);
                canvas.ShowToast("PNJ importé");
            }
            catch (System.Exception ex)
            {
                canvas.ShowToast("Import impossible : " + ex.Message);
            }
        }
    }

    private Npc BuildNpc()
    {
        var race = _fields[1].Random ? NpcGenerator.RandomRace() : _fields[1].Value;
        return new Npc(
            _fields[0].Random ? NpcGenerator.RandomName(race) : _fields[0].Value,
            race,
            _fields[2].Random ? NpcGenerator.RandomClasse() : _fields[2].Value,
            _fields[3].Random ? NpcGenerator.RandomApparence(race) : _fields[3].Value,
            _fields[4].Random ? NpcGenerator.RandomPerssonnality(race) : _fields[4].Value,
            _fields[5].Random ? NpcGenerator.RandomMotivtion() : _fields[5].Value,
            _fields[6].Random ? NpcGenerator.RandomIntro() : _fields[6].Value);
    }

    private static IEnumerable<string> SplitLines(string text, int width)
    {
        if (string.IsNullOrEmpty(text))
        {
            yield break;
        }

        var start = 0;
        while (start < text.Length)
        {
            var length = Math.Min(width, text.Length - start);
            if (start + length < text.Length)
            {
                var breakAt = text.LastIndexOf(' ', start + length - 1, length);
                if (breakAt > start)
                {
                    length = breakAt - start;
                }
            }

            yield return text.Substring(start, length).TrimEnd();
            start += length;
            if (start < text.Length && char.IsWhiteSpace(text[start]))
            {
                start++;
            }
        }
    }
}
