using System;
using AeroRampage.Stages;
using Microsoft.Xna.Framework;
using Xunit;

namespace AeroRampage.Tests;

public class GroundBasesTests
{
    private static readonly Vector2 Target = new(40, 100);
    private readonly BaseDefinition[] _types = StageDefinition.LoadStage1().Bases;

    private GroundBases Only(string sprite) => new(
        [Array.Find(_types, type => type.Sprite == sprite)!], 480, 270, 1);

    private static void Run(GroundBases bases, float time, bool armed)
    {
        for (var i = 0; i < time * 60; i++) bases.Update(1 / 60f, Target, armed);
    }

    [Fact]
    public void Armed_buildings_shoot_only_when_told_to()
    {
        var bases = Only("base_tower");

        Run(bases, 7, armed: false);
        Assert.Equal(0, bases.ShotCount);

        Run(bases, 3, armed: true);
        Assert.True(bases.ShotCount > 0);
    }

    [Fact]
    public void A_bunker_can_be_destroyed()
    {
        var bases = Only("base_bunker");
        Run(bases, 7, armed: false);
        var center = bases.NearestAhead(Vector2.Zero)!.Value.ToPoint();

        Assert.True(bases.TryHit(new Rectangle(center.X, center.Y, 4, 2), 100, out var score));
        Assert.True(score > 0);
        Assert.False(bases.TryHit(new Rectangle(center.X, center.Y, 4, 2), 1, out _));
    }

    [Fact]
    public void Radar_stations_are_scenery()
    {
        var bases = Only("base_radar");

        Run(bases, 7, armed: true);

        Assert.Equal(0, bases.ShotCount);
        Assert.Null(bases.NearestAhead(Vector2.Zero));
    }
}
