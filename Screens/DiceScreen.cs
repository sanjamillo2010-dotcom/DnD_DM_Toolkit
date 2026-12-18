using Dice_Roller;
using Microsoft.Xna.Framework;
using Toolkit.Core;
using Toolkit.Ui;

namespace Toolkit.Screens;

/// <summary>
/// Dice roller screen: pick a die, count and modifier, roll it, or roll six
/// ability scores (4d6 keep best 3). The pure logic lives in
/// <see cref="Dice"/>; this screen renders the results and keeps a history.
/// </summary>
public sealed class DiceScreen : IScreen
{
    private static readonly int[] SideChoices = [4, 6, 8, 10, 12, 20, 100];

    private readonly Core.ScreenManager _manager;

    private int _sidesIndex = 5; // d20
    private int _count = 1;
    private int _modifier;
    private DiceRoll? _lastRoll;
    private readonly List<DiceRoll> _history = [];
    private AbilityScoreSet? _abilities;
    private bool _showAbilities;
    private int _scrollFirst;

    public DiceScreen(Core.ScreenManager manager) => _manager = manager;

    public void Update(InputState input)
    {
        // Widget hit-testing happens in Draw (see Ui/Widgets.cs); nothing per-frame here.
    }

    public void Draw(UiCanvas canvas)
    {
        canvas.DrawTitle("Lancer les Dés");

        // ---------------- Settings panel ----------------
        canvas.DrawFrame(new Rectangle(80, 90, 380, 540), "Réglages");

        canvas.DrawText("Type de dé", 100, 122, 1, Theme.InkSoft);
        var clickedSides = -1;
        for (var i = 0; i < SideChoices.Length; i++)
        {
            var x = 100 + (i % 4) * 86;
            var y = 138 + (i / 4) * 44;
            if (canvas.Widgets.DrawButton($"d{SideChoices[i]}", new Rectangle(x, y, 76, 34), i == _sidesIndex))
            {
                clickedSides = i;
            }
        }
        if (clickedSides >= 0)
        {
            _sidesIndex = clickedSides;
            _showAbilities = false;
        }

        _count = Math.Clamp(canvas.Widgets.DrawNumberBox("Nombre de dés", new Rectangle(100, 240, 240, 22), _count), 1, 99);
        _modifier = Math.Clamp(canvas.Widgets.DrawNumberBox("Modificateur", new Rectangle(100, 300, 240, 22), _modifier), -100, 100);

        if (canvas.Widgets.DrawButton("Lancer !", new Rectangle(100, 360, 240, 40), false))
        {
            _lastRoll = Dice.RollDice(SideChoices[_sidesIndex], _count, _modifier);
            _history.Insert(0, _lastRoll);
            if (_history.Count > 100)
            {
                _history.RemoveAt(_history.Count - 1);
            }
            _showAbilities = false;
            canvas.ShowToast("Jet effectué");
        }
        if (canvas.Widgets.DrawButton("Caractéristiques", new Rectangle(100, 420, 240, 40), false))
        {
            _abilities = Dice.RollAbilityScores(_modifier);
            _showAbilities = true;
            canvas.ShowToast("Caractéristiques générées");
        }
        canvas.DrawText("4d6, on garde les 3 meilleurs", 100, 472, 1, Theme.InkSoft);

        // ---------------- Result panel ----------------
        canvas.DrawFrame(new Rectangle(500, 90, 700, 540), "Résultat");

        if (_showAbilities && _abilities is not null)
        {
            DrawAbilityTable(canvas);
        }
        else
        {
            DrawRollResult(canvas);
        }
    }

    private void DrawRollResult(UiCanvas canvas)
    {
        if (_lastRoll is null)
        {
            canvas.DrawText("Configure et lance les dés", 850, 340, 2, TextAlignment.Center, Theme.InkSoft);
            return;
        }

        canvas.DrawText("Total", 850, 112, 1, TextAlignment.Center, Theme.InkSoft);
        canvas.DrawText(_lastRoll.Total.ToString(), 850, 126, 6, TextAlignment.Center, Theme.Gold);

        var breakdown = $"{_lastRoll.Rolls.Length}d{_lastRoll.Sides} : {string.Join(" + ", _lastRoll.Rolls)}";
        if (_lastRoll.Modifier != 0)
        {
            breakdown += $" ({_lastRoll.Modifier:+0;-0})";
        }
        canvas.DrawText(breakdown, 850, 184, 2, TextAlignment.Center, Theme.Text);

        canvas.DrawHeading("Historique", 530, 240, 2);
        const int tableY = 272;
        const int tableHeight = 330;
        var viewRows = (tableHeight - 20) / 18;
        var rows = _history
            .Skip(_scrollFirst)
            .Take(viewRows)
            .Select(r => new[]
            {
                $"{r.Rolls.Length}d{r.Sides}{FormatModifier(r.Modifier)}",
                string.Join(" + ", r.Rolls),
                r.Total.ToString()
            })
            .ToArray();
        var headers = new[] { "Jet", "Détail", "Total" };
        canvas.Widgets.DrawTable(headers, rows, new Rectangle(530, tableY, 600, tableHeight));
        _scrollFirst = canvas.Widgets.DrawScrollbar(1136, tableY + 20, tableHeight - 20, viewRows, _history.Count, _scrollFirst);
    }

    private void DrawAbilityTable(UiCanvas canvas)
    {
        var abilities = _abilities!;
        var rows = abilities.Scores
            .Select((score, i) => new[]
            {
                (i + 1).ToString(),
                score.ToString(),
                FormatModifier(Bonus(score)),
                string.Join(" + ", abilities.KeptRolls[i])
            })
            .ToArray();
        var headers = new[] { "#", "Score", "Mod", "Dés gardés" };
        canvas.Widgets.DrawTable(headers, rows, new Rectangle(530, 130, 600, 200));
        canvas.DrawText("Modificateur = (score − 10) / 2", 530, 350, 1, Theme.InkSoft);
    }

    private static int Bonus(int score) => (int)Math.Floor((score - 10) / 2.0);

    private static string FormatModifier(int modifier) =>
        modifier == 0 ? string.Empty : modifier > 0 ? $" +{modifier}" : $" {modifier}";
}
