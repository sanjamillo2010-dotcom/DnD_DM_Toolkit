using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Toolkit.Core;

namespace Toolkit.Ui;

/// <summary>
/// Interactive widgets for one frame. Obtain from
/// <see cref="UiCanvas.Widgets(InputState)"/> in a screen's <c>Draw</c>;
/// each method both draws and reports the user action of that frame
/// (clicked / new value), so a screen needs no separate hit-testing code.
/// Pure-drawing ornaments (panel, divider, meter, badge, icons, toast)
/// live on <see cref="UiCanvas"/> itself.
/// </summary>
public sealed class Widgets
{
    private readonly UiCanvas _ui;
    private InputState _input = null!;

    // Scrollbar drag state (lives across frames on the canvas's single instance).
    private bool _scrollDragging;
    private float _scrollGrabDelta;

    internal Widgets(UiCanvas ui) => _ui = ui;

    /// <summary>Bind this frame's input. MainGame calls it once per frame in Update,
    /// so screens can hit-test inside their (pure) Draw.</summary>
    public void Bind(InputState input) => _input = input;

    /// <summary>True when the mouse cursor is inside <paramref name="rect"/>.</summary>
    public bool Hovered(Rectangle rect) => _input.Inside(rect);

    /// <summary>True when the left button went down this frame inside <paramref name="rect"/>.</summary>
    public bool Clicked(Rectangle rect) => _input.LeftClicked() && _input.Inside(rect);

    // ------------------------------------------------------------------
    // Menus
    // ------------------------------------------------------------------

    /// <summary>Layout of one <see cref="DrawOptions"/> row (shared with hover checks in Update).</summary>
    public static Rectangle OptionRect(int index, int centerX, int startY, int spacing, int width) =>
        new(centerX - width / 2, startY + index * spacing - 12, width, spacing - 8);

    /// <summary>
    /// Vertical menu list (themed). The selected row gets the shadow
    /// background + gold text; the hovered row gets a gold border.
    /// Returns the index clicked this frame, or -1.
    /// </summary>
    public int DrawOptions(string[] options, int selectedIndex, int hoverIndex, int centerX, int startY, int spacing = 58, int scale = 2, int width = 360)
    {
        var clicked = -1;
        for (var index = 0; index < options.Length; index++)
        {
            var rect = OptionRect(index, centerX, startY, spacing, width);
            var isHover = index == hoverIndex;
            var isSelected = index == selectedIndex;
            if (isSelected || isHover)
            {
                _ui.Fill(rect, isSelected ? Theme.SelectedBackground : Theme.OptionBackground);
            }
            if (isHover && !isSelected)
            {
                _ui.Fill(new Rectangle(rect.X, rect.Y, rect.Width, 2), Theme.Gold);
                _ui.Fill(new Rectangle(rect.X, rect.Y + rect.Height - 2, rect.Width, 2), Theme.Gold);
                _ui.Fill(new Rectangle(rect.X, rect.Y, 2, rect.Height), Theme.Gold);
                _ui.Fill(new Rectangle(rect.X + rect.Width - 2, rect.Y, 2, rect.Height), Theme.Gold);
            }
            var color = isSelected ? Theme.SelectedText : Theme.Text;
            _ui.DrawText(options[index], centerX, rect.Y + (rect.Height - UiCanvas.GlyphRows * scale) / 2, scale, TextAlignment.Center, color);
            if (Clicked(rect) && clicked < 0)
            {
                clicked = index;
            }
        }
        return clicked;
    }

    // ------------------------------------------------------------------
    // Buttons / toggles / steppers
    // ------------------------------------------------------------------

