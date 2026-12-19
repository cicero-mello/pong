using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Pong.Utils;

public static class DrawText
{
    public static void CenteredHorizontally(
        string text,
        SpriteFont font,
        Color color,
        Rectangle bounds,
        float verticalPosition,
        SpriteBatch spriteBatch
    )
    {
        Vector2 textSize = font.MeasureString(text);
        float horizontalPosition = Alignment.CenteredHorizontallyIn(bounds, textSize.X);
        spriteBatch.DrawString(
            font,
            text,
            new Vector2(horizontalPosition, verticalPosition),
            color
        );
    }
}
