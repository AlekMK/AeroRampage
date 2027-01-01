using System;
using AeroRampage.Players;
using AeroRampage.Weapons;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace AeroRampage;

/// <summary>Health, weapon level and score, top left, in the colour of the aircraft being flown.</summary>
public static class Hud
{
    private const int BarLeft = 22;
    private const int HealthWidth = 40;
    private const float Slant = 0.6f; // how far a bar leans, per unit of height

    private static int _shownScore;
    private static string _scoreText = "000000";

    /// <param name="topSprite">The aircraft seen from above, nose up; used as its emblem.</param>
    /// <param name="seconds">Game time, for the low health warning.</param>
    public static void Draw(SpriteBatch spriteBatch, Texture2D pixel, Texture2D topSprite,
        AircraftDefinition aircraft, int health, int weaponLevel, int score, float seconds)
    {
        var rgb = Convert.FromHexString(aircraft.Accent);
        var accent = new Color(rgb[0], rgb[1], rgb[2]);
        var back = new Color(8, 14, 28) * 0.72f;

        // Plate, with the accent down its left side and along the bottom.
        Slanted(spriteBatch, pixel, 4, 4, 58, 25, back);
        spriteBatch.Draw(pixel, new Rectangle(4, 4, 1, 25), accent);
        spriteBatch.Draw(pixel, new Rectangle(4, 28, 40, 1), accent * 0.8f);

        // Emblem: the top view turned to point right.
        spriteBatch.Draw(topSprite, new Vector2(13, 16), null, Color.White, MathHelper.PiOver2,
            new Vector2(topSprite.Width, topSprite.Height) / 2f, 14f / topSprite.Height,
            SpriteEffects.None, 0f);

        // One health cell per hit the aircraft can take; the last one pulses.
        var cell = HealthWidth / (float)aircraft.MaxHealth;
        var low = health == 1 && (int)(seconds * 4) % 2 == 0;
        for (var i = 0; i < aircraft.MaxHealth; i++)
            Cell(spriteBatch, pixel, BarLeft + i * cell, 7, cell - 1, 5,
                i < health ? (low ? Color.White : accent) : Color.White * 0.14f);

        // Weapon level: one thin bar per level.
        for (var i = 0; i < WeaponDefinition.LevelCount; i++)
            Cell(spriteBatch, pixel, BarLeft + i * 10, 15, 9, 3,
                i < weaponLevel ? accent : Color.White * 0.14f);

        // Fixed width, so the number does not jump as it grows. The text is built only on change.
        if (score != _shownScore)
        {
            _shownScore = score;
            _scoreText = score.ToString("D6");
        }

        PixelText.Draw(spriteBatch, pixel, _scoreText, BarLeft, 21, 1, Color.White);
    }

    // A slanted bar with a light strip along the top, so it looks lit.
    private static void Cell(SpriteBatch spriteBatch, Texture2D pixel,
        float left, float top, float width, float height, Color color)
    {
        Slanted(spriteBatch, pixel, left, top, width, height, color);
        Slanted(spriteBatch, pixel, left + height * Slant * 0.7f, top, width, height * 0.3f,
            Color.White * (color.A / 255f * 0.35f));
    }

    // Built from thin rows, one per pixel of the enlarged picture.
    private static void Slanted(SpriteBatch spriteBatch, Texture2D pixel,
        float left, float top, float width, float height, Color color)
    {
        const float row = 0.25f;
        for (var y = 0f; y < height; y += row)
            spriteBatch.Draw(pixel, new Vector2(left + (height - y) * Slant, top + y), null, color,
                0f, Vector2.Zero, new Vector2(width, row), SpriteEffects.None, 0f);
    }
}
