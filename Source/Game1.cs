using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Pong.Screens;

namespace Pong;

public class Game1 : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    private GameplayScreen _gameplayScreen;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        Rectangle screen = GraphicsDevice.Viewport.Bounds;

        _gameplayScreen = new GameplayScreen();
        _gameplayScreen.LoadContent(Content, screen);
    }

    protected override void Update(GameTime gameTime)
    {
        Rectangle screen = GraphicsDevice.Viewport.Bounds;
        KeyboardState keyboard = Keyboard.GetState();
        GamePadState gamePad = GamePad.GetState(PlayerIndex.One);
        float frameDeltaSeconds = (float)gameTime.ElapsedGameTime.TotalSeconds;

        HandleExitGame(keyboard, gamePad);
        _gameplayScreen.Update(frameDeltaSeconds, keyboard, screen);

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);
        _spriteBatch.Begin();

        _gameplayScreen.Draw(_spriteBatch, GraphicsDevice.Viewport.Bounds);

        _spriteBatch.End();
        base.Draw(gameTime);
    }

    private void HandleExitGame(KeyboardState keyboard, GamePadState gamePad)
    {
        bool isBackPressed = gamePad.Buttons.Back == ButtonState.Pressed;
        bool isEscapePressed = keyboard.IsKeyDown(Keys.Escape);
        bool shouldExitGame = isBackPressed || isEscapePressed;

        if (shouldExitGame) Exit();
    }
}
