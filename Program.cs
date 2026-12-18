using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Toolkit.Core;

namespace Toolkit;

public class MainGame : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private Ui.UiCanvas _canvas = null!;
    private Core.ScreenManager _screens = null!;
    private KeyboardState _previousKeyboard;
    private MouseState _previousMouse;
    private string _textInput = string.Empty;

    public MainGame()
    {
        _graphics = new GraphicsDeviceManager(this);
        _graphics.PreferredBackBufferWidth = 1280;
        _graphics.PreferredBackBufferHeight = 720;
        _graphics.IsFullScreen = false;

        Window.Title = "Boîte à Outils du MJ";
        Window.AllowUserResizing = true;
    }

    protected override void Initialize()
    {
        _canvas = new Ui.UiCanvas(GraphicsDevice);
        _screens = new Core.ScreenManager(_canvas);
        Window.TextInput += (_, e) => _textInput += e.Character;
        base.Initialize();
    }

    protected override void Update(GameTime gameTime)
    {
        var keyboard = Keyboard.GetState();
        var mouse = Mouse.GetState();

        // Un-project the window-pixel mouse position through the letterbox
        // transform into 1280×720 canvas coordinates (same math as Begin).
        var viewport = GraphicsDevice.Viewport;
        var scale = Math.Min(viewport.Width / (float)Ui.UiCanvas.CanvasWidth, viewport.Height / (float)Ui.UiCanvas.CanvasHeight);
        var offset = new Vector2(
            (viewport.Width - Ui.UiCanvas.CanvasWidth * scale) / 2f,
            (viewport.Height - Ui.UiCanvas.CanvasHeight * scale) / 2f);
        var mouseCanvas = scale > 0
            ? new Vector2((mouse.Position.X - offset.X) / scale, (mouse.Position.Y - offset.Y) / scale)
            : Vector2.Zero;

        var input = new InputState
        {
            Keyboard = keyboard,
            PreviousKeyboard = _previousKeyboard,
            Mouse = mouse,
            PreviousMouse = _previousMouse,
            MouseCanvas = mouseCanvas,
            TextInput = _textInput,
        };
        _textInput = string.Empty;

        // Esc = back; at the menu, Esc quits.
        if (input.Pressed(Keys.Escape))
        {
            if (_screens.CanGoBack)
            {
                _screens.Pop();
            }
            else
            {
                Exit();
            }
        }

        _canvas.Update((float)gameTime.ElapsedGameTime.TotalSeconds);
        _canvas.Widgets.Bind(input);
        _screens.Update(input);
        _previousKeyboard = keyboard;
        _previousMouse = mouse;
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        _canvas.Begin();
        _screens.Draw(_canvas);
        _canvas.DrawToast();
        _canvas.End();
        base.Draw(gameTime);
    }
}

public static class Program
{
    [STAThread]
    public static void Main()
    {
        using var game = new MainGame();
        game.Run();
    }
}
