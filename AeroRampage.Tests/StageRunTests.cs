using System.Collections.Generic;
using AeroRampage.Bosses;
using AeroRampage.Campaign;
using AeroRampage.Enemies;
using AeroRampage.Input;
using AeroRampage.Players;
using AeroRampage.Stages;
using Microsoft.Xna.Framework;
using Xunit;

namespace AeroRampage.Tests;

public class StageRunTests
{
    private sealed class Idle : IPlayerInput
    {
        public Vector2 Move() => Vector2.Zero;
        public bool Fire() => false;
    }

    private static StageRun Create(Checkpoint? from = null, bool startAtBoss = false) => new(
        StageDefinition.Load(1), EnemyDefinition.LoadAll(), LeviathanDefinition.Load(),
        AircraftDefinition.Load("falcon"), new Idle(), 480, 270, 1, from, startAtBoss);

    [Fact]
    public void Continuing_restores_the_weapon_and_score()
    {
        var run = Create(new Checkpoint("stage1", 2, 3, 700));

        Assert.Equal(3, run.Player.WeaponLevel);
        Assert.Equal(700, run.Player.Score);
        Assert.False(run.IsOver);
    }

    [Fact]
    public void Reaching_the_boss_is_a_checkpoint()
    {
        var sections = StageDefinition.Load(1).Sections.Length;
        var run = Create(new Checkpoint("stage1", sections, 2, 100));
        var reached = new List<Checkpoint>();
        run.CheckpointReached += reached.Add;

        run.Update(0.02f);

        Assert.Equal(new Checkpoint("stage1", sections, 2, 100), Assert.Single(reached));
    }

    [Fact]
    public void A_repair_appears_when_the_boss_arrives()
    {
        var run = Create(startAtBoss: true);

        run.Update(0.02f);
        run.Update(0.02f);

        Assert.Equal(1, run.PickupCount);
    }

    [Fact]
    public void A_stage_without_a_boss_ends_after_its_last_wave()
    {
        var stage = StageDefinition.Load(2);
        var run = new StageRun(stage, EnemyDefinition.LoadAll(), LeviathanDefinition.Load(),
            AircraftDefinition.Load("titan"), new Idle(), 480, 270, 1,
            new Checkpoint("stage2", stage.Sections.Length, 1, 0));

        run.Update(0.02f);

        Assert.True(run.IsClear);
    }

    [Fact]
    public void A_boss_test_run_saves_nothing()
    {
        var run = Create(startAtBoss: true);
        var reached = new List<Checkpoint>();
        run.CheckpointReached += reached.Add;

        run.Update(0.02f);

        Assert.Empty(reached);
        Assert.Equal(3, run.Player.WeaponLevel);
    }
}
