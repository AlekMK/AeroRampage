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

    [Fact]
    public void Variants_of_one_picture_are_never_neighbours()
    {
        var widths = new float[] { 40, 40, 40, 40, 40, 40 }; // three looks of two pictures
        var row = new ScrollingRow(widths, 10, 0, 0, 2000, new Random(1), pictures: 2);

        for (var i = 1; i < row.Items.Count; i++)
            Assert.NotEqual(row.Items[i - 1].Piece % 2, row.Items[i].Piece % 2);
    }
}
