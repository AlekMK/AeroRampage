using System;
using AeroRampage.Weapons;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace AeroRampage.Effects;

/// <summary>Draws every kind of projectile, turned the way it is flying.</summary>
public static class ShotPainter
{
    /// <summary>A glowing shot: a coloured halo around a white-hot core.</summary>
    public static void Glowing(
        SpriteBatch spriteBatch, EffectArt art, BulletPool shots, Vector2 size, Color color)
    {
        for (var i = 0; i < shots.Count; i++)
        {
            var (center, angle) = Placement(shots, i);
            Particles.Stamp(spriteBatch, art.Glow, center, size * 2f, angle, Particles.Add(color, 0.9f));
            Particles.Stamp(spriteBatch, art.Core, center, size, angle, color);
            Particles.Stamp(spriteBatch, art.Core, center, size * 0.55f, angle, Color.White);
        }
    }

    /// <summary>The player's plasma bolts; their size flickers as they fly.</summary>
    public static void Plasma(SpriteBatch spriteBatch, EffectArt art, BulletPool shots)
    {
        for (var i = 0; i < shots.Count; i++)
        {
            var (center, angle) = Placement(shots, i);
            var flicker = 1f + 0.14f * MathF.Sin(center.X * 0.3f + i);
            var back = new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * -5f;
            Particles.Stamp(spriteBatch, art.Plasma, center + back,
                new Vector2(20, 6.5f * flicker), angle, Color.White);
        }
    }

    /// <summary>A long thin red beam pulse.</summary>
    public static void Lasers(
        SpriteBatch spriteBatch, EffectArt art, BulletPool shots, Color? tint = null)
    {
        for (var i = 0; i < shots.Count; i++)
        {
            var (center, angle) = Placement(shots, i);
            var color = tint ?? Color.Red;
            // Piercing beams are longer, thicker and hotter.
            var size = shots.Pierces(i) ? new Vector2(1.4f, 1.6f) : Vector2.One;
            Particles.Stamp(spriteBatch, art.Glow, center, new Vector2(40, 8) * size, angle,
                Particles.Add(color, 1f));
            Particles.Stamp(spriteBatch, art.Core, center, new Vector2(28, 2.2f) * size, angle,
                tint ?? Color.OrangeRed);
            Particles.Stamp(spriteBatch, art.Core, center, new Vector2(24, 0.9f) * size, angle,
                Color.White);
        }
    }

    public static void Missiles(
        SpriteBatch spriteBatch, EffectArt art, BulletPool shots, Color? friendly = null)
    {
        for (var i = 0; i < shots.Count; i++)
        {
            var (center, angle) = Placement(shots, i);
            var back = new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * -9f;
            Particles.Stamp(spriteBatch, art.Glow, center + back, new Vector2(12, 7), angle,
                Particles.Add(friendly ?? Color.Orange, 1f));
            Particles.Stamp(spriteBatch, art.Missile, center, new Vector2(16, 6), angle,
                friendly is { } tint ? Color.Lerp(tint, Color.White, 0.6f) : Color.White);
        }
    }

    /// <summary>Leaves a puff of smoke behind each missile; call a few times a second.</summary>
    public static void Trail(Particles particles, BulletPool shots)
    {
        for (var i = 0; i < shots.Count; i++)
        {
            var (center, angle) = Placement(shots, i);
            particles.Smoke(center - new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * 10f, 5f);
        }
    }

    private static (Vector2 Center, float Angle) Placement(BulletPool shots, int index) =>
        (shots.AreaOf(index).Center.ToVector2(), shots.AngleOf(index));
}
