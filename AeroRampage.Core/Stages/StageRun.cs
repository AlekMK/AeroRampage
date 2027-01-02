using System;
using AeroRampage.Bosses;
using AeroRampage.Campaign;
using AeroRampage.Effects;
using AeroRampage.Enemies;
using AeroRampage.Input;
using AeroRampage.Players;
using AeroRampage.Weapons;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace AeroRampage.Stages;

/// <summary>Textures a stage is drawn with. All are loaded once and shared by every run.</summary>
public sealed record StageArt(
    Texture2D Pixel,
    EffectArt Effects,
    Texture2D[] Bases,
    Texture2D[] Enemies,
    LeviathanSprites Boss,
    Texture2D WeaponPickup,
    Texture2D HealthPickup,
    Texture2D Girder,
    Texture2D TunnelWall);

/// <summary>
/// One flight through a stage, from its first wave (or a checkpoint) to the end. A retry is a
/// new run, so nothing has to be reset.
/// </summary>
public sealed class StageRun
{
    private const int BossBonus = 1000;
    private const float TrailInterval = 0.04f;

    private readonly StageDefinition _stage;
    private readonly LeviathanDefinition _bossDefinition;
    private readonly AircraftDefinition _aircraft;
    private readonly int _width;
    private readonly int _height;
    private readonly bool _startAtBoss;
    private readonly Particles _particles = new();
    private readonly EnemyWaves _enemies;
    private readonly GroundBases _bases;
    private readonly Overhead _overhead;
    private readonly Pickups _pickups;
    private readonly Func<Rectangle, int, bool> _hitByBullet; // cached to avoid allocating every frame
    private readonly Func<bool> _passesThrough; // cached for the same reason
    private readonly Func<Vector2, Vector2?> _findTarget; // cached for the same reason
    private bool _destroyed; // whether the last hit destroyed its target
    private Leviathan? _boss;
    private Vector2? _lastKill; // where the latest enemy was shot down
    private int _section;
    private float _trail;
    private float _time;

    /// <param name="from">Where to resume; the start of the stage when null.</param>
    /// <param name="startAtBoss">For testing: the boss arrives at once, against a full weapon.</param>
    public StageRun(StageDefinition stage, EnemyDefinition[] enemyTypes,
        LeviathanDefinition boss, AircraftDefinition aircraft, IPlayerInput input,
        int width, int height, int seed, Checkpoint? from = null, bool startAtBoss = false)
    {
        _stage = stage;
        _pickups = new Pickups(stage.WeaponDropKills, stage.HealthDropKills);
        _bossDefinition = boss;
        _aircraft = aircraft;
        _width = width;
        _height = height;
        _startAtBoss = startAtBoss = startAtBoss && stage.HasBoss;
        _hitByBullet = HitByBullet;
        _passesThrough = () => _destroyed;
        _findTarget = FindTarget;
        Seed = seed;

        // A stage with a floor is flown, fought and walked above it.
        var ground = height - stage.FloorHeight;
        Player = new Player(aircraft, input, width, ground);
        var weaponLevel = startAtBoss ? WeaponDefinition.LevelCount : from?.WeaponLevel ?? 1;
        while (Player.WeaponLevel < Math.Min(weaponLevel, WeaponDefinition.LevelCount))
            Player.UpgradeWeapon();
        if (from is not null) Player.AddScore(from.Score);

        _enemies = new EnemyWaves(
            enemyTypes, stage, width, ground, seed, _particles, from?.Section ?? 0);
        _bases = new GroundBases(stage.Bases, width, ground, seed, _particles,
            stage.BaseGapMin, stage.BaseGapMax);
        _section = _enemies.Section;
        _overhead = new Overhead(stage.Sections[_section].Ceiling, width);
    }

    /// <summary>A point worth saving was passed. Never raised in a boss test run.</summary>
    public event Action<Checkpoint>? CheckpointReached;

    public Player Player { get; }
    public int Seed { get; }
    public bool IsClear { get; private set; }
    public bool IsOver => IsClear || !Player.IsAlive;

