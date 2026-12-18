using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Toolkit.Ui;

/// <summary>
/// The in-app canvas. Phase 0 keeps it lean: 1280×720 virtual canvas with
/// letterboxing, a D&D rule-book theme, and the two primitives every screen
/// needs — Fill and DrawOptions (text is glyph-based, no font asset).
/// Phases 1+ add the full widget set from "Big UI Update.md" §3.
/// </summary>
public sealed class UiCanvas : IDisposable
{
    private const int CanvasWidth = 1280;
    private const int CanvasHeight = 720;

    private readonly GraphicsDeviceManager? _graphicsDeviceManager;
    private readonly SpriteBatch _spriteBatch;
    private readonly Texture2D _pixel;

    private static readonly IReadOnlyDictionary<char, string[]> Glyphs = Theme.Glyphs;

    public UiCanvas(GraphicsDevice graphicsDevice)
    {
        _spriteBatch = new SpriteBatch(graphicsDevice);
        _pixel = new Texture2D(graphicsDevice, 1, 1);
        _pixel.SetData([Color.White]);
    }

    public void Begin()
    {
        var viewport = _spriteBatch.GraphicsDevice.Viewport;
        var scale = Math.Min(viewport.Width / (float)CanvasWidth, viewport.Height / (float)CanvasHeight);
        var offset = new Vector2(
            (viewport.Width - CanvasWidth * scale) / 2f,
            (viewport.Height - CanvasHeight * scale) / 2f);
        var transform = Matrix.CreateScale(scale) * Matrix.CreateTranslation(offset.X, offset.Y, 0);
        _spriteBatch.Begin(transformMatrix: transform);
        Fill(new Rectangle(0, 0, CanvasWidth, CanvasHeight), Theme.Background);
    }

    public void End() => _spriteBatch.End();

    public void Fill(Rectangle bounds, Color color) => _spriteBatch.Draw(_pixel, bounds, color);

    public void DrawOptions(
        IReadOnlyList<string> options,
        int selectedIndex,
        int centerX,
        int startY,
        int verticalSpacing = 58,
        int textScale = 3,
        int optionWidth = 360)
    {
        ArgumentNullException.ThrowIfNull(options);

        for (var i = 0; i < options.Count; i++)
        {
            var y = startY + i * verticalSpacing;
            var selected = i == selectedIndex;
            Fill(new Rectangle(centerX - optionWidth / 2, y - 12, optionWidth, 42),
                selected ? Theme.SelectedBackground : Theme.OptionBackground);
            if (selected)
            {
                Fill(new Rectangle(centerX - optionWidth / 2, y - 12, 4, 42), Theme.Highlight);
            }

            DrawText(options[i], centerX, y, textScale, selected ? Theme.SelectedText : Theme.Text);
        }
    }

    public void DrawText(string text, int centerX, int y, int scale, Color color)
    {
        text = text.ToUpperInvariant();
        var startX = centerX - (text.Length * 6 * scale - scale) / 2;
        for (var characterIndex = 0; characterIndex < text.Length; characterIndex++)
        {
            var glyph = Glyphs.TryGetValue(text[characterIndex], out var rows) ? rows : Glyphs['?'];
            for (var row = 0; row < glyph.Length; row++)
            {
                for (var column = 0; column < glyph[row].Length; column++)
                {
                    if (glyph[row][column] == '1')
                    {
                        Fill(new Rectangle(startX + (characterIndex * 6 + column) * scale, y + row * scale, scale, scale), color);
                    }
                }
            }
        }
    }

    public void Dispose()
    {
        _spriteBatch.Dispose();
        _pixel.Dispose();
    }

    public static bool Pressed(KeyboardState keyboard, KeyboardState previousKeyboard, Keys key) =>
        keyboard.IsKeyDown(key) && !previousKeyboard.IsKeyDown(key);
}
