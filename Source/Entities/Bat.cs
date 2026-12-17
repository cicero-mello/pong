using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Pong.Enums;
using Pong.Utils;

namespace Pong.Entities;

public class Bat(
    Texture2D texture,
    Vector2 initialPosition,
    float speed = Bat.DefaultSpeed
)
{
    public const float DefaultSpeed = 400f;

    public Vector2 Position { get; private set; } = initialPosition;
    public Texture2D Texture { get; } = texture;

    public Rectangle Bounds => Hitbox.From(Position, Texture);
    public float CenterY => Position.Y + (Texture.Height / 2f);

    // -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- --

    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(Texture, Position, Color.White);
    }

    // -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- --

    public void Move(VerticalDirection direction, float frameDeltaSeconds, Rectangle screen)
    {
        float nextY = Position.Y + ((int)direction * speed * frameDeltaSeconds);
        float clampedY = MathHelper.Clamp(nextY, 0, screen.Height - Texture.Height);

        Position = new Vector2(Position.X, clampedY);
    }
}
