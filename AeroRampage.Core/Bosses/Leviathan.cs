using System;
using AeroRampage.Effects;
using AeroRampage.Players;
using AeroRampage.Weapons;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace AeroRampage.Bosses;

public enum BossPhase { Assault, Siege, Overload, Destroyed }

/// <summary>
/// Textures used to draw LEVIATHAN: one hull per phase, plus damaged pictures of the turrets
/// (Assault), missile bays and engines (Siege). All share one scale.
/// </summary>
public sealed record LeviathanSprites(
    Texture2D Assault, Texture2D Siege, Texture2D Overload, Texture2D Destroyed,
    Texture2D[] DamagedTurrets, Texture2D[] DamagedBays, Texture2D[] DamagedEngines,
    Texture2D StrikerDrone, Texture2D GuardianDrone);

/// <summary>
/// The Stage 1 boss. Each phase ends when its weak points are destroyed: the turrets (Assault),
/// then the missile bays and engines (Siege), then the reactor (Overload). Lost engines slow its
/// movement for the rest of the fight.
/// </summary>
public class Leviathan
{
    private enum Attack { Bolts, Beam, Wave }

    private const float MuzzleLength = 16f;
    private const float BlinkSeconds = 0.16f; // lit for the first half, then dark
    private const float PhaseShieldSeconds = 1.5f; // no damage or attacks between phases
    private const float WreckSeconds = 4f;
    private const float BurstGap = 0.35f;
    private const int Bursts = 3;
    private const int LaneMargin = 3; // weak points are a little taller to shots than drawn

    private static readonly Color[] BarColors =
        [new(255, 205, 40), new(255, 120, 20), new(225, 30, 40)]; // in phase order

    private readonly LeviathanDefinition _definition;
    private readonly int _screenWidth;
    private readonly int _screenHeight;

    // Weak points: turrets first, then missile bays, engines and the reactor.
    private readonly (Area Area, BossPhase Phase)[] _parts;
    private readonly int[] _partHealth;
    private readonly int[] _fullHealth;
    private readonly float[] _blink; // time left in each weak point's hit blink
    private readonly float[] _cooldowns;

    private readonly BulletPool _bolts = new(64, 5, 5);
    private readonly BulletPool _missiles = new(32, 7, 4);
    private readonly BulletPool _wave = new(64, 6, 6);
    private readonly (Vector2 Position, int Health, bool Guardian, float Cooldown)[] _drones;
    private readonly Particles _particles;
    private float _trail;
    private float _hullWear; // damage from hull hits that has not yet added up to a point
    private readonly Func<Rectangle, int, bool> _touches;
    private readonly Func<Vector2, Vector2?> _homeOnPlayer;

    private Vector2 _position;
    private Vector2 _target;
    private Rectangle _touchArea;
    private float _bobAge;
    private float _mobility = 1f; // 1 with all engines; eases down as they are lost
    private float _smoke;
    private float _shield;
    private float _droneCooldown = 1.5f;
    private float _wreckAge;
    private float _fallSpeed;
    private float _nextBurst;
    private int _wreckBursts;

    private Attack _attack;
    private float _attackClock; // counts up from the start of the current Overload attack
    private int _burstsFired;

