using Microsoft.Xna.Framework;
using Enemy_Generator;
using Toolkit.Core;
using Toolkit.Ui;

namespace Toolkit.Screens;

/// <summary>
/// Enemy generator screen: search the local enemy database, browse the
/// matching sheets, view one sheet's key stats, and export it as text.
/// The pure logic lives in <see cref="Search"/> and <see cref="EnemyReader"/>.
/// </summary>
public sealed class EnemyScreen : IScreen
{
    private static readonly string EnemiesDir =
        Path.Combine(AppContext.BaseDirectory, "conf", "Enemy_Generator", "Enemy_Database", "enemies");
    private static readonly string ExportDir = Path.Combine(AppContext.BaseDirectory, "Exports");

    private readonly Core.ScreenManager _manager;
    private string _query = "";
    private string[] _files = [];
    private readonly List<Enemy?> _loaded = [];
    private Enemy? _selectedEnemy;
    private int _firstRow = 0;
    private string _exportError = "";

    public EnemyScreen(Core.ScreenManager manager) => _manager = manager;

    public void Update(InputState input)
    {
        // Widget hit-testing happens in Draw (see Ui/Widgets.cs); nothing per-frame here.
    }

    public void Draw(UiCanvas canvas)
    {
        canvas.DrawTitle("Générateur d'Ennemi");

        // ---------------- Search panel ----------------
        canvas.DrawFrame(new Rectangle(80, 90, 380, 540), "Recherche");
        canvas.DrawText("Nom, type, identifiant ou chemin", 100, 118, 1, Theme.InkSoft);

        _query = canvas.Widgets.DrawTextField(
            "Recherche",
            new Rectangle(100, 145, 340, 26),
            _query,
            false);

        if (canvas.Widgets.DrawButton("Rechercher", new Rectangle(100, 200, 340, 40), false))
        {
            SearchEnemies();
            canvas.ShowToast("Recherche effectuée");
        }
        if (canvas.Widgets.DrawButton("Tout afficher", new Rectangle(100, 250, 340, 40), false))
        {
            _query = "";
            SearchEnemies();
        }

        if (_exportError.Length > 0)
        {
            canvas.DrawText(_exportError, 100, 300, 1, Theme.Danger);
        }

        // ---------------- Results panel ----------------
        canvas.DrawFrame(new Rectangle(500, 90, 700, 540), "Fiche de l'ennemi");

        if (_files.Length == 0)
        {
            canvas.DrawText("Recherchez un ennemi pour voir sa fiche", 850, 340, 2, TextAlignment.Center, Theme.InkSoft);
            return;
        }

        string[] headers = ["Ennemi", "CA", "Niveau"];
        string[][] rows = new string[_files.Length][];
        for (int i = 0; i < _files.Length; i++)
        {
            Enemy? loadedEnemy = _loaded[i];
            rows[i] = loadedEnemy is null
                ? new[] { _files[i], "-", "-" }
                : new[] { loadedEnemy.name, loadedEnemy.BaseValues.armorClass.ToString(), loadedEnemy.challengeRating.ToString() };
        }

        if (rows.Length == 0)
        {
            canvas.DrawText("Aucun résultat", 850, 340, 2, TextAlignment.Center, Theme.InkSoft);
            return;
        }

        int hitRow = canvas.Widgets.DrawTable(headers, rows, new Rectangle(530, 120, 420, 300), -1);
        int firstRow = canvas.Widgets.DrawScrollbar(530 + 420 + 8, 120, 300, 14, rows.Length, _firstRow);
        _firstRow = Math.Clamp(firstRow, 0, Math.Max(0, rows.Length - 14));

        if (hitRow >= 0 && hitRow < rows.Length)
        {
            int index = hitRow + _firstRow;
            if (index < _loaded.Count)
            {
                _selectedEnemy = _loaded[index];
            }
        }

        if (_selectedEnemy is { } enemy)
        {
            DrawEnemyDetails(canvas, enemy);
        }

        if (canvas.Widgets.DrawButton("Exporter TXT", new Rectangle(530, 580, 180, 34), false))
        {
            try
            {
                if (_selectedEnemy is null)
                {
                    _exportError = "Sélectionnez d'abord un ennemi";
                    return;
                }
                string path = Path.Combine(ExportDir, _selectedEnemy.name + ".txt");
                EnemyExporter.ExportEnemy(path, _selectedEnemy, metric: false);
                _exportError = "";
                canvas.ShowToast("Fiche exportée");
            }
            catch (System.Exception ex)
            {
                _exportError = ex.Message;
            }
        }
    }

    private static Enemy? LoadEnemy(string relativePath)
    {
        try
        {
            var enemy = EnemyReader.Load(Path.Combine(EnemiesDir, relativePath));
            HumanoidGenerator.Apply(enemy);
            return enemy;
        }
        catch (System.Exception)
        {
            return null;
        }
    }

    private void SearchEnemies()
    {
        _files = Search.SearchEnemies(_query, EnemiesDir);
        _loaded.Clear();
        foreach (string file in _files)
        {
            _loaded.Add(LoadEnemy(file));
        }
        _selectedEnemy = null;
        _firstRow = 0;
    }

    private static void DrawEnemyDetails(UiCanvas canvas, Enemy enemy)
    {
        canvas.DrawText(enemy.name + " — " + enemy.size + " " + enemy.type, 530, 440, 2);
        canvas.DrawText($"CA {enemy.BaseValues.armorClass}  PV {enemy.BaseValues.hitPoints}  " +
            $"Niveau {enemy.challengeRating}  Vitesse {FormatSpeed(enemy.BaseValues.speed)}",
            530, 470, 1);
        foreach (var line in SplitLines(enemy.description, 78))
        {
            canvas.DrawText(line, 530, 500, 1, Theme.InkSoft);
            break;
        }
    }

    private static string FormatSpeed(speed value)
    {
        List<string> speeds = [];
        if (value.walk > 0) speeds.Add($"{value.walk} pi.");
        if (value.fly > 0) speeds.Add($"vol {value.fly} pi.");
        if (value.swim > 0) speeds.Add($"nage {value.swim} pi.");
        return speeds.Count == 0 ? "0 pi." : string.Join(", ", speeds);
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
