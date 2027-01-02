using System;
using System.Collections.Generic;
using AeroRampage.Effects;
using AeroRampage.Stages;
using AeroRampage.Weapons;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace AeroRampage.Enemies;

/// <summary>Spawns waves of enemies that come from the right and moves them by their kind.</summary>
public class EnemyWaves
{
    private const float SectionBreak = 3f;   // extra calm before a new section
    private const float Gap = 14f;           // between the ships of a wave
    private const float ChargeSeconds = 0.4f; // a laser glows this long before it fires
    private const float MissileTurn = 1.2f;
    private const float TrailInterval = 0.05f;
    private const float MinFireDistance = 60f;
    private const float FlashSeconds = 0.08f;
    private const int ShotSize = 5;
    private const int MaxShots = 48;
    private const float HoverAt = 0.55f;     // how far across the screen a hovering ship stops

    private class Enemy
    {
        public EnemyDefinition Type = null!;
        public int TypeIndex;
        public float X;
        public float BaseY;
        public float Age;
        public float Swing;
        public int Health;
        public float Cooldown;
        public float Flash;
        public int Shots;
        public float StopX;     // where a hovering ship waits
        public float HoverLeft;

        public bool Leaving => Type.Move == EnemyMove.Hover && HoverLeft <= 0;
        public int Y => (int)(BaseY + MathF.Sin(Age * 3f) * Swing);
        public Rectangle Bounds => new((int)X, Y, Type.Width, Type.Height);
        public bool Hanging => Type.Move == EnemyMove.Ceiling; // drawn upside down
        public int Flip(int y) => Hanging ? Type.Height - y : y;
        public Rectangle Hitbox => new(
            (int)X + Type.Hitbox.X,
            Y + (Hanging ? Type.Height - Type.Hitbox.Y - Type.Hitbox.Height : Type.Hitbox.Y),
            Type.Hitbox.Width, Type.Hitbox.Height);
    }

    private readonly List<Enemy> _enemies = new();
    private readonly EnemyDefinition[] _types;
    private readonly StageDefinition _stage;
    private readonly Particles _particles;
    private readonly BulletPool _shots = new(MaxShots, ShotSize, ShotSize);
    private readonly BulletPool _lasers = new(24, 24, 2);
    private readonly BulletPool _missiles = new(16, 7, 4);
    private readonly Func<Vector2, Vector2?> _homeOnPlayer;
    private Vector2 _target;
    private float _trail;
    private readonly Func<Rectangle, int, bool> _touches;
    private readonly int _width;
    private readonly int _height;
    private readonly WaveGenerator _generator;
    private Rectangle _touchArea;
    private float _nextWave = 1f;
    private int _wave;
    private int _wavesInSection;

    public EnemyWaves(EnemyDefinition[] types, StageDefinition stage, int width, int height,
        int seed, Particles? particles = null, int startSection = 0)
    {
        _types = types;
        _stage = stage;
        _width = width;
        _height = height;
        _particles = particles ?? new Particles();
        _touches = (area, _) => area.Intersects(_touchArea);
        // A missile follows only while the player is still ahead of it.
        _homeOnPlayer = from => _target.X < from.X ? _target : null;
        _generator = new WaveGenerator(seed);
        // A continued run skips the sections already flown; past the last one means the boss.
        for (var i = 0; i < Math.Min(startSection, stage.Sections.Length); i++)
            _wave += stage.Sections[i].Waves;
        Section = Math.Clamp(startSection, 0, stage.Sections.Length - 1);

        // Fail at the start, not half way through the stage.
        foreach (var section in stage.Sections)
        foreach (var formation in section.Formations)
        foreach (var group in formation)
            if (types[IndexOf(group.Enemy)].Move == EnemyMove.Ceiling &&
                section.Ceiling == Ceiling.None)
                throw new InvalidOperationException(
                    $"'{group.Enemy}' hangs, so its section needs a rail or a tunnel.");
    }

    public int Count => _enemies.Count;
    public int WavesSpawned => _wave;
    public bool AllSpawned => _wave >= _stage.TotalWaves;
    public int ShotCount => _shots.Count + _lasers.Count + _missiles.Count;
    public int LaserCount => _lasers.Count;
    public int MissileCount => _missiles.Count;

    /// <summary>The section now being flown, from 0.</summary>
    public int Section { get; private set; }