    public Leviathan(LeviathanDefinition definition, int screenWidth, int screenHeight,
        Particles? particles = null)
    {
        _particles = particles ?? new Particles();
        _definition = definition;
        _screenWidth = screenWidth;
        _screenHeight = screenHeight;
        _drones = new (Vector2, int, bool, float)[definition.Drones.Max];
        _position = new Vector2(screenWidth, RestingY);
        _target = new Vector2(0, screenHeight / 2f);
        _touches = (area, _) => area.Intersects(_touchArea);
        // A missile only follows while the player is still ahead of it, so none can circle forever.
        _homeOnPlayer = from => _target.X < from.X ? _target : null;

        var turrets = definition.Turrets.Length;
        var bays = definition.MissileBays.Length;
        var count = turrets + bays + definition.Engines.Length + 1;
        _parts = new (Area, BossPhase)[count];
        _partHealth = new int[count];
        _cooldowns = new float[count];
        _blink = new float[count];

        for (var i = 0; i < turrets; i++)
        {
            var turret = definition.Turrets[i];
            _parts[i] = (turret.Area, BossPhase.Assault);
            _partHealth[i] = turret.Health;
            _cooldowns[i] = turret.FirstShot;
        }

        for (var i = 0; i < definition.MissileBays.Length; i++)
        {
            var bay = definition.MissileBays[i];
            _parts[turrets + i] = (bay.Area, BossPhase.Siege);
            _partHealth[turrets + i] = bay.Health;
            _cooldowns[turrets + i] = bay.FirstShot;
        }

        for (var i = 0; i < definition.Engines.Length; i++)
        {
            var engine = definition.Engines[i];
            _parts[turrets + bays + i] = (engine.Area, BossPhase.Siege);
            _partHealth[turrets + bays + i] = engine.Health;
        }

        _parts[count - 1] = (definition.Reactor.Area, BossPhase.Overload);
        _partHealth[count - 1] = definition.Reactor.Health;

        _fullHealth = (int[])_partHealth.Clone();
        Health = definition.MaxHealth;
    }

    public BossPhase Phase { get; private set; }

    /// <summary>Whole-boss health; only damage to weak points lowers it.</summary>
    public int Health { get; private set; }

    /// <summary>How much of the current phase's weak points is left, from 1 down to 0.</summary>
    public float PhaseHealth
    {
        get
        {
            int left = 0, full = 0;
            for (var i = 0; i < _parts.Length; i++)
            {
                if (_parts[i].Phase != Phase) continue;
                left += _partHealth[i];
                full += _fullHealth[i];
            }

            return full == 0 ? 0 : left / (float)full;
        }
    }

    /// <summary>Projectiles of all kinds in flight.</summary>
    public int ShotCount => _bolts.Count + _missiles.Count + _wave.Count;

    public int DroneCount
    {
        get
        {
            var count = 0;
            foreach (var drone in _drones)
                if (drone.Health > 0) count++;
            return count;
        }
    }

    public int GuardianCount
    {
        get
        {
            var count = 0;
            foreach (var drone in _drones)
                if (drone.Health > 0 && drone.Guardian) count++;
            return count;
        }
    }

    /// <summary>True once the wreck has finished falling.</summary>
    public bool IsGone => Phase == BossPhase.Destroyed && _wreckAge >= WreckSeconds;

    private float RestingY => (_screenHeight - _definition.Height) / 2f;
    private float ParkedX => _screenWidth - _definition.Width - 6;
    private bool HasArrived => _position.X <= ParkedX;
    private bool IsBeaming =>
        Phase == BossPhase.Overload && _attack == Attack.Beam && _shield <= 0;
    private int FirstEngine => _definition.Turrets.Length + _definition.MissileBays.Length;
    private Vector2 ReactorCenter => OnScreen(_definition.Reactor.Area).Center.ToVector2();

    /// <summary>Where a turret is on screen right now.</summary>
    public Rectangle TurretBounds(int index) => OnScreen(_definition.Turrets[index].Area);

    public Rectangle BayBounds(int index) => OnScreen(_definition.MissileBays[index].Area);

    public Rectangle EngineBounds(int index) => OnScreen(_definition.Engines[index].Area);

    /// <summary>How much of its movement the boss has left, from 1 downwards.</summary>
    public float Mobility => _mobility;

    public Rectangle ReactorBounds => OnScreen(_definition.Reactor.Area);

    /// <summary>The closest thing worth shooting to the right of the point, if any.</summary>
    public Vector2? NearestTargetAhead(Vector2 from)
    {
        Vector2? nearest = null;
        for (var i = 0; i < _parts.Length; i++)
            if (IsTarget(i))
                Consider(OnScreen(_parts[i].Area).Center.ToVector2());

        foreach (var drone in _drones)
            if (drone.Health > 0)
                Consider(drone.Position);

        return nearest;

        void Consider(Vector2 point)
        {
            if (point.X <= from.X || point.X >= _screenWidth) return;
            if (nearest is null ||
                Vector2.DistanceSquared(from, point) < Vector2.DistanceSquared(from, nearest.Value))
                nearest = point;
        }
    }

