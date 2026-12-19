using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Pong.Utils;

public static class DrawArena
{
    public static void VerticalDivider(
        Texture2D segmentTexture,
        Color color,
        Rectangle bounds,
        int segmentSize,
        int verticalStep,
        SpriteBatch spriteBatch
    )
    {
        int centerX = bounds.Width / 2;
        int startVerticalPosition = 5;

        for (
            int verticalPosition = startVerticalPosition;
            verticalPosition < bounds.Height;
            verticalPosition += verticalStep
        )
        {
            Rectangle segmentRectangle = new(
                centerX - segmentSize / 2,
                verticalPosition,
                segmentSize,
                segmentSize
            );
            spriteBatch.Draw(segmentTexture, segmentRectangle, color);
        }
    }
}
