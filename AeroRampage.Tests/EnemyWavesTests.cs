using System;
using AeroRampage.Enemies;
using Microsoft.Xna.Framework;
using Xunit;

namespace AeroRampage.Tests;

public class EnemyWavesTests
{
    private static readonly Vector2 Target = new(40, 135);
    private readonly EnemyDefinition[] _types = EnemyDefinition.LoadAll();

    private EnemyDefinition Type(string name) => Array.Find(_types, type => type.Name == name)!;

    private static void Run(EnemyWaves waves, float time, bool spawning = true)
    {
        for (var i = 0; i < time * 60; i++) waves.Update(1 / 60f, Target, spawning);
    }

    /// <summary>A single gunship wave that has flown into view.</summary>
    private EnemyWaves Gunships()
    {
        var waves = new EnemyWaves(
            [Type("Gunship") with { EveryWaves = 1, FromWave = 1, MaxPerWave = 1 }], 480, 270, 1);
        Run(waves, 1.1f);
        Run(waves, 2f, spawning: false);
        return waves;
    }

    [Fact]
    public void Gunship_takes_several_hits()
    {
        var waves = Gunships();
        var center = waves.NearestAhead(Vector2.Zero)!.Value.ToPoint();
        var bullet = new Rectangle(center.X, center.Y, 4, 2);

        for (var i = 1; i < Type("Gunship").Health; i++)
        {
            Assert.True(waves.TryHit(bullet, 1, out var survived));
            Assert.Null(survived);
        }

        Assert.True(waves.TryHit(bullet, 1, out var kill));
        Assert.Equal(Type("Gunship").Score, kill!.Value.Score);
        Assert.Equal(0, waves.Count);
    }

    [Fact]
    public void Gunship_shoots() => Assert.True(Gunships().ShotCount > 0);

    [Fact]
    public void A_type_joins_from_its_first_wave_on()
    {
        // Slow ships, so none leaves the screen while counting.
        var drone = Type("Drone") with { Speed = 1, MaxPerWave = 1 };
        var gunship = Type("Gunship") with
        {
            Speed = 1, MaxPerWave = 2, FireInterval = 0, EveryWaves = 2, FromWave = 3
        };
        var waves = new EnemyWaves([drone, gunship], 480, 270, 5);

        // Waves arrive at 1, 3.5, 6 and 8.5 seconds.
        Run(waves, 7f);
        Assert.Equal(3, waves.Count);

        Run(waves, 2.5f);
        Assert.Equal(5, waves.Count);
    }
}
