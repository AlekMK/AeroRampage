using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace AeroRampage.Stages;

/// <summary>Mountain Skies: sky, drifting clouds, two mountain ranges and military bases.</summary>
public class Stage1Background
{
    private const float TextureScale = 0.25f; // the art is drawn at 4x
    private const float FarScale = 1.2f;
    private const float FarLift = 14f;        // the far range sits a little higher
    private const float Haze = 0.6f;          // how much the far range fades into the sky
    private const int Clouds = 4;

    private static readonly Color SkyTop = new(38, 62, 104);
    private static readonly Color Horizon = new(132, 160, 188);

    private readonly int _width;
    private readonly int _height;
    private readonly Texture2D _sky;
    private readonly Texture2D[] _clouds;
    private readonly Texture2D[] _mountains;
    private readonly Texture2D[] _farMountains;
    private readonly Texture2D[] _bases;
    private readonly ScrollingRow _far;
    private readonly ScrollingRow _near;
    private readonly ScrollingRow _ground;
    private readonly (int Picture, Vector2 Position, float Speed)[] _sprites =
        new (int, Vector2, float)[Clouds];

    public Stage1Background(
        GraphicsDevice device, Func<string, Texture2D> load, int width, int height)
    {
        _width = width;
        _height = height;
        _sky = CreateSky(device, height);
        _clouds = [load("Assets.cloud1.png"), load("Assets.cloud2.png"), load("Assets.cloud3.png")];
        _mountains =
        [
            load("Assets.mountain1.png"), load("Assets.mountain2.png"),
            load("Assets.mountain3.png"), load("Assets.mountain4.png")
        ];
        _farMountains = Array.ConvertAll(_mountains, mountain => Fade(device, mountain));
        _bases =
        [
            load("Assets.base_bunker.png"), load("Assets.base_radar.png"),
            load("Assets.base_tower.png")
        ];

        _far = new ScrollingRow(
            Widths(_mountains, FarScale), 8, -28, -28, width, Random.Shared);
        _near = new ScrollingRow(Widths(_mountains, 1), 22, -24, -24, width, Random.Shared);
        _ground = new ScrollingRow(Widths(_bases, 1), 40, 90, 260, width, Random.Shared);

        for (var i = 0; i < Clouds; i++)
            _sprites[i] = NewCloud(i * width / (float)Clouds);
    }

    public void Update(float seconds)
    {
        _far.Update(seconds);
        _near.Update(seconds);
        _ground.Update(seconds);

        for (var i = 0; i < Clouds; i++)
        {
            var cloud = _sprites[i];
            cloud.Position.X -= cloud.Speed * seconds;
            _sprites[i] = cloud.Position.X + _clouds[cloud.Picture].Width * TextureScale < 0
                ? NewCloud(_width)
                : cloud;
        }
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(_sky, new Rectangle(0, 0, _width, _height), Color.White);

        foreach (var (picture, position, _) in _sprites)
            Draw(spriteBatch, _clouds[picture], position, 1, Color.White * 0.8f);

        DrawRow(spriteBatch, _far, _farMountains, FarScale, _height - FarLift, Color.White);
        DrawRow(spriteBatch, _near, _mountains, 1, _height, Color.White);
        // Slightly dimmed, so the bases stay behind the action.
        DrawRow(spriteBatch, _ground, _bases, 1, _height, new Color(205, 212, 225));
    }

    private (int, Vector2, float) NewCloud(float x) => (
        Random.Shared.Next(_clouds.Length),
        new Vector2(x, Random.Shared.Next(10, _height / 2)),
        Random.Shared.Next(8, 20));

    private static void DrawRow(SpriteBatch spriteBatch, ScrollingRow row, Texture2D[] textures,
        float scale, float bottom, Color color)
    {
        for (var i = 0; i < row.Items.Count; i++)
        {
            var (piece, x) = row.Items[i];
            var top = bottom - textures[piece].Height * TextureScale * scale;
            Draw(spriteBatch, textures[piece], new Vector2(x, top), scale, color);
        }
    }

    private static void Draw(
        SpriteBatch spriteBatch, Texture2D texture, Vector2 position, float scale, Color color) =>
        spriteBatch.Draw(texture, position, null, color, 0f, Vector2.Zero,
            TextureScale * scale, SpriteEffects.None, 0f);

    private static float[] Widths(Texture2D[] textures, float scale) =>
        Array.ConvertAll(textures, texture => texture.Width * TextureScale * scale);

    private static Texture2D CreateSky(GraphicsDevice device, int height)
    {
        var colors = new Color[height];
        for (var y = 0; y < height; y++)
            colors[y] = Color.Lerp(SkyTop, Horizon, y / (height - 1f));

        var sky = new Texture2D(device, 1, height);
        sky.SetData(colors);
        return sky;
    }

    // A copy blended towards the horizon colour, made once at load so it adds no files.
    private static Texture2D Fade(GraphicsDevice device, Texture2D source)
    {
        var pixels = new Color[source.Width * source.Height];
        source.GetData(pixels);
        for (var i = 0; i < pixels.Length; i++)
        {
            var alpha = pixels[i].A;
            // Pixels are premultiplied, so the haze colour is scaled by alpha too.
            var faded = Color.Lerp(pixels[i], Horizon * (alpha / 255f), Haze);
            faded.A = alpha;
            pixels[i] = faded;
        }

        var texture = new Texture2D(device, source.Width, source.Height);
        texture.SetData(pixels);
        return texture;
    }
}
