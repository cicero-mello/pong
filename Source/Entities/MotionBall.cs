using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Pong.Enums;
using Pong.Utils;

namespace Pong.Entities;

public class MotionBall(
    Texture2D texture,
    Vector2 initialPosition,
    float speed = MotionBall.DefaultSpeed
)
{
    public const float DefaultSpeed = 300f;

    private Vector2 _velocityBeforeStop;

    public Vector2 Position { get; private set; } = initialPosition;
    public Vector2 Velocity { get; private set; }

    public Rectangle Bounds => Hitbox.From(Position, texture);

    // -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- --

    public void Update(float frameDeltaSeconds)
    {
        Position += Velocity * frameDeltaSeconds;
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(texture, Position, Color.White);
    }

    // -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- --

    public void Start(
        HorizontalDirection horizontalDirection = HorizontalDirection.Right,
        Vector2? position = null
    )
    {
        if (position.HasValue) Position = position.Value;

        float horizontalVelocity = (int)horizontalDirection * speed;
        float verticalVelocity = (Random.Shared.NextSingle() - 0.5f) * speed;
        Velocity = new Vector2(horizontalVelocity, verticalVelocity);
    }

    public void Stop()
    {
        _velocityBeforeStop = Velocity;
        Velocity = Vector2.Zero;
    }

    public void Resume()
    {
        Velocity = _velocityBeforeStop;
    }

    public void ReboundVertical()
    {
        Velocity = new Vector2(Velocity.X, -Velocity.Y);
    }

    public void ReboundHorizontal()
    {
        Velocity = new Vector2(-Velocity.X, Velocity.Y);
    }

    public void Accelerate(float multiplier)
    {
        Velocity *= multiplier;
    }

    public void SetVerticalVelocity(float verticalVelocity)
    {
        Velocity = new Vector2(Velocity.X, verticalVelocity);
    }

    public void SetVelocity(Vector2 velocity)
    {
        Velocity = velocity;
    }
}
