using System.Text.Json;
using CR_Calculator;
using Microsoft.Xna.Framework;
using Toolkit.Core;
using Toolkit.Ui;

namespace Toolkit.Screens;

/// <summary>
/// CR calculator screen: edit the party (count, level, difficulty), read the
/// XP budget, and pick an encounter suggestion from the pure
/// <see cref="Calculator"/> engine. Export writes a JSON report.
/// </summary>
public sealed class CrCalculatorScreen : IScreen
{
    private static readonly string[] DifficultyNames = ["Facile", "Moyen", "Difficile", "Mortel"];

    private readonly Core.ScreenManager _manager;

    private int _partyCount = 4;
    private int _partyLevel = 5;
    private int _difficulty;
    private int _maxMonsters = 10;
    private int _selectedSuggestion = -1;
    private EncounterReport? _report;
    private int _scrollFirst;

    public CrCalculatorScreen(Core.ScreenManager manager) => _manager = manager;

    public void Update(InputState input)
    {
        // Widget hit-testing happens in Draw (see Ui/Widgets.cs); nothing per-frame here.
    }

    public void Draw(UiCanvas canvas)
    {
        canvas.DrawTitle("Calculateur de CR");

        // ---------------- Party panel ----------------
        canvas.DrawFrame(new Rectangle(80, 90, 380, 540), "Groupe");

        _partyCount = Math.Clamp(canvas.Widgets.DrawNumberBox("Personnages", new Rectangle(100, 130, 240, 22), _partyCount), 1, 12);
        _partyLevel = Math.Clamp(canvas.Widgets.DrawNumberBox("Niveau moyen", new Rectangle(100, 190, 240, 22), _partyLevel), 1, 20);

        canvas.DrawText("Difficulté", 100, 240, 1, Theme.InkSoft);
        var clickedDifficulty = -1;
        for (var i = 0; i < DifficultyNames.Length; i++)
        {
            var x = 100 + (i % 2) * 122;
            var y = 258 + (i / 2) * 44;
            if (canvas.Widgets.DrawButton(DifficultyNames[i], new Rectangle(x, y, 112, 34), i == _difficulty))
            {
                clickedDifficulty = i;
            }
        }
        if (clickedDifficulty >= 0)
        {
            _difficulty = clickedDifficulty;
        }

        _maxMonsters = Math.Clamp(canvas.Widgets.DrawNumberBox("Monstres max", new Rectangle(100, 370, 240, 22), _maxMonsters), 1, 100);

        if (canvas.Widgets.DrawButton("Calculer", new Rectangle(100, 430, 240, 40), false))
        {
            Recalculate(canvas);
        }
        if (canvas.Widgets.DrawButton("Exporter JSON", new Rectangle(100, 486, 240, 40), false))
        {
            Export(canvas);
        }

        // ---------------- Result panel ----------------
        canvas.DrawFrame(new Rectangle(500, 90, 700, 540), "Rencontres proposées");

        if (_report is null)
        {
            canvas.DrawText("Règle le groupe puis clique Calculer", 850, 320, 2, TextAlignment.Center, Theme.InkSoft);
            return;
        }

        var budget = _report.XpBudget;
        canvas.DrawText("Budget d'XP du groupe", 530, 118, 1, Theme.InkSoft);
        canvas.DrawText(budget.ToString(), 530, 134, 4, Theme.Gold);
        var danger = DifficultyNames[Math.Clamp(_difficulty, 0, DifficultyNames.Length - 1)];
        canvas.DrawBadge(danger, 1120 - ThemeWidth(canvas, danger, 2) - 12, 134);

        canvas.DrawHeading("Suggestions", 530, 190, 2);

        const int tableY = 222;
        const int tableHeight = 380;
        var viewRows = (tableHeight - 20) / 18;
        var rows = _report.Suggestions
            .Skip(_scrollFirst)
            .Take(viewRows)
            .Select(s => new[]
            {
                s.CreatureCount.ToString(),
                s.TotalXp.ToString(),
                s.RemainingXp.ToString(),
                DescribeCreatures(s)
            })
            .ToArray();
        var headers = new[] { "Nb", "XP", "Reste", "Monstres" };
        var clicked = canvas.Widgets.DrawTable(headers, rows, new Rectangle(530, tableY, 600, tableHeight), _selectedSuggestion - _scrollFirst);
        if (clicked >= 0)
        {
            _selectedSuggestion = _scrollFirst + clicked;
        }
        _scrollFirst = canvas.Widgets.DrawScrollbar(1136, tableY + 20, tableHeight - 20, viewRows, _report.Suggestions.Count, _scrollFirst);
    }

    private void Recalculate(UiCanvas canvas)
    {
        try
        {
            var xpBudget = Calculator.Get_Party_XP_Buget(_partyCount, _partyLevel, _difficulty + 1);
            _report = Calculator.Generate_Encounter_Report(xpBudget, _maxMonsters);
            _selectedSuggestion = -1;
            _scrollFirst = 0;
            canvas.ShowToast("Rencontres calculées");
        }
        catch (ArgumentOutOfRangeException e)
        {
            canvas.ShowToast(e.Message, 3.5f);
        }
    }

    private void Export(UiCanvas canvas)
    {
        if (_report is null)
        {
            canvas.ShowToast("Rien à exporter : calcule d'abord", 3f);
            return;
        }
        var path = Path.Combine(AppContext.BaseDirectory, $"rencontre_{DateTime.Now:yyyyMMdd_HHmmss}.json");
        try
        {
            Calculator.Write_Encounter_Report(path, _report);
            canvas.ShowToast($"Exporté : {Path.GetFileName(path)}", 3.5f);
        }
        catch (Exception e)
        {
            canvas.ShowToast($"Échec de l'export : {e.Message}", 3.5f);
        }
    }

    private static string DescribeCreatures(EncounterSuggestion suggestion) =>
        string.Join(", ", suggestion.Creatures.Select(c => c.Quantity > 1 ? $"{c.Quantity}× CR {c.ChallengeRating}" : $"CR {c.ChallengeRating}"));

    private static int ThemeWidth(UiCanvas canvas, string text, int scale) => canvas.TextWidth(text, scale);
}