    public void Update(float seconds, Vector2 target)
    {
        _target = target;
        for (var i = 0; i < _blink.Length; i++)
            _blink[i] = MathF.Max(0, _blink[i] - seconds);

        if (Phase == BossPhase.Destroyed)
        {
            Sink(seconds);
            return;
        }

        // The ship holds still while it aims and fires the beam, so the warning stays honest.
        var lost = 0;
        for (var i = 0; i < _definition.Engines.Length; i++)
            if (_partHealth[FirstEngine + i] <= 0) lost++;

        // Eased, so the ship does not jump when an engine dies.
        var wanted = 1f - lost * _definition.EngineLoss;
        _mobility = MathF.Max(wanted, _mobility - 0.3f * seconds);
        if (lost > 0) Smoke(seconds);

        if (!IsBeaming) _bobAge += seconds * _mobility;
        _position.X = MathF.Max(ParkedX, _position.X - _definition.EntrySpeed * seconds);
        _position.Y = RestingY + MathF.Sin(_bobAge * 0.7f) * _definition.BobDistance * _mobility;

        _bolts.Update(seconds, _screenWidth, _screenHeight);
        _missiles.Update(seconds, _screenWidth, _screenHeight, _homeOnPlayer);
        _wave.Update(seconds, _screenWidth, _screenHeight);
        UpdateDrones(seconds);

        _trail -= seconds;
        if (_trail <= 0)
        {
            _trail = 0.04f;
            ShotPainter.Trail(_particles, _missiles);
        }

        _shield -= seconds;
        if (!HasArrived || _shield > 0) return;

        switch (Phase)
        {
            case BossPhase.Assault: FireTurrets(seconds); break;
            case BossPhase.Siege: FireMissiles(seconds); LaunchDrones(seconds); break;
            case BossPhase.Overload: Overload(seconds); break;
        }
    }

    /// <summary>Returns true if the boss stopped the bullet, whether or not it did damage.</summary>
    public bool TryHit(Rectangle bullet, int damage)
    {
        if (Phase == BossPhase.Destroyed) return false;

        for (var i = 0; i < _drones.Length; i++)
        {
            if (_drones[i].Health <= 0 || !DroneBounds(i).Intersects(bullet)) continue;

            _drones[i].Health -= damage;
            if (_drones[i].Health <= 0) _particles.Explode(_drones[i].Position, 14);
            return true;
        }

        var inLine = false;
        for (var i = 0; i < _parts.Length; i++)
        {
            if (!IsTarget(i)) continue;

            // Destroyed weak points are not targets, so they never stop a shot.
            var bounds = OnScreen(_parts[i].Area);
            bounds.Inflate(0, LaneMargin);
            if (bounds.Intersects(bullet))
            {
                if (_shield <= 0) Damage(i, damage);
                return true;
            }

            inLine |= bullet.Right <= bounds.Right &&
                      bullet.Bottom > bounds.Top && bullet.Top < bounds.Bottom;
        }

        // Shots lined up with an open weak point pass over the armour in front of it.
        if (inLine || !TouchesHull(bullet)) return false;

        if (_shield <= 0) WearHull(damage);
        return true;
    }

    // Hits on the armour count for a small share. They wear down the healthiest weak point of
    // the phase but never finish one off: that takes a direct hit.
    private void WearHull(int damage)
    {
        _hullWear += damage * _definition.HullDamage;
        while (_hullWear >= 1)
        {
            _hullWear -= 1;
            var worn = -1;
            for (var i = 0; i < _parts.Length; i++)
                if (IsTarget(i) && _partHealth[i] > 1 &&
                    (worn < 0 || _partHealth[i] > _partHealth[worn]))
                    worn = i;

            if (worn < 0) return;
            _partHealth[worn]--;
            Health--;
        }
    }

