using System;
using AeroRampage.Weapons;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace AeroRampage.Bosses;

/// <summary>Textures used to draw LEVIATHAN.</summary>
public sealed record LeviathanSprites(Texture2D Hull, Texture2D Turret, Texture2D Barrel);

/// <summary>
/// Phase 1 of LEVIATHAN: two turrets that can be destroyed. The hull absorbs shots.
/// With both turrets gone it retreats; phases 2 and 3 are not built yet.
/// </summary>
public class Leviathan
{
    private const int ShotSize = 5;
    private const int MaxShots = 64;
    private const float MuzzleLength = 22f;

    private readonly LeviathanDefinition _definition;
    private readonly int _screenWidth;
    private readonly int _screenHeight;
    private readonly BulletPool _shots = new(MaxShots, ShotSize, ShotSize);
    private readonly Func<Rectangle, int, bool> _touches;
    private readonly int[] _turretHealth;
    private readonly float[] _cooldowns;
    private Vector2 _position;
    private Vector2 _target;
    private Rectangle _touchArea;
    private float _age;

    public Leviathan(LeviathanDefinition definition, int screenWidth, int screenHeight)
    {
        _definition = definition;
        _screenWidth = screenWidth;
        _screenHeight = screenHeight;
        _position = new Vector2(screenWidth, RestingY);
        _target = new Vector2(0, screenHeight / 2f);
        _touches = (area, _) => area.Intersects(_touchArea);

        _turretHealth = new int[definition.Turrets.Length];
        _cooldowns = new float[definition.Turrets.Length];
        for (var i = 0; i < definition.Turrets.Length; i++)
        {
            _turretHealth[i] = definition.Turrets[i].Health;
            _cooldowns[i] = definition.Turrets[i].FirstShot;
        }

        Health = definition.MaxHealth;
    }

    /// <summary>Whole-boss health; only damage to components lowers it.</summary>
    public int Health { get; private set; }
    public int ShotCount => _shots.Count;
    public bool IsRetreating => Array.TrueForAll(_turretHealth, health => health <= 0);
    public bool HasLeft => IsRetreating && _position.X >= _screenWidth;

    private float RestingY => (_screenHeight - _definition.Height) / 2f;
    private float ParkedX => _screenWidth - _definition.Width - 6;

    /// <summary>Where a turret is on screen right now.</summary>
    public Rectangle TurretBounds(int index) => OnScreen(_definition.Turrets[index].Area);

    public void Update(float seconds, Vector2 target)
    {
        _age += seconds;
        _target = target;
        _position.X = IsRetreating
            ? _position.X + _definition.RetreatSpeed * seconds
            : MathF.Max(ParkedX, _position.X - _definition.EntrySpeed * seconds);
        _position.Y = RestingY + MathF.Sin(_age * 0.7f) * _definition.BobDistance;

        _shots.Update(seconds, _screenWidth, _screenHeight);

        // Turrets open fire once the boss has fully arrived.
        if (IsRetreating || _position.X > ParkedX) return;

        for (var i = 0; i < _cooldowns.Length; i++)
        {
            if (_turretHealth[i] <= 0) continue;

            _cooldowns[i] -= seconds;
            if (_cooldowns[i] > 0) continue;

            _cooldowns[i] = _definition.Turrets[i].FireInterval;
            Fire(_definition.Turrets[i]);
        }
    }

    /// <summary>Returns true if the boss stopped the bullet, whether or not it did damage.</summary>
    public bool TryHit(Rectangle bullet, int damage)
    {
        if (IsRetreating) return false;

        for (var i = 0; i < _turretHealth.Length; i++)
        {
            if (_turretHealth[i] <= 0 || !TurretBounds(i).Intersects(bullet)) continue;

            var dealt = Math.Min(damage, _turretHealth[i]);
            _turretHealth[i] -= dealt;
            Health -= dealt;
            return true;
        }

        return TouchesHull(bullet);
    }

    /// <summary>True if the area touches the boss or one of its shots.</summary>
    public bool Hurts(Rectangle area)
    {
        _touchArea = area;
        var before = _shots.Count;
        _shots.ResolveHits(_touches);
        if (_shots.Count < before) return true;

        if (TouchesHull(area)) return true;

        for (var i = 0; i < _turretHealth.Length; i++)
            if (_turretHealth[i] > 0 && TurretBounds(i).Intersects(area))
                return true;

        return false;
    }

    public void Draw(SpriteBatch spriteBatch, LeviathanSprites sprites, Texture2D pixel)
    {
        var scale = _definition.Width / (float)sprites.Hull.Width;
        spriteBatch.Draw(sprites.Hull, _position, null, Color.White, 0f, Vector2.Zero,
            scale, SpriteEffects.None, 0f);

        for (var i = 0; i < _turretHealth.Length; i++)
            DrawTurret(spriteBatch, sprites, i, scale);

        _shots.Draw(spriteBatch, pixel, Color.OrangeRed);
        DrawHealthBar(spriteBatch, pixel);
    }

    private void DrawTurret(SpriteBatch spriteBatch, LeviathanSprites sprites, int index, float scale)
    {
        var turret = _definition.Turrets[index];
        var alive = _turretHealth[index] > 0;
        var pivot = PivotOf(turret);

        if (alive)
        {
            var aim = _target - pivot;
            // The barrel sprite points left and turns around its right end.
            var rotation = MathF.Atan2(aim.Y, aim.X) - MathF.PI;
            var origin = new Vector2(sprites.Barrel.Width - sprites.Barrel.Height / 2f,
                sprites.Barrel.Height / 2f);
            spriteBatch.Draw(sprites.Barrel, pivot, null, Color.White, rotation, origin,
                scale, SpriteEffects.None, 0f);
        }

        // Turrets under the hull are drawn upside down; destroyed ones are burnt.
        var upsideDown = turret.Pivot.Y > _definition.Height / 2;
        spriteBatch.Draw(sprites.Turret, TurretBounds(index).Location.ToVector2(), null,
            alive ? Color.White : new Color(90, 45, 35), 0f, Vector2.Zero, scale,
            upsideDown ? SpriteEffects.FlipVertically : SpriteEffects.None, 0f);
    }

    private void DrawHealthBar(SpriteBatch spriteBatch, Texture2D pixel)
    {
        const int width = 200;
        var left = (_screenWidth - width) / 2;
        spriteBatch.Draw(pixel, new Rectangle(left, 8, width, 6), Color.DimGray);
        spriteBatch.Draw(pixel,
            new Rectangle(left, 8, width * Health / _definition.MaxHealth, 6), Color.Red);
    }

    private void Fire(TurretDefinition turret)
    {
        var pivot = PivotOf(turret);
        var aim = _target - pivot;
        if (aim == Vector2.Zero) return;
        aim.Normalize();

        var angle = MathF.Atan2(aim.Y, aim.X);
        foreach (var spread in turret.SpreadDegrees)
        {
            var radians = angle + MathHelper.ToRadians(spread);
            var direction = new Vector2(MathF.Cos(radians), MathF.Sin(radians));
            _shots.Add(pivot + direction * MuzzleLength, direction * _definition.ShotSpeed, 1);
        }
    }

    private Vector2 PivotOf(TurretDefinition turret) =>
        _position + new Vector2(turret.Pivot.X, turret.Pivot.Y);

    private bool TouchesHull(Rectangle area)
    {
        foreach (var part in _definition.Hull)
            if (OnScreen(part).Intersects(area))
                return true;

        return false;
    }

    private Rectangle OnScreen(Players.Area area) => new(
        (int)_position.X + area.X, (int)_position.Y + area.Y, area.Width, area.Height);
}
