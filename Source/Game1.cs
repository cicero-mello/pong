using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Pong.Screens;

namespace Pong;

public class Game1 : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private ScreenManager _screenManager;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _screenManager = new ScreenManager(Content, GraphicsDevice);

        ShowMenu();
    }

    protected override void Update(GameTime gameTime)
    {
        KeyboardState keyboard = Keyboard.GetState();
        float frameDeltaSeconds = (float)gameTime.ElapsedGameTime.TotalSeconds;

        _screenManager.Update(frameDeltaSeconds, keyboard);

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);
        _spriteBatch.Begin();

        _screenManager.Draw(_spriteBatch);

        _spriteBatch.End();
        base.Draw(gameTime);
    }

    private void ShowMenu()
    {
        MenuScreen menu = new([
            new MenuScreenItem("1 Player (vs Bot)", () => _screenManager.ChangeScreen(new SinglePlayerScreen(ShowMenu))),
            new MenuScreenItem("2 Players (Local)", () => _screenManager.ChangeScreen(new LocalPVPScreen(ShowMenu))),
            new MenuScreenItem("Quit", Exit)
        ]);
        _screenManager.ChangeScreen(menu);
    }
}