    public void Update(float seconds, Vector2 target, bool spawning = true)
    {
        _nextWave -= seconds;
        if (spawning && !AllSpawned && _nextWave <= 0) SpawnWave();

        _target = target;
        _shots.Update(seconds, _width, _height);
        _lasers.Update(seconds, _width, _height);
        _missiles.Update(seconds, _width, _height, _homeOnPlayer);

        _trail -= seconds;
        if (_trail <= 0)
        {
            _trail = TrailInterval;
            ShotPainter.Trail(_particles, _missiles);
        }

        foreach (var enemy in _enemies)
        {
            Advance(enemy, seconds);
            enemy.Age += seconds;
            enemy.Flash -= seconds;
            if (enemy.Type.Weapon != EnemyWeapon.None) UpdateGun(enemy, seconds, target);
        }

        _enemies.RemoveAll(e => e.X < -e.Type.Width || (e.Leaving && e.X > _width));
    }

    /// <summary>
    /// Damages the first enemy touching the area. Returns true if one was hit;
    /// kill is set when that destroyed it.
    /// </summary>
    public bool TryHit(Rectangle area, int damage, out (Vector2 Position, int Score)? kill)
    {
        kill = null;
        for (var i = 0; i < _enemies.Count; i++)
        {
            var enemy = _enemies[i];
            if (!enemy.Hitbox.Intersects(area)) continue;

            enemy.Health -= damage;
            enemy.Flash = FlashSeconds;
            if (enemy.Health <= 0)
            {
                kill = (enemy.Bounds.Location.ToVector2(), enemy.Type.Score);
                _particles.Explode(enemy.Bounds.Center.ToVector2(), enemy.Type.Height);
                _enemies.RemoveAt(i);
            }

            return true;
        }

        return false;
    }

    /// <summary>True if the ship touches an enemy or a shot. Whatever it rammed is destroyed.</summary>
    public bool Hurts(Rectangle ship)
    {
        _touchArea = ship;
        var before = ShotCount;
        _shots.ResolveHits(_touches);
        _lasers.ResolveHits(_touches);
        _missiles.ResolveHits(_touches);
        if (ShotCount < before) return true;

        for (var i = 0; i < _enemies.Count; i++)
        {
            if (!_enemies[i].Hitbox.Intersects(ship)) continue;

            _particles.Explode(_enemies[i].Bounds.Center.ToVector2(), _enemies[i].Type.Height);
            _enemies.RemoveAt(i);
            return true;
        }

        return false;
    }

    /// <summary>The closest visible enemy to the right of the point, if any.</summary>
    public Vector2? NearestAhead(Vector2 from)
    {
        Vector2? nearest = null;
        foreach (var enemy in _enemies)
        {
            var center = enemy.Bounds.Center.ToVector2();
            if (center.X <= from.X || center.X >= _width) continue;
            if (nearest is null ||
                Vector2.DistanceSquared(from, center) < Vector2.DistanceSquared(from, nearest.Value))
                nearest = center;
        }

        return nearest;
    }

    /// <param name="sprites">One texture per enemy type, in the order of the data file.</param>
    public void Draw(SpriteBatch spriteBatch, Texture2D[] sprites, EffectArt art)
    {
        foreach (var enemy in _enemies)
        {
            var sprite = sprites[enemy.TypeIndex];
            spriteBatch.Draw(sprite, enemy.Bounds.Location.ToVector2(), null,
                enemy.Flash > 0 ? Color.OrangeRed : Color.White, 0f, Vector2.Zero,
                enemy.Type.Width / (float)sprite.Width,
                enemy.Hanging ? SpriteEffects.FlipVertically : SpriteEffects.None, 0f);
        }

        foreach (var enemy in _enemies)
        {
            if (!IsCharging(enemy)) continue;

            var size = 16f * (1f - enemy.Cooldown / ChargeSeconds);
            Particles.Stamp(spriteBatch, art.Glow, MuzzleOf(enemy), new Vector2(size), 0,
                Particles.Add(Color.Red, 1f));
        }

        ShotPainter.Glowing(spriteBatch, art, _shots, new Vector2(7, 5), Color.OrangeRed);
        ShotPainter.Lasers(spriteBatch, art, _lasers);
        ShotPainter.Missiles(spriteBatch, art, _missiles);
    }

