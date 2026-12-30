using System;
using AeroRampage.Stages;
using Xunit;

namespace AeroRampage.Tests;

public class ScrollingRowTests
{
    [Fact]
    public void Overlapping_pieces_never_leave_a_hole_on_screen()
    {
        var row = new ScrollingRow([336f, 320f, 300f], 22, -12, -12, 480, new Random(3));

        for (var frame = 0; frame < 60 * 300; frame++)
        {
            row.Update(1 / 60f);

            Assert.True(row.Items[0].X <= 0);
            var last = row.Items[^1];
            Assert.True(last.X + row.WidthOf(last.Piece) >= 480);
        }

        Assert.InRange(row.Items.Count, 1, 4);
    }
}
