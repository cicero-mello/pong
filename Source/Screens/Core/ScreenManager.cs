using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Pong.Screens;

public class ScreenManager(ContentManager content, GraphicsDevice graphicsDevice)
{
    private IScreen _currentScreen;

    // -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- --

    public void Update(float frameDeltaSeconds, KeyboardState keyboard)
    {
        _currentScreen.Update(frameDeltaSeconds, keyboard, graphicsDevice.Viewport.Bounds);
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        _currentScreen.Draw(spriteBatch, graphicsDevice.Viewport.Bounds);
    }

    // -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- --

    public void ChangeScreen(IScreen nextScreen)
    {
        _currentScreen = nextScreen;
        _currentScreen.LoadContent(content, graphicsDevice.Viewport.Bounds);
    }
}
