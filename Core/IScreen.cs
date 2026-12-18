using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Toolkit.Core;

/// <summary>
/// A screen is anything that reacts to input and paints itself on the canvas.
/// Phase 0 keeps the contract small; phases 1+ extend the canvas, not this.
/// </summary>
public interface IScreen
{
    void Update(InputState input);
    void Draw(Ui.UiCanvas canvas);
}
