using System;
using AeroRampage.Effects;
using AeroRampage.Input;
using AeroRampage.Weapons;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace AeroRampage.Players;

/// <summary>One player's ship, shots, health and score.</summary>
public class Player
{
    private const int MaxBullets = 128;

    private readonly AircraftDefinition _aircraft;
    private readonly IPlayerInput _input;
    private readonly int _screenWidth;
    private readonly int _screenHeight;
    private readonly BulletPool _bullets;
    private Vector2 _position;
    private float _fireCooldown;
    private float _safeLeft; // seconds of blinking and safety left

    public Player(AircraftDefinition aircraft, IPlayerInput input, int screenWidth, int screenHeight)
    {
        _aircraft = aircraft;
        _input = input;
        _bullets = new BulletPool(
            MaxBullets, aircraft.Weapon.BulletWidth, aircraft.Weapon.BulletHeight);
        _screenWidth = screenWidth;
        _screenHeight = screenHeight;
        Reset();
    }

    public int Health { get; private set; }
    public int Score { get; private set; }
    public int WeaponLevel { get; private set; }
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
        WeaponLevel = 1;
        _position = new Vector2(40, (_screenHeight - _aircraft.Sprite.Height) / 2f);
        _fireCooldown = 0;
        _safeLeft = 0;
        _bullets.Clear();
    }

    public void Update(float seconds, Func<Vector2, Vector2?>? findTarget = null)
    {
        _safeLeft -= seconds;

        _position += _input.Move() * _aircraft.Speed * seconds;
        _position.X = MathHelper.Clamp(_position.X, 0, _screenWidth - _aircraft.Sprite.Width);
        _position.Y = MathHelper.Clamp(_position.Y, 0, _screenHeight - _aircraft.Sprite.Height);

        _bullets.Update(seconds, _screenWidth, _screenHeight, findTarget);

        _fireCooldown -= seconds;
        if (_input.Fire() && _fireCooldown <= 0)
            FireVolley();
    }

    /// <summary>Removes every bullet the callback (area, damage) reports as a hit.</summary>
    public void ResolveHits(Func<Rectangle, int, bool> hits) => _bullets.ResolveHits(hits);

    public void UpgradeWeapon() =>
        WeaponLevel = Math.Min(WeaponLevel + 1, WeaponDefinition.LevelCount);

    public void AddScore(int points) => Score += points;

    public void TakeHit()
    {
        Health--;
        _safeLeft = _aircraft.SafeSeconds;
    }

    public void DrawBullets(SpriteBatch spriteBatch, EffectArt art) =>
        ShotPainter.Glowing(spriteBatch, art, _bullets, new Vector2(11, 3), Color.Aqua);

    /// <summary>Gives back one hit, up to the aircraft's maximum.</summary>
    public void Repair() => Health = Math.Min(Health + 1, _aircraft.MaxHealth);

    public void DrawShip(SpriteBatch spriteBatch, Texture2D sprite)
    {
        var blinkOff = IsSafe && (int)(_safeLeft * 10) % 2 == 0;
        if (!IsAlive || blinkOff) return;

        var scale = _aircraft.Sprite.Width / (float)sprite.Width;
        spriteBatch.Draw(sprite, _position, null, Color.White, 0f, Vector2.Zero,
            scale, SpriteEffects.None, 0f);
    }

    private void FireVolley()
    {
        var level = _aircraft.Weapon.Levels[WeaponLevel - 1];
        var muzzle = _position + new Vector2(_aircraft.Muzzle.X, _aircraft.Muzzle.Y);

        foreach (var shot in level.Shots)
        {
            var radians = MathHelper.ToRadians(shot.Angle);
            var velocity = new Vector2(MathF.Cos(radians), MathF.Sin(radians)) *
                           _aircraft.Weapon.BulletSpeed;
            _bullets.Add(muzzle + new Vector2(0, shot.OffsetY), velocity, level.Damage,
                MathHelper.ToRadians(level.HomingDegrees));
        }

        _fireCooldown = level.FireInterval;
    }
}
