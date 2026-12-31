using System;
using AeroRampage.Bosses;
using AeroRampage.Campaign;
using AeroRampage.Data;
using AeroRampage.Effects;
using AeroRampage.Enemies;
using AeroRampage.Input;
using AeroRampage.Menu;
using AeroRampage.Players;
using AeroRampage.Stages;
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
    private const int BossBonus = 1000;
    private const string StageId = "stage1";

    private readonly GraphicsDeviceManager _graphics;
    private readonly StageDefinition _stage = StageDefinition.LoadStage1();
    private Stage1Background _background = null!;
    private Particles _particles = null!; // created by Restart
    private GroundBases _bases = null!;   // created by Restart
    private Texture2D[] _baseSprites = null!;
    private EffectArt _effects = null!;
    private int _section;
    private float _trail;
    private float _time; // seconds since the game opened
    private bool _stageClear;
    private readonly AircraftDefinition[] _aircraft =
        Array.ConvertAll(AircraftDefinition.Ids, AircraftDefinition.Load);
    private readonly IPlayerInput _input =
        new KeyboardGamePadInput(PlayerIndex.One, useKeyboard: true);
    private readonly MenuInput _commands = new();
    private readonly ProgressStore _progress = new(ProgressStore.DefaultPath);
    private readonly TitleScreen _title;
    private bool _inMenu;
    private int _chosen; // index of the aircraft being flown
    private Player _player = null!; // created by Restart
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
    private readonly Func<bool> _passesThrough; // cached for the same reason
    private bool _destroyed; // whether the last hit destroyed its target
    private readonly Func<Vector2, Vector2?> _findTarget; // cached for the same reason
    private SpriteBatch _spriteBatch = null!;
    private RenderTarget2D _screen = null!;
    private Texture2D _pixel = null!;
    private Texture2D[] _shipSprites = null!;
    private Texture2D[] _topSprites = null!;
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
        _passesThrough = () => _destroyed;
        _fixedSeed = seed;
        _title = new TitleScreen(_aircraft);
        IsMouseVisible = true;
        _chosen = Math.Max(0, Array.IndexOf(AircraftDefinition.Ids, _progress.Progress.Aircraft));
        Restart();
        if (!startAtBoss) OpenMenu();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _screen = new RenderTarget2D(
            GraphicsDevice, VirtualWidth * RenderScale, VirtualHeight * RenderScale);
        // A single white pixel, stretched and tinted to draw placeholder shapes.
        _pixel = new Texture2D(GraphicsDevice, 1, 1);
        _pixel.SetData(new[] { Color.White });
        _background = new Stage1Background(
            GraphicsDevice, LoadTexture, VirtualWidth, VirtualHeight);
        _effects = new EffectArt(GraphicsDevice);
        _baseSprites = Array.ConvertAll(
            _stage.Bases, item => LoadTexture($"Assets.{item.Sprite}.png"));
        _shipSprites = Array.ConvertAll(
            AircraftDefinition.Ids, id => LoadTexture($"Assets.{id}.png"));
        _topSprites = Array.ConvertAll(
            AircraftDefinition.Ids, id => LoadTexture($"Assets.{id}_top.png"));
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
            ],
            LoadTexture("Assets.enemy_drone.png"),
            LoadTexture("Assets.drone_guardian.png"));
    }

    private Texture2D LoadTexture(string name)
    {
        using var stream = GameData.Open(name);
        return Texture2D.FromStream(GraphicsDevice, stream, DefaultColorProcessors.PremultiplyAlpha);
    }

    protected override void Update(GameTime gameTime)
    {
        _commands.Update();
        var seconds = (float)gameTime.ElapsedGameTime.TotalSeconds;
        _background.Update(seconds);
        _time += seconds;

        if (_inMenu)
        {
            if (IsActive) UpdateMenu();
            base.Update(gameTime);
            return;
        }

        if (_commands.Back)
        {
            OpenMenu();
            base.Update(gameTime);
            return;
        }

        _particles.Update(seconds); // keeps burning after the game ends

        // Game over or stage clear: the action freezes until the player restarts.
        if (!_player.IsAlive || _stageClear)
        {
            if (_commands.Restart)
            {
                if (_stageClear) OpenMenu();
                else Restart();
            }
            base.Update(gameTime);
            return;
        }

        _player.Update(seconds, _findTarget);
        _trail -= seconds;
        if (_trail <= 0)
        {
            _trail = 0.04f;
            ShotPainter.Trail(_particles, _player.Missiles);
        }
        // The boss comes once every wave has flown past or been shot down.
        var wavesDone = _enemies.AllSpawned;
        if (_boss is null && (_startAtBoss || (wavesDone && _enemies.Count == 0)))
        {
            _boss = new Leviathan(_leviathan, VirtualWidth, VirtualHeight, _particles);
            SaveCheckpoint(_stage.Sections.Length);
        }

        // No new waves during a boss fight or after the last one.
        _enemies.Update(seconds, _player.Center, spawning: _boss is null && !wavesDone);
        _boss?.Update(seconds, _player.Center);
        _bases.Update(seconds, _player.Center,
            armed: _boss is null && _enemies.Section >= _stage.BasesFireFromSection);

        // Each new section patches the ship up a little.
        if (_enemies.Section != _section)
        {
            _section = _enemies.Section;
            _player.Repair();
            SaveCheckpoint(_section);
        }
        _pickups.Update(seconds);
        CheckCollisions();

        base.Update(gameTime);
    }

    private void CheckCollisions()
    {
        _player.ResolveHits(_hitByBullet, _passesThrough);
        if (_pickups.TryCollect(_player.Bounds)) _player.UpgradeWeapon();

        if (_boss is { IsGone: true })
        {
            _boss = null;
            AddScore(BossBonus);
            _stageClear = true;
            if (!_startAtBoss) _progress.CompleteStage(StageId);
        }

        // The ship is safe while it blinks after a crash.
        if (_player.IsSafe) return;

        if (_enemies.Hurts(_player.Bounds) || _bases.Hurts(_player.Bounds) ||
            (_boss?.Hurts(_player.Bounds) ?? false))
        {
            _player.TakeHit();
            _particles.Explode(_player.Center, _player.IsAlive ? 12 : 30);
        }
    }

    // Waves stop during a boss fight, but stragglers can still be on screen.
    private Vector2? FindTarget(Vector2 from) =>
        _enemies.NearestAhead(from) ?? _boss?.NearestTargetAhead(from) ??
        _bases.NearestAhead(from);

    private bool HitByBullet(Rectangle bullet, int damage)
    {
        _destroyed = false;
        if (!_enemies.TryHit(bullet, damage, out var kill))
        {
            if (_boss?.TryHit(bullet, damage) ?? false) return true;
            if (!_bases.TryHit(bullet, damage, out var score)) return false;

            if (score > 0) AddScore(score);
            return true;
        }

        if (kill is { } destroyed)
        {
            _destroyed = true;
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

    private void UpdateMenu()
    {
        Point? click = null;
        if (_commands.Click is { } mouse)
        {
            var view = ViewArea();
            if (view.Width > 0 && view.Contains(mouse))
                click = new Point(
                    (mouse.X - view.X) * VirtualWidth / view.Width,
                    (mouse.Y - view.Y) * VirtualHeight / view.Height);
        }

        var action = _title.Update(_commands, click);
        if (action == MenuAction.None) return;
        if (action == MenuAction.Exit)
        {
            Exit();
            return;
        }

        _chosen = _title.Selected;
        _progress.RememberAircraft(AircraftDefinition.Ids[_chosen]);
        _inMenu = false;
        Restart(action == MenuAction.Continue ? _progress.Progress.Checkpoint : null);
    }

    private void OpenMenu()
    {
        _inMenu = true;
        var checkpoint = _progress.Progress.Checkpoint;
        var status = checkpoint is null
            ? (_progress.IsCompleted(StageId) ? "STAGE 1 COMPLETE" : "")
            : checkpoint.Section >= _stage.Sections.Length
                ? "CONTINUE: STAGE 1 BOSS"
                : $"CONTINUE: STAGE 1 PART {checkpoint.Section + 1}/{_stage.Sections.Length}";
        _title.Open(_chosen, checkpoint is not null, status);
        Window.Title = "Aero Rampage";
    }

    private void SaveCheckpoint(int section)
    {
        if (_startAtBoss) return; // test runs are not progress
        _progress.ReachCheckpoint(
            new Checkpoint(StageId, section, _player.WeaponLevel, _player.Score));
    }

    /// <param name="from">Where to resume; the start of the stage when null.</param>
    private void Restart(Checkpoint? from = null)
    {
        _player = new Player(_aircraft[_chosen], _input, VirtualWidth, VirtualHeight);
        if (from is not null)
        {
            for (var level = 1; level < from.WeaponLevel; level++) _player.UpgradeWeapon();
            _player.AddScore(from.Score);
        }
        if (_startAtBoss)
        {
            // Testing the boss: start with the full weapon, as a real run would have it.
            _player.UpgradeWeapon();
            _player.UpgradeWeapon();
        }
        _pickups.Reset();
        _boss = null;
        _stageClear = false;
        _seed = _fixedSeed ?? Random.Shared.Next(100_000);
        _particles = new Particles();
        _enemies = new EnemyWaves(_enemyTypes, _stage, VirtualWidth, VirtualHeight,
            _seed, _particles, from?.Section ?? 0);
        _bases = new GroundBases(_stage.Bases, VirtualWidth, VirtualHeight, _seed, _particles);
        _section = _enemies.Section;
        UpdateTitle();
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.SetRenderTarget(_screen);
        _spriteBatch.Begin(
            samplerState: SamplerState.LinearClamp,
            transformMatrix: Matrix.CreateScale(RenderScale));
        _background.Draw(_spriteBatch);
        if (_inMenu)
            _title.Draw(_spriteBatch, _pixel, _topSprites);
        else
            DrawStage();
        _spriteBatch.End();

        // Scale to the window, keeping the aspect ratio (black bars if needed).
        GraphicsDevice.SetRenderTarget(null);
        GraphicsDevice.Clear(Color.Black);
        _spriteBatch.Begin(samplerState: SamplerState.LinearClamp);
        _spriteBatch.Draw(_screen, ViewArea(), Color.White);
        _spriteBatch.End();

        base.Draw(gameTime);
    }

    // The part of the window the picture fills.
    private Rectangle ViewArea()
    {
        var view = GraphicsDevice.PresentationParameters;
        var scale = Math.Min(
            view.BackBufferWidth / (float)VirtualWidth,
            view.BackBufferHeight / (float)VirtualHeight);
        var width = (int)(VirtualWidth * scale);
        var height = (int)(VirtualHeight * scale);
        return new Rectangle(
            (view.BackBufferWidth - width) / 2,
            (view.BackBufferHeight - height) / 2,
            width, height);
    }

    private void DrawStage()
    {
        _bases.Draw(_spriteBatch, _baseSprites);
        _enemies.Draw(_spriteBatch, _enemySprites, _effects);
        _pickups.Draw(_spriteBatch, _pixel);
        _boss?.Draw(_spriteBatch, _leviathanSprites, _pixel, _effects);
        // Above the boss, so shots flying over its armour stay visible.
        _player.DrawBullets(_spriteBatch, _effects);
        _player.DrawShip(_spriteBatch, _shipSprites[_chosen]);
        _bases.DrawShots(_spriteBatch, _effects);
        _particles.Draw(_spriteBatch, _effects);

        Hud.Draw(_spriteBatch, _pixel, _topSprites[_chosen], _aircraft[_chosen],
            _player.Health, _player.WeaponLevel, _time);

        if (!_player.IsAlive || _stageClear)
        {
            if (_commands.Restart)
            {
                if (_stageClear) OpenMenu();
                else Restart();
            }
            base.Update(gameTime);
            return;
        }

        _player.Update(seconds, _findTarget);
        _trail -= seconds;
        if (_trail <= 0)
        {
            _trail = 0.04f;
            ShotPainter.Trail(_particles, _player.Missiles);
        }
        // The boss comes once every wave has flown past or been shot down.
        var wavesDone = _enemies.AllSpawned;
        if (_boss is null && (_startAtBoss || (wavesDone && _enemies.Count == 0)))
        {
            _boss = new Leviathan(_leviathan, VirtualWidth, VirtualHeight, _particles);
            SaveCheckpoint(_stage.Sections.Length);
        }

        // No new waves during a boss fight or after the last one.
        _enemies.Update(seconds, _player.Center, spawning: _boss is null && !wavesDone);
        _boss?.Update(seconds, _player.Center);
        _bases.Update(seconds, _player.Center,
            armed: _boss is null && _enemies.Section >= _stage.BasesFireFromSection);

        // Each new section patches the ship up a little.
        if (_enemies.Section != _section)
        {
            _section = _enemies.Section;
            _player.Repair();
            SaveCheckpoint(_section);
        }
        _pickups.Update(seconds);
        CheckCollisions();

        base.Update(gameTime);
    }

    private void CheckCollisions()
    {
        _player.ResolveHits(_hitByBullet, _passesThrough);
        if (_pickups.TryCollect(_player.Bounds)) _player.UpgradeWeapon();

        if (_boss is { IsGone: true })
        {
            _boss = null;
            AddScore(BossBonus);
            _stageClear = true;
            if (!_startAtBoss) _progress.CompleteStage(StageId);
        }

        // The ship is safe while it blinks after a crash.
        if (_player.IsSafe) return;

        if (_enemies.Hurts(_player.Bounds) || _bases.Hurts(_player.Bounds) ||
            (_boss?.Hurts(_player.Bounds) ?? false))
        {
            _player.TakeHit();
            _particles.Explode(_player.Center, _player.IsAlive ? 12 : 30);
        }
    }

    // Waves stop during a boss fight, but stragglers can still be on screen.
    private Vector2? FindTarget(Vector2 from) =>
        _enemies.NearestAhead(from) ?? _boss?.NearestTargetAhead(from) ??
        _bases.NearestAhead(from);

    private bool HitByBullet(Rectangle bullet, int damage)
    {
        _destroyed = false;
        if (!_enemies.TryHit(bullet, damage, out var kill))
        {
            if (_boss?.TryHit(bullet, damage) ?? false) return true;
            if (!_bases.TryHit(bullet, damage, out var score)) return false;

            if (score > 0) AddScore(score);
            return true;
        }

        if (kill is { } destroyed)
        {
            _destroyed = true;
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

    private void UpdateMenu()
    {
        Point? click = null;
        if (_commands.Click is { } mouse)
        {
            var view = ViewArea();
            if (view.Width > 0 && view.Contains(mouse))
                click = new Point(
                    (mouse.X - view.X) * VirtualWidth / view.Width,
                    (mouse.Y - view.Y) * VirtualHeight / view.Height);
        }

        var action = _title.Update(_commands, click);
        if (action == MenuAction.None) return;
        if (action == MenuAction.Exit)
        {
            Exit();
            return;
        }

        _chosen = _title.Selected;
        _progress.RememberAircraft(AircraftDefinition.Ids[_chosen]);
        _inMenu = false;
        Restart(action == MenuAction.Continue ? _progress.Progress.Checkpoint : null);
    }

    private void OpenMenu()
    {
        _inMenu = true;
        var checkpoint = _progress.Progress.Checkpoint;
        var status = checkpoint is null
            ? (_progress.IsCompleted(StageId) ? "STAGE 1 COMPLETE" : "")
            : checkpoint.Section >= _stage.Sections.Length
                ? "CONTINUE: STAGE 1 BOSS"
                : $"CONTINUE: STAGE 1 PART {checkpoint.Section + 1}/{_stage.Sections.Length}";
        _title.Open(_chosen, checkpoint is not null, status);
        Window.Title = "Aero Rampage";
    }

    private void SaveCheckpoint(int section)
    {
        if (_startAtBoss) return; // test runs are not progress
        _progress.ReachCheckpoint(
            new Checkpoint(StageId, section, _player.WeaponLevel, _player.Score));
    }

    /// <param name="from">Where to resume; the start of the stage when null.</param>
    private void Restart(Checkpoint? from = null)
    {
        _player = new Player(_aircraft[_chosen], _input, VirtualWidth, VirtualHeight);
        if (from is not null)
        {
            for (var level = 1; level < from.WeaponLevel; level++) _player.UpgradeWeapon();
            _player.AddScore(from.Score);
        }
        if (_startAtBoss)
        {
            // Testing the boss: start with the full weapon, as a real run would have it.
            _player.UpgradeWeapon();
            _player.UpgradeWeapon();
        }
        _pickups.Reset();
        _boss = null;
        _stageClear = false;
        _seed = _fixedSeed ?? Random.Shared.Next(100_000);
        _particles = new Particles();
        _enemies = new EnemyWaves(_enemyTypes, _stage, VirtualWidth, VirtualHeight,
            _seed, _particles, from?.Section ?? 0);
        _bases = new GroundBases(_stage.Bases, VirtualWidth, VirtualHeight, _seed, _particles);
        _section = _enemies.Section;
        UpdateTitle();
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.SetRenderTarget(_screen);
        _spriteBatch.Begin(
            samplerState: SamplerState.LinearClamp,
            transformMatrix: Matrix.CreateScale(RenderScale));
        _background.Draw(_spriteBatch);
        if (_inMenu)
            _title.Draw(_spriteBatch, _pixel, _topSprites);
        else
            DrawStage();
        _spriteBatch.End();

        // Scale to the window, keeping the aspect ratio (black bars if needed).
        GraphicsDevice.SetRenderTarget(null);
        GraphicsDevice.Clear(Color.Black);
        _spriteBatch.Begin(samplerState: SamplerState.LinearClamp);
        _spriteBatch.Draw(_screen, ViewArea(), Color.White);
        _spriteBatch.End();

        base.Draw(gameTime);
    }

    // The part of the window the picture fills.
    private Rectangle ViewArea()
    {
        var view = GraphicsDevice.PresentationParameters;
        var scale = Math.Min(
            view.BackBufferWidth / (float)VirtualWidth,
            view.BackBufferHeight / (float)VirtualHeight);
        var width = (int)(VirtualWidth * scale);
        var height = (int)(VirtualHeight * scale);
        return new Rectangle(
            (view.BackBufferWidth - width) / 2,
            (view.BackBufferHeight - height) / 2,
            width, height);
    }

    private void DrawStage()
    {
        _bases.Draw(_spriteBatch, _baseSprites);
        _enemies.Draw(_spriteBatch, _enemySprites, _effects);
        _pickups.Draw(_spriteBatch, _pixel);
        _boss?.Draw(_spriteBatch, _leviathanSprites, _pixel, _effects);
        // Above the boss, so shots flying over its armour stay visible.
        _player.DrawBullets(_spriteBatch, _effects);
        _player.DrawShip(_spriteBatch, _shipSprites[_chosen]);
        _bases.DrawShots(_spriteBatch, _effects);
        _particles.Draw(_spriteBatch, _effects);

        // Health: one green block per remaining hit.
        for (var i = 0; i < _player.Health; i++)
            _spriteBatch.Draw(_pixel, new Rectangle(8 + i * 14, 8, 10, 6), Color.LimeGreen);

        // Weapon level: one gold bar per level.
        for (var i = 0; i < _player.WeaponLevel; i++)
            _spriteBatch.Draw(_pixel, new Rectangle(8 + i * 14, 18, 10, 3), Color.Gold);

        if (!_player.IsAlive || _stageClear)
        {
            PixelText.DrawCentered(_spriteBatch, _pixel, _stageClear ? "STAGE CLEAR" : "GAME OVER",
                VirtualWidth / 2, 120, 6, Color.White);
            PixelText.DrawCentered(_spriteBatch, _pixel,
                _stageClear ? "ENTER: MENU" : "ENTER: RETRY   ESC: MENU",
                VirtualWidth / 2, 160, 2, Color.White);
        }
    }
}
