using Microsoft.Xna.Framework;

namespace Pong.Utils;

public static class Alignment
{
    public static Vector2 CenteredIn(
        Rectangle bounds, Vector2 size
    )
    {
        return new Vector2(
            bounds.Width - size.X,
            bounds.Height - size.Y
        ) / 2;
    }

    public static float CenteredHorizontallyIn(
        Rectangle bounds, float width
    )
    {
        return (bounds.Width - width) / 2;
    }
}
