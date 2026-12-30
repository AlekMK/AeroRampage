using System;
using System.Collections.Generic;
using AeroRampage.Weapons;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace AeroRampage.Enemies;

/// <summary>Spawns waves of enemies that fly right to left in a wavy line.</summary>
public class EnemyWaves
{
    private const float WaveInterval = 2.5f; // seconds between waves
    private const float Gap = 14f;           // between the ships of a wave
    private const float FirstShot = 0.8f;    // seconds after coming fully into view
    private const float MinFireDistance = 60f;
    private const float FlashSeconds = 0.08f;
    private const int ShotSize = 5;
    private const int MaxShots = 32;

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

        public int Y => (int)(BaseY + MathF.Sin(Age * 3f) * Swing);
        public Rectangle Bounds => new((int)X, Y, Type.Width, Type.Height);
        public Rectangle Hitbox => new(
            (int)X + Type.Hitbox.X, Y + Type.Hitbox.Y, Type.Hitbox.Width, Type.Hitbox.Height);
    }

    private readonly List<Enemy> _enemies = new();
    private readonly EnemyDefinition[] _types;
    private readonly BulletPool _shots = new(MaxShots, ShotSize, ShotSize);
    private readonly Func<Rectangle, int, bool> _touches;
    private readonly int _width;
    private readonly int _height;
    private readonly WaveGenerator _generator;
    private Rectangle _touchArea;
    private float _nextWave = 1f;
    private int _wave;

    public EnemyWaves(EnemyDefinition[] types, int width, int height, int seed)
    {
        _types = types;
        _width = width;
        _height = height;
        _touches = (area, _) => area.Intersects(_touchArea);

        var tallest = 0;
        foreach (var type in types) tallest = Math.Max(tallest, type.Height);
        _generator = new WaveGenerator(seed, height, tallest);
    }

    public int Count => _enemies.Count;
    public int WavesSpawned => _wave;
    public int ShotCount => _shots.Count;

    public void Update(float seconds, Vector2 target, bool spawning = true)
    {
        _nextWave -= seconds;
        if (spawning && _nextWave <= 0)
        {
            SpawnWave();
            _nextWave = WaveInterval;
        }

        _shots.Update(seconds, _width, _height);

        foreach (var enemy in _enemies)
        {
            enemy.X -= enemy.Type.Speed * seconds;
            enemy.Age += seconds;
            enemy.Flash -= seconds;
            if (enemy.Type.FireInterval > 0) UpdateGun(enemy, seconds, target);
        }

        _enemies.RemoveAll(e => e.X < -e.Type.Width);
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
        var before = _shots.Count;
        _shots.ResolveHits(_touches);
        if (_shots.Count < before) return true;

        for (var i = 0; i < _enemies.Count; i++)
        {
            if (!_enemies[i].Hitbox.Intersects(ship)) continue;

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
    public void Draw(SpriteBatch spriteBatch, Texture2D[] sprites, Texture2D pixel)
    {
        foreach (var enemy in _enemies)
        {
            var sprite = sprites[enemy.TypeIndex];
            spriteBatch.Draw(sprite, enemy.Bounds.Location.ToVector2(), null,
                enemy.Flash > 0 ? Color.OrangeRed : Color.White, 0f, Vector2.Zero,
                enemy.Type.Width / (float)sprite.Width, SpriteEffects.None, 0f);
        }

        _shots.Draw(spriteBatch, pixel, Color.OrangeRed);
    }

    private void UpdateGun(Enemy enemy, float seconds, Vector2 target)
    {
        // Only shoot when fully visible and still well ahead of the player.
        if (enemy.X + enemy.Type.Width > _width || enemy.X - target.X < MinFireDistance) return;

        enemy.Cooldown -= seconds;
        if (enemy.Cooldown > 0) return;
        enemy.Cooldown = enemy.Type.FireInterval;

        var muzzle = new Vector2(enemy.X + enemy.Type.Muzzle!.X, enemy.Y + enemy.Type.Muzzle.Y);
        var aim = target - muzzle;
        if (aim == Vector2.Zero) return;
        aim.Normalize();
        _shots.Add(muzzle, aim * enemy.Type.ShotSpeed, 1);
    }

    private void SpawnWave()
    {
        var wave = _generator.Next();
        _wave++;

        var index = 0;
        for (var i = 1; i < _types.Length; i++)
            if (_wave >= _types[i].FromWave && _wave % _types[i].EveryWaves == 0) index = i;
        var type = _types[index];

        // Start just off the right edge, one behind the other.
        for (var i = 0; i < Math.Min(wave.Count, type.MaxPerWave); i++)
            _enemies.Add(new Enemy
            {
                Type = type, TypeIndex = index, Health = type.Health, Cooldown = FirstShot,
                X = _width + i * (type.Width + Gap), BaseY = wave.Y, Swing = wave.Swing,
                Age = -i * 0.3f
            });
    }
}