    /// <summary>Selectable button: shadow when selected, gold border when hovered. Returns true when clicked this frame.</summary>
    public bool DrawButton(string label, Rectangle rect, bool selected)
    {
        var hovered = Hovered(rect);
        _ui.Fill(rect, selected ? Theme.SelectedBackground : hovered ? Theme.OptionBackground : Theme.Panel);
        var border = selected || hovered ? Theme.Gold : Theme.Ink;
        _ui.Fill(new Rectangle(rect.X, rect.Y, rect.Width, 2), border);
        _ui.Fill(new Rectangle(rect.X, rect.Y + rect.Height - 2, rect.Width, 2), border);
        _ui.Fill(new Rectangle(rect.X, rect.Y, 2, rect.Height), border);
        _ui.Fill(new Rectangle(rect.X + rect.Width - 2, rect.Y, 2, rect.Height), border);
        var color = selected ? Theme.SelectedText : Theme.Text;
        _ui.DrawText(label, rect.X + rect.Width / 2, rect.Y + (rect.Height - UiCanvas.GlyphRows * 2) / 2, 2, TextAlignment.Center, color);
        return Clicked(rect);
    }

    /// <summary>Square checkbox + label at scale 2. Returns true when the box (or label) was clicked this frame.</summary>
    public bool DrawCheckbox(string label, int x, int y, bool isChecked, bool selected)
    {
        var box = new Rectangle(x, y + 2, 14, 14);
        _ui.Fill(box, Theme.Parchment);
        var border = selected ? Theme.Gold : Theme.Ink;
        _ui.Fill(new Rectangle(x, y + 2, 14, 2), border);
        _ui.Fill(new Rectangle(x, y + 14, 14, 2), border);
        _ui.Fill(new Rectangle(x, y + 2, 2, 14), border);
        _ui.Fill(new Rectangle(x + 12, y + 2, 2, 14), border);
        if (isChecked)
        {
            _ui.Fill(new Rectangle(x + 3, y + 5, 8, 8), Theme.Success);
        }
        _ui.DrawText(label, x + 24, y + 4, 2, Theme.Text);
        var full = new Rectangle(x, y, 24 + _ui.TextWidth(label, 2), 20);
        return Clicked(full);
    }

    /// <summary>
    /// Horizontal slider, <paramref name="value"/> in [0,1].
    /// Click or drag on the track moves the knob. Returns the new value.
    /// </summary>
    public float DrawSlider(string label, Rectangle rect, float value)
    {
        _ui.DrawText(label, rect.X, rect.Y - 10, 1, Theme.InkSoft);
        var trackY = rect.Y + 10;
        _ui.Fill(new Rectangle(rect.X, trackY, rect.Width, 4), Theme.InkSoft);
        var filled = (int)(rect.Width * value);
        if (filled > 0)
        {
            _ui.Fill(new Rectangle(rect.X, trackY, filled, 4), Theme.Gold);
        }
        _ui.Fill(new Rectangle(rect.X + (int)(rect.Width * value) - 4, trackY - 5, 8, 14), Theme.Ink);
        _ui.DrawText(Math.Round(value, 2).ToString("0.00"), rect.X + rect.Width + 10, trackY - 4, 1, Theme.InkSoft);

        var track = new Rectangle(rect.X, trackY - 10, rect.Width, 20);
        if ((Clicked(track) || (_input.Mouse.LeftButton == ButtonState.Pressed && Hovered(track))) && rect.Width > 0)
        {
            value = Math.Clamp((_input.MouseCanvas.X - rect.X) / rect.Width, 0f, 1f);
        }
        return value;
    }

