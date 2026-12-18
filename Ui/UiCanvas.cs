using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Toolkit.Ui;

/// <summary>Text anchor semantics for <see cref="UiCanvas.DrawText"/>.</summary>
public enum TextAlignment
{
    Left,
    Center,
    Right
}

/// <summary>
/// The in-app canvas. Owns the 1280×720 virtual canvas with letterbox
/// scaling, the D&amp;D rule-book theme, and base drawing primitives.
/// Text is glyph-based (5×7 / 7×7 bitmaps in <see cref="Theme"/>), so no
/// font asset is needed. Interactive widgets live in <see cref="Widgets"/>.
///
/// Coordinate system: all arguments are in canvas pixels (0..1280 × 0..720).
/// <see cref="Begin"/> applies the letterbox transform, so drawing code never
/// touches the actual back-buffer size.
/// </summary>
public sealed class UiCanvas : IDisposable
{
    public const int CanvasWidth = 1280;
    public const int CanvasHeight = 720;

    internal const int GlyphCols = 5;
    internal const int GlyphRows = 7;
    internal const int IconCols = 7;
    internal const int IconRows = 7;

    private readonly SpriteBatch _spriteBatch;
    private readonly Texture2D _pixel;

    // Filled by Begin each frame; used to un-project the mouse.
    public float ViewScale { get; private set; }
    public Vector2 ViewOffset { get; private set; }

    // Optional toast, shown by the framework until replaced or cleared.
    private string _toast = string.Empty;
    private float _toastSecondsLeft;

    private readonly Widgets _widgets;

    public UiCanvas(GraphicsDevice graphicsDevice)
    {
        _spriteBatch = new SpriteBatch(graphicsDevice);
        _pixel = new Texture2D(graphicsDevice, 1, 1);
        _pixel.SetData([Color.White]);
        _widgets = new Widgets(this);
    }

    // ------------------------------------------------------------------
    // Frame bracket
    // ------------------------------------------------------------------

    public void Begin()
    {
        var viewport = _spriteBatch.GraphicsDevice.Viewport;
        ViewScale = Math.Min(viewport.Width / (float)CanvasWidth, viewport.Height / (float)CanvasHeight);
        ViewOffset = new Vector2(
            (viewport.Width - CanvasWidth * ViewScale) / 2f,
            (viewport.Height - CanvasHeight * ViewScale) / 2f);
        var transform = Matrix.CreateScale(ViewScale) * Matrix.CreateTranslation(ViewOffset.X, ViewOffset.Y, 0);
        _spriteBatch.Begin(transformMatrix: transform);
        Fill(new Rectangle(0, 0, CanvasWidth, CanvasHeight), Theme.Background);
    }

    public void End() => _spriteBatch.End();

    /// <summary>
    /// Convert a window-pixel position (e.g. <see cref="MouseState.Position"/>)
    /// to canvas coordinates, using the transform captured by the last <see cref="Begin"/>.
    /// Returns the origin before the first Begin has run.
    /// </summary>
    public Vector2 ToCanvas(Point windowPosition)
    {
        if (ViewScale <= 0f)
        {
            return Vector2.Zero;
        }
        return new((windowPosition.X - ViewOffset.X) / ViewScale,
            (windowPosition.Y - ViewOffset.Y) / ViewScale);
    }

    public void Fill(Rectangle bounds, Color color) => _spriteBatch.Draw(_pixel, bounds, color);

    /// <summary>Draw a Theme bitmap (glyph or icon rows of '0'/'1') at a pixel scale.</summary>
    internal void FillBitmap(string[] rows, int x, int y, int scale, Color color)
    {
        for (var row = 0; row < rows.Length; row++)
        {
            var chars = rows[row];
            for (var column = 0; column < chars.Length; column++)
            {
                if (chars[column] == '1')
                {
                    Fill(new Rectangle(x + column * scale, y + row * scale, scale, scale), color);
                }
            }
        }
    }

    // ------------------------------------------------------------------
    // Text
    // ------------------------------------------------------------------

    /// <summary>Pixel-glyph text width in canvas units: <c>text.Length * 6 * scale - scale</c>.</summary>
    public int TextWidth(string text, int scale) =>
        text.Length * (GlyphCols + 1) * scale - scale;

    /// <summary>Draw text anchored by <paramref name="align"/> at <paramref name="x"/>.</summary>
    public void DrawText(string text, int x, int y, int scale, TextAlignment align = TextAlignment.Left, Color? color = null)
    {
        var originX = align switch
        {
            TextAlignment.Left => x,
            TextAlignment.Center => x - TextWidth(text, scale) / 2,
            _ => x - TextWidth(text, scale)
        };
        DrawTextLeft(text, originX, y, scale, color ?? Theme.Text);
    }

