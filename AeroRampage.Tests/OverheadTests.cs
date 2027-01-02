using AeroRampage.Stages;
using Microsoft.Xna.Framework;
using Xunit;

namespace AeroRampage.Tests;

public class OverheadTests
{
    private static readonly Rectangle Ship = new(40, 100, 40, 10);

    [Fact]
    public void A_tunnel_lowers_the_limit_as_it_arrives_and_frees_it_after_leaving()
    {
        var overhead = new Overhead(Ceiling.None, 480);
        overhead.Enter(Ceiling.Tunnel);
        Assert.Equal(0, overhead.LimitFor(Ship));

        overhead.Update(8f); // the entrance is just ahead of the ship
        var approaching = overhead.LimitFor(Ship);
        Assert.InRange(approaching, 1, Overhead.HeightOf(Ceiling.Tunnel) - 1);

        overhead.Update(3f);
        Assert.Equal(Overhead.HeightOf(Ceiling.Tunnel), overhead.LimitFor(Ship));

        overhead.Enter(Ceiling.None);
        overhead.Update(12f); // the exit has passed the ship
        Assert.Equal(0, overhead.LimitFor(Ship));
    }

    [Fact]
    public void A_run_continued_inside_a_tunnel_starts_under_its_roof()
    {
        var overhead = new Overhead(Ceiling.Tunnel, 480);

        Assert.Equal(Overhead.HeightOf(Ceiling.Tunnel), overhead.LimitFor(Ship));
    }
}
