using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace AeroRampage.Stages;

/// <summary>
/// Industrial Megacity: two skylines against a smoggy sky. The buildings are painted in code
/// as stand-ins until there is art for them.
/// </summary>
public sealed class CityBackground : IStageBackground
{
    private const int Pieces = 6;

    private static readonly Color SkyTop = new(16, 22, 36);
    private static readonly Color Horizon = new(150, 92, 58);
    private static readonly Color FarWall = new(70, 60, 66);
    private static readonly Color NearWall = new(30, 34, 44);
    private static readonly Color WorkLight = new(255, 170, 60);
    private static readonly Color Cyan = new(80, 220, 230);

    private readonly int _width;
    private readonly int _height;
    private readonly Texture2D _sky;
    private readonly Texture2D[] _farTowers = new Texture2D[Pieces];
    private readonly Texture2D[] _nearTowers = new Texture2D[Pieces];
    private readonly ScrollingRow _far;
    private readonly ScrollingRow _near;

    public CityBackground(GraphicsDevice device, int width, int height)
    {
        _width = width;
        _height = height;
        _sky = new Texture2D(device, 1, height);
        var colors = new Color[height];
        for (var y = 0; y < height; y++)
            colors[y] = Color.Lerp(SkyTop, Horizon, y / (height - 1f));
        _sky.SetData(colors);

        var random = new Random(2); // the same skyline every time
        for (var i = 0; i < Pieces; i++)
        {
            _farTowers[i] = Tower(device, random, 24, 50, 90, 170, FarWall, 0.02);
            _nearTowers[i] = Tower(device, random, 30, 70, 40, 110, NearWall, 0.08);
        }

        _far = new ScrollingRow(Widths(_farTowers), 10, -6, 4, width, Random.Shared);
        _near = new ScrollingRow(Widths(_nearTowers), 26, -4, 22, width, Random.Shared);
    }

    public void Update(float seconds)
    {
        _far.Update(seconds);
        _near.Update(seconds);
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(_sky, new Rectangle(0, 0, _width, _height), Color.White);
        DrawRow(spriteBatch, _far, _farTowers);
        DrawRow(spriteBatch, _near, _nearTowers);
    }

    private void DrawRow(SpriteBatch spriteBatch, ScrollingRow row, Texture2D[] towers)
    {
        for (var i = 0; i < row.Items.Count; i++)
        {
            var (piece, x) = row.Items[i];
            spriteBatch.Draw(towers[piece], new Vector2(x, _height - towers[piece].Height), Color.White);
        }
    }

    private static float[] Widths(Texture2D[] textures) =>
        Array.ConvertAll(textures, texture => (float)texture.Width);

    // A block with a narrower top, sometimes a chimney light, and a scatter of lit windows.
    private static Texture2D Tower(GraphicsDevice device, Random random,
        int minWidth, int maxWidth, int minHeight, int maxHeight, Color wall, double lit)
    {
        var width = random.Next(minWidth, maxWidth + 1);
        var height = random.Next(minHeight, maxHeight + 1);
        var roof = random.Next(6, 18);
        var inset = random.Next(3, width / 3);
        var pixels = new Color[width * height];

        for (var y = 0; y < height; y++)
        for (var x = 0; x < width; x++)
            if (y >= roof || (x >= inset && x < width - inset))
                pixels[y * width + x] = wall;

        for (var y = roof + 4; y < height - 3; y += 7)
        for (var x = 3; x < width - 4; x += 6)
        {
            if (random.NextDouble() >= lit) continue;
            var glow = random.Next(5) == 0 ? Cyan : WorkLight;
            pixels[y * width + x] = pixels[y * width + x + 1] = Color.Lerp(wall, glow, 0.8f);
        }

        pixels[width / 2] = WorkLight;

        var texture = new Texture2D(device, width, height);
        texture.SetData(pixels);
        return texture;
    }
}