    /// <summary>
    /// "[-] value [+]" stepper. The minus/plus boxes are 22px tall at both
    /// ends of <paramref name="rect"/>; clicking one steps the value.
    /// Returns the new value.
    /// </summary>
    public int DrawNumberBox(string label, Rectangle rect, int value)
    {
        _ui.DrawText(label, rect.X, rect.Y - 10, 1, Theme.InkSoft);
        var minus = new Rectangle(rect.X, rect.Y, rect.Width / 3, 22);
        var plus = new Rectangle(rect.X + 2 * rect.Width / 3, rect.Y, rect.Width / 3, 22);
        var middle = new Rectangle(minus.Right, rect.Y, plus.Left - minus.Right, 22);

        _ui.Fill(minus, Hovered(minus) ? Theme.OptionBackground : Theme.Panel);
        _ui.Fill(plus, Hovered(plus) ? Theme.OptionBackground : Theme.Panel);
        _ui.DrawText("−", minus.X + minus.Width / 2, rect.Y + 4, 2, TextAlignment.Center, Theme.Ink);
        _ui.DrawText("+", plus.X + plus.Width / 2, rect.Y + 4, 2, TextAlignment.Center, Theme.Ink);
        _ui.DrawText(value.ToString(), middle.X + middle.Width / 2, rect.Y + 4, 2, TextAlignment.Center, Theme.Text);

        if (Clicked(minus))
        {
            value--;
        }
        if (Clicked(plus))
        {
            value++;
        }
        return value;
    }

    /// <summary>
    /// Text entry field. When <paramref name="focused"/>, printable
    /// <see cref="InputState.TextInput"/> characters are appended, Backspace
    /// deletes and Delete clears. With <paramref name="mask"/>, the field
    /// displays mask characters instead of the real value.
    /// Returns the new value.
    /// </summary>
    public string DrawTextField(string label, Rectangle rect, string value, bool focused, char mask = '\0')
    {
        value ??= string.Empty;
        _ui.DrawText(label, rect.X, rect.Y - 10, 1, Theme.InkSoft);
        _ui.Fill(rect, Theme.Parchment);
        var border = focused ? Theme.Gold : Theme.Ink;
        _ui.Fill(new Rectangle(rect.X, rect.Y, rect.Width, 2), border);
        _ui.Fill(new Rectangle(rect.X, rect.Y + rect.Height - 2, rect.Width, 2), border);
        _ui.Fill(new Rectangle(rect.X, rect.Y, 2, rect.Height), border);
        _ui.Fill(new Rectangle(rect.X + rect.Width - 2, rect.Y, 2, rect.Height), border);

        var capacity = Math.Max(1, rect.Width / (UiCanvas.GlyphCols + 1) - 2);
        if (value.Length > capacity)
        {
            value = value[^capacity..];
        }
        var display = mask != '\0' ? new string(mask, value.Length) : value;
        _ui.DrawText(display, rect.X + 4, rect.Y + (rect.Height - UiCanvas.GlyphRows * 2) / 2, 2, Theme.Text);
        if (focused)
        {
            var caretX = rect.X + 4 + display.Length * (UiCanvas.GlyphCols + 1) * 2;
            if (caretX < rect.Right - 4)
            {
                _ui.Fill(new Rectangle(caretX, rect.Y + 4, 2, rect.Height - 8), Theme.Gold);
            }
        }

        if (focused)
        {
            if (_input.Pressed(Keys.Back))
            {
                value = value.Length > 0 ? value[..^1] : value;
            }
            if (_input.Pressed(Keys.Delete))
            {
                value = string.Empty;
            }
            foreach (var c in _input.TextInput)
            {
                if (c >= 32 && c < 127)
                {
                    value += c;
                }
            }
        }
        return value;
    }

    // ------------------------------------------------------------------
    // Tables / scrolling lists
    // ------------------------------------------------------------------

    /// <summary>
    /// Ruled table: shadow header, zebra rows, highlight on
    /// <paramref name="selectedRow"/>. Returns the row clicked this frame,
    /// or -1. Rows that do not fit below the header are clipped.
    /// </summary>
    public int DrawTable(string[] headers, string[][] rows, Rectangle rect, int selectedRow = -1)
    {
        var headerHeight = 20;
        var rowHeight = 18;
        var headerRect = new Rectangle(rect.X, rect.Y, rect.Width, headerHeight);
        _ui.Fill(headerRect, Theme.Shadow);
        DrawColumns(headerRect, headers, Theme.Gold, headerHeight);

        var clickedRow = -1;
        for (var row = 0; row < rows.Length; row++)
        {
            var y = rect.Y + headerHeight + row * rowHeight;
            if (y + rowHeight > rect.Bottom)
            {
                break;
            }
            var rowRect = new Rectangle(rect.X, y, rect.Width, rowHeight);
            if (row == selectedRow)
            {
                _ui.Fill(rowRect, Theme.SelectedBackground);
            }
            else if (row % 2 == 1)
            {
                _ui.Fill(rowRect, Theme.ParchmentDark);
            }
            var color = row == selectedRow ? Theme.SelectedText : Theme.Ink;
            DrawColumns(rowRect, rows[row], color, rowHeight);
            if (Clicked(rowRect) && clickedRow < 0)
            {
                clickedRow = row;
            }
        }
        _ui.Fill(new Rectangle(rect.X, rect.Bottom - 2, rect.Width, 2), Theme.Ink);
        return clickedRow;
    }

