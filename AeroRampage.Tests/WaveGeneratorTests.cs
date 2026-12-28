using System.Linq;
using AeroRampage.Enemies;
using Xunit;

namespace AeroRampage.Tests;

public class WaveGeneratorTests
{
    private static Wave[] Take(int seed, int count)
    {
        var generator = new WaveGenerator(seed, 270, 14);
        return Enumerable.Range(0, count).Select(_ => generator.Next()).ToArray();
    }

    [Fact]
    public void Same_seed_gives_the_same_waves() => Assert.Equal(Take(42, 50), Take(42, 50));

    [Fact]
    public void Different_seeds_give_different_waves() =>
        Assert.NotEqual(Take(1, 50), Take(2, 50));

    [Fact]
    public void Waves_stay_on_screen() =>
        Assert.All(Take(7, 500), wave =>
        {
            Assert.True(wave.Y - wave.Swing >= 0);
            Assert.True(wave.Y + wave.Swing + 14 <= 270);
        });
}
