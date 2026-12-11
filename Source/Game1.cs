using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Pong;

public class Game1 : Microsoft.Xna.Framework.Game
{
    // Pixels pear second
    private const float BatSpeedPS = 400f;
    private const float BallSpeedPS = 300f;

    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    private Texture2D _batTexture;
    private Texture2D _ballTexture;

    private SpriteFont _scoreFont;
    private SoundEffect _hitSound;

    private Vector2 _leftBat;
    private Vector2 _rightBat;
    private Vector2 _ballPosition;
    private Vector2 _ballVelocity;

    private int _leftScore;
    private int _rightScore;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        // TODO: Add your initialization logic here

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        // TODO: use this.Content to load your game content here
        _batTexture = Content.Load<Texture2D>("bat");
        _ballTexture = Content.Load<Texture2D>("ball");

        Rectangle screen = GraphicsDevice.Viewport.Bounds;
        float initialBatY = (screen.Height - _batTexture.Height) / 2f;
        _leftBat = new Vector2(20, initialBatY); // 20px a direita da lateral esquerda
        _rightBat = new Vector2(screen.Width - 20 - _batTexture.Width, initialBatY); // 20px a esquerda da lateral direita
        _scoreFont = Content.Load<SpriteFont>("Fonts/Score");
        _hitSound = Content.Load<SoundEffect>("hit");

        ResetBall(1, screen);
    }

    protected override void Update(GameTime gameTime)
    {
        Rectangle screen = GraphicsDevice.Viewport.Bounds;
        KeyboardState keyboard = Keyboard.GetState();
        GamePadState gamePad = GamePad.GetState(PlayerIndex.One);
        float frameDeltaSeconds = (float)gameTime.ElapsedGameTime.TotalSeconds;



        HandleExitGame(keyboard, gamePad);

        HandleMoveBat(ref _leftBat, keyboard, Keys.W, Keys.S, frameDeltaSeconds, screen);
        HandleMoveBat(ref _rightBat, keyboard, Keys.Up, Keys.Down, frameDeltaSeconds, screen);

        HandleMoveBall(frameDeltaSeconds, screen);
        HandleBatHitBall();

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);

        _spriteBatch.Begin();

        DrawVerticalDivider();
        DrawScore();

        _spriteBatch.Draw(_batTexture, _leftBat, Color.White);
        _spriteBatch.Draw(_batTexture, _rightBat, Color.White);
        _spriteBatch.Draw(_ballTexture, _ballPosition, Color.White);

        _spriteBatch.End();

        base.Draw(gameTime);
    }

    // My methods ---------------------------

    private void DrawVerticalDivider()
    {
        int middleScreenX = GraphicsDevice.Viewport.Width / 2;
        for (int y = 5; y < GraphicsDevice.Viewport.Height; y += 20)
        {
            _spriteBatch.Draw(_ballTexture, new Rectangle(middleScreenX - 4, y, 8, 8), Color.White * 0.2f);
        }
    }

    private void DrawScore()
    {
        string score = $"{_leftScore}    {_rightScore}";
        Vector2 scoreSize = _scoreFont.MeasureString(score);
        Vector2 scorePosition = new((GraphicsDevice.Viewport.Width - scoreSize.X) / 2, 20);
        _spriteBatch.DrawString(_scoreFont, score, scorePosition, Color.White);
    }

    private void HandleExitGame(
        KeyboardState keyboard,
        GamePadState gamePad
    )
    {
        bool isBackPressed = gamePad.Buttons.Back == ButtonState.Pressed;
        bool isEscapePressed = keyboard.IsKeyDown(Keys.Escape);
        bool shouldExitGame = isBackPressed || isEscapePressed;
        if (shouldExitGame) Exit();
    }

    private void HandleMoveBat(
        ref Vector2 batVector,
        KeyboardState keyboard,
        Keys upKey,
        Keys downKey,
        float frameDeltaSeconds,
        Rectangle screen
    )
    {
        float GetDirection()
        {
            if (keyboard.IsKeyDown(upKey)) return -1;
            if (keyboard.IsKeyDown(downKey)) return 1;
            return 0;
        }
        float direction = GetDirection();

        float nextBatY = batVector.Y + (direction * BatSpeedPS * frameDeltaSeconds);
        float clampedNextBatY = MathHelper.Clamp(nextBatY, 0, screen.Height - _batTexture.Height);
        batVector.Y = clampedNextBatY;
    }

    private void ResetBall(int direction, Rectangle screen)
    {
        Vector2 screenCenter = new Vector2(
                screen.Width - _ballTexture.Width,
                screen.Height - _ballTexture.Height
            ) / 2f
        ;

        _ballPosition = screenCenter;

        float horizontalVelocity = direction * BallSpeedPS;
        float verticalVelocity = (Random.Shared.NextSingle() - 0.5f) * BallSpeedPS;

        _ballVelocity = new Vector2(horizontalVelocity, verticalVelocity);

        // Play the sound one octave lower for each serve.
        _hitSound.Play(1f, -1f, 0f);
    }

    private void HandleMoveBall(
        float frameDeltaSeconds,
        Rectangle screen
    )
    {
        Vector2 nextBallPosition = (_ballVelocity * frameDeltaSeconds) + _ballPosition;
        _ballPosition = nextBallPosition;

        bool ballHitVerticalBounds =
            (_ballPosition.Y < 0 && _ballVelocity.Y < 0) ||
            (_ballPosition.Y > screen.Height - _ballTexture.Height && _ballVelocity.Y > 0)
        ;
        if (ballHitVerticalBounds)
        {
            _hitSound.Play(0.5f, -0.5f, 0f); // Half volume, lower pitch.
            _ballVelocity.Y = -_ballVelocity.Y;
        }

        bool ballHitLeftBound = _ballPosition.X < -_ballTexture.Width;
        if (ballHitLeftBound)
        {
            _rightScore++;
            ResetBall(-1, screen);
            return;
        }

        bool ballHitRightBound = _ballPosition.X > screen.Width;
        if (ballHitRightBound)
        {
            ResetBall(1, screen);
            _leftScore++;
        }
    }

    private static Rectangle GetHitbox(Vector2 position, Texture2D texture)
    {
        return new Rectangle((int)position.X, (int)position.Y, texture.Width, texture.Height);
    }

    private void HandleBatHitBall()
    {
        Vector2 CalculateBallVelocityAfterBatHits(Vector2 bat)
        {
            float reboundedVelocityX = -_ballVelocity.X * 1.05f;

            float ballCenterY = _ballPosition.Y + (_ballTexture.Height / 2f);
            float batCenterY = bat.Y + (_batTexture.Height / 2f);
            float verticalVelocityBasedOnHitPosition = (ballCenterY - batCenterY) * 6f;

            return new Vector2(reboundedVelocityX, verticalVelocityBasedOnHitPosition);
        }

        Rectangle ballHitbox = GetHitbox(_ballPosition, _ballTexture);

        bool leftBatHitBall =
            _ballVelocity.X < 0 &&
            ballHitbox.Intersects(GetHitbox(_leftBat, _batTexture));

        if (leftBatHitBall)
        {
            _hitSound.Play();
            _ballVelocity = CalculateBallVelocityAfterBatHits(_leftBat);
            return;
        }

        bool rightBatHitBall =
            _ballVelocity.X > 0 &&
            ballHitbox.Intersects(GetHitbox(_rightBat, _batTexture));

        if (rightBatHitBall)
        {
            _hitSound.Play();
            _ballVelocity = CalculateBallVelocityAfterBatHits(_rightBat);
        }
    }
}
