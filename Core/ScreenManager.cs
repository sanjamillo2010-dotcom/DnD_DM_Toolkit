using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Toolkit.Screens;

namespace Toolkit.Core;

/// <summary>
/// A tiny screen stack. Push opens a screen, Pop returns to the previous one.
/// Esc goes back (handled in MainGame.Update). Empty stack = quit.
/// </summary>
public sealed class ScreenManager
{
    private readonly Ui.UiCanvas _canvas;
    private readonly Stack<IScreen> _stack = new();

    public ScreenManager(Ui.UiCanvas canvas)
    {
        _canvas = canvas;
        _stack.Push(new MainMenuScreen(this));
    }

    public void Push(IScreen screen) => _stack.Push(screen);
    public void Pop()
    {
        if (_stack.Count > 1)
        {
            _stack.Pop();
        }
    }

    public bool CanGoBack => _stack.Count > 1;
    public bool Empty => _stack.Count == 0;

    /// <summary>Replaces the top of the stack (e.g. menu → tool screen).</summary>
    public void ReplaceTop(IScreen screen)
    {
        Pop();
        _stack.Push(screen);
    }

    public void Update(InputState input) => _stack.Peek().Update(input);

    public void Draw(Ui.UiCanvas canvas) => _stack.Peek().Draw(canvas);
}
