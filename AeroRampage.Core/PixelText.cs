using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace AeroRampage;

/// <summary>Draws text from blocks, so no font files are needed. Lower case shows as capitals.</summary>
public static class PixelText
{
    private const int GlyphWidth = 5;
    private const int GlyphHeight = 5;

    /// <param name="block">The size of one dot of a letter.</param>
    public static void Draw(SpriteBatch spriteBatch, Texture2D pixel, string text,
        int left, int top, int block, Color color)
    {
        for (var i = 0; i < text.Length; i++)
        {
            var glyph = Glyph(char.ToUpperInvariant(text[i]));
            for (var cell = 0; cell < glyph.Length; cell++)
            {
                if (glyph[cell] != '#') continue;
                // One empty column between letters.
                var x = left + (i * (GlyphWidth + 1) + cell % GlyphWidth) * block;
                var y = top + cell / GlyphWidth * block;
                spriteBatch.Draw(pixel, new Rectangle(x, y, block, block), color);
            }
        }
    }

    public static void DrawCentered(SpriteBatch spriteBatch, Texture2D pixel, string text,
        int centerX, int top, int block, Color color) =>
        Draw(spriteBatch, pixel, text,
            centerX - (text.Length * (GlyphWidth + 1) - 1) * block / 2, top, block, color);

    // Anything not listed is blank.
    private static string Glyph(char letter) => letter switch
    {
        'A' => " ### #   #######   ##   #",
        'B' => "#### #   ##### #   ##### ",
        'C' => " #####    #    #     ####",
        'D' => "#### #   ##   ##   ##### ",
        'E' => "######    #### #    #####",
        'F' => "######    #### #    #    ",
        'G' => " ### #    #  ###   # ### ",
        'H' => "#   ##   #######   ##   #",
        'I' => "#####  #    #    #  #####",
        'J' => "  ###   #    # #  #  ##  ",
        'K' => "#   ##  # ###  #  # #   #",
        'L' => "#    #    #    #    #####",
        'M' => "#   ### ### # ##   ##   #",
        'N' => "#   ###  ## # ##  ###   #",
        'O' => " ### #   ##   ##   # ### ",
        'P' => "#### #   ##### #    #    ",
        'Q' => " ### #   ## # ##  #  ## #",
        'R' => "#### #   ##### #  # #   #",
        'S' => " #####     ###     ##### ",
        'T' => "#####  #    #    #    #  ",
        'U' => "#   ##   ##   ##   # ### ",
        'V' => "#   ##   ##   # # #   #  ",
        'W' => "#   ##   ## # ### ###   #",
        'X' => "#   # # #   #   # # #   #",
        'Y' => "#   # # #   #    #    #  ",
        'Z' => "#####   #   #   #   #####",
        '0' => " ### #  ### # ###  # ### ",
        '1' => "  #   ##    #    #   ### ",
        '2' => "####     # ### #    #####",
        '3' => "####     # ###     ##### ",
        '4' => "#  # #  # #####   #    # ",
        '5' => "######    ####     ##### ",
        '6' => " ### #    #### #   # ### ",
        '7' => "#####    #   #   #    #  ",
        '8' => " ### #   # ### #   # ### ",
        '9' => " ### #   # ####    # ### ",
        ':' => "       #         #       ",
        '/' => "    #   #   #   #   #    ",
        _ => ""
    };
}