    /// <summary>True if the area touches the boss, a drone or one of its attacks.</summary>
    public bool Hurts(Rectangle area)
    {
        if (Phase == BossPhase.Destroyed) return false;

        _touchArea = area;
        var before = ShotCount;
        _bolts.ResolveHits(_touches);
        _missiles.ResolveHits(_touches);
        _wave.ResolveHits(_touches);
        if (ShotCount < before) return true;

        for (var i = 0; i < _drones.Length; i++)
        {
            if (_drones[i].Health <= 0 || !DroneBounds(i).Intersects(area)) continue;

            _drones[i].Health = 0;
            _particles.Explode(_drones[i].Position, 14);
            return true;
        }

        if (IsBeaming && _attackClock >= _definition.Overload.BeamWarning &&
            BeamBounds().Intersects(area))
            return true;

        if (TouchesHull(area)) return true;

        for (var i = 0; i < _parts.Length; i++)
            if (IsTarget(i) && OnScreen(_parts[i].Area).Intersects(area))
                return true;

        return false;
    }

    public void Draw(
        SpriteBatch spriteBatch, LeviathanSprites sprites, Texture2D pixel, EffectArt art)
    {
        var scale = _definition.Width / (float)sprites.Assault.Width;
        var hull = Phase switch
        {
            BossPhase.Assault => sprites.Assault,
            BossPhase.Siege => sprites.Siege,
            BossPhase.Overload => sprites.Overload,
            _ => sprites.Destroyed
        };
        // The wreck picture is taller (smoke above), so it is lined up by its bottom part.
        var lift = Phase == BossPhase.Destroyed ? (hull.Height - sprites.Assault.Height) * scale : 0;
        lift = MathF.Min(lift, 20);
        DrawTexture(spriteBatch, hull, _position - new Vector2(0, lift), scale);

        // Weak points are painted on the hull; a destroyed one gets its damaged picture on top.
        var turrets = _definition.Turrets.Length;
        if (Phase == BossPhase.Assault)
            for (var i = 0; i < turrets; i++)
                if (_partHealth[i] <= 0)
                    DrawTexture(spriteBatch, sprites.DamagedTurrets[i],
                        TurretBounds(i).Location.ToVector2(), scale);

        if (Phase == BossPhase.Siege)
            for (var i = 0; i < _definition.MissileBays.Length; i++)
                if (_partHealth[turrets + i] <= 0)
                    DrawTexture(spriteBatch, sprites.DamagedBays[i],
                        BayBounds(i).Location.ToVector2(), scale);

        if (Phase is BossPhase.Siege or BossPhase.Overload)
            for (var i = 0; i < _definition.Engines.Length; i++)
                if (_partHealth[FirstEngine + i] <= 0)
                    DrawTexture(spriteBatch, sprites.DamagedEngines[i],
                        EngineBounds(i).Location.ToVector2(), scale);

        DrawHits(spriteBatch, hull, scale);
        DrawDrones(spriteBatch, sprites);
        if (Phase == BossPhase.Overload && _shield <= 0) DrawOverload(spriteBatch, pixel, art);

        ShotPainter.Glowing(spriteBatch, art, _bolts, new Vector2(7, 5), Color.OrangeRed);
        ShotPainter.Missiles(spriteBatch, art, _missiles);
        ShotPainter.Glowing(spriteBatch, art, _wave, new Vector2(8, 8), Color.Crimson);
        DrawHealthBar(spriteBatch, pixel);
    }

    private bool IsTarget(int part) => _parts[part].Phase == Phase && _partHealth[part] > 0;

    private void Damage(int part, int damage)
    {
        var dealt = Math.Min(damage, _partHealth[part]);
        _partHealth[part] -= dealt;
        Health -= dealt;
        // Not restarted while running, so steady fire blinks instead of staying lit.
        if (_blink[part] <= 0) _blink[part] = BlinkSeconds;
        if (_partHealth[part] > 0) return;

        _particles.Explode(OnScreen(_parts[part].Area).Center.ToVector2(), 28);
        for (var i = 0; i < _parts.Length; i++)
            if (IsTarget(i))
                return;

        NextPhase();
    }

