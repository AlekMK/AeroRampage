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
        Plasma = Create(device, 96, 32, PlasmaPixel);   // full colour, pointing right
    }

    public Texture2D Glow { get; }
    public Texture2D Core { get; }
    public Texture2D Puff { get; }
    public Texture2D Missile { get; }
    public Texture2D Plasma { get; }

    // Distance from the middle of a square texture: 0 at the centre, 1 at the edge.
    private static float Distance(int x, int y, int size)
    {
        var half = (size - 1) / 2f;
        return Vector2.Distance(new Vector2(x, y), new Vector2(half)) / half;
    }

    // A hot head with a flickering tail inside a soft blue halo. The halo and tail have little
    // alpha, so they add light instead of covering what is behind.
    private static Color PlasmaPixel(int x, int y)
    {
        const float headX = 74f, middle = 15.5f;
        var dy = y - middle;

        var head = Smooth(1f - MathF.Sqrt(Square((x - headX) / 17f) + Square(dy / 4.5f)));

        var along = Math.Clamp(x / headX, 0f, 1f);
        var wave = 1.8f * MathF.Sin(x * 0.22f) * (1f - along);
        var width = 0.6f + 3.6f * along;
        var tail = x <= headX ? Smooth(1f - MathF.Abs(dy - wave) / width) * along * along : 0f;

        var nearest = Math.Clamp(x, 34f, headX);
        var halo = MathF.Exp(-(Square(x - nearest) + Square(dy)) / 40f) *
                   Math.Clamp(x / 40f, 0f, 1f);

        var light = new Vector3(0.05f, 0.35f, 1f) * (halo * 0.55f) +
                    new Vector3(0.2f, 0.8f, 1f) * tail +
                    new Vector3(0.85f, 1f, 1f) * head;
        var alpha = Math.Clamp(head * 0.9f + tail * 0.35f, 0f, 1f);
        return new Color(Vector4.Clamp(new Vector4(light, alpha), Vector4.Zero, Vector4.One));
    }

    private static float Square(float value) => value * value;

    private static float Smooth(float value)
    {
        var t = Math.Clamp(value * 1.6f, 0f, 1f);
        return t * t * (3f - 2f * t);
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
