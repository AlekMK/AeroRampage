using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace AeroRampage.Stages;

/// <summary>Industrial Megacity: a smoggy sky, two skylines and the factory floor.</summary>
public sealed class CityBackground : IStageBackground
{
    private const float TextureScale = 0.25f; // the art is drawn at 4x
    private const float FarScale = 1.4f;      // the far skyline has to show above the near one
    private const float FloorSpeed = GroundBases.ScrollSpeed; // turrets stand on it
    private const float SeamOverlap = -0.5f;  // hides hairlines between floor pieces
    private const int FloorTop = 28;          // height of the floor picture

    // Each building also appears mirrored and in a few sizes, so the skyline varies.
    private static readonly float[] Sizes = [0.82f, 1f, 1.15f];

    private static readonly Color SkyTop = new(16, 22, 36);
    private static readonly Color Horizon = new(150, 92, 58);
    private static readonly Color NearTint = new(215, 215, 225); // keeps the action readable

    private readonly int _width;
    private readonly int _height;
    private readonly Texture2D _sky;
    private readonly Texture2D[] _farTowers;
    private readonly Texture2D[] _nearTowers;
    private readonly Texture2D[] _floor;
    private readonly ScrollingRow _far;
    private readonly ScrollingRow _near;
    private readonly ScrollingRow _ground;

    public CityBackground(
        GraphicsDevice device, Func<string, Texture2D> load, int width, int height)
    {
        _width = width;
        _height = height;
        _sky = new Texture2D(device, 1, height);
        var colors = new Color[height];
        for (var y = 0; y < height; y++)
            colors[y] = Color.Lerp(SkyTop, Horizon, y / (height - 1f));
        _sky.SetData(colors);

        _farTowers =
        [
            load("Assets.city_far1.png"), load("Assets.city_far2.png"),
            load("Assets.city_far3.png"), load("Assets.city_far4.png")
        ];
        _nearTowers =
        [
            load("Assets.city_near1.png"), load("Assets.city_near2.png"),
            load("Assets.city_near3.png"), load("Assets.city_near4.png")
        ];
        _floor = [load("Assets.floor1.png"), load("Assets.floor2.png")];

        _far = new ScrollingRow(Variants(_farTowers, FarScale), 10, -10, 30, width,
            Random.Shared, _farTowers.Length);
        _near = new ScrollingRow(Variants(_nearTowers, 1), 24, 0, 120, width,
            Random.Shared, _nearTowers.Length);
        _ground = new ScrollingRow(
            Widths(_floor), FloorSpeed, SeamOverlap, SeamOverlap, width, Random.Shared);
    }

    public void Update(float seconds)
    {
        _far.Update(seconds);
        _near.Update(seconds);
        _ground.Update(seconds);
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(_sky, new Rectangle(0, 0, _width, _height), Color.White);
        var street = _height - FloorTop;
        DrawSkyline(spriteBatch, _far, _farTowers, FarScale, street, Color.White);
        DrawSkyline(spriteBatch, _near, _nearTowers, 1, street, NearTint);
        for (var i = 0; i < _ground.Items.Count; i++)
        {
            var (piece, x) = _ground.Items[i];
            Draw(spriteBatch, _floor[piece], x, _height, TextureScale, Color.White, false);
        }
    }

    // A row piece is a building, a facing and a size packed into one number.
    private static void DrawSkyline(SpriteBatch spriteBatch, ScrollingRow row,
        Texture2D[] towers, float scale, float bottom, Color color)
    {
        for (var i = 0; i < row.Items.Count; i++)
        {
            var (piece, x) = row.Items[i];
            var mirrored = piece / towers.Length % 2 == 1;
            var size = TextureScale * scale * Sizes[piece / (towers.Length * 2)];
            Draw(spriteBatch, towers[piece % towers.Length], x, bottom, size, color, mirrored);
        }
    }

    private static void Draw(SpriteBatch spriteBatch, Texture2D texture, float x, float bottom,
        float size, Color color, bool mirrored) =>
        spriteBatch.Draw(texture, new Vector2(x, bottom - texture.Height * size), null, color,
            0f, Vector2.Zero, size,
            mirrored ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);

    private static float[] Variants(Texture2D[] towers, float scale)
    {
        var widths = new float[towers.Length * 2 * Sizes.Length];
        for (var piece = 0; piece < widths.Length; piece++)
            widths[piece] = towers[piece % towers.Length].Width * TextureScale * scale *
                Sizes[piece / (towers.Length * 2)];
        return widths;
    }

    private static float[] Widths(Texture2D[] textures) =>
        Array.ConvertAll(textures, texture => texture.Width * TextureScale);
}
