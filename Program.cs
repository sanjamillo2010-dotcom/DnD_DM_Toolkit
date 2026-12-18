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
        base.Initialize();
    }

    protected override void Update(GameTime gameTime)
    {
        var keyboard = Keyboard.GetState();
        var input = new InputState { Keyboard = keyboard, PreviousKeyboard = _previousKeyboard };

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

        _screens.Update(input);
        _previousKeyboard = keyboard;
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        _canvas.Begin();
        _screens.Draw(_canvas);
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