    private void DrawColumns(Rectangle rowRect, string[] cells, Color color, int rowHeight)
    {
        var colCount = Math.Max(1, cells.Length);
        var colWidth = rowRect.Width / colCount;
        for (var column = 0; column < cells.Length; column++)
        {
            var text = cells[column] ?? string.Empty;
            var maxChars = Math.Max(1, (colWidth - 8) / (UiCanvas.GlyphCols + 1));
            if (text.Length > maxChars)
            {
                text = text[..maxChars] + "…";
            }
            _ui.DrawText(text, rowRect.X + 8 + column * colWidth, rowRect.Y + (rowHeight - UiCanvas.GlyphRows) / 2, 1, color);
        }
    }

    /// <summary>
    /// Vertical scrollbar at (x, y) of the given height.
    /// <paramref name="first"/> is the index of the first visible row of
    /// <paramref name="total"/> rows, <paramref name="view"/> visible.
    /// Wheel, click-to-jump and thumb drag all move it.
    /// Returns the new <c>first</c>.
    /// </summary>
    public int DrawScrollbar(int x, int y, int height, int view, int total, int first)
    {
        if (total <= view)
        {
            return 0;
        }
        first = Math.Clamp(first, 0, total - view);

        var thumbHeight = Math.Max(12, (int)((float)view / total * height));
        var travel = height - thumbHeight;
        var thumbY = y + (int)((float)travel * first / (total - view));
        var thumb = new Rectangle(x + 1, thumbY, 6, thumbHeight);
        var track = new Rectangle(x, y, 8, height);

        var wheel = _input.Mouse.ScrollWheelValue - _input.PreviousMouse.ScrollWheelValue;
        if (wheel != 0)
        {
            first = Math.Clamp(first - wheel * 2, 0, total - view);
        }
        if (_input.LeftClicked() && _input.Inside(thumb))
        {
            _scrollDragging = true;
            _scrollGrabDelta = _input.MouseCanvas.Y - thumbY;
        }
        if (_input.LeftClicked() && _input.Inside(track) && !_input.Inside(thumb))
        {
            first = Math.Clamp((int)Math.Round((_input.MouseCanvas.Y - y - thumbHeight / 2f) * (total - view) / travel), 0, total - view);
        }
        if (_scrollDragging && _input.Mouse.LeftButton == ButtonState.Pressed)
        {
            first = Math.Clamp((int)Math.Round((_input.MouseCanvas.Y - _scrollGrabDelta - y) * (total - view) / (float)travel), 0, total - view);
        }
        if (_scrollDragging && _input.Mouse.LeftButton == ButtonState.Released)
        {
            _scrollDragging = false;
        }

        _ui.Fill(track, Theme.ParchmentDark);
        _ui.Fill(new Rectangle(x, y, 2, height), Theme.InkSoft);
        _ui.Fill(new Rectangle(x + 6, y, 2, height), Theme.InkSoft);
        _ui.Fill(thumb, Theme.Gold);
        return first;
    }

    // ------------------------------------------------------------------
    // Toast
    // ------------------------------------------------------------------

    /// <summary>Show a transient bottom message ("Enregistré", "Exporté", …).</summary>
    public void DrawToast(string text) => _ui.ShowToast(text);
}
