using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace AeroRampage;

/// <summary>A big ship that flies in, patrols up and down and fires at the player.</summary>
public class Boss
{
    private const int Width = 56;
    private const int Height = 64;
    private const int MaxHealth = 80;          // damage needed to destroy it
    private const float EntrySpeed = 60f;
    private const float ShotSpeed = 140f;
    private const float ShotInterval = 1.1f;
    private const int ShotSize = 5;

    private readonly List<(Vector2 Position, Vector2 Velocity)> _shots = new();
    private readonly int _screenWidth;
    private readonly int _screenHeight;
    private float _x;
    private float _age;
    private float _shotCooldown = ShotInterval;
    private int _health = MaxHealth;

    public Boss(int screenWidth, int screenHeight)
    {
        _screenWidth = screenWidth;
        _screenHeight = screenHeight;
        _x = screenWidth;
    }

    public bool IsDestroyed => _health <= 0;

    private float ParkedX => _screenWidth - Width - 20;

    private Rectangle Bounds => new(
        (int)_x,
        (int)((_screenHeight - Height) / 2f + MathF.Sin(_age) * 80f),
        Width, Height);

    public void Update(float seconds, Vector2 target)
    {
        _age += seconds;
        _x = MathF.Max(ParkedX, _x - EntrySpeed * seconds);

        for (var i = _shots.Count - 1; i >= 0; i--)
        {
            var (position, velocity) = _shots[i];
            position += velocity * seconds;
            if (position.X < -ShotSize || position.X > _screenWidth || position.Y < -ShotSize || position.Y > _screenHeight)
                _shots.RemoveAt(i);
            else
                _shots[i] = (position, velocity);
        }

        // It only starts shooting once it has fully arrived.
        if (_x > ParkedX) return;

        _shotCooldown -= seconds;
        if (_shotCooldown > 0) return;

        _shotCooldown = ShotInterval;
        var muzzle = new Vector2(Bounds.Left, Bounds.Center.Y);
        var aim = target - muzzle;
        if (aim == Vector2.Zero) return;
        aim.Normalize();

        // Three shots: one at the player and one to each side.
        foreach (var angle in new[] { -0.25f, 0f, 0.25f })
        {
            var direction = Vector2.Transform(aim, Matrix.CreateRotationZ(angle));
            _shots.Add((muzzle, direction * ShotSpeed));
        }
    }

    /// <summary>Returns true if the bullet hit the boss.</summary>
    public bool TryHit(Rectangle bullet, int damage)
    {
        if (IsDestroyed || !Bounds.Intersects(bullet)) return false;

        _health = Math.Max(0, _health - damage);
        return true;
    }

    /// <summary>True if the area touches the boss or one of its shots.</summary>
    public bool Hurts(Rectangle area)
    {
        var index = _shots.FindIndex(s =>
            new Rectangle((int)s.Position.X, (int)s.Position.Y, ShotSize, ShotSize)
                .Intersects(area));
        if (index < 0) return Bounds.Intersects(area);

        _shots.RemoveAt(index);
        return true;
    }

    public void Draw(SpriteBatch spriteBatch, Texture2D pixel)
    {
        var b = Bounds;
        spriteBatch.Draw(pixel, new Rectangle(b.X + 16, b.Y, 40, b.Height), Color.DarkSlateGray);
        spriteBatch.Draw(pixel, new Rectangle(b.X, b.Y + 20, 56, 24), Color.Purple);
        spriteBatch.Draw(pixel, new Rectangle(b.X + 4, b.Y + 27, 10, 10), Color.Gold);

        foreach (var (position, _) in _shots)
            spriteBatch.Draw(pixel,
                new Rectangle((int)position.X, (int)position.Y, ShotSize, ShotSize),
                Color.OrangeRed);

        // Health bar at the top of the screen.
        var barWidth = 200;
        var left = (_screenWidth - barWidth) / 2;
        spriteBatch.Draw(pixel, new Rectangle(left, 8, barWidth, 6), Color.DimGray);
        spriteBatch.Draw(pixel,
            new Rectangle(left, 8, barWidth * _health / MaxHealth, 6), Color.Red);
    }
}
