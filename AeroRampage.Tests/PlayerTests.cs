using System.IO;
using AeroRampage.Input;
using AeroRampage.Players;
using Microsoft.Xna.Framework;
using Xunit;

namespace AeroRampage.Tests;

public class PlayerTests
{
    private sealed class FakeInput : IPlayerInput
    {
        public Vector2 Direction;
        public bool Firing;
        public Vector2 Move() => Direction;
        public bool Fire() => Firing;
    }

    private readonly AircraftDefinition _falcon = AircraftDefinition.Load("falcon");
    private readonly FakeInput _input = new();

    private Player CreatePlayer() => new(_falcon, _input, 480, 270);

    private static int CountBullets(Player player)
    {
        var count = 0;
        player.ResolveHits((_, _) => { count++; return false; });
        return count;
    }

    [Fact]
    public void Moves_at_the_speed_from_data()
    {
        var player = CreatePlayer();
        var start = player.Center;
        _input.Direction = Vector2.UnitX;

        player.Update(0.5f);

        Assert.Equal(start.X + _falcon.Speed * 0.5f, player.Center.X, 3);
    }

    [Fact]
    public void Stays_on_screen()
    {
        var player = CreatePlayer();
        _input.Direction = -Vector2.UnitX;

        player.Update(10f);

        Assert.Equal(_falcon.Hitbox.X, player.Bounds.Left);
    }

    [Fact]
    public void Waits_between_shots()
    {
        var player = CreatePlayer();
        _input.Firing = true;

        player.Update(0.01f);
        player.Update(0.01f);

        Assert.Equal(2, CountBullets(player)); // one volley of the dual cannons
    }

    [Fact]
    public void Level_three_adds_two_missiles_and_is_the_maximum()
    {
        var player = CreatePlayer();
        for (var i = 0; i < 5; i++) player.UpgradeWeapon();
        _input.Firing = true;

        player.Update(0.01f);

        Assert.Equal(3, player.WeaponLevel);
        Assert.Equal(2, player.Missiles.Count);
        Assert.Equal(6, CountBullets(player)); // four plasma bolts and the missiles
    }

    [Fact]
    public void Level_two_fires_four_bullets()
    {
        var player = CreatePlayer();
        player.UpgradeWeapon();
        _input.Firing = true;

        player.Update(0.01f);

        Assert.Equal(4, CountBullets(player));
    }

    [Fact]
    public void Reset_returns_the_weapon_to_level_one()
    {
        var player = CreatePlayer();
        player.UpgradeWeapon();

        player.Reset();

        Assert.Equal(1, player.WeaponLevel);
    }

    [Fact]
    public void Is_safe_after_a_hit_until_the_time_runs_out()
    {
        var player = CreatePlayer();

        player.TakeHit();
        Assert.True(player.IsSafe);

        player.Update(_falcon.SafeSeconds + 0.1f);
        Assert.False(player.IsSafe);
    }

    [Fact]
    public void Reset_restores_health_score_and_clears_bullets()
    {
        var player = CreatePlayer();
        _input.Firing = true;
        player.Update(0.01f);
        player.AddScore(100);
        player.TakeHit();

        player.Reset();

        Assert.Equal(_falcon.MaxHealth, player.Health);
        Assert.Equal(0, player.Score);
        Assert.Equal(0, CountBullets(player));
        Assert.False(player.IsSafe);
    }

    [Fact]
    public void Rejects_data_with_missing_values()
    {
        Assert.Throws<InvalidDataException>(
            () => AircraftDefinition.Parse("""{ "name": "Broken" }"""));
    }
}
