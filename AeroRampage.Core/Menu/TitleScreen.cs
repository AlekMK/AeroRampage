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
    private const int CardHeight = 156;
    private const int StageTop = 200;
    private const int StageHeight = 14;
    private const int ButtonTop = 218;
    private const int ButtonHeight = 18;
    private const int TopSpriteHeight = 66;
    private static readonly string[] StageNames = ["MOUNTAIN SKIES", "INDUSTRIAL MEGACITY"];
    private static readonly Rectangle StageBox = new(12, StageTop, 456, StageHeight);

    private static readonly MenuAction[] Actions = [MenuAction.Continue, MenuAction.Start, MenuAction.Exit];
    private static readonly string[] Labels = ["CONTINUE", "START", "EXIT"];

    private readonly AircraftDefinition[] _aircraft;
    // The arrows move over three columns: aircraft on top, buttons below. Between them is
    // a single wide stage picker, shown once there is more than one stage to pick.
    private enum Row { Aircraft, Stage, Buttons }

    private int _column;
    private Row _row;
    private int _unlocked = 1;
    private bool _canContinue;
    private string _status = "";

    public TitleScreen(AircraftDefinition[] aircraft) => _aircraft = aircraft;

    /// <summary>Index of the chosen aircraft.</summary>
    public int Selected { get; private set; }

    /// <summary>The stage START will fly, from 1.</summary>
    public int Stage { get; private set; } = 1;

    /// <param name="unlocked">How many stages can be picked.</param>
    /// <param name="status">A line about the saved progress.</param>
    public void Open(int selected, int unlocked, bool canContinue, string status)
    {
        Selected = selected;
        Stage = _unlocked = unlocked;
        _canContinue = canContinue;
        _status = status;
        _column = selected;
        _row = Row.Aircraft;
    }

    /// <param name="click">A click in game units, if there was one.</param>
    public MenuAction Update(MenuInput input, Point? click)
    {
        if (input.Back) return MenuAction.Exit;

        var count = _aircraft.Length;
        if (input.Up) _row = Step(_row, -1);
        if (input.Down) _row = Step(_row, 1);
        var turn = (input.Right ? 1 : 0) - (input.Left ? 1 : 0);
        if (_row == Row.Stage) Stage = (Stage - 1 + turn + _unlocked) % _unlocked + 1;
        else _column = (_column + turn + count) % count;
        // The plane under the cursor is the chosen one; it stays chosen below.
        if (_row == Row.Aircraft) Selected = _column;

        if (click is { } point)
        {
            for (var i = 0; i < count; i++)
                if (Card(i).Contains(point))
                {
                    Selected = _column = i;
                    _row = Row.Aircraft;
                }
            if (_unlocked > 1 && StageBox.Contains(point))
            {
                Stage = Stage % _unlocked + 1;
                _row = Row.Stage;
            }
            for (var i = 0; i < Actions.Length; i++)
                if (Button(i).Contains(point) && Enabled(i))
                    return Actions[i];
        }

        if (!input.Confirm) return MenuAction.None;
        if (_row == Row.Buttons) return Enabled(_column) ? Actions[_column] : MenuAction.None;

        _row = Step(_row, 1); // confirming a choice goes down
        return MenuAction.None;
    }

    private Row Step(Row row, int by)
    {
        var next = (Row)Math.Clamp((int)row + by, (int)Row.Aircraft, (int)Row.Buttons);
        return next == Row.Stage && _unlocked < 2 ? (Row)((int)next + by) : next;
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
                i != Selected ? Color.SlateGray : _row != Row.Aircraft ? Color.White : Color.Gold);
            PixelText.DrawCentered(spriteBatch, pixel, aircraft.Name, card.Center.X, card.Y + 6, 2,
                i == Selected ? Color.Gold : Color.White);

            var sprite = topSprites[i];
            var scale = TopSpriteHeight / (float)sprite.Height;
            spriteBatch.Draw(sprite, new Vector2(card.Center.X - sprite.Width * scale / 2, card.Y + 22),
                null, Color.White, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);

            PixelText.DrawCentered(spriteBatch, pixel, aircraft.Role, card.Center.X, card.Y + 94, 1,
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
            var focused = _row == Row.Buttons && i == _column;
            Box(spriteBatch, pixel, button, focused ? Color.Gold : Color.SlateGray);
            PixelText.DrawCentered(spriteBatch, pixel, Labels[i], button.Center.X, button.Y + 4, 2,
                !Enabled(i) ? Color.Gray : focused ? Color.Gold : Color.White);
        }

        if (_unlocked > 1)
        {
            var color = _row == Row.Stage ? Color.Gold : Color.SlateGray;
            Box(spriteBatch, pixel, StageBox, color);
            PixelText.DrawCentered(spriteBatch, pixel,
                $"< STAGE {Stage}: {StageNames[Stage - 1]} >", 240, StageTop + 4, 1,
                _row == Row.Stage ? Color.Gold : Color.White);
        }

        PixelText.DrawCentered(spriteBatch, pixel, _status, 240, 244, 1, Color.White);
        PixelText.DrawCentered(spriteBatch, pixel, "ARROWS: MOVE  ENTER: OK  ESC: EXIT",
            240, 258, 1, Color.LightGray);
    }

    private static Rectangle Card(int index) => new(12 + index * 156, CardTop, CardWidth, CardHeight);

    private static Rectangle Button(int index) => new(12 + index * 156, ButtonTop, CardWidth, ButtonHeight);

    private bool Enabled(int button) => Actions[button] != MenuAction.Continue || _canContinue;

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
        var y = card.Y + 108 + row * 11;
        PixelText.Draw(spriteBatch, pixel, label, card.X + 10, y, 1, Color.White);
        for (var i = 0; i < 5; i++)
            spriteBatch.Draw(pixel, new Rectangle(card.X + 72 + i * 13, y, 10, 5),
                i < value ? Color.DeepSkyBlue : Color.DimGray);
    }
}
