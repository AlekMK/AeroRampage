using System;
using System.Collections.Generic;
using AeroRampage.Effects;
using AeroRampage.Weapons;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace AeroRampage.Stages;

/// <summary>
/// Buildings and turrets scrolling along the ground. Armed ones shoot
/// and can be destroyed; flying into a building does no harm.
/// </summary>
public class GroundBases
{
    public const float ScrollSpeed = 40f;
    private const float MinFireDistance = 40f;
    private const float FlashSeconds = 0.08f;
    private const float MissileTurn = 1.3f;
    private const float TrailInterval = 0.05f;

    private class Base
    {
        public BaseDefinition Type = null!;
        public int TypeIndex;
        public float X;
        public int Health;
        public float Cooldown;
        public float Flash;
        public float Smoke;
    }

    private readonly BaseDefinition[] _types;
    private readonly List<Base> _bases = new(8);
    private readonly BulletPool _bullets = new(32, 5, 5);
    private readonly BulletPool _missiles = new(16, 7, 4);
    private readonly Particles _particles;
    private readonly Random _random;
    private readonly int _minGap;
    private readonly int _maxGap;
    private readonly int _width;
    private readonly int _height;
    private readonly Func<Rectangle, int, bool> _touches;
    private readonly Func<Vector2, Vector2?> _homeOnPlayer;
    private Rectangle _touchArea;
    private Vector2 _target;
    private float _trail;

    public GroundBases(BaseDefinition[] types, int width, int height, int seed,
        Particles? particles = null, int minGap = 70, int maxGap = 220)
    {
        _minGap = minGap;
        _maxGap = maxGap;
        _types = types;
        _width = width;
        _height = height;
        _random = new Random(seed);
        _particles = particles ?? new Particles();
        _touches = (area, _) => area.Intersects(_touchArea);
        // A missile follows only while the player is still ahead of it.
        _homeOnPlayer = from => _target.X < from.X ? _target : null;
        Fill();
    }

    public int ShotCount => _bullets.Count + _missiles.Count;

    /// <param name="armed">Whether buildings open fire; off early in a stage and at the boss.</param>
    public void Update(float seconds, Vector2 target, bool armed)
    {
        _target = target;
        _bullets.Update(seconds, _width, _height);
        _missiles.Update(seconds, _width, _height, _homeOnPlayer);

        _trail -= seconds;
        if (_trail <= 0)
        {
            _trail = TrailInterval;
            ShotPainter.Trail(_particles, _missiles);
        }

        foreach (var item in _bases)
        {
            item.X -= ScrollSpeed * seconds;
            item.Flash -= seconds;
            if (item.Type.Weapon == BaseWeapon.None) continue;

            if (item.Health <= 0) Burn(item, seconds);
            else if (armed) Aim(item, seconds);
        }

        _bases.RemoveAll(item => item.X < -item.Type.Width);
        Fill();
    }

    /// <summary>Damages an armed building touching the area; score is set when it is destroyed.</summary>
    public bool TryHit(Rectangle area, int damage, out int score)
    {
        score = 0;
        foreach (var item in _bases)
        {
            if (!IsTarget(item) || !HitboxOf(item).Intersects(area)) continue;

            item.Health -= damage;
            item.Flash = FlashSeconds;
            if (item.Health > 0) return true;

            score = item.Type.Score;
            var center = HitboxOf(item).Center.ToVector2();
            _particles.Explode(center, item.Type.Height * 0.6f);
            _particles.Explode(center - new Vector2(item.Type.Width / 4f, 4), 20);
            return true;
        }

        return false;
    }

    /// <summary>True if the area is touched by a shot fired from the ground.</summary>
    public bool Hurts(Rectangle area)
    {
        _touchArea = area;
        var before = ShotCount;
        _bullets.ResolveHits(_touches);
        _missiles.ResolveHits(_touches);
        return ShotCount < before;
    }

