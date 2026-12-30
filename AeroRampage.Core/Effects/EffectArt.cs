using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace AeroRampage.Effects;

/// <summary>
/// Small textures for shots and explosions, painted by code at load so they add no files.
/// All are premultiplied white unless noted, and tinted when drawn.
/// </summary>
public sealed class EffectArt
{
    public EffectArt(GraphicsDevice device)
    {
        Glow = Create(device, 64, 64, (x, y) =>
        {
            var falloff = Math.Clamp(1f - Distance(x, y, 64), 0f, 1f);
            return Color.White * (falloff * falloff);
        });
        Core = Create(device, 32, 32, (x, y) =>
            Color.White * Math.Clamp((1f - Distance(x, y, 32)) * 5f, 0f, 1f));
        // A lumpy disc, for smoke and fire.
        Puff = Create(device, 64, 64, (x, y) =>
        {
            var angle = MathF.Atan2(y - 31.5f, x - 31.5f);
            var edge = 0.78f + 0.12f * MathF.Sin(angle * 5) + 0.08f * MathF.Sin(angle * 9 + 2);
            var falloff = Math.Clamp((edge - Distance(x, y, 64)) * 3f, 0f, 1f);
            var grain = 0.8f + 0.2f * MathF.Sin(x * 0.45f) * MathF.Sin(y * 0.38f);
            return Color.White * (falloff * grain);
        });
        Missile = Create(device, 48, 18, MissilePixel); // full colour, pointing right
    }

    public Texture2D Glow { get; }
    public Texture2D Core { get; }
    public Texture2D Puff { get; }
    public Texture2D Missile { get; }

    // Distance from the middle of a square texture: 0 at the centre, 1 at the edge.
    private static float Distance(int x, int y, int size)
    {
        var half = (size - 1) / 2f;
        return Vector2.Distance(new Vector2(x, y), new Vector2(half)) / half;
    }

    private static Color MissilePixel(int x, int y)
    {
        var fromMiddle = Math.Abs(y - 8.5f);
        var nose = x > 36;
        var halfWidth = nose ? 5f * (1f - (x - 36) / 12f) : 5f;

        if (x is >= 4 and < 48 && fromMiddle <= halfWidth)
        {
            var light = 1f - (y - 3.5f) / 20f; // lit from above
            var body = nose ? new Color(215, 60, 45) : new Color(190, 196, 205);
            if (x is >= 28 and < 31) body = new Color(215, 60, 45);
            return new Color(body.ToVector3() * light);
        }

        // Tail fins.
        if (x is >= 2 and < 14 && fromMiddle <= 8.5f - (x - 2) * 0.3f)
            return new Color(95, 100, 112);

        return Color.Transparent;
    }

    private static Texture2D Create(
        GraphicsDevice device, int width, int height, Func<int, int, Color> pixel)
    {
        var colors = new Color[width * height];
        for (var y = 0; y < height; y++)
        for (var x = 0; x < width; x++)
            colors[y * width + x] = pixel(x, y);

        var texture = new Texture2D(device, width, height);
        texture.SetData(colors);
        return texture;
    }
}
