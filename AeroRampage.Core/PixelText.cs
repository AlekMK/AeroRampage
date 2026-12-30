using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace AeroRampage;

/// <summary>Draws short messages from blocks, so no font files are needed yet.</summary>
public static class PixelText
{
    private const int Block = 6;
    private const int GlyphWidth = 5;
    private const int GlyphHeight = 5;

    public static void DrawCentered(SpriteBatch spriteBatch, Texture2D pixel, string text,
        int screenWidth, int screenHeight)
    {
        // One empty column between letters.
        var left = (screenWidth - (text.Length * (GlyphWidth + 1) - 1) * Block) / 2;
        var top = (screenHeight - GlyphHeight * Block) / 2;

        for (var i = 0; i < text.Length; i++)
        {
            var glyph = Glyph(text[i]);
            for (var cell = 0; cell < glyph.Length; cell++)
            {
                if (glyph[cell] != '#') continue;
                var x = left + (i * (GlyphWidth + 1) + cell % GlyphWidth) * Block;
                var y = top + cell / GlyphWidth * Block;
                spriteBatch.Draw(pixel, new Rectangle(x, y, Block, Block), Color.White);
            }
        }
    }

    // Only the letters the game's messages use; anything else is blank.
    private static string Glyph(char letter) => letter switch
    {
        'A' => " ### #   #######   ##   #",
        'C' => " ####    #    #     ####",
        'E' => "######    #### #    #####",
        'G' => " ### #    #  ###   # ### ",
        'L' => "#    #    #    #    #####",
        'M' => "#   ### ### # ##   ##   #",
        'O' => " ### #   ##   ##   # ### ",
        'R' => "#### #   ##### #  # #   #",
        'S' => " #####     ###     ##### ",
        'T' => "#####  #    #    #    #  ",
        'V' => "#   ##   ##   # # #   #  ",
        _ => ""
    };
}
