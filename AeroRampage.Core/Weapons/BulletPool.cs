using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace AeroRampage.Weapons;

public struct Bullet
{
    public Vector2 Position;
    public Vector2 Velocity;
    public int Damage;
}

/// <summary>A fixed set of bullet slots, so firing never allocates during play.</summary>
public class BulletPool
{
    private readonly Bullet[] _bullets;
    private readonly int _width;
    private readonly int _height;

    public BulletPool(int capacity, int width, int height)
    {
        _bullets = new Bullet[capacity];
        _width = width;
        _height = height;
    }

    public int Count { get; private set; }

    /// <summary>Does nothing when every slot is in use.</summary>
    public void Add(Vector2 position, Vector2 velocity, int damage)
    {
        if (Count == _bullets.Length) return;
        _bullets[Count++] = new Bullet { Position = position, Velocity = velocity, Damage = damage };
    }

    public void Clear() => Count = 0;

    public void Update(float seconds, int screenWidth, int screenHeight)
    {
        // Walk backwards: removing moves the last bullet into the freed slot.
        for (var i = Count - 1; i >= 0; i--)
        {
            ref var bullet = ref _bullets[i];
            bullet.Position += bullet.Velocity * seconds;
            if (bullet.Position.X < -_width || bullet.Position.X > screenWidth ||
                bullet.Position.Y < -_height || bullet.Position.Y > screenHeight)
                RemoveAt(i);
        }
    }

    /// <summary>Removes every bullet the callback (area, damage) reports as a hit.</summary>
    public void ResolveHits(Func<Rectangle, int, bool> hits)
    {
        for (var i = Count - 1; i >= 0; i--)
            if (hits(AreaOf(_bullets[i]), _bullets[i].Damage))
                RemoveAt(i);
    }

    public void Draw(SpriteBatch spriteBatch, Texture2D pixel, Color color)
    {
        for (var i = 0; i < Count; i++)
            spriteBatch.Draw(pixel, AreaOf(_bullets[i]), color);
    }

    private Rectangle AreaOf(in Bullet bullet) =>
        new((int)bullet.Position.X, (int)bullet.Position.Y, _width, _height);

    private void RemoveAt(int index) => _bullets[index] = _bullets[--Count];
}
