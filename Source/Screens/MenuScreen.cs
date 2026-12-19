using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Pong.Utils;

namespace Pong.Screens;

public record MenuScreenItem(string Text, Action Action);

public class MenuScreen(MenuScreenItem[] options) : IScreen
{
    private SpriteFont _font;
    private int _selectedOptionIndex;
    private readonly KeyboardTracker _keyboardTracker = new();

    // -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- --

    public void LoadContent(ContentManager content, Rectangle screen)
    {
        _font = content.Load<SpriteFont>("Fonts/Score");
    }

    public void Update(float frameDeltaSeconds, KeyboardState keyboard, Rectangle screen)
    {
        _keyboardTracker.Update(keyboard);
        HandleNavigation();
    }

    public void Draw(SpriteBatch spriteBatch, Rectangle screen)
    {
        DrawCenteredText(spriteBatch, "PONG", screen, 100f, Color.White);

        float startY = screen.Height / 2f;
        for (int i = 0; i < options.Length; i++)
        {
            bool isSelected = i == _selectedOptionIndex;
            string label = isSelected ? $"> {options[i].Text} <" : options[i].Text;
            Color color = isSelected ? Color.White : Color.Gray;

            DrawCenteredText(spriteBatch, label, screen, startY + (i * 50f), color);
        }
    }

    // -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- --

    private void HandleNavigation()
    {
        bool moveUp = _keyboardTracker.JustPressedAny([Keys.Up, Keys.W]);
        bool moveDown = _keyboardTracker.JustPressedAny([Keys.Down, Keys.S]);
        bool confirm = _keyboardTracker.JustPressedAny([Keys.Space, Keys.Enter]);

        if (moveUp)
        {
            _selectedOptionIndex = (_selectedOptionIndex - 1 + options.Length) % options.Length;
            return;
        }

        if (moveDown)
        {
            _selectedOptionIndex = (_selectedOptionIndex + 1) % options.Length;
            return;
        }

        if (confirm) options[_selectedOptionIndex].Action();
    }

    private void DrawCenteredText(SpriteBatch spriteBatch, string text, Rectangle screen, float y, Color color)
    {
        Vector2 size = _font.MeasureString(text);
        float x = Alignment.CenteredHorizontallyIn(screen, size.X);
        spriteBatch.DrawString(_font, text, new Vector2(x, y), color);
    }
}
