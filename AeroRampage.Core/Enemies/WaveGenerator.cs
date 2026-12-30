using System;

namespace AeroRampage.Enemies;

/// <summary>Where one group of a wave flies: its middle height and how far it weaves.</summary>
public readonly record struct Lane(int Y, float Swing);

/// <summary>Produces waves from a seed: the same seed always gives the same sequence.</summary>
public class WaveGenerator
{
    private const int MinSwing = 8;
    private const int MaxSwing = 32; // how far enemies weave up and down

    private readonly Random _random;

    public WaveGenerator(int seed) => _random = new Random(seed);

    /// <summary>Picks one of a number of formations.</summary>
    public int Pick(int choices) => _random.Next(choices);

    /// <summary>A lane for ships of this height that stays between top and bottom.</summary>
    public Lane Next(int top, int bottom, int height)
    {
        var room = Math.Max(0, (bottom - top - height) / 2);
        var swing = Math.Min(_random.Next(MinSwing, MaxSwing + 1), room);
        var lowest = Math.Max(top + swing, bottom - swing - height);
        return new Lane(_random.Next(top + swing, lowest + 1), swing);
    }
}