    /// <summary>The closest working gun to the right of the point, if any.</summary>
    public Vector2? NearestAhead(Vector2 from)
    {
        Vector2? nearest = null;
        foreach (var item in _bases)
        {
            var center = HitboxOf(item).Center.ToVector2();
            if (!IsTarget(item) || center.X <= from.X || center.X >= _width) continue;
            if (nearest is null ||
                Vector2.DistanceSquared(from, center) < Vector2.DistanceSquared(from, nearest.Value))
                nearest = center;
        }

        return nearest;
    }

    /// <param name="sprites">One texture per building type, in the order of the data file.</param>
    public void Draw(SpriteBatch spriteBatch, Texture2D[] sprites)
    {
        foreach (var item in _bases)
        {
            var sprite = sprites[item.TypeIndex];
            // Slightly dimmed, so buildings stay behind the action; burnt when destroyed.
            var color = item.Flash > 0 ? Color.OrangeRed
                : IsDestroyed(item) ? new Color(95, 82, 80)
                : new Color(215, 220, 232);
            spriteBatch.Draw(sprite, new Vector2(item.X, _height - item.Type.Height), null, color,
                0f, Vector2.Zero, item.Type.Width / (float)sprite.Width, SpriteEffects.None, 0f);
        }
    }

    public void DrawShots(SpriteBatch spriteBatch, EffectArt art)
    {
        ShotPainter.Glowing(spriteBatch, art, _bullets, new Vector2(7, 5), Color.OrangeRed);
        ShotPainter.Missiles(spriteBatch, art, _missiles);
    }

    private static bool IsDestroyed(Base item) =>
        item.Type.Weapon != BaseWeapon.None && item.Health <= 0;

    private static bool IsTarget(Base item) =>
        item.Type.Weapon != BaseWeapon.None && item.Health > 0;

    private Rectangle HitboxOf(Base item) => new(
        (int)item.X + item.Type.Hitbox.X, _height - item.Type.Height + item.Type.Hitbox.Y,
        item.Type.Hitbox.Width, item.Type.Hitbox.Height);

    private void Aim(Base item, float seconds)
    {
        var type = item.Type;
        var muzzle = new Vector2(item.X + type.Muzzle!.X, _height - type.Height + type.Muzzle.Y);
        if (item.X < 0 || item.X + type.Width > _width || muzzle.X - _target.X < MinFireDistance)
            return;

        item.Cooldown -= seconds;
        if (item.Cooldown > 0) return;
        item.Cooldown = type.FireInterval;

        if (type.Weapon == BaseWeapon.Missile)
        {
            // Launched up and to the left, then it curves towards the player.
            var up = new Vector2(-0.7f, -0.7f) * type.ShotSpeed;
            _missiles.Add(muzzle, up, 1, MissileTurn);
            return;
        }

        var aim = _target - muzzle;
        if (aim == Vector2.Zero) return;
        aim.Normalize();
        _bullets.Add(muzzle, aim * type.ShotSpeed, 1);
    }

    private void Burn(Base item, float seconds)
    {
        item.Smoke -= seconds;
        if (item.Smoke > 0) return;
        item.Smoke = 0.15f;
        _particles.Smoke(new Vector2(
            item.X + item.Type.Width * 0.5f + _random.Next(-10, 11),
            _height - item.Type.Height * 0.6f), 12);
    }

    private void Fill()
    {
        while (_bases.Count == 0 || _bases[^1].X + _bases[^1].Type.Width < _width)
        {
            var index = _random.Next(_types.Length);
            var type = _types[index];
            var after = _bases.Count == 0 ? 0 : _bases[^1].X + _bases[^1].Type.Width;
            _bases.Add(new Base
            {
                Type = type, TypeIndex = index, Health = type.Health,
                Cooldown = type.FireInterval / 2, X = after + _random.Next(_minGap, _maxGap + 1)
            });
        }
    }
}
