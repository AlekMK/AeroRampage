using System;

namespace AeroRampage.Enemies;

/// <summary>What one wave looks like.</summary>
public readonly record struct Wave(int Count, int Y, float Swing);

/// <summary>Produces waves from a seed: the same seed always gives the same sequence.</summary>
public class WaveGenerator
{
    private const int MinCount = 4;
    private const int MaxCount = 6;
    private const int MinSwing = 8;
    private const int MaxSwing = 32; // how far enemies weave up and down

    private readonly Random _random;
    private readonly int _screenHeight;
    private readonly int _enemySize;

    public WaveGenerator(int seed, int screenHeight, int enemySize)
    {
        _random = new Random(seed);
        _screenHeight = screenHeight;
        _enemySize = enemySize;
    }

    public Wave Next()
    {
        var count = _random.Next(MinCount, MaxCount + 1);
        var swing = _random.Next(MinSwing, MaxSwing + 1);
        // Keep the whole weave on screen.
        var y = _random.Next(swing, _screenHeight - swing - _enemySize + 1);
        return new Wave(count, y, swing);
    }
}
