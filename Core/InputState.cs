using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Toolkit.Core;

/// <summary>
/// Snapshot of the frame's input, built each Update by MainGame:
/// keyboard (with edge detection via PreviousKeyboard), mouse in
/// canvas coordinates (un-projected through the letterbox transform),
/// and the text input captured since the last frame (Window.TextInput).
/// </summary>
public sealed class InputState
{
    public KeyboardState Keyboard { get; init; }
    public KeyboardState PreviousKeyboard { get; init; }

    public MouseState Mouse { get; init; }
    public MouseState PreviousMouse { get; init; }

    /// <summary>Mouse position in 1280×720 canvas coordinates (off-canvas values may fall outside).</summary>
    public Vector2 MouseCanvas { get; init; }

    /// <summary>Text captured by Window.TextInput since the previous frame.</summary>
    public string TextInput { get; init; } = string.Empty;

    public bool Pressed(Keys key) =>
        Keyboard.IsKeyDown(key) && !PreviousKeyboard.IsKeyDown(key);

    public bool LeftClicked() =>
        Mouse.LeftButton == ButtonState.Pressed && PreviousMouse.LeftButton == ButtonState.Released;

    public bool RightClicked() =>
        Mouse.RightButton == ButtonState.Pressed && PreviousMouse.RightButton == ButtonState.Released;

    /// <summary>True while the mouse pointer is inside the given canvas rectangle.</summary>
    public bool Inside(Rectangle rect) =>
        rect.Contains((int)MouseCanvas.X, (int)MouseCanvas.Y);
}
