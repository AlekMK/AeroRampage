using AeroRampage.Bosses;
using Microsoft.Xna.Framework;
using Xunit;

namespace AeroRampage.Tests;

public class LeviathanTests
{
    private readonly LeviathanDefinition _data = LeviathanDefinition.Load();
    private readonly Vector2 _target = new(40, 135);

    private void Run(Leviathan boss, float time)
    {
        // Small steps, like the game loop.
        for (var i = 0; i < time * 60; i++) boss.Update(1 / 60f, _target);
    }

    private Leviathan Arrive()
    {
        var boss = new Leviathan(_data, 480, 270);
        Run(boss, 6);
        return boss;
    }

    private Leviathan ReachSiege()
    {
        var boss = Arrive();
        for (var i = 0; i < _data.Turrets.Length; i++) boss.TryHit(boss.TurretBounds(i), 10_000);
        Run(boss, 2); // the pause between phases
        return boss;
    }

    private Leviathan ReachOverload()
    {
        var boss = ReachSiege();
        for (var i = 0; i < _data.MissileBays.Length; i++) boss.TryHit(boss.BayBounds(i), 10_000);
        for (var i = 0; i < _data.Engines.Length; i++) boss.TryHit(boss.EngineBounds(i), 10_000);
        Run(boss, 2);
        return boss;
    }

    [Fact]
    public void Turrets_fire_once_the_boss_has_arrived() => Assert.True(Arrive().ShotCount > 0);

    [Fact]
    public void Hull_stops_bullets_without_taking_damage()
    {
        var boss = Arrive();
        var turret = boss.TurretBounds(0);
        var hull = new Rectangle(turret.X + 60, turret.Y + 30, 4, 4);

        Assert.True(boss.TryHit(hull, 5));
        Assert.Equal(_data.MaxHealth, boss.Health);
    }

    [Fact]
    public void Destroying_all_turrets_starts_the_siege_at_70_percent()
    {
        var boss = ReachSiege();

        Assert.Equal(BossPhase.Siege, boss.Phase);
        Assert.Equal(_data.MaxHealth * 7 / 10, boss.Health);
    }

    [Fact]
    public void Each_phase_starts_with_a_full_bar()
    {
        var boss = ReachSiege();

        Assert.Equal(1f, boss.PhaseHealth);
    }

    [Fact]
    public void Siege_fires_missiles_and_launches_drones()
    {
        var boss = ReachSiege();
        Run(boss, 2); // the first drone leaves after 1.5 seconds of fighting

        Assert.True(boss.ShotCount > 0);
        Assert.True(boss.DroneCount > 0);
    }

    [Fact]
    public void Siege_adds_one_guardian_drone_after_the_first_striker()
    {
        var boss = ReachSiege();
        Run(boss, 7); // two launches

        Assert.Equal(1, boss.GuardianCount);
    }

    [Fact]
    public void Shots_lined_up_with_an_open_bay_pass_over_the_armour()
    {
        var boss = ReachSiege();
        var bay = boss.BayBounds(0);
        var atTheNose = new Rectangle(bay.X - 60, bay.Y + 2, 8, 2);

        Assert.False(boss.TryHit(atTheNose, 1));
    }

    [Fact]
    public void Destroying_bays_and_engines_starts_overload_at_35_percent()
    {
        var boss = ReachOverload();

        Assert.Equal(BossPhase.Overload, boss.Phase);
        Assert.Equal(_data.MaxHealth * 35 / 100, boss.Health);
    }

    [Fact]
    public void Each_destroyed_engine_reduces_mobility()
    {
        var boss = ReachSiege();

        boss.TryHit(boss.EngineBounds(0), 10_000);
        Run(boss, 2);
        Assert.Equal(1f - _data.EngineLoss, boss.Mobility, 3);

        boss.TryHit(boss.EngineBounds(1), 10_000);
        Run(boss, 2);
        Assert.Equal(1f - 2 * _data.EngineLoss, boss.Mobility, 3);
        Assert.Equal(BossPhase.Siege, boss.Phase); // the bays are still working
    }

    /// <summary>A level shot fired from the left edge, moved as far as a frame at a time.</summary>
    private static void ShootStraight(Leviathan boss, int y)
    {
        for (var x = 0; x < 480; x += 7)
            if (boss.TryHit(new Rectangle(x, y - 1, 8, 2), 5))
                return;
    }

    [Fact]
    public void Rear_turret_can_be_hit_straight_once_the_ones_in_front_are_gone()
    {
        var boss = Arrive();
        for (var i = 0; i < 3; i++) boss.TryHit(boss.TurretBounds(i), 10_000);
        var health = boss.Health;

        ShootStraight(boss, boss.TurretBounds(3).Center.Y);

        Assert.Equal(health - 5, boss.Health);
    }

    [Fact]
    public void Rear_bay_can_be_hit_straight_once_the_front_one_is_gone()
    {
        var boss = ReachSiege();
        boss.TryHit(boss.BayBounds(0), 10_000);
        var health = boss.Health;

        ShootStraight(boss, boss.BayBounds(1).Center.Y);

        Assert.Equal(health - 5, boss.Health);
    }

    [Fact]
    public void Reactor_cannot_be_damaged_before_overload()
    {
        var boss = ReachSiege();
        var health = boss.Health;

        boss.TryHit(boss.ReactorBounds, 10_000);

        Assert.Equal(health, boss.Health);
    }

    [Fact]
    public void Overload_attacks()
    {
        var boss = ReachOverload();
        Run(boss, 1);

        Assert.True(boss.ShotCount > 0);
    }

    [Fact]
    public void Destroying_the_reactor_wrecks_the_boss()
    {
        var boss = ReachOverload();

        boss.TryHit(boss.ReactorBounds, 10_000);

        Assert.Equal(BossPhase.Destroyed, boss.Phase);
        Assert.Equal(0, boss.Health);
        Assert.Equal(0, boss.ShotCount);
        Assert.False(boss.IsGone);
        Run(boss, 5);
        Assert.True(boss.IsGone);
    }
}