    /// <summary>Phase-0 signature, kept so existing callers compile unchanged.</summary>
    public void DrawText(string text, int centerX, int y, int scale, Color color) =>
        DrawText(text, centerX, y, scale, TextAlignment.Center, color);

    /// <summary>Left-anchored text (the primitive the aligned overloads build on).</summary>
    public void DrawTextLeft(string text, int x, int y, int scale, Color color)
    {
        text = text ?? string.Empty;
        for (var characterIndex = 0; characterIndex < text.Length; characterIndex++)
        {
            if (!Theme.Glyphs.TryGetValue(text[characterIndex], out var rows))
            {
                rows = Theme.Glyphs['?'];
            }
            FillBitmap(rows, x + characterIndex * (GlyphCols + 1) * scale, y, scale, color);
        }
    }

    /// <summary>Word-wrap <paramref name="text"/> inside <paramref name="bounds"/> (8px inner padding, left-anchored).</summary>
    public void DrawTextWrapped(string text, Rectangle bounds, int scale, Color color)
    {
        var words = (text ?? string.Empty).Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var y = bounds.Y;
        var currentLine = string.Empty;
        foreach (var word in words)
        {
            var candidate = string.IsNullOrEmpty(currentLine) ? word : currentLine + " " + word;
            if (TextWidth(candidate, scale) > bounds.Width - 16)
            {
                if (currentLine.Length > 0)
                {
                    DrawTextLeft(currentLine, bounds.X + 8, y, scale, color);
                    y += GlyphRows * scale + 6;
                }
                currentLine = string.Empty;
            }
            else
            {
                currentLine = candidate;
            }
        }
        if (currentLine.Length > 0)
        {
            DrawTextLeft(currentLine, bounds.X + 8, y, scale, color);
        }
    }

    /// <summary>Heading: ink text with a gold underline rule.</summary>
    public void DrawHeading(string text, int x, int y, int scale = 2, Color? underline = null)
    {
        DrawTextLeft(text, x, y, scale, Theme.Ink);
        var width = TextWidth(text, scale);
        Fill(new Rectangle(x, y + GlyphRows * scale + 2, width, 3), underline ?? Theme.Gold);
    }

    /// <summary>Page title: centered gold text with d20 ornaments at both edges.</summary>
    public void DrawTitle(string text, int y = 24)
    {
        DrawIcon("d20", 24, y + 4, 2, Theme.Gold);
        DrawText(text, CanvasWidth / 2, y, 3, TextAlignment.Center, Theme.Gold);
        DrawIcon("d20", CanvasWidth - 24 - IconCols * 2, y + 4, 2, Theme.Gold);
    }

    // ------------------------------------------------------------------
    // Ornaments
    // ------------------------------------------------------------------

    /// <summary>Horizontal rule (2px).</summary>
    public void DrawDivider(int x, int y, int width, Color? color = null) =>
        Fill(new Rectangle(x, y, width, 2), color ?? Theme.InkSoft);

    /// <summary>Parchment panel with a double-line border (outer ink rule, inner gold rule).</summary>
    public void DrawPanel(Rectangle rect, Color? panelColor = null, Color? borderColor = null)
    {
        Fill(rect, panelColor ?? Theme.Panel);
        var border = borderColor ?? Theme.Ink;
        Fill(new Rectangle(rect.X, rect.Y, rect.Width, 2), border);
        Fill(new Rectangle(rect.X, rect.Y + rect.Height - 2, rect.Width, 2), border);
        Fill(new Rectangle(rect.X, rect.Y, 2, rect.Height), border);
        Fill(new Rectangle(rect.X + rect.Width - 2, rect.Y, 2, rect.Height), border);
        Fill(new Rectangle(rect.X + 5, rect.Y + 5, rect.Width - 10, 2), Theme.Gold);
        Fill(new Rectangle(rect.X + 5, rect.Y + rect.Height - 7, rect.Width - 10, 2), Theme.Gold);
    }

    /// <summary>Panel plus a shadow title tab hanging on its top edge.</summary>
    public void DrawFrame(Rectangle rect, string? title = null)
    {
        DrawPanel(rect);
        if (!string.IsNullOrWhiteSpace(title))
        {
            var tabWidth = Math.Min(rect.Width - 8, TextWidth(title, 2) + 24);
            Fill(new Rectangle(rect.X + 12, rect.Y - 8, tabWidth, 16), Theme.Shadow);
            DrawTextLeft(title, rect.X + 22, rect.Y - 6, 2, Theme.Gold);
        }
    }

