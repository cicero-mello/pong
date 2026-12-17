using Microsoft.Xna.Framework.Input;

namespace Pong.Utils;

public sealed class KeyboardTracker
{
    private KeyboardState _previous;
    private KeyboardState _current;

    public void Update(KeyboardState current)
    {
        _previous = _current;
        _current = current;
    }

    public bool JustPressed(Keys key) =>
        _current.IsKeyDown(key) && _previous.IsKeyUp(key)
    ;

    public bool JustPressedAny(Keys[] keys)
    {
        for (int i = 0; i < keys.Length; i++)
        {
            if (JustPressed(keys[i])) return true;
        }
        return false;
    }
}
