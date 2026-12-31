using AeroRampage.Weapons;
using Microsoft.Xna.Framework;
using Xunit;

namespace AeroRampage.Tests;

public class WeaponTests
{
    [Fact]
    public void Pool_never_exceeds_its_capacity()
    {
        var pool = new BulletPool(2, 8, 2);

        for (var i = 0; i < 5; i++) pool.Add(Vector2.Zero, Vector2.UnitX, 1);

        Assert.Equal(2, pool.Count);
    }

    [Fact]
    public void Bullets_that_leave_the_screen_free_their_slot()
    {
        var pool = new BulletPool(4, 8, 2);
        pool.Add(Vector2.Zero, new Vector2(1000, 0), 1);
        pool.Add(Vector2.Zero, Vector2.Zero, 1);

        pool.Update(1f, 480, 270);

        Assert.Equal(1, pool.Count);
    }

    [Fact]
    public void Homing_bullets_turn_towards_the_target_and_others_fly_straight()
    {
        var pool = new BulletPool(2, 8, 2);
        pool.Add(new Vector2(0, 100), new Vector2(100, 0), 1, turnRate: 1f);
        pool.Add(new Vector2(0, 100), new Vector2(100, 0), 1);

        for (var i = 0; i < 30; i++) pool.Update(1 / 60f, 480, 270, _ => new Vector2(100, 200));

        var turned = 0;
        pool.ResolveHits((area, _) => { if (area.Y > 100) turned++; return false; });
        Assert.Equal(1, turned);
    }

    [Fact]
    public void Every_few_kills_drops_a_pickup_that_can_be_collected_once()
    {
        var pickups = new Pickups(weaponEvery: 3, healthEvery: 100);
        for (var i = 0; i < 3; i++)
            pickups.EnemyDestroyed(new Vector2(100, 100));
        var ship = new Rectangle(100, 100, 10, 10);

        Assert.True(pickups.TryCollect(ship, out var kind));
        Assert.Equal(PickupKind.Weapon, kind);
        Assert.False(pickups.TryCollect(ship, out _));
    }

    [Fact]
    public void Repairs_drop_on_their_own_count()
    {
        var pickups = new Pickups(weaponEvery: 100, healthEvery: 2);
        pickups.EnemyDestroyed(new Vector2(100, 100));
        pickups.EnemyDestroyed(new Vector2(100, 100));

        Assert.True(pickups.TryCollect(new Rectangle(125, 105, 4, 4), out var kind));
        Assert.Equal(PickupKind.Health, kind);
    }
}
