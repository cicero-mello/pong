using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Pong.Screens;

public interface IGameScreen
{
    void Update(float frameDeltaSeconds, Rectangle screen);
    void Draw(SpriteBatch spriteBatch, Rectangle screen);
}
