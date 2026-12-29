using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace AeroRampage.Enemies;

/// <summary>Spawns waves of enemies that fly right to left in a wavy line.</summary>
public class EnemyWaves
{
    private const int Size = 14;
    private const float Speed = 90f;         // virtual pixels per second
    private const float WaveInterval = 2.5f; // seconds between waves
    private const float Spacing = 28f;

    private class Enemy
    {
        public float X;
        public float BaseY;
        public float Age;
        public float Swing;

        public Rectangle Bounds => new(
            (int)X, (int)(BaseY + MathF.Sin(Age * 3f) * Swing), Size, Size);
    }

    private readonly List<Enemy> _enemies = new();
    private readonly int _width;
    private readonly WaveGenerator _generator;
    private float _nextWave = 1f;

    public EnemyWaves(int width, int height, int seed)
    {
        _width = width;
        _generator = new WaveGenerator(seed, height, Size);
    }

    public void Update(float seconds, bool spawning = true)
    {
        _nextWave -= seconds;
        if (spawning && _nextWave <= 0)
        {
            SpawnWave();
            _nextWave = WaveInterval;
        }

        foreach (var enemy in _enemies)
        {
            enemy.X -= Speed * seconds;
            enemy.Age += seconds;
        }

        _enemies.RemoveAll(e => e.X < -Size);
    }

    /// <summary>Destroys the first enemy touching the area. Returns true if one was hit.</summary>
    public bool TryHit(Rectangle area) => TryHit(area, out _);

    public bool TryHit(Rectangle area, out Vector2 position)
    {
        position = default;
        var index = _enemies.FindIndex(e => e.Bounds.Intersects(area));
        if (index < 0) return false;

        position = _enemies[index].Bounds.Location.ToVector2();
        _enemies.RemoveAt(index);
        return true;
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

    public void Draw(SpriteBatch spriteBatch, Texture2D pixel)
    {
        foreach (var enemy in _enemies)
        {
            var bounds = enemy.Bounds;
            spriteBatch.Draw(pixel, bounds, Color.Crimson);
            spriteBatch.Draw(pixel, new Rectangle(bounds.X + 2, bounds.Y + 5, 4, 4), Color.Gold);
        }
    }

    private void SpawnWave()
    {
        var wave = _generator.Next();

        // Start just off the right edge, one behind the other.
        for (var i = 0; i < wave.Count; i++)
            _enemies.Add(new Enemy
            {
                X = _width + i * Spacing, BaseY = wave.Y, Swing = wave.Swing, Age = -i * 0.3f
            });
    }
}
