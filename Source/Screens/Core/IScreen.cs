using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Pong.Screens;

public interface IScreen
{
    void LoadContent(ContentManager content, Rectangle screen);
    void Update(float frameDeltaSeconds, KeyboardState keyboard, Rectangle screen);
    void Draw(SpriteBatch spriteBatch, Rectangle screen);
}
