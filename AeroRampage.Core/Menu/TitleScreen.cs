using System;
using AeroRampage.Input;
using AeroRampage.Players;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace AeroRampage.Menu;

public enum MenuAction { None, Continue, Start, Exit }

/// <summary>The starting page: pick an aircraft, then continue, start or leave.</summary>
public sealed class TitleScreen
{
    private const int CardWidth = 144;
    private const int CardTop = 40;
    private const int CardHeight = 170;
    private const int ButtonTop = 218;
    private const int ButtonHeight = 18;
    private const int TopSpriteHeight = 80;

    private static readonly MenuAction[] Actions = [MenuAction.Continue, MenuAction.Start, MenuAction.Exit];
    private static readonly string[] Labels = ["CONTINUE", "START", "EXIT"];

    private readonly AircraftDefinition[] _aircraft;
    private int _button = 1;
    private bool _onButtons; // which row the arrows move along: aircraft, or the buttons below
    private bool _canContinue;
    private string _status = "";

    public TitleScreen(AircraftDefinition[] aircraft) => _aircraft = aircraft;

    /// <summary>Index of the chosen aircraft.</summary>
    public int Selected { get; private set; }

    /// <param name="status">A line about the saved progress.</param>
    public void Open(int selected, bool canContinue, string status)
    {
        Selected = selected;
        _canContinue = canContinue;
        _status = status;
        _button = canContinue ? 0 : 1;
        _onButtons = false;
    }

    /// <param name="click">A click in game units, if there was one.</param>
    public MenuAction Update(MenuInput input, Point? click)
    {
        if (input.Back) return MenuAction.Exit;

        var count = _aircraft.Length;
        if (input.Up) _onButtons = false;
        if (input.Down) _onButtons = true;
        var step = (input.Right ? 1 : 0) - (input.Left ? 1 : 0);
        if (step != 0)
        {
            if (_onButtons) MoveButton(step);
            else Selected = (Selected + step + count) % count;
        }

        if (click is { } point)
        {
            for (var i = 0; i < count; i++)
                if (Card(i).Contains(point))
                {
                    Selected = i;
                    _onButtons = false;
                }
            for (var i = 0; i < Actions.Length; i++)
                if (Button(i).Contains(point) && Enabled(i))
                    return Actions[i];
        }

        if (!input.Confirm) return MenuAction.None;
        if (_onButtons) return Actions[_button];

        _onButtons = true; // confirming a plane goes on to the buttons
        return MenuAction.None;
    }

    /// <param name="topSprites">One top view per aircraft, in the same order.</param>
    public void Draw(SpriteBatch spriteBatch, Texture2D pixel, Texture2D[] topSprites)
    {
        spriteBatch.Draw(pixel, new Rectangle(0, 0, 480, 270), Color.Black * 0.35f);
        PixelText.DrawCentered(spriteBatch, pixel, "AERO RAMPAGE", 240, 12, 4, Color.White);

        for (var i = 0; i < _aircraft.Length; i++)
        {
            var aircraft = _aircraft[i];
            var card = Card(i);
            Box(spriteBatch, pixel, card,
                i != Selected ? Color.SlateGray : _onButtons ? Color.White : Color.Gold);
            PixelText.DrawCentered(spriteBatch, pixel, aircraft.Name, card.Center.X, card.Y + 6, 2,
                i == Selected ? Color.Gold : Color.White);

            var sprite = topSprites[i];
            var scale = TopSpriteHeight / (float)sprite.Height;
            spriteBatch.Draw(sprite, new Vector2(card.Center.X - sprite.Width * scale / 2, card.Y + 22),
                null, Color.White, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);

            PixelText.DrawCentered(spriteBatch, pixel, aircraft.Role, card.Center.X, card.Y + 110, 1,
                Color.LightSkyBlue);
            var ratings = aircraft.Ratings;
            Rating(spriteBatch, pixel, card, 0, "FIREPOWER", ratings.Firepower);
            Rating(spriteBatch, pixel, card, 1, "SPEED", ratings.Speed);
            Rating(spriteBatch, pixel, card, 2, "DEFENSE", ratings.Defense);
            Rating(spriteBatch, pixel, card, 3, "SPREAD", ratings.Spread);
        }

        for (var i = 0; i < Actions.Length; i++)
        {
            var button = Button(i);
            var focused = _onButtons && i == _button;
            Box(spriteBatch, pixel, button, focused ? Color.Gold : Color.SlateGray);
            PixelText.DrawCentered(spriteBatch, pixel, Labels[i], button.Center.X, button.Y + 4, 2,
                !Enabled(i) ? Color.Gray : focused ? Color.Gold : Color.White);
        }

        PixelText.DrawCentered(spriteBatch, pixel, _status, 240, 244, 1, Color.White);
        PixelText.DrawCentered(spriteBatch, pixel, "UP/DOWN: ROW  LEFT/RIGHT: CHOOSE  ENTER: OK",
            240, 258, 1, Color.LightGray);
    }

    private static Rectangle Card(int index) => new(12 + index * 156, CardTop, CardWidth, CardHeight);

    private static Rectangle Button(int index) => new(12 + index * 156, ButtonTop, CardWidth, ButtonHeight);

    private bool Enabled(int button) => Actions[button] != MenuAction.Continue || _canContinue;

    private void MoveButton(int step)
    {
        do _button = (_button + step + Actions.Length) % Actions.Length;
        while (!Enabled(_button));
    }

    private static void Box(SpriteBatch spriteBatch, Texture2D pixel, Rectangle area, Color edge)
    {
        spriteBatch.Draw(pixel, area, new Color(10, 18, 36) * 0.8f);
        spriteBatch.Draw(pixel, new Rectangle(area.X, area.Y, area.Width, 1), edge);
        spriteBatch.Draw(pixel, new Rectangle(area.X, area.Bottom - 1, area.Width, 1), edge);
        spriteBatch.Draw(pixel, new Rectangle(area.X, area.Y, 1, area.Height), edge);
        spriteBatch.Draw(pixel, new Rectangle(area.Right - 1, area.Y, 1, area.Height), edge);
    }

    private static void Rating(SpriteBatch spriteBatch, Texture2D pixel, Rectangle card, int row,
        string label, int value)
    {
        var y = card.Y + 124 + row * 11;
        PixelText.Draw(spriteBatch, pixel, label, card.X + 10, y, 1, Color.White);
        for (var i = 0; i < 5; i++)
            spriteBatch.Draw(pixel, new Rectangle(card.X + 72 + i * 13, y, 10, 5),
                i < value ? Color.DeepSkyBlue : Color.DimGray);
    }
}
