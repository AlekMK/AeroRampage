using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace AeroRampage;

/// <summary>Draws "GAME OVER" from blocks, so no font files are needed yet.</summary>
public static class PixelText
{
    private static readonly string[] GameOverRows =
    {
        " ###   ###  #   # #####      ###  #   # ##### #### ",
        "#     #   # ## ## #         #   # #   # #     #   #",
        "#  ## ##### # # # ####      #   # #   # ####  #### ",
        "#   # #   # #   # #         #   #  # #  #     #  # ",
        " ###  #   # #   # #####      ###    #   ##### #   #",
    };

    public static void DrawGameOver(SpriteBatch spriteBatch, Texture2D pixel,
        int screenWidth, int screenHeight)
    {
        const int block = 6;
        var left = (screenWidth - GameOverRows[0].Length * block) / 2;
        var top = (screenHeight - GameOverRows.Length * block) / 2;

        for (var row = 0; row < GameOverRows.Length; row++)
        for (var column = 0; column < GameOverRows[row].Length; column++)
        {
            if (GameOverRows[row][column] != '#') continue;
            spriteBatch.Draw(pixel,
                new Rectangle(left + column * block, top + row * block, block, block),
                Color.White);
        }
    }
}