    private void NextPhase()
    {
        Phase++;
        _shield = PhaseShieldSeconds;
        _hullWear = 0;
        _attack = Attack.Bolts;
        _attackClock = 0;
        _burstsFired = 0;
        _bolts.Clear();
        _missiles.Clear();
        _wave.Clear();
        for (var i = 0; i < 6; i++) _particles.Explode(PointOnHull(i), 24);

        if (Phase == BossPhase.Destroyed) Array.Clear(_drones);
    }

    // Dead engines keep smoking and flaring.
    private void Smoke(float seconds)
    {
        _smoke -= seconds;
        if (_smoke > 0) return;
        _smoke = 0.12f;

        for (var i = 0; i < _definition.Engines.Length; i++)
            if (_partHealth[FirstEngine + i] <= 0)
                _particles.Smoke(EngineBounds(i).Center.ToVector2(), 12);
    }

    private void Sink(float seconds)
    {
        _wreckAge += seconds;
        _fallSpeed += 35f * seconds;
        _position += new Vector2(12f, _fallSpeed) * seconds;

        _nextBurst -= seconds;
        if (_nextBurst > 0) return;
        _nextBurst = 0.12f;
        _particles.Explode(PointOnHull(_wreckBursts++), 30);
    }

    // Spreads explosions over the ship in a fixed but scattered order.
    private Vector2 PointOnHull(int index) => _position + new Vector2(
        20 + index * 83 % (_definition.Width - 40),
        15 + index * 29 % (_definition.Height - 30));

    private void FireTurrets(float seconds)
    {
        for (var i = 0; i < _definition.Turrets.Length; i++)
        {
            if (_partHealth[i] <= 0) continue;

            _cooldowns[i] -= seconds;
            if (_cooldowns[i] > 0) continue;

            var turret = _definition.Turrets[i];
            _cooldowns[i] = turret.FireInterval;
            FireAimed(_position + new Vector2(turret.Pivot.X, turret.Pivot.Y),
                turret.SpreadDegrees, MuzzleLength);
        }
    }

    private void FireAimed(Vector2 from, float[] spreadDegrees, float muzzle)
    {
        var aim = _target - from;
        if (aim == Vector2.Zero) return;

        var angle = MathF.Atan2(aim.Y, aim.X);
        foreach (var spread in spreadDegrees)
        {
            var direction = Direction(angle + MathHelper.ToRadians(spread));
            _bolts.Add(from + direction * muzzle, direction * _definition.ShotSpeed, 1);
        }
    }

    private void FireMissiles(float seconds)
    {
        var turrets = _definition.Turrets.Length;
        for (var i = 0; i < _definition.MissileBays.Length; i++)
        {
            if (_partHealth[turrets + i] <= 0) continue;

            _cooldowns[turrets + i] -= seconds;
            if (_cooldowns[turrets + i] > 0) continue;

            var bay = _definition.MissileBays[i];
            _cooldowns[turrets + i] = bay.FireInterval;
            var from = BayBounds(i).Center.ToVector2();
            // Three missiles fan out to the left, then curve towards the player.
            for (var angle = 145; angle <= 215; angle += 35)
                _missiles.Add(from, Direction(MathHelper.ToRadians(angle)) * _definition.MissileSpeed,
                    1, _definition.MissileTurn);
        }
    }

    private void LaunchDrones(float seconds)
    {
        _droneCooldown -= seconds;
        if (_droneCooldown > 0) return;
        _droneCooldown = _definition.Drones.Interval;

        for (var i = 0; i < _drones.Length; i++)
        {
            if (_drones[i].Health > 0) continue;

            // One Guardian at a time; the others are Strikers.
            var guardian = GuardianCount == 0 && DroneCount > 0;
            _drones[i] = (_position + new Vector2(60, _definition.Height),
                guardian ? _definition.Drones.GuardianHealth : _definition.Drones.StrikerHealth,
                guardian, _definition.Drones.StrikerFireInterval / 2);
            return;
        }
    }

