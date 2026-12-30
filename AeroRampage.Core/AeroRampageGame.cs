using System;
using AeroRampage.Bosses;
using AeroRampage.Data;
using AeroRampage.Enemies;
using AeroRampage.Input;
using AeroRampage.Players;
using AeroRampage.Weapons;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace AeroRampage;

public class AeroRampageGame : Game
{
    // Game logic uses these units. The picture is drawn RenderScale times larger
    // (1920x1080) and then scaled to the window.
    private const int VirtualWidth = 480;
    private const int VirtualHeight = 270;
    private const int RenderScale = 4;
    private const int BossEvery = 2000;   // points to earn before a boss appears
    private const int BossBonus = 1000;

    private readonly GraphicsDeviceManager _graphics;
    private readonly Starfield _stars = new(VirtualWidth, VirtualHeight);
    private readonly Player _player = new(
        AircraftDefinition.LoadFalcon(),
        new KeyboardGamePadInput(PlayerIndex.One, useKeyboard: true),
        VirtualWidth, VirtualHeight);
    private readonly int? _fixedSeed;
    private readonly bool _startAtBoss;
    private int _seed;
    private readonly EnemyDefinition[] _enemyTypes = EnemyDefinition.LoadAll();
    private EnemyWaves _enemies = null!; // created by Restart
    private Texture2D[] _enemySprites = null!;
    private readonly LeviathanDefinition _leviathan = LeviathanDefinition.Load();
    private Leviathan? _boss;
    private readonly UpgradePickups _pickups = new();
    private readonly Func<Rectangle, int, bool> _hitByBullet; // cached to avoid allocating every frame
    private readonly Func<Vector2, Vector2?> _findTarget; // cached for the same reason
    private int _nextBossAt;
    private SpriteBatch _spriteBatch = null!;
    private RenderTarget2D _screen = null!;
    private Texture2D _pixel = null!;
    private Texture2D _falcon = null!;
    private LeviathanSprites _leviathanSprites = null!;

