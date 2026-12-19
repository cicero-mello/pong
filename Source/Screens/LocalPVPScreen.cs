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

public class LocalPVPScreen(Action onBackToMenu) : IScreen
{
    private readonly KeyboardTracker _keyboardTracker = new();
    private Texture2D _batTexture;
    private Texture2D _ballTexture;
    private SpriteFont _scoreFont;
    private SoundEffect _hitSound;

    private Bat _leftBat;
    private Bat _rightBat;
    private MotionBall _motionBall;

    private int _leftScore;
    private int _rightScore;

    private const int ScreenPadding = 20;

    // -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- --

    public void LoadContent(ContentManager content, Rectangle screen)
    {
        _batTexture = content.Load<Texture2D>("bat");
        _ballTexture = content.Load<Texture2D>("ball");
        _scoreFont = content.Load<SpriteFont>("Fonts/Score");
        _hitSound = content.Load<SoundEffect>("hit");

        float initialBatY = (screen.Height - _batTexture.Height) / 2;
        _leftBat = new Bat(_batTexture, new Vector2(ScreenPadding, initialBatY));
        _rightBat = new Bat(
            _batTexture,
            new Vector2(screen.Width - ScreenPadding - _batTexture.Width, initialBatY)
        );

        Vector2 centeredBallPosition = Alignment.CenteredIn(
            screen,
            new Vector2(_ballTexture.Width, _ballTexture.Height)
        );
        _motionBall = new MotionBall(_ballTexture, centeredBallPosition);
        _motionBall.Start(HorizontalDirection.Right);
    }

    public void Update(float frameDeltaSeconds, KeyboardState keyboard, Rectangle screen)
    {
        _keyboardTracker.Update(keyboard);
        _motionBall.Update(frameDeltaSeconds);

        UpdateBat(_leftBat, keyboard, Keys.W, Keys.S, frameDeltaSeconds, screen);
        UpdateBat(_rightBat, keyboard, Keys.Up, Keys.Down, frameDeltaSeconds, screen);

        HandleBallHitVerticalBounds(screen);
        HandleGoal(screen);
        HandleBatHitBall();
        HandleBackToMenu();
    }

    public void Draw(SpriteBatch spriteBatch, Rectangle screen)
    {
        DrawScore(spriteBatch, screen);
        DrawVerticalDivider(spriteBatch, screen);

        _leftBat.Draw(spriteBatch);
        _rightBat.Draw(spriteBatch);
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
        string score = $"{_leftScore}    {_rightScore}";
        DrawText.CenteredHorizontally(
            score,
            _scoreFont,
            Color.White,
            screen,
            ScreenPadding,
            spriteBatch
        );
    }

    private void UpdateBat(
        Bat bat,
        KeyboardState keyboard,
        Keys upKey,
        Keys downKey,
        float frameDeltaSeconds,
        Rectangle screen
    )
    {
        bool moveUp = keyboard.IsKeyDown(upKey);
        bool moveDown = keyboard.IsKeyDown(downKey);
        if (moveUp == moveDown) return;

        VerticalDirection direction = moveUp ? VerticalDirection.Up : VerticalDirection.Down;
        bat.Move(direction, frameDeltaSeconds, screen);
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

        bool rightScored = _motionBall.Position.X < -_ballTexture.Width;
        if (rightScored)
        {
            _rightScore++;
            _motionBall.Start(HorizontalDirection.Left, centeredBallPosition);
            _hitSound.Play(1f, 0.5f, 0f);
            return;
        }

        bool leftScored = _motionBall.Position.X > screen.Width;
        if (leftScored)
        {
            _leftScore++;
            _motionBall.Start(HorizontalDirection.Right, centeredBallPosition);
            _hitSound.Play(1f, 0.5f, 0f);
        }
    }

    private void HandleBatHitBall()
    {
        Rectangle ballHitbox = Hitbox.From(_motionBall.Position, _ballTexture);
        Rectangle leftBatHitbox = Hitbox.From(_leftBat.Position, _leftBat.Texture);
        Rectangle rightBatHitbox = Hitbox.From(_rightBat.Position, _rightBat.Texture);

        bool leftBatHitBall =
            _motionBall.Velocity.X < 0 &&
            ballHitbox.Intersects(leftBatHitbox)
        ;
        if (leftBatHitBall)
        {
            _hitSound.Play();
            _motionBall.SetVelocity(CalculateReboundVelocity(_leftBat));
            return;
        }

        bool rightBatHitBall =
            _motionBall.Velocity.X > 0 &&
            ballHitbox.Intersects(rightBatHitbox)
        ;
        if (rightBatHitBall)
        {
            _hitSound.Play();
            _motionBall.SetVelocity(CalculateReboundVelocity(_rightBat));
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