    private void UpdateDrones(float seconds)
    {
        for (var i = 0; i < _drones.Length; i++)
        {
            if (_drones[i].Health <= 0) continue;

            // Strikers fly across and shoot; a Guardian stays in front of the boss to block shots.
            var position = _drones[i].Position;
            position.X -= _definition.Drones.Speed * seconds;
            if (_drones[i].Guardian)
                position.X = MathF.Max(position.X, _position.X - _definition.Drones.GuardianLead);
            else
                FireStriker(i, seconds);
            position.Y += Math.Clamp(
                _target.Y - position.Y, -_definition.Drones.Climb * seconds, _definition.Drones.Climb * seconds);
            _drones[i].Position = position;
            if (position.X < -DroneBounds(i).Width) _drones[i].Health = 0;
        }
    }

    private void FireStriker(int index, float seconds)
    {
        _drones[index].Cooldown -= seconds;
        var from = _drones[index].Position;
        // Holds fire once it is close to the player or past them.
        if (_drones[index].Cooldown > 0 || from.X - _target.X < 60 || from.X >= _screenWidth) return;

        _drones[index].Cooldown = _definition.Drones.StrikerFireInterval;
        FireAimed(from, [0], 0);
    }

    // Overload repeats three attacks: aimed bursts, the beam, then the Crimson Wave.
    private void Overload(float seconds)
    {
        var values = _definition.Overload;
        _attackClock += seconds;

        switch (_attack)
        {
            case Attack.Bolts:
                if (_burstsFired < Bursts && _attackClock >= values.Pause + _burstsFired * BurstGap)
                {
                    FireAimed(ReactorCenter, values.BurstSpreadDegrees, 0);
                    _burstsFired++;
                }

                if (_burstsFired == Bursts) StartAttack(Attack.Beam);
                break;

            case Attack.Beam:
                if (_attackClock >= values.BeamWarning + values.BeamSeconds)
                    StartAttack(Attack.Wave);
                break;

            case Attack.Wave:
                if (_attackClock < values.WaveWarning) break;

                for (var i = 0; i < values.WaveShots; i++)
                    _wave.Add(ReactorCenter,
                        Direction(MathHelper.TwoPi * i / values.WaveShots) * values.WaveSpeed, 1);
                StartAttack(Attack.Bolts);
                break;
        }
    }

    private void StartAttack(Attack attack)
    {
        _attack = attack;
        _attackClock = 0;
        _burstsFired = 0;
    }

    private Rectangle BeamBounds()
    {
        var center = ReactorCenter;
        return new Rectangle(0, (int)center.Y - 6, (int)center.X, 12);
    }

    private void DrawOverload(SpriteBatch spriteBatch, Texture2D pixel, EffectArt art)
    {
        var values = _definition.Overload;
        var blink = (int)(_attackClock * 12) % 2 == 0;

        if (_attack == Attack.Beam)
        {
            if (_attackClock < values.BeamWarning)
                DrawBeamCharge(spriteBatch, pixel, art, _attackClock / values.BeamWarning);
            else
                DrawBeam(spriteBatch, pixel, art, _attackClock - values.BeamWarning);
        }
        else if (_attack == Attack.Wave && blink)
        {
            // A growing square over the reactor warns of the wave.
            var size = 8 + 30 * _attackClock / values.WaveWarning;
            spriteBatch.Draw(pixel, ReactorCenter, null, Color.Crimson * 0.7f, MathHelper.PiOver4,
                new Vector2(0.5f), size, SpriteEffects.None, 0f);
        }
    }

