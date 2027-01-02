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

        _far = new ScrollingRow(
            Widths(_farTowers, FarScale), 10, -10, 12, width, Random.Shared);
        _near = new ScrollingRow(Widths(_nearTowers, 1), 24, 10, 90, width, Random.Shared);
        _ground = new ScrollingRow(
            Widths(_floor, 1), FloorSpeed, SeamOverlap, SeamOverlap, width, Random.Shared);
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
        DrawRow(spriteBatch, _far, _farTowers, FarScale, street, Color.White);
        DrawRow(spriteBatch, _near, _nearTowers, 1, street, NearTint);
        DrawRow(spriteBatch, _ground, _floor, 1, _height, Color.White);
    }

    private static void DrawRow(SpriteBatch spriteBatch, ScrollingRow row, Texture2D[] textures,
        float scale, float bottom, Color color)
    {
        for (var i = 0; i < row.Items.Count; i++)
        {
            var (piece, x) = row.Items[i];
            var size = TextureScale * scale;
            spriteBatch.Draw(textures[piece],
                new Vector2(x, bottom - textures[piece].Height * size), null, color,
                0f, Vector2.Zero, size, SpriteEffects.None, 0f);
        }
    }

    private static float[] Widths(Texture2D[] textures, float scale) =>
        Array.ConvertAll(textures, texture => texture.Width * TextureScale * scale);
}
