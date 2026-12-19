using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Pong.Entities;
using Pong.Enums;
using Pong.Utils;

namespace Pong.Screens;

public class SinglePlayerScreen(Action onBackToMenu) : IScreen
{
    private readonly KeyboardTracker _keyboardTracker = new();
    private Texture2D _batTexture;
    private Texture2D _ballTexture;
    private SpriteFont _scoreFont;
    private SoundEffect _hitSound;

    private Bat _playerBat;
    private Bat _botBat;
    private MotionBall _motionBall;

    private int _playerScore;
    private int _botScore;

    private const int ScreenPadding = 20;

    // -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- --

    public void LoadContent(ContentManager content, Rectangle screen)
    {
        _batTexture = content.Load<Texture2D>("bat");
        _ballTexture = content.Load<Texture2D>("ball");
        _scoreFont = content.Load<SpriteFont>("Fonts/Score");
        _hitSound = content.Load<SoundEffect>("hit");

        float initialBatY = (screen.Height - _batTexture.Height) / 2;
        _playerBat = new Bat(_batTexture, new Vector2(20, initialBatY));
        _botBat = new Bat(_batTexture, new Vector2(screen.Width - ScreenPadding - _batTexture.Width, initialBatY));

        Vector2 centeredBallPosition = Alignment.CenteredIn(
            screen,
            new Vector2(_ballTexture.Width, _ballTexture.Height)
        );
        _motionBall = new MotionBall(_ballTexture, centeredBallPosition);
        _motionBall.Start(HorizontalDirection.Left);
    }

    public void Update(float frameDeltaSeconds, KeyboardState keyboard, Rectangle screen)
    {
        _keyboardTracker.Update(keyboard);
        _motionBall.Update(frameDeltaSeconds);
        UpdatePlayerBat(keyboard, frameDeltaSeconds, screen);
        UpdateBotBat(frameDeltaSeconds, screen);

        HandleBallHitVerticalBounds(screen);
        HandleGoal(screen);
        HandleBatHitBall();
        HandleBackToMenu();
    }

    public void Draw(SpriteBatch spriteBatch, Rectangle screen)
    {
        DrawScore(spriteBatch, screen);
        DrawVerticalDivider(spriteBatch, screen);

        _playerBat.Draw(spriteBatch);
        _botBat.Draw(spriteBatch);
        _motionBall.Draw(spriteBatch);
    }

    // -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- --

    private void DrawVerticalDivider(SpriteBatch spriteBatch, Rectangle screen)
    {
        int dotSize = 4;
        int dotGap = 20;
        DrawArena.VerticalDivider(
            _ballTexture,
            Color.White * 0.2f,
            screen,
            dotSize,
            dotGap,
            spriteBatch
        );
    }

    private void DrawScore(SpriteBatch spriteBatch, Rectangle screen)
    {
        string score = $"{_playerScore}    {_botScore}";
        DrawText.CenteredHorizontally(
            score,
            _scoreFont,
            Color.White,
            screen,
            ScreenPadding,
            spriteBatch
        );
    }

    private void UpdatePlayerBat(KeyboardState keyboard, float frameDeltaSeconds, Rectangle screen)
    {
        bool moveUp = keyboard.IsKeyDown(Keys.W) || keyboard.IsKeyDown(Keys.Up);
        bool moveDown = keyboard.IsKeyDown(Keys.S) || keyboard.IsKeyDown(Keys.Down);
        if (moveUp == moveDown) return;

        VerticalDirection direction = moveUp ?
            VerticalDirection.Up :
            VerticalDirection.Down
        ;
        _playerBat.Move(direction, frameDeltaSeconds, screen);
    }

    private void UpdateBotBat(float frameDeltaSeconds, Rectangle screen)
    {
        float ballVerticalPosition = _motionBall.Bounds.Center.Y;
        float botBatVerticalPosition = _botBat.Bounds.Center.Y;
        float verticalDelta = botBatVerticalPosition - ballVerticalPosition;

        if (Math.Abs(verticalDelta) < 5f) return;

        VerticalDirection moveDirection = verticalDelta > 0f
            ? VerticalDirection.Up
            : VerticalDirection.Down;

        _botBat.Move(moveDirection, frameDeltaSeconds, screen);
    }

    private void HandleBallHitVerticalBounds(Rectangle screen)
    {
        bool hitTopOrBottom =
            (_motionBall.Position.Y < 0 && _motionBall.Velocity.Y < 0) ||
            (_motionBall.Position.Y > screen.Height - _ballTexture.Height && _motionBall.Velocity.Y > 0)
        ;

        if (hitTopOrBottom)
        {
            _hitSound.Play(0.5f, -0.5f, 0f);
            _motionBall.ReboundVertical();
        }
    }

    private void HandleGoal(Rectangle screen)
    {
        Vector2 centeredBallPosition = Alignment.CenteredIn(
            screen, new Vector2(_ballTexture.Width, _ballTexture.Height)
        );

        bool playerScored = _motionBall.Position.X > screen.Width;
        if (playerScored)
        {
            _playerScore++;
            _motionBall.Start(HorizontalDirection.Left, centeredBallPosition);
            _hitSound.Play(1f, 0.5f, 0f);
            return;
        }

        bool botScored = _motionBall.Position.X < -_ballTexture.Width;
        if (botScored)
        {
            _botScore++;
            _motionBall.Start(HorizontalDirection.Right, centeredBallPosition);
            _hitSound.Play(1f, 0.5f, 0f);
        }
    }

    private void HandleBatHitBall()
    {
        Rectangle ballHitbox = Hitbox.From(_motionBall.Position, _ballTexture);
        Rectangle playerBatHitbox = Hitbox.From(_playerBat.Position, _playerBat.Texture);
        Rectangle botBatHitbox = Hitbox.From(_botBat.Position, _botBat.Texture);

        bool playerBatHitBall =
            _motionBall.Velocity.X < 0 &&
            ballHitbox.Intersects(playerBatHitbox)
        ;
        if (playerBatHitBall)
        {
            _hitSound.Play();
            _motionBall.SetVelocity(CalculateReboundVelocity(_playerBat));
            return;
        }

        bool botBatHitBall =
            _motionBall.Velocity.X > 0 &&
            ballHitbox.Intersects(botBatHitbox)
        ;
        if (botBatHitBall)
        {
            _hitSound.Play();
            _motionBall.SetVelocity(CalculateReboundVelocity(_botBat));
        }
    }

    private Vector2 CalculateReboundVelocity(Bat bat)
    {
        float reboundedX = -_motionBall.Velocity.X * 1.05f;
        float ballCenterY = _motionBall.Bounds.Center.Y;
        float verticalVelocity = (ballCenterY - bat.CenterY) * 6f;

        return new Vector2(reboundedX, verticalVelocity);
    }

    private void HandleBackToMenu()
    {
        bool isEscPressed = _keyboardTracker.JustPressed(Keys.Escape);
        if (isEscPressed) onBackToMenu();
    }
}