    // Energy gathers at the reactor while a thin sight line shows where the beam will go.
    private void DrawBeamCharge(
        SpriteBatch spriteBatch, Texture2D pixel, EffectArt art, float charge)
    {
        var source = ReactorCenter;
        var flicker = 0.7f + 0.3f * MathF.Sin(_attackClock * 45f);
        Band(spriteBatch, pixel, source, 0.75f, Particles.Add(Color.Red, (0.3f + 0.6f * charge) * flicker));

        // Motes fall into the orb, faster as it fills.
        for (var i = 0; i < 8; i++)
        {
            var travel = (_attackClock * (1.5f + charge) + i * 0.37f) % 1f;
            var angle = i * MathHelper.TwoPi / 8f + _attackClock;
            Particles.Stamp(spriteBatch, art.Glow,
                source + Direction(angle) * (34f * (1f - travel)), new Vector2(7f, 3f), angle,
                Particles.Add(Color.OrangeRed, travel));
        }

        Orb(spriteBatch, art, source, 12f + 30f * charge, flicker);
    }

    // A white hot core inside orange and red light, with knots of energy running down it.
    private void DrawBeam(
        SpriteBatch spriteBatch, Texture2D pixel, EffectArt art, float age)
    {
        var source = ReactorCenter;
        // Opens quickly and narrows just before it ends; it hurts for as long as it shows.
        var open = MathHelper.Clamp(
            MathF.Min(age / 0.08f, (_definition.Overload.BeamSeconds - age) / 0.15f), 0.35f, 1f);
        var pulse = 1f + 0.12f * MathF.Sin(age * 60f);
        var width = open * pulse;

        Band(spriteBatch, pixel, source, 24f * width, Particles.Add(Color.DarkRed, 0.35f));
        Band(spriteBatch, pixel, source, 17f * width, Particles.Add(Color.Red, 0.45f));
        Band(spriteBatch, pixel, source, 12f * width, new Color(230, 45, 25) * 0.9f);
        Band(spriteBatch, pixel, source, 7.5f * width, new Color(255, 140, 40));
        Band(spriteBatch, pixel, source, 4f * width, new Color(255, 225, 150));
        Band(spriteBatch, pixel, source, 2f * width, Color.White);

        for (var x = source.X - age * 700f % 36f; x > 0; x -= 36f)
            Particles.Stamp(spriteBatch, art.Glow, new Vector2(x, source.Y),
                new Vector2(30f, 15f * width), 0, Particles.Add(Color.Orange, 0.8f));

        // Two crackling threads wind along the edges.
        for (var x = 0f; x < source.X; x += 3f)
        {
            var wave = (7.5f + 2.5f * MathF.Sin(x * 0.21f + age * 55f)) * width;
            var jitter = 1.5f * MathF.Sin(x * 0.77f - age * 90f);
            for (var side = -1; side <= 1; side += 2)
                Particles.Stamp(spriteBatch, art.Glow,
                    new Vector2(x, source.Y + side * wave + jitter), new Vector2(6f, 2f), 0,
                    Particles.Add(Color.OrangeRed, 0.9f));
        }

        Orb(spriteBatch, art, source, 46f * width, 1f);
    }

    // A horizontal strip from the left edge to the reactor.
    private static void Band(SpriteBatch spriteBatch, Texture2D pixel, Vector2 source,
        float height, Color color) =>
        spriteBatch.Draw(pixel, new Vector2(0, source.Y - height / 2f), null, color, 0f,
            Vector2.Zero, new Vector2(source.X, height), SpriteEffects.None, 0f);

    private static void Orb(
        SpriteBatch spriteBatch, EffectArt art, Vector2 center, float size, float strength)
    {
        Particles.Stamp(spriteBatch, art.Glow, center, new Vector2(size * 1.5f), 0,
            Particles.Add(Color.Red, strength));
        Particles.Stamp(spriteBatch, art.Glow, center, new Vector2(size), 0,
            Particles.Add(Color.Orange, strength));
        // A thin upright flare.
        Particles.Stamp(spriteBatch, art.Glow, center, new Vector2(size * 0.18f, size * 1.7f), 0,
            Particles.Add(Color.OrangeRed, strength));
        Particles.Stamp(spriteBatch, art.Core, center, new Vector2(size * 0.3f), 0, Color.White);
    }

