using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Toolkit.Core;
using Toolkit.Ui;

namespace Toolkit.Screens;

/// <summary>
/// The main menu: one entry per tool + Quit. Up/Down move the selection,
/// Enter opens a tool (placeholder screen in phase 0), Esc goes back.
/// Tool screens are placeholders until phases 2–5 wire the real logic in.
/// </summary>
public sealed class MainMenuScreen : IScreen
{
    private static readonly string[] Options =
    [
        "Lancer les Dés",
        "Calculateur de CR",
        "Générateur de Butin",
        "Générateur de PNJ",
        "Générateur d'Ennemi",
        "Régie de Rencontre",
        "Quitter"
    ];

    private readonly Core.ScreenManager _manager;
    private KeyboardState _previousKeyboard;
    private int _selection;
    private int _hover = -1;

    public MainMenuScreen(Core.ScreenManager manager) => _manager = manager;

    public void Update(InputState input)
    {
        var keyboard = input.Keyboard;

        if (UiCanvas.Pressed(keyboard, _previousKeyboard, Keys.Up))
        {
            _selection = (_selection - 1 + Options.Length) % Options.Length;
        }
        if (UiCanvas.Pressed(keyboard, _previousKeyboard, Keys.Down))
        {
            _selection = (_selection + 1) % Options.Length;
        }
        if (UiCanvas.Pressed(keyboard, _previousKeyboard, Keys.Enter))
        {
            Select(_selection);
        }

        // Mouse: hover moves the selection, click opens the tool.
        var hoverIndex = -1;
        for (var index = 0; index < Options.Length; index++)
        {
            if (input.Inside(Widgets.OptionRect(index, 640, 220, 58, 420)))
            {
                hoverIndex = index;
                break;
            }
        }
        _hover = hoverIndex;
        if (hoverIndex >= 0)
        {
            _selection = hoverIndex;
            if (input.LeftClicked())
            {
                Select(hoverIndex);
            }
        }

        _previousKeyboard = keyboard;
    }

    private void Select(int index)
    {
        switch (index)
        {
            case 0:
                _manager.ReplaceTop(new PlaceholderScreen("Lancer les Dés"));
                break;
            case 1:
                _manager.ReplaceTop(new PlaceholderScreen("Calculateur de CR"));
                break;
            case 2:
                _manager.ReplaceTop(new PlaceholderScreen("Générateur de Butin"));
                break;
            case 3:
                _manager.ReplaceTop(new PlaceholderScreen("Générateur de PNJ"));
                break;
            case 4:
                _manager.ReplaceTop(new PlaceholderScreen("Générateur d'Ennemi"));
                break;
            case 5:
                _manager.ReplaceTop(new PlaceholderScreen("Régie de Rencontre"));
                break;
            default: // Quitter
                _manager.Pop(); // stack becomes empty → MainGame exits
                break;
        }
    }

    public void Draw(UiCanvas canvas)
    {
        canvas.DrawText("Boîte à Outils du MJ", 640, 120, 4, Theme.Highlight);
        canvas.DrawDivider(440, 160, 400);
        canvas.Widgets.DrawOptions(Options, _selection, _hover, 640, 220, 58, 2, 420);
    }
}

/// <summary>A stand-in tool screen until the tool's logic is wired in.</summary>
public sealed class PlaceholderScreen : IScreen
{
    private readonly string _title;

    public PlaceholderScreen(string title) => _title = title;

    public void Update(InputState input)
    {
    }

    public void Draw(UiCanvas canvas)
    {
        canvas.DrawTitle(_title);
        canvas.DrawText("En cours de construction", 640, 200, 2, Theme.Text);
        canvas.DrawText("Retour avec Esc", 640, 240, 2, Theme.Text);
    }
}