    /// <param name="seed">Replays the same waves every run; random when omitted.</param>
    /// <param name="startAtBoss">For testing: the boss arrives at once.</param>
    public AeroRampageGame(int? seed = null, bool startAtBoss = false)
    {
        _startAtBoss = startAtBoss;
        _graphics = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth = VirtualWidth * 3,
            PreferredBackBufferHeight = VirtualHeight * 3
        };
        Window.AllowUserResizing = true;
        _hitByBullet = HitByBullet;
        _findTarget = FindTarget;
        _fixedSeed = seed;
        Restart();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _screen = new RenderTarget2D(
            GraphicsDevice, VirtualWidth * RenderScale, VirtualHeight * RenderScale);
        // A single white pixel, stretched and tinted to draw placeholder shapes.
        _pixel = new Texture2D(GraphicsDevice, 1, 1);
        _pixel.SetData(new[] { Color.White });
        _falcon = LoadTexture("Assets.falcon.png");
        _enemySprites = Array.ConvertAll(
            _enemyTypes, type => LoadTexture($"Assets.{type.Sprite}.png"));
        _leviathanSprites = new LeviathanSprites(
            LoadTexture("Assets.leviathan.png"),
            LoadTexture("Assets.leviathan_siege.png"),
            LoadTexture("Assets.leviathan_overload.png"),
            LoadTexture("Assets.leviathan_destroyed.png"),
            [
                LoadTexture("Assets.leviathan_turret1_damaged.png"),
                LoadTexture("Assets.leviathan_turret2_damaged.png"),
                LoadTexture("Assets.leviathan_turret3_damaged.png"),
                LoadTexture("Assets.leviathan_turret4_damaged.png")
            ],
            [
                LoadTexture("Assets.leviathan_bay1_damaged.png"),
                LoadTexture("Assets.leviathan_bay2_damaged.png")
            ],
            [
                LoadTexture("Assets.leviathan_engine1_damaged.png"),
                LoadTexture("Assets.leviathan_engine2_damaged.png")
            ]);
    }

    private Texture2D LoadTexture(string name)
    {
        using var stream = GameData.Open(name);
        return Texture2D.FromStream(GraphicsDevice, stream, DefaultColorProcessors.PremultiplyAlpha);
    }

    protected override void Update(GameTime gameTime)
    {
        if (GameCommands.Quit()) Exit();

        var seconds = (float)gameTime.ElapsedGameTime.TotalSeconds;
        _stars.Update(seconds);

        // Game over: the action freezes until the player restarts.
        if (!_player.IsAlive)
        {
            if (GameCommands.Restart()) Restart();
            base.Update(gameTime);
            return;
        }

        _player.Update(seconds, _findTarget);
        if (_boss is null && _player.Score >= _nextBossAt)
            _boss = new Leviathan(_leviathan, VirtualWidth, VirtualHeight);

        // No new waves during a boss fight.
        _enemies.Update(seconds, _player.Center, spawning: _boss is null);
        _boss?.Update(seconds, _player.Center);
        _pickups.Update(seconds);
        CheckCollisions();

        base.Update(gameTime);
    }

    private void CheckCollisions()
    {
        _player.ResolveHits(_hitByBullet);
        if (_pickups.TryCollect(_player.Bounds)) _player.UpgradeWeapon();

        if (_boss is { IsGone: true })
        {
            _boss = null;
            AddScore(BossBonus);
            _nextBossAt = _player.Score + BossEvery;
        }

        // The ship is safe while it blinks after a crash.
        if (_player.IsSafe) return;

        if (_enemies.Hurts(_player.Bounds) || (_boss?.Hurts(_player.Bounds) ?? false))
            _player.TakeHit();
    }

    // Waves stop during a boss fight, but stragglers can still be on screen.
    private Vector2? FindTarget(Vector2 from) =>
        _enemies.NearestAhead(from) ?? _boss?.NearestTargetAhead(from);

    private bool HitByBullet(Rectangle bullet, int damage)
    {
        if (!_enemies.TryHit(bullet, damage, out var kill))
            return _boss?.TryHit(bullet, damage) ?? false;

        if (kill is { } destroyed)
        {
            _pickups.EnemyDestroyed(destroyed.Position);
            AddScore(destroyed.Score);
        }

        return true;
    }

    private void AddScore(int points)
    {
        _player.AddScore(points);
        UpdateTitle();
    }

    // The seed is shown so an interesting run can be replayed with --seed.
    private void UpdateTitle() =>
        Window.Title = $"Aero Rampage - Score {_player.Score} - Seed {_seed}";

    private void Restart()
    {
        _player.Reset();
        _pickups.Reset();
        _boss = null;
        _nextBossAt = _startAtBoss ? 0 : BossEvery;
        _seed = _fixedSeed ?? Random.Shared.Next(100_000);
        _enemies = new EnemyWaves(_enemyTypes, VirtualWidth, VirtualHeight, _seed);
        UpdateTitle();
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.SetRenderTarget(_screen);
        GraphicsDevice.Clear(new Color(12, 16, 40));
        _spriteBatch.Begin(
            samplerState: SamplerState.LinearClamp,
            transformMatrix: Matrix.CreateScale(RenderScale));
        _stars.Draw(_spriteBatch, _pixel);

        _enemies.Draw(_spriteBatch, _enemySprites, _pixel);
        _pickups.Draw(_spriteBatch, _pixel);
        _boss?.Draw(_spriteBatch, _leviathanSprites, _pixel);
        // Above the boss, so shots flying over its armour stay visible.
        _player.DrawBullets(_spriteBatch, _pixel);

        _player.DrawShip(_spriteBatch, _falcon);

        // Health: one green block per remaining hit.
        for (var i = 0; i < _player.Health; i++)
            _spriteBatch.Draw(_pixel, new Rectangle(8 + i * 14, 8, 10, 6), Color.LimeGreen);

        // Weapon level: one gold bar per level.
        for (var i = 0; i < _player.WeaponLevel; i++)
            _spriteBatch.Draw(_pixel, new Rectangle(8 + i * 14, 18, 10, 3), Color.Gold);

        if (!_player.IsAlive)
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
        _spriteBatch.Begin(samplerState: SamplerState.LinearClamp);
        _spriteBatch.Draw(_screen, new Rectangle(
            (view.BackBufferWidth - width) / 2,
            (view.BackBufferHeight - height) / 2,
            width, height), Color.White);
        _spriteBatch.End();

        base.Draw(gameTime);
    }
}
