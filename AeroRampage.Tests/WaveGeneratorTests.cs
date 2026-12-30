using System.Linq;
using AeroRampage.Enemies;
using Xunit;

namespace AeroRampage.Tests;

public class WaveGeneratorTests
{
    private static Lane[] Take(int seed, int count)
    {
        var generator = new WaveGenerator(seed);
        return Enumerable.Range(0, count).Select(_ => generator.Next(0, 270, 23)).ToArray();
    }

    [Fact]
    public void Same_seed_gives_the_same_waves() => Assert.Equal(Take(42, 50), Take(42, 50));

    [Fact]
    public void Different_seeds_give_different_waves() =>
        Assert.NotEqual(Take(1, 50), Take(2, 50));

    [Fact]
    public void Ships_stay_inside_their_lane()
    {
        var generator = new WaveGenerator(7);
        for (var i = 0; i < 500; i++)
        {
            var lane = generator.Next(90, 180, 23);

            Assert.True(lane.Y - lane.Swing >= 90);
            Assert.True(lane.Y + lane.Swing + 23 <= 180);
        }
    }
}
