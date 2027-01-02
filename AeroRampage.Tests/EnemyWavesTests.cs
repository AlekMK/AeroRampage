using System;
using AeroRampage.Enemies;
using AeroRampage.Stages;
using Microsoft.Xna.Framework;
using Xunit;

namespace AeroRampage.Tests;

public class EnemyWavesTests
{
    private static readonly Vector2 Target = new(40, 135);
    private readonly EnemyDefinition[] _types = EnemyDefinition.LoadAll();

    private EnemyDefinition Type(string name) => Array.Find(_types, type => type.Name == name)!;

    private static StageDefinition Stage(params SectionDefinition[] sections) =>
        new("Test", sections, []);

    private static SectionDefinition Section(int waves, params GroupDefinition[] formation) =>
        new(waves, 2f, [formation]);

    private static void Run(EnemyWaves waves, float time, bool spawning = true)
    {
        for (var i = 0; i < time * 60; i++) waves.Update(1 / 60f, Target, spawning);
    }

    /// <summary>A single gunship wave that has flown into view.</summary>
    private EnemyWaves Gunship()
    {
        var waves = new EnemyWaves(
            _types, Stage(Section(1, new GroupDefinition("Gunship", 1))), 480, 270, 1);
        Run(waves, 3.5f);
        return waves;
    }

    [Fact]
    public void Gunship_takes_several_hits()
    {
        var waves = Gunship();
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
    public void Gunship_shoots() => Assert.True(Gunship().ShotCount > 0);

    private EnemyWaves Lone(string name)
    {
        var waves = new EnemyWaves(
            _types, Stage(Section(1, new GroupDefinition(name, 1))), 480, 270, 1);
        return waves;
    }

    [Fact]
    public void Interceptor_fires_a_laser()
    {
        var waves = Lone("Interceptor");

        Run(waves, 2.3f);

        Assert.True(waves.LaserCount > 0);
    }

    [Fact]
    public void Gunship_sends_a_missile_on_every_fourth_shot()
    {
        var waves = Lone("Gunship");

        // In view after about 2.2 seconds, then a shot every 1.1 seconds.
        Run(waves, 5.5f);
        Assert.Equal(0, waves.MissileCount);

        Run(waves, 1.5f);
        Assert.Equal(1, waves.MissileCount);
    }

    [Fact]
    public void Drones_do_not_shoot() => Assert.Equal(EnemyWeapon.None, Type("Drone").Weapon);

    [Fact]
    public void A_mixed_wave_brings_every_group()
    {
        var stage = Stage(Section(
            1, new GroupDefinition("Drone", 4), new GroupDefinition("Gunship", 1)));
        var waves = new EnemyWaves(_types, stage, 480, 270, 5);

        Run(waves, 1.1f);

        Assert.Equal(5, waves.Count);
    }

    [Fact]
    public void Sections_follow_in_order_and_the_waves_run_out()
    {
        var one = new GroupDefinition("Drone", 1);
        var waves = new EnemyWaves(_types, Stage(Section(2, one), Section(1, one)), 480, 270, 5);

        Run(waves, 2f);
        Assert.Equal(0, waves.Section);

        // The second wave ends the first section, followed by a longer pause.
        Run(waves, 2f);
        Assert.Equal(1, waves.Section);
        Assert.False(waves.AllSpawned);

        Run(waves, 6f);
        Assert.True(waves.AllSpawned);
        Assert.Equal(3, waves.WavesSpawned);
    }

    [Fact]
    public void Stage_one_is_long_and_only_uses_known_enemies()
    {
        var stage = StageDefinition.Load(1);

        // The constructor rejects unknown names.
        _ = new EnemyWaves(_types, stage, 480, 270, 1);

        Assert.True(stage.TotalWaves >= 80);
    }

    [Fact]
    public void A_mining_drone_fires_on_arrival_and_again_before_leaving()
    {
        var stage = new StageDefinition("test",
            [new SectionDefinition(1, 1, [[new GroupDefinition("Mining Drone", 1)]])], []);
        var waves = new EnemyWaves(EnemyDefinition.LoadAll(), stage, 480, 270, 1);
        var shots = new System.Collections.Generic.List<float>();

        for (var time = 0f; time < 12f; time += 0.02f)
        {
            var before = waves.ShotCount;
            waves.Update(0.02f, new Microsoft.Xna.Framework.Vector2(40, 135));
            if (waves.ShotCount > before) shots.Add(time);
        }

        Assert.Equal(2, shots.Count);
        Assert.InRange(shots[1] - shots[0], 2.5f, 2.9f);
        Assert.Equal(0, waves.Count); // it has left again
    }
}