    public void Update(float seconds)
    {
        _time += seconds;
        _particles.Update(seconds); // keeps burning after the run ends
        if (IsOver) return;         // the action freezes

        _overhead.Update(seconds);
        Player.Top = _overhead.LimitFor(Player.Bounds);
        Player.Update(seconds, _findTarget);
        _trail -= seconds;
        if (_trail <= 0)
        {
            _trail = TrailInterval;
            ShotPainter.Trail(_particles, Player.Missiles);
        }

        // The boss comes once every wave has flown past or been shot down.
        var wavesDone = _enemies.AllSpawned;
        var swept = wavesDone && _enemies.Count == 0;
        if (_boss is null && _stage.HasBoss && (_startAtBoss || swept))
        {
            _boss = new Leviathan(_bossDefinition, _width, _height, _particles);
            SaveCheckpoint(_stage.Sections.Length);
            DropRepairForBoss();
        }

        // No new waves during a boss fight or after the last one.
        _enemies.Update(seconds, Player.Center, spawning: _boss is null && !wavesDone);
        _boss?.Update(seconds, Player.Center);
        _bases.Update(seconds, Player.Center,
            armed: _boss is null && _enemies.Section >= _stage.BasesFireFromSection);

        // Each new section is a point to continue from.
        if (_enemies.Section != _section)
        {
            _section = _enemies.Section;
            SaveCheckpoint(_section);
            _overhead.Enter(_stage.Sections[_section].Ceiling);
        }

        _pickups.Update(seconds);
        CheckCollisions();

        // Without a boss the stage ends with its last enemy.
        if (!_stage.HasBoss && swept && Player.IsAlive) IsClear = true;
    }

    /// <param name="ship">The side view of the aircraft flown.</param>
    /// <param name="emblem">Its top view, for the health display.</param>
    public void Draw(SpriteBatch spriteBatch, StageArt art, Texture2D ship, Texture2D emblem)
    {
        _overhead.Draw(spriteBatch, art.Girder, art.TunnelWall, art.Pixel,
            _height - _stage.FloorHeight - 2);
        _bases.Draw(spriteBatch, art.Bases);
        _enemies.Draw(spriteBatch, art.Enemies, art.Effects);
        _pickups.Draw(spriteBatch, art.WeaponPickup, art.HealthPickup, art.Effects);
        _boss?.Draw(spriteBatch, art.Boss, art.Pixel, art.Effects);
        // Above the boss, so shots flying over its armour stay visible.
        Player.DrawBullets(spriteBatch, art.Effects);
        Player.DrawShip(spriteBatch, ship);
        _bases.DrawShots(spriteBatch, art.Effects);
        _particles.Draw(spriteBatch, art.Effects);
        Hud.Draw(spriteBatch, art.Pixel, emblem, _aircraft,
            Player.Health, Player.WeaponLevel, Player.Score, _time);
    }

    public int PickupCount => _pickups.Count;

    // One repair before the boss, where the last enemy fell. It is kept on the right half, so
    // there is time to reach it; if nothing was shot down it drifts in from the middle right.
    private void DropRepairForBoss()
    {
        var at = _lastKill ?? new Vector2(_width * 0.75f, _height / 2f);
        at.X = MathF.Max(at.X, _width / 2f);
        _pickups.Drop(PickupKind.Health, at);
    }

    private void SaveCheckpoint(int section)
    {
        if (_startAtBoss) return; // test runs are not progress
        CheckpointReached?.Invoke(
            new Checkpoint(_stage.Id, section, Player.WeaponLevel, Player.Score));
    }

    private void CheckCollisions()
    {
        Player.ResolveHits(_hitByBullet, _passesThrough);
        while (_pickups.TryCollect(Player.Bounds, out var pickup))
            if (pickup == PickupKind.Weapon) Player.UpgradeWeapon();
            else Player.Repair();

        if (_boss is { IsGone: true })
        {
            _boss = null;
            Player.AddScore(BossBonus);
            IsClear = true;
        }

        // The ship is safe while it blinks after a crash.
        if (Player.IsSafe) return;

        if (_enemies.Hurts(Player.Bounds) || _bases.Hurts(Player.Bounds) ||
            (_boss?.Hurts(Player.Bounds) ?? false))
        {
            Player.TakeHit();
            _particles.Explode(Player.Center, Player.IsAlive ? 12 : 30);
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

            if (score > 0) Player.AddScore(score);
            return true;
        }

        if (kill is { } destroyed)
        {
            _destroyed = true;
            _lastKill = destroyed.Position;
            _pickups.EnemyDestroyed(destroyed.Position);
            Player.AddScore(destroyed.Score);
        }

        return true;
    }
}