    private void DrawDrones(SpriteBatch spriteBatch, LeviathanSprites sprites)
    {
        for (var i = 0; i < _drones.Length; i++)
        {
            if (_drones[i].Health <= 0) continue;

            var sprite = _drones[i].Guardian ? sprites.GuardianDrone : sprites.StrikerDrone;
            var bounds = DroneBounds(i);
            DrawTexture(spriteBatch, sprite, bounds.Location.ToVector2(),
                bounds.Width / (float)sprite.Width);
        }
    }

    // The weak point being hit lights up: its piece of the hull is added on top of itself.
    private void DrawHits(SpriteBatch spriteBatch, Texture2D hull, float scale)
    {
        for (var i = 0; i < _parts.Length; i++)
        {
            if (!IsTarget(i) || _blink[i] <= BlinkSeconds / 2) continue;

            var area = _parts[i].Area;
            var source = new Rectangle((int)(area.X / scale), (int)(area.Y / scale),
                (int)(area.Width / scale), (int)(area.Height / scale));
            var at = _position + new Vector2(area.X, area.Y);
            // No alpha means the colour is added, which keeps the ship's outline.
            for (var layer = 0; layer < 2; layer++)
                spriteBatch.Draw(hull, at, source, new Color(255, 190, 170, 0), 0f,
                    Vector2.Zero, scale, SpriteEffects.None, 0f);
        }
    }

    // One bar per phase, emptied in turn. What is drained shows the next phase's bar behind
    // it, and the last one is red.
    private void DrawHealthBar(SpriteBatch spriteBatch, Texture2D pixel)
    {
        if (Phase == BossPhase.Destroyed) return;

        const int width = 220;
        const int height = 7;
        var left = (_screenWidth - width) / 2;
        var color = BarColors[(int)Phase];
        var behind = Phase < BossPhase.Overload
            ? BarColors[(int)Phase + 1]
            : new Color(40, 14, 18);
        var filled = (int)MathF.Ceiling(width * PhaseHealth);

        spriteBatch.Draw(pixel, new Rectangle(left - 2, 6, width + 4, height + 4), Color.Black * 0.75f);
        spriteBatch.Draw(pixel, new Rectangle(left, 8, width, height), behind);
        spriteBatch.Draw(pixel, new Rectangle(left, 8, filled, height), color);
        // A light top edge, and a bright line where the current bar ends.
        spriteBatch.Draw(pixel, new Rectangle(left, 8, filled, 2), Color.White * 0.3f);
        spriteBatch.Draw(pixel, new Rectangle(left + filled - 1, 8, 1, height), Color.White);

        PixelText.Draw(spriteBatch, pixel, _definition.Name, left, 18, 1, Color.White);
        // A mark for each bar still to empty, this one included.
        for (var phase = (int)Phase; phase <= (int)BossPhase.Overload; phase++)
        {
            var slot = (int)BossPhase.Overload - phase;
            spriteBatch.Draw(pixel, new Rectangle(left + width - 10 - slot * 12, 18, 10, 4),
                BarColors[phase]);
        }
    }

    private static void DrawTexture(
        SpriteBatch spriteBatch, Texture2D texture, Vector2 position, float scale) =>
        spriteBatch.Draw(texture, position, null, Color.White, 0f, Vector2.Zero, scale,
            SpriteEffects.None, 0f);

    private static Vector2 Direction(float radians) => new(MathF.Cos(radians), MathF.Sin(radians));

    private Rectangle DroneBounds(int index)
    {
        var (width, height) = _drones[index].Guardian ? (32, 15) : (30, 11);
        var position = _drones[index].Position;
        return new Rectangle(
            (int)position.X - width / 2, (int)position.Y - height / 2, width, height);
    }

    private bool TouchesHull(Rectangle area)
    {
        foreach (var part in _definition.Hull)
            if (OnScreen(part).Intersects(area))
                return true;

        return false;
    }

    private Rectangle OnScreen(Area area) => new(
        (int)_position.X + area.X, (int)_position.Y + area.Y, area.Width, area.Height);
}