    private static void Advance(Enemy enemy, float seconds)
    {
        var step = enemy.Type.Speed * seconds;
        if (enemy.Type.Move != EnemyMove.Hover) enemy.X -= step;
        else if (enemy.Leaving) enemy.X += step;
        else if (enemy.X > enemy.StopX) enemy.X = MathF.Max(enemy.StopX, enemy.X - step);
        else enemy.HoverLeft -= seconds;
    }

    // Only ships that are fully visible and still well ahead of the player shoot.
    private bool CanShoot(Enemy enemy) =>
        enemy.X + enemy.Type.Width <= _width && enemy.X - _target.X >= MinFireDistance;

    private static bool Spent(Enemy enemy) =>
        enemy.Type.ShotLimit > 0 && enemy.Shots >= enemy.Type.ShotLimit;

    private bool IsCharging(Enemy enemy) =>
        !Spent(enemy) &&
        enemy.Type.Weapon == EnemyWeapon.Laser && CanShoot(enemy) &&
        enemy.Cooldown is > 0 and <= ChargeSeconds;

    private static Vector2 MuzzleOf(Enemy enemy) =>
        new(enemy.X + enemy.Type.Muzzle!.X, enemy.Y + enemy.Flip(enemy.Type.Muzzle.Y));

    private void UpdateGun(Enemy enemy, float seconds, Vector2 target)
    {
        if (!CanShoot(enemy) || Spent(enemy)) return;
        // A hovering ship holds its fire until it has arrived, and while it leaves.
        if (enemy.Type.Move == EnemyMove.Hover && (enemy.X > enemy.StopX || enemy.Leaving)) return;

        enemy.Cooldown -= seconds;
        if (enemy.Cooldown > 0) return;
        enemy.Cooldown = enemy.Type.FireInterval;
        enemy.Shots++;

        var type = enemy.Type;
        var muzzle = MuzzleOf(enemy);
        if (type.Weapon == EnemyWeapon.Laser)
        {
            _lasers.Add(muzzle - new Vector2(24, 1), new Vector2(-type.ShotSpeed, 0), 1);
            return;
        }

        var aim = target - muzzle;
        if (aim == Vector2.Zero) return;
        aim.Normalize();

        if (type.MissileEvery > 0 && enemy.Shots % type.MissileEvery == 0)
            _missiles.Add(muzzle, aim * (type.ShotSpeed * 0.8f), 1, MissileTurn);
        else
            _shots.Add(muzzle, aim * type.ShotSpeed, 1);
    }

    private void SpawnWave()
    {
        var section = _stage.Sections[Section];
        var formation = section.Formations[_generator.Pick(section.Formations.Length)];
        var top = Overhead.HeightOf(section.Ceiling);
        // Fliers stay below the ceiling, and clear of turrets hanging from a rail.
        var sky = section.Ceiling == Ceiling.Rail ? top + 24 : top;
        var lane = (_height - sky) / formation.Length;

        for (var g = 0; g < formation.Length; g++)
        {
            var index = IndexOf(formation[g].Enemy);
            var type = _types[index];
            var path = _generator.Next(sky + g * lane, sky + (g + 1) * lane, type.Height);
            // Walkers keep to the floor, whatever lane the wave gave them.
            if (type.Move == EnemyMove.Ground) path = new Lane(_height - type.Height, 0);
            if (type.Move == EnemyMove.Ceiling) path = new Lane(top, 0);

            // Start just off the right edge, one behind the other.
            for (var i = 0; i < formation[g].Count; i++)
                _enemies.Add(new Enemy
                {
                    Type = type, TypeIndex = index, Health = type.Health, Cooldown = type.FirstShot,
                    X = _width + i * (type.Width + Gap), BaseY = path.Y, Swing = path.Swing,
                    StopX = _width * HoverAt + i * (type.Width + Gap),
                    HoverLeft = type.HoverSeconds, Age = -i * 0.3f
                });
        }

        _wave++;
        _nextWave = section.Interval;
        if (++_wavesInSection < section.Waves || Section == _stage.Sections.Length - 1) return;

        Section++;
        _wavesInSection = 0;
        _nextWave += SectionBreak;
    }

    private int IndexOf(string name)
    {
        for (var i = 0; i < _types.Length; i++)
            if (_types[i].Name == name)
                return i;

        throw new InvalidOperationException($"The stage asks for an unknown enemy '{name}'.");
    }
}
