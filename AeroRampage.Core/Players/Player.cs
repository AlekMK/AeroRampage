using System.Collections.Generic;
using AeroRampage.Input;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace AeroRampage.Players;

/// <summary>One player's ship, shots, health and score.</summary>
public class Player
{
    private const int ShipWidth = 24;
    private const int ShipHeight = 12;
    private const int BulletWidth = 8;
    private const int BulletHeight = 2;
    private const float ShipSpeed = 180f;    // virtual pixels per second
    private const float BulletSpeed = 420f;
    private const float FireInterval = 0.15f; // seconds between shots
    private const int MaxHealth = 3;
    private const float SafeTime = 1.5f;     // no damage for this long after a crash

    private readonly IPlayerInput _input;
    private readonly int _screenWidth;
    private readonly int _screenHeight;
    private readonly List<Vector2> _bullets = new();
    private Vector2 _position;
    private float _fireCooldown;
    private float _safeLeft; // seconds of blinking and safety left

    public Player(IPlayerInput input, int screenWidth, int screenHeight)
    {
        _input = input;
        _screenWidth = screenWidth;
        _screenHeight = screenHeight;
        Reset();
    }

    public int Health { get; private set; }
    public int Score { get; private set; }
    public bool IsAlive => Health > 0;
    public bool IsSafe => _safeLeft > 0;
    public Vector2 Center => _position + new Vector2(ShipWidth / 2f, ShipHeight / 2f);
    public Rectangle Bounds => new((int)_position.X, (int)_position.Y, ShipWidth, ShipHeight);

    public void Reset()
    {
        Health = MaxHealth;
        Score = 0;
        _position = new Vector2(40, (_screenHeight - ShipHeight) / 2f);
        _fireCooldown = 0;
        _safeLeft = 0;
        _bullets.Clear();
    }

    public void Update(float seconds)
    {
        _safeLeft -= seconds;

        _position += _input.Move() * ShipSpeed * seconds;
        _position.X = MathHelper.Clamp(_position.X, 0, _screenWidth - ShipWidth);
        _position.Y = MathHelper.Clamp(_position.Y, 0, _screenHeight - ShipHeight);

        // Walk backwards so removing a bullet doesn't skip the next one.
        for (var i = _bullets.Count - 1; i >= 0; i--)
        {
            var bullet = _bullets[i];
            bullet.X += BulletSpeed * seconds;
            if (bullet.X > _screenWidth) _bullets.RemoveAt(i);
            else _bullets[i] = bullet;
        }

        _fireCooldown -= seconds;
        if (_input.Fire() && _fireCooldown <= 0)
        {
            _bullets.Add(_position + new Vector2(ShipWidth, ShipHeight / 2 - 1));
            _fireCooldown = FireInterval;
        }
    }

    /// <summary>Removes every bullet the callback reports as having hit something.</summary>
    public void ResolveHits(System.Func<Rectangle, bool> hits)
    {
        for (var i = _bullets.Count - 1; i >= 0; i--)
        {
            var area = new Rectangle(
                (int)_bullets[i].X, (int)_bullets[i].Y, BulletWidth, BulletHeight);
            if (hits(area)) _bullets.RemoveAt(i);
        }
    }

    public void AddScore(int points) => Score += points;

    public void TakeHit()
    {
        Health--;
        _safeLeft = SafeTime;
    }

    public void DrawBullets(SpriteBatch spriteBatch, Texture2D pixel)
    {
        foreach (var bullet in _bullets)
            spriteBatch.Draw(pixel,
                new Rectangle((int)bullet.X, (int)bullet.Y, BulletWidth, BulletHeight),
                Color.Yellow);
    }

    public void DrawShip(SpriteBatch spriteBatch, Texture2D pixel)
    {
        var blinkOff = IsSafe && (int)(_safeLeft * 10) % 2 == 0;
        if (!IsAlive || blinkOff) return;

        var x = (int)_position.X;
        var y = (int)_position.Y;
        spriteBatch.Draw(pixel, new Rectangle(x, y + 3, ShipWidth - 6, 6), Color.LightGray);
        spriteBatch.Draw(pixel, new Rectangle(x + 4, y, 8, ShipHeight), Color.SteelBlue);
        spriteBatch.Draw(pixel, new Rectangle(x + ShipWidth - 6, y + 5, 6, 2), Color.Orange);
    }
}
