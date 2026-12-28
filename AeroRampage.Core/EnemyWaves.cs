using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace AeroRampage;

/// <summary>Spawns waves of enemies that fly right to left in a wavy line.</summary>
public class EnemyWaves
{
    private const int Size = 14;
    private const float Speed = 90f;         // virtual pixels per second
    private const float WaveInterval = 2.5f; // seconds between waves
    private const int EnemiesPerWave = 5;
    private const float Spacing = 28f;
    private const float Swing = 24f;         // how far they weave up and down

    private class Enemy
    {
        public float X;
        public float BaseY;
        public float Age;

        public Rectangle Bounds => new(
            (int)X, (int)(BaseY + MathF.Sin(Age * 3f) * Swing), Size, Size);
    }

    private readonly List<Enemy> _enemies = new();
    private readonly int _width;
    private readonly int _height;
    private float _nextWave = 1f;

    public EnemyWaves(int width, int height)
    {
        _width = width;
        _height = height;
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
        var margin = (int)Swing;
        var y = Random.Shared.Next(margin, _height - margin - Size);

        // Start just off the right edge, one behind the other.
        for (var i = 0; i < EnemiesPerWave; i++)
            _enemies.Add(new Enemy { X = _width + i * Spacing, BaseY = y, Age = -i * 0.3f });
    }
}
