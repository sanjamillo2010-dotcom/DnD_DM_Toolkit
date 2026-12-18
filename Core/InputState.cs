using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Toolkit.Core;

/// <summary>
/// Snapshot of the frame's input, built each Update by MainGame.
/// Phase 0: keyboard only. Mouse/TextInput arrive with the widget set (Phase 1).
/// </summary>
public sealed class InputState
{
    public KeyboardState Keyboard { get; init; }
    public KeyboardState PreviousKeyboard { get; init; }

    public bool Pressed(Keys key) =>
        Keyboard.IsKeyDown(key) && !PreviousKeyboard.IsKeyDown(key);
}
