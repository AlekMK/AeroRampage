using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace AeroRampage.Effects;

/// <summary>Explosions, sparks and smoke. A fixed pool, so nothing is allocated in play.</summary>
public class Particles
{
    private enum Kind { Smoke, Debris, Fire, Spark, Flash }

    private struct Particle
    {
        public Kind Kind;
        public Vector2 Position;
        public Vector2 Velocity;
        public float Age;
        public float Life;
        public float Size;
        public float Angle;
        public float Spin;
    }

    private const int Capacity = 700;
    private const float Drift = 25f; // everything left in the air falls behind

    private readonly Particle[] _items = new Particle[Capacity];
    private readonly Random _random = new();

    public int Count { get; private set; }

    public void Explode(Vector2 position, float size)
    {
        Add(Kind.Flash, position, Vector2.Zero, 0.12f, size * 2.2f);

        for (var i = 0; i < 7; i++)
            Add(Kind.Fire, position + Scatter(size * 0.3f), Scatter(size * 1.2f),
                Between(0.25f, 0.55f), size * Between(0.5f, 0.9f));

        for (var i = 0; i < 6; i++)
            Add(Kind.Smoke, position + Scatter(size * 0.4f), Scatter(size * 0.7f),
                Between(0.6f, 1.3f), size * Between(0.6f, 1f));

        for (var i = 0; i < 8; i++)
            Add(Kind.Spark, position, Scatter(size * 6f), Between(0.15f, 0.4f), Between(4f, 9f));

        for (var i = 0; i < 4; i++)
            Add(Kind.Debris, position, Scatter(size * 3f), Between(0.5f, 1f), Between(1.5f, 3f));
    }

    /// <summary>One puff of smoke, for trails and burning wrecks.</summary>
    public void Smoke(Vector2 position, float size) =>
        Add(Kind.Smoke, position + Scatter(1), new Vector2(0, -6), 0.6f, size);

    public void Update(float seconds)
    {
        for (var i = Count - 1; i >= 0; i--)
        {
            ref var item = ref _items[i];
            item.Age += seconds;
            if (item.Age >= item.Life)
            {
                _items[i] = _items[--Count];
                continue;
            }

            item.Position += item.Velocity * seconds;
            item.Angle += item.Spin * seconds;
            if (item.Kind == Kind.Debris) item.Velocity.Y += 120f * seconds;
            else item.Velocity *= MathF.Max(0, 1f - 2.5f * seconds);
            if (item.Kind == Kind.Smoke) item.Position.X -= Drift * seconds;
        }
    }

    public void Draw(SpriteBatch spriteBatch, EffectArt art)
    {
        // Smoke and debris first, so the fire glows on top of them.
        for (var i = 0; i < Count; i++)
            if (_items[i].Kind <= Kind.Debris)
                DrawOne(spriteBatch, art, in _items[i]);

        for (var i = 0; i < Count; i++)
            if (_items[i].Kind > Kind.Debris)
                DrawOne(spriteBatch, art, in _items[i]);
    }

    private static void DrawOne(SpriteBatch spriteBatch, EffectArt art, in Particle item)
    {
        var t = item.Age / item.Life;
        var fade = 1f - t;

        switch (item.Kind)
        {
            case Kind.Smoke:
                var shade = Color.Lerp(new Color(70, 62, 60), new Color(165, 168, 175), t);
                Stamp(spriteBatch, art.Puff, item.Position, new Vector2(item.Size * (0.7f + t)),
                    item.Angle, shade * (0.65f * fade));
                break;

            case Kind.Debris:
                Stamp(spriteBatch, art.Core, item.Position, new Vector2(item.Size),
                    item.Angle, new Color(45, 42, 48) * fade);
                break;

            case Kind.Fire:
                // From white-yellow through orange to deep red.
                var heat = t < 0.4f
                    ? Color.Lerp(new Color(255, 240, 170), Color.OrangeRed, t / 0.4f)
                    : Color.Lerp(Color.OrangeRed, new Color(120, 20, 10), (t - 0.4f) / 0.6f);
                var size = new Vector2(item.Size * (0.6f + t * 0.8f));
                Stamp(spriteBatch, art.Puff, item.Position, size, item.Angle, heat * fade);
                Stamp(spriteBatch, art.Glow, item.Position, size * 1.4f, 0, Add(heat, fade * 0.6f));
                break;

            case Kind.Spark:
                var heading = MathF.Atan2(item.Velocity.Y, item.Velocity.X);
                Stamp(spriteBatch, art.Glow, item.Position, new Vector2(item.Size, 2f),
                    heading, Add(Color.Gold, fade));
                break;

            case Kind.Flash:
                Stamp(spriteBatch, art.Glow, item.Position, new Vector2(item.Size),
                    0, Add(Color.LightYellow, fade));
                break;
        }
    }

    /// <summary>Draws a texture stretched to a size, centred on a point.</summary>
    public static void Stamp(SpriteBatch spriteBatch, Texture2D texture, Vector2 center,
        Vector2 size, float angle, Color color) =>
        spriteBatch.Draw(texture, center, null, color, angle,
            new Vector2(texture.Width, texture.Height) / 2f,
            size / new Vector2(texture.Width, texture.Height), SpriteEffects.None, 0f);

    // With premultiplied alpha blending, a colour with no alpha adds light.
    public static Color Add(Color color, float strength) => new(
        (int)(color.R * strength), (int)(color.G * strength), (int)(color.B * strength), 0);

    private void Add(Kind kind, Vector2 position, Vector2 velocity, float life, float size)
    {
        if (Count == Capacity) return;
        _items[Count++] = new Particle
        {
            Kind = kind, Position = position, Velocity = velocity, Life = life, Size = size,
            Angle = Between(0, MathHelper.TwoPi), Spin = Between(-2f, 2f)
        };
    }

    private float Between(float low, float high) =>
        low + (float)_random.NextDouble() * (high - low);

    private Vector2 Scatter(float radius) =>
        new(Between(-radius, radius), Between(-radius, radius));
}