    /// <summary>Small filled label with parchment text (blood red by default).</summary>
    public void DrawBadge(string text, int x, int y, Color? color = null, int scale = 2)
    {
        var width = TextWidth(text, scale) + 12;
        Fill(new Rectangle(x, y, width, GlyphRows * scale + 4), color ?? Theme.BloodRed);
        DrawTextLeft(text, x + 6, y + 2, scale, Theme.Parchment);
    }

    /// <summary>Label + dark meter with a colored fill and a centered "n / max" counter.</summary>
    public void DrawMeter(string label, Rectangle rect, int current, int max, Color? barColor = null)
    {
        DrawTextLeft(label, rect.X, rect.Y - 12, 1, Theme.InkSoft);
        Fill(rect, Theme.Shadow);
        var fraction = max > 0 ? (float)current / max : 0f;
        var filledWidth = (int)(rect.Width * Math.Clamp(fraction, 0f, 1f));
        if (filledWidth > 0)
        {
            Fill(new Rectangle(rect.X, rect.Y, filledWidth, rect.Height), barColor ?? Theme.Success);
        }
        Fill(new Rectangle(rect.X, rect.Y, 2, rect.Height), Theme.Ink);
        Fill(new Rectangle(rect.X + rect.Width - 2, rect.Y, 2, rect.Height), Theme.Ink);
        var text = $"{current} / {max}";
        DrawText(text, rect.X + rect.Width / 2, rect.Y + rect.Height / 2 - 6, 1, TextAlignment.Center, Theme.Parchment);
    }

    // ------------------------------------------------------------------
    // Icons
    // ------------------------------------------------------------------

    /// <summary>Draw a named 7×7 icon from <see cref="Theme.Icons"/> ("die" if unknown).</summary>
    public void DrawIcon(string name, int x, int y, int scale = 2, Color? color = null)
    {
        if (!Theme.Icons.TryGetValue(name, out var rows))
        {
            rows = Theme.Icons["die"];
        }
        FillBitmap(rows, x, y, scale, color ?? Theme.Ink);
    }

    /// <summary>Pip-face die icon plus a "d&lt;n&gt;" label to its right.</summary>
    public void DrawDiceIcon(int sides, int x, int y, int scale = 2, Color? color = null)
    {
        var ink = color ?? Theme.Ink;
        var face = Theme.DieFaces.TryGetValue(sides, out var faceName) ? faceName : "die";
        DrawIcon(face, x, y, scale, ink);
        DrawTextLeft($"d{sides}", x + IconCols * scale + 4 * scale, y + scale, 1, ink);
    }

    // ------------------------------------------------------------------
    // Toast
    // ------------------------------------------------------------------

    /// <summary>Show a bottom-centered message for <paramref name="durationSeconds"/>.</summary>
    public void ShowToast(string message, float durationSeconds = 2.0f)
    {
        _toast = message;
        _toastSecondsLeft = durationSeconds;
    }

    /// <summary>Age the toast. Call once per frame from the game loop.</summary>
    public void Update(float deltaSeconds)
    {
        if (string.IsNullOrEmpty(_toast))
        {
            return;
        }
        _toastSecondsLeft -= deltaSeconds;
        if (_toastSecondsLeft <= 0)
        {
            _toast = string.Empty;
        }
    }

    /// <summary>Draw the toast if one is showing.</summary>
    public void DrawToast()
    {
        if (string.IsNullOrEmpty(_toast))
        {
            return;
        }
        var width = TextWidth(_toast, 2) + 24;
        var x = CanvasWidth / 2 - width / 2;
        DrawPanel(new Rectangle(x, UiCanvas.CanvasHeight - 56, width, 40));
        DrawText(_toast, UiCanvas.CanvasWidth / 2, UiCanvas.CanvasHeight - 44, 2, TextAlignment.Center, Theme.Gold);
    }

    /// <summary>
    /// The canvas's interactive-widget surface. A single instance lives with
    /// the canvas so drag state (scrollbar) survives across frames. The
    /// current frame's input is bound by <c>MainGame.Update</c> via
    /// <see cref="Widgets.Bind"/>, so screens can hit-test inside their
    /// (pure) <c>Draw</c>.
    /// </summary>
    public Widgets Widgets => _widgets;

    // ------------------------------------------------------------------
    // Input helpers
    // ------------------------------------------------------------------

    public static bool Pressed(KeyboardState keyboard, KeyboardState previousKeyboard, Keys key) =>
        keyboard.IsKeyDown(key) && !previousKeyboard.IsKeyDown(key);

    public void Dispose()
    {
        _spriteBatch.Dispose();
        _pixel.Dispose();
    }
}
