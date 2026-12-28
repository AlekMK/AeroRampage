using System.Collections.Generic;
using AeroRampage.Input;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace AeroRampage.Players;

/// <summary>One player's ship, shots, health and score.</summary>
public class Player
{
    private readonly AircraftDefinition _aircraft;
    private readonly IPlayerInput _input;
    private readonly int _screenWidth;
    private readonly int _screenHeight;
    private readonly List<Vector2> _bullets = new();
    private Vector2 _position;
    private float _fireCooldown;
    private float _safeLeft; // seconds of blinking and safety left

    public Player(AircraftDefinition aircraft, IPlayerInput input, int screenWidth, int screenHeight)
    {
        _aircraft = aircraft;
        _input = input;
        _screenWidth = screenWidth;
        _screenHeight = screenHeight;
        Reset();
    }

    public int Health { get; private set; }
    public int Score { get; private set; }
    public bool IsAlive => Health > 0;
    public bool IsSafe => _safeLeft > 0;
    public Vector2 Center => Bounds.Center.ToVector2();

    /// <summary>The part of the ship that can be hit; smaller than the sprite.</summary>
    public Rectangle Bounds => new(
        (int)_position.X + _aircraft.Hitbox.X, (int)_position.Y + _aircraft.Hitbox.Y,
        _aircraft.Hitbox.Width, _aircraft.Hitbox.Height);

    public void Reset()
    {
        Health = _aircraft.MaxHealth;
        Score = 0;
        _position = new Vector2(40, (_screenHeight - _aircraft.Sprite.Height) / 2f);
        _fireCooldown = 0;
        _safeLeft = 0;
        _bullets.Clear();
    }

    public void Update(float seconds)
    {
        _safeLeft -= seconds;

        _position += _input.Move() * _aircraft.Speed * seconds;
        _position.X = MathHelper.Clamp(_position.X, 0, _screenWidth - _aircraft.Sprite.Width);
        _position.Y = MathHelper.Clamp(_position.Y, 0, _screenHeight - _aircraft.Sprite.Height);

        // Walk backwards so removing a bullet doesn't skip the next one.
        for (var i = _bullets.Count - 1; i >= 0; i--)
        {
            var bullet = _bullets[i];
            bullet.X += _aircraft.Weapon.BulletSpeed * seconds;
            if (bullet.X > _screenWidth) _bullets.RemoveAt(i);
            else _bullets[i] = bullet;
        }

        _fireCooldown -= seconds;
        if (_input.Fire() && _fireCooldown <= 0)
        {
            _bullets.Add(_position + new Vector2(_aircraft.Muzzle.X, _aircraft.Muzzle.Y));
            _fireCooldown = _aircraft.Weapon.FireInterval;
        }
    }

    /// <summary>Removes every bullet the callback reports as having hit something.</summary>
    public void ResolveHits(System.Func<Rectangle, bool> hits)
    {
        for (var i = _bullets.Count - 1; i >= 0; i--)
        {
            var area = new Rectangle(
                (int)_bullets[i].X, (int)_bullets[i].Y,
                _aircraft.Weapon.BulletWidth, _aircraft.Weapon.BulletHeight);
            if (hits(area)) _bullets.RemoveAt(i);
        }
    }

    public void AddScore(int points) => Score += points;

    public void TakeHit()
    {
        Health--;
        _safeLeft = _aircraft.SafeSeconds;
    }

    public void DrawBullets(SpriteBatch spriteBatch, Texture2D pixel)
    {
        foreach (var bullet in _bullets)
            spriteBatch.Draw(pixel,
                new Rectangle((int)bullet.X, (int)bullet.Y,
                    _aircraft.Weapon.BulletWidth, _aircraft.Weapon.BulletHeight),
                Color.Yellow);
    }

    public void DrawShip(SpriteBatch spriteBatch, Texture2D sprite)
    {
        var blinkOff = IsSafe && (int)(_safeLeft * 10) % 2 == 0;
        if (!IsAlive || blinkOff) return;

        var scale = _aircraft.Sprite.Width / (float)sprite.Width;
        spriteBatch.Draw(sprite, _position, null, Color.White, 0f, Vector2.Zero,
            scale, SpriteEffects.None, 0f);
    }
}
