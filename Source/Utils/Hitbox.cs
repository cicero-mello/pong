using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Pong.Utils;

public static class Hitbox
{
    public static Rectangle From(Vector2 position, Texture2D texture)
    {
        return new Rectangle(
            (int)position.X,
            (int)position.Y,
            texture.Width,
            texture.Height
        );
    }
}
