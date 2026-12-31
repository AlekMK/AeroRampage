using AeroRampage.Input;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace AeroRampage.Menu;

public enum PauseAction { None, Resume, Quit }

/// <summary>Shown over a frozen stage: carry on, or go back to the title screen.</summary>
public sealed class PauseScreen
{
    private static readonly string[] Labels = ["RESUME", "MAIN MENU"];
    private int _selected;

    public void Open() => _selected = 0;

    /// <param name="click">A click in game units, if there was one.</param>
    public PauseAction Update(MenuInput input, Point? click)
    {
        if (input.Pause) return PauseAction.Resume;
        if (input.Up || input.Down) _selected = 1 - _selected;

        if (click is { } point)
            for (var i = 0; i < Labels.Length; i++)
                if (Button(i).Contains(point))
                    return ActionOf(i);

        return input.Confirm ? ActionOf(_selected) : PauseAction.None;
    }

    public void Draw(SpriteBatch spriteBatch, Texture2D pixel)
    {
        spriteBatch.Draw(pixel, new Rectangle(0, 0, 480, 270), Color.Black * 0.55f);
        PixelText.DrawCentered(spriteBatch, pixel, "PAUSED", 240, 80, 5, Color.White);

        for (var i = 0; i < Labels.Length; i++)
        {
            var button = Button(i);
            var color = i == _selected ? Color.Gold : Color.White;
            spriteBatch.Draw(pixel, button, i == _selected ? Color.Gold : Color.SlateGray);
            button.Inflate(-1, -1);
            spriteBatch.Draw(pixel, button, new Color(10, 18, 36));
            PixelText.DrawCentered(spriteBatch, pixel, Labels[i], button.Center.X, button.Y + 3, 2, color);
        }
    }

    private static Rectangle Button(int index) => new(168, 140 + index * 26, 144, 18);

    private static PauseAction ActionOf(int index) =>
        index == 0 ? PauseAction.Resume : PauseAction.Quit;
}
