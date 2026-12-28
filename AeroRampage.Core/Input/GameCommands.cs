using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace AeroRampage.Input;

/// <summary>Commands that apply to the whole game, not to one player.</summary>
public static class GameCommands
{
    public static bool Restart() =>
        Keyboard.GetState().IsKeyDown(Keys.Enter) ||
        GamePad.GetState(PlayerIndex.One).Buttons.Start == ButtonState.Pressed;

    public static bool Quit() =>
        Keyboard.GetState().IsKeyDown(Keys.Escape) ||
        GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed;
}
