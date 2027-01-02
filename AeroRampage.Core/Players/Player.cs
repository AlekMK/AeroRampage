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
    private const int MaxMissiles = 16;

    private readonly AircraftDefinition _aircraft;
    private readonly IPlayerInput _input;
    private readonly int _screenWidth;
    private readonly int _screenHeight;
    private readonly BulletPool _bullets;
    private readonly BulletPool _missiles = new(MaxMissiles, 7, 4);
    private float _missileCooldown;
    private int _nextMissile; // which shot an alternating launcher fires next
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
        _missiles.Clear();
        _missileCooldown = 0;
        _nextMissile = 0;
    }

    /// <summary>The highest the ship may fly; above zero under a rail or in a tunnel.</summary>
    public float Top { get; set; }

    public void Update(float seconds, Func<Vector2, Vector2?>? findTarget = null)
    {
        _safeLeft -= seconds;

        _position += _input.Move() * _aircraft.Speed * seconds;
        _position.X = MathHelper.Clamp(_position.X, 0, _screenWidth - _aircraft.Sprite.Width);
        _position.Y = MathHelper.Clamp(_position.Y, Top, _screenHeight - _aircraft.Sprite.Height);

        _bullets.Update(seconds, _screenWidth, _screenHeight);
        _missiles.Update(seconds, _screenWidth, _screenHeight, findTarget);

        _fireCooldown -= seconds;
        _missileCooldown -= seconds;
        if (!_input.Fire()) return;

        if (_fireCooldown <= 0) FireVolley();
        if (_missileCooldown <= 0) LaunchMissiles();
    }

    /// <summary>Removes every bullet the callback (area, damage) reports as a hit.</summary>
    public void ResolveHits(Func<Rectangle, int, bool> hits, Func<bool>? passesThrough = null)
    {
        _bullets.ResolveHits(hits, passesThrough);
        _missiles.ResolveHits(hits);
    }

    /// <summary>Guided missiles in flight, for their smoke trails.</summary>
    public BulletPool Missiles => _missiles;

    public void UpgradeWeapon() =>
        WeaponLevel = Math.Min(WeaponLevel + 1, WeaponDefinition.LevelCount);

    public void AddScore(int points) => Score += points;

    public void TakeHit()
    {
        Health--;
        _safeLeft = _aircraft.SafeSeconds;
    }

    public void DrawBullets(SpriteBatch spriteBatch, EffectArt art)
    {
        switch (_aircraft.Weapon.Style)
        {
            case ShotStyle.Laser:
                ShotPainter.Lasers(spriteBatch, art, _bullets, new Color(255, 40, 130));
                break;
            case ShotStyle.HeavyPlasma:
                ShotPainter.Glowing(spriteBatch, art, _bullets, new Vector2(14, 9), Color.Orange);
                break;
            default:
                ShotPainter.Plasma(spriteBatch, art, _bullets);
                break;
        }
        ShotPainter.Missiles(spriteBatch, art, _missiles,
            _aircraft.Weapon.Style switch
            {
                ShotStyle.Laser => new Color(255, 45, 85),
                ShotStyle.HeavyPlasma => Color.Orange,
                _ => Color.DeepSkyBlue
            });
    }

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
        Launch(_bullets, level.Shots, _aircraft.Weapon.BulletSpeed, level.Damage, 0, level.Pierce);
        _fireCooldown = level.FireInterval;
    }

    private void LaunchMissiles()
    {
        if (_aircraft.Weapon.Levels[WeaponLevel - 1].Missiles is not { } missiles) return;

        ReadOnlySpan<Shot> shots = missiles.Shots;
        if (missiles.Alternate) shots = shots.Slice(_nextMissile++ % shots.Length, 1);
        Launch(_missiles, shots, missiles.Speed, missiles.Damage,
            MathHelper.ToRadians(missiles.TurnDegrees));
        _missileCooldown = missiles.Interval;
    }

    private void Launch(BulletPool pool, ReadOnlySpan<Shot> shots, float speed, int damage, float turnRate,
        bool pierce = false)
    {
        var muzzle = _position + new Vector2(_aircraft.Muzzle.X, _aircraft.Muzzle.Y);

        foreach (var shot in shots)
        {
            var radians = MathHelper.ToRadians(shot.Angle);
            var velocity = new Vector2(MathF.Cos(radians), MathF.Sin(radians)) * speed;
            pool.Add(muzzle + new Vector2(0, shot.OffsetY), velocity, damage, turnRate, pierce);
        }
    }
}
