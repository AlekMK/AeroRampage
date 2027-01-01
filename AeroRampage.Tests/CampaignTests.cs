using System;
using System.IO;
using AeroRampage.Campaign;
using AeroRampage.Enemies;
using AeroRampage.Players;
using AeroRampage.Stages;
using AeroRampage.Weapons;
using Microsoft.Xna.Framework;
using Xunit;

namespace AeroRampage.Tests;

public sealed class CampaignTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
    private string SavePath => Path.Combine(_folder, "save.json");

    public void Dispose()
    {
        if (Directory.Exists(_folder)) Directory.Delete(_folder, recursive: true);
    }

    [Fact]
    public void Progress_is_kept_between_runs()
    {
        var store = new ProgressStore(SavePath);
        store.RememberAircraft("titan");
        store.ReachCheckpoint(new Checkpoint("stage1", 3, 2, 500));

        var saved = new ProgressStore(SavePath).Progress;

        Assert.Equal("titan", saved.Aircraft);
        Assert.Equal(new Checkpoint("stage1", 3, 2, 500), saved.Checkpoint);
    }

    [Fact]
    public void An_earlier_point_does_not_replace_a_later_one_and_clearing_ends_it()
    {
        var store = new ProgressStore(SavePath);
        store.ReachCheckpoint(new Checkpoint("stage1", 4, 3, 900));
        store.ReachCheckpoint(new Checkpoint("stage1", 1, 1, 100));
        Assert.Equal(4, store.Progress.Checkpoint!.Section);

        store.CompleteStage("stage1");

        Assert.True(store.IsCompleted("stage1"));
        Assert.Null(store.Progress.Checkpoint);
    }

    [Fact]
    public void Replaying_an_earlier_stage_keeps_the_later_checkpoint()
    {
        var store = new ProgressStore(SavePath);
        store.ReachCheckpoint(new Checkpoint("stage2", 1, 2, 300));

        store.ReachCheckpoint(new Checkpoint("stage1", 4, 3, 900));
        store.CompleteStage("stage1");

        Assert.Equal("stage2", store.Progress.Checkpoint!.Stage);
    }

    [Fact]
    public void Every_stage_asks_only_for_known_enemies()
    {
        var types = EnemyDefinition.LoadAll();
        for (var number = 1; number <= StageDefinition.Count; number++)
        {
            var stage = StageDefinition.Load(number);
            Assert.Equal($"stage{number}", stage.Id);
            _ = new EnemyWaves(types, stage, 480, 270, 1); // throws on an unknown name
        }
    }

    [Fact]
    public void A_damaged_save_is_set_aside()
    {
        Directory.CreateDirectory(_folder);
        File.WriteAllText(SavePath, "not json");

        var store = new ProgressStore(SavePath);

        Assert.Null(store.Progress.Checkpoint);
        Assert.Equal("not json", File.ReadAllText(SavePath + ".bak"));
    }

    [Fact]
    public void A_save_from_a_newer_game_is_left_alone()
    {
        Directory.CreateDirectory(_folder);
        File.WriteAllText(SavePath, "{\"version\":99}");

        new ProgressStore(SavePath).RememberAircraft("viper");

        Assert.Equal("{\"version\":99}", File.ReadAllText(SavePath));
    }

    [Fact]
    public void Every_aircraft_loads()
    {
        foreach (var id in AircraftDefinition.Ids)
            Assert.NotEmpty(AircraftDefinition.Load(id).Name);
    }

    [Fact]
    public void A_piercing_shot_flies_on_only_through_what_it_destroys()
    {
        var pool = new BulletPool(4, 2, 2);
        pool.Add(Vector2.Zero, Vector2.UnitX, 1, pierce: true);

        pool.ResolveHits((_, _) => true, () => true);
        Assert.Equal(1, pool.Count);

        pool.ResolveHits((_, _) => true, () => false);
        Assert.Equal(0, pool.Count);
    }

    [Fact]
    public void Continuing_at_the_boss_skips_every_wave()
    {
        var stage = StageDefinition.Load(1);

        var waves = new EnemyWaves(
            EnemyDefinition.LoadAll(), stage, 480, 270, 1, startSection: stage.Sections.Length);

        Assert.True(waves.AllSpawned);
    }

    [Fact]
    public void Top_level_weapons_differ_per_aircraft()
    {
        var viper = AircraftDefinition.Load("viper").Weapon.Levels[2];
        var titan = AircraftDefinition.Load("titan").Weapon.Levels[2];

        Assert.True(viper.Pierce);
        Assert.Equal(2, viper.Shots.Length);
        Assert.Equal(2, titan.Shots.Length);
        Assert.Equal(0, titan.Missiles!.TurnDegrees);
    }
}
