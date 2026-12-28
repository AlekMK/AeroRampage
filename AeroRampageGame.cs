using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace AeroRampage;

public class AeroRampageGame : Game
{
    // The game always draws at this size; the result is scaled to the window.
    private const int VirtualWidth = 480;
    private const int VirtualHeight = 270;
    private const int ShipWidth = 24;
    private const int ShipHeight = 12;
    private const float ShipSpeed = 180f; // virtual pixels per second
    private const float BulletSpeed = 420f;
    private const float FireInterval = 0.15f; // seconds between shots

    private const int MaxHealth = 3;
    private const int BossEvery = 2000;   // points to earn before a boss appears
    private const int BossBonus = 1000;
    private const float SafeTime = 1.5f; // no damage for this long after a crash

    private readonly GraphicsDeviceManager _graphics;
    private readonly Starfield _stars = new(VirtualWidth, VirtualHeight);
    private readonly List<Vector2> _bullets = new();
    private float _fireCooldown;
    private EnemyWaves _enemies = new(VirtualWidth, VirtualHeight);
    private int _score;
    private Boss? _boss;
    private int _nextBossAt = BossEvery;
    private int _health = MaxHealth;
    private float _hitFlash; // seconds left of the "you were hit" blink
    private SpriteBatch _spriteBatch = null!;
    private RenderTarget2D _screen = null!;
    private Texture2D _pixel = null!;
    private Vector2 _ship = new(40, (VirtualHeight - ShipHeight) / 2f);

    public AeroRampageGame()
    {
        _graphics = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth = VirtualWidth * 3,
            PreferredBackBufferHeight = VirtualHeight * 3
        };
        Window.AllowUserResizing = true;
        Window.Title = "Aero Rampage";
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _screen = new RenderTarget2D(GraphicsDevice, VirtualWidth, VirtualHeight);
        // A single white pixel, stretched and tinted to draw placeholder shapes.
        _pixel = new Texture2D(GraphicsDevice, 1, 1);
        _pixel.SetData(new[] { Color.White });
    }

    protected override void Update(GameTime gameTime)
    {
        if (PlayerInput.Quit()) Exit();

        var seconds = (float)gameTime.ElapsedGameTime.TotalSeconds;
        _stars.Update(seconds);

        // Game over: the action freezes until the player restarts.
        if (_health <= 0)
        {
            if (PlayerInput.Restart()) Restart();
            base.Update(gameTime);
            return;
        }

        _ship += PlayerInput.Move() * ShipSpeed * seconds;
        _ship.X = MathHelper.Clamp(_ship.X, 0, VirtualWidth - ShipWidth);
        _ship.Y = MathHelper.Clamp(_ship.Y, 0, VirtualHeight - ShipHeight);

        UpdateShooting(seconds);
        if (_boss is null && _score >= _nextBossAt)
            _boss = new Boss(VirtualWidth, VirtualHeight);

        // No new waves during a boss fight.
        _enemies.Update(seconds, spawning: _boss is null);
        _boss?.Update(seconds, _ship + new Vector2(ShipWidth / 2f, ShipHeight / 2f));
        CheckCollisions(seconds);

        base.Update(gameTime);
    }

    private void UpdateShooting(float seconds)
    {
        // Walk backwards so removing a bullet doesn't skip the next one.
        for (var i = _bullets.Count - 1; i >= 0; i--)
        {
            var bullet = _bullets[i];
            bullet.X += BulletSpeed * seconds;
            if (bullet.X > VirtualWidth) _bullets.RemoveAt(i);
            else _bullets[i] = bullet;
        }

        _fireCooldown -= seconds;
        if (PlayerInput.Fire() && _fireCooldown <= 0)
        {
            _bullets.Add(_ship + new Vector2(ShipWidth, ShipHeight / 2 - 1));
            _fireCooldown = FireInterval;
        }
    }

    private void CheckCollisions(float seconds)
    {
        for (var i = _bullets.Count - 1; i >= 0; i--)
        {
            var bullet = new Rectangle((int)_bullets[i].X, (int)_bullets[i].Y, 8, 2);
            if (_enemies.TryHit(bullet))
                AddScore(100);
            else if (_boss is null || !_boss.TryHit(bullet))
                continue;

            _bullets.RemoveAt(i);
        }

        if (_boss is { IsDestroyed: true })
        {
            _boss = null;
            AddScore(BossBonus);
            _nextBossAt = _score + BossEvery;
        }

        // The ship is safe while it blinks after a crash.
        _hitFlash -= seconds;
        if (_hitFlash > 0) return;

        var ship = new Rectangle((int)_ship.X, (int)_ship.Y, ShipWidth, ShipHeight);
        if (_enemies.TryHit(ship) || (_boss?.Hurts(ship) ?? false))
        {
            _health--;
            _hitFlash = SafeTime;
        }
    }

    private void AddScore(int points)
    {
        _score += points;
        Window.Title = $"Aero Rampage - Score {_score}";
    }

    private void Restart()
    {
        _health = MaxHealth;
        _score = 0;
        _boss = null;
        _nextBossAt = BossEvery;
        _hitFlash = 0;
        _fireCooldown = 0;
        _bullets.Clear();
        _enemies = new EnemyWaves(VirtualWidth, VirtualHeight);
        _ship = new Vector2(40, (VirtualHeight - ShipHeight) / 2f);
        Window.Title = "Aero Rampage";
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.SetRenderTarget(_screen);
        GraphicsDevice.Clear(new Color(12, 16, 40));
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        _stars.Draw(_spriteBatch, _pixel);
        foreach (var bullet in _bullets)
            _spriteBatch.Draw(_pixel, new Rectangle((int)bullet.X, (int)bullet.Y, 8, 2), Color.Yellow);

        _enemies.Draw(_spriteBatch, _pixel);
        _boss?.Draw(_spriteBatch, _pixel);

        var x = (int)_ship.X;
        var y = (int)_ship.Y;
        var blinkOff = _hitFlash > 0 && (int)(_hitFlash * 10) % 2 == 0;
        if (_health > 0 && !blinkOff)
        {
            _spriteBatch.Draw(_pixel, new Rectangle(x, y + 3, ShipWidth - 6, 6), Color.LightGray);
            _spriteBatch.Draw(_pixel, new Rectangle(x + 4, y, 8, ShipHeight), Color.SteelBlue);
            _spriteBatch.Draw(_pixel, new Rectangle(x + ShipWidth - 6, y + 5, 6, 2), Color.Orange);
        }

        // Health: one green block per remaining hit.
        for (var i = 0; i < _health; i++)
            _spriteBatch.Draw(_pixel, new Rectangle(8 + i * 14, 8, 10, 6), Color.LimeGreen);

        if (_health <= 0)
            PixelText.DrawGameOver(_spriteBatch, _pixel, VirtualWidth, VirtualHeight);
        _spriteBatch.End();

        // Scale to the window, keeping the aspect ratio (black bars if needed).
        GraphicsDevice.SetRenderTarget(null);
        GraphicsDevice.Clear(Color.Black);
        var view = GraphicsDevice.PresentationParameters;
        var scale = Math.Min(
            view.BackBufferWidth / (float)VirtualWidth,
            view.BackBufferHeight / (float)VirtualHeight);
        var width = (int)(VirtualWidth * scale);
        var height = (int)(VirtualHeight * scale);
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        _spriteBatch.Draw(_screen, new Rectangle(
            (view.BackBufferWidth - width) / 2,
            (view.BackBufferHeight - height) / 2,
            width, height), Color.White);
        _spriteBatch.End();

        base.Draw(gameTime);
    }
}
