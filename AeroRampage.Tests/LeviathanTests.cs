using AeroRampage.Bosses;
using Microsoft.Xna.Framework;
using Xunit;

namespace AeroRampage.Tests;

public class LeviathanTests
{
    private readonly LeviathanDefinition _data = LeviathanDefinition.Load();
    private readonly Vector2 _target = new(40, 135);

    private Leviathan Arrive()
    {
        var boss = new Leviathan(_data, 480, 270);
        // Long enough to fly in, in small steps like the game loop.
        for (var i = 0; i < 60 * 6; i++) boss.Update(1 / 60f, _target);
        return boss;
    }

    private static void Destroy(Leviathan boss, int turret) =>
        boss.TryHit(boss.TurretBounds(turret), 10_000);

    private void DestroyAll(Leviathan boss)
    {
        for (var i = 0; i < _data.Turrets.Length; i++) Destroy(boss, i);
    }

    [Fact]
    public void Hull_stops_bullets_without_taking_damage()
    {
        var boss = Arrive();
        var turret = boss.TurretBounds(0);
        // The reactor area, well below and behind the upper turret.
        var hull = new Rectangle(turret.X + 60, turret.Y + 30, 4, 4);

        Assert.True(boss.TryHit(hull, 5));
        Assert.Equal(_data.MaxHealth, boss.Health);
    }

    [Fact]
    public void Each_turret_can_be_damaged()
    {
        var boss = Arrive();

        for (var i = 0; i < _data.Turrets.Length; i++)
        {
            var before = boss.Health;
            Destroy(boss, i);
            Assert.Equal(before - _data.Turrets[i].Health, boss.Health);
        }

        Assert.True(boss.IsRetreating);
    }

    [Fact]
    public void Destroying_all_turrets_ends_phase_one_at_70_percent()
    {
        var boss = Arrive();

        DestroyAll(boss);

        Assert.Equal(_data.MaxHealth * 7 / 10, boss.Health);
    }

    [Fact]
    public void Destroyed_turrets_stop_firing()
    {
        var boss = Arrive();
        DestroyAll(boss);

        // Old shots fly off and no new ones appear.
        for (var i = 0; i < 60 * 8; i++) boss.Update(1 / 60f, _target);

        Assert.Equal(0, boss.ShotCount);
        Assert.True(boss.HasLeft);
    }

    [Fact]
    public void Turrets_fire_once_the_boss_has_arrived() => Assert.True(Arrive().ShotCount > 0);
}
