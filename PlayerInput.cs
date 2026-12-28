using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace AeroRampage;

/// <summary>Turns keyboard and gamepad into game actions, so touch can be added later.</summary>
public static class PlayerInput
{
    public static Vector2 Move()
    {
        var keys = Keyboard.GetState();
        var pad = GamePad.GetState(PlayerIndex.One);
        var move = new Vector2(pad.ThumbSticks.Left.X, -pad.ThumbSticks.Left.Y);

        if (keys.IsKeyDown(Keys.Left) || keys.IsKeyDown(Keys.A)) move.X -= 1;
        if (keys.IsKeyDown(Keys.Right) || keys.IsKeyDown(Keys.D)) move.X += 1;
        if (keys.IsKeyDown(Keys.Up) || keys.IsKeyDown(Keys.W)) move.Y -= 1;
        if (keys.IsKeyDown(Keys.Down) || keys.IsKeyDown(Keys.S)) move.Y += 1;

        // Stop diagonals from being faster than straight lines.
        if (move.LengthSquared() > 1) move.Normalize();
        return move;
    }

    public static bool Fire()
    {
        var keys = Keyboard.GetState();
        return keys.IsKeyDown(Keys.Space) ||
               GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed;
    }

    public static bool Restart() =>
        Keyboard.GetState().IsKeyDown(Keys.Enter) ||
        GamePad.GetState(PlayerIndex.One).Buttons.Start == ButtonState.Pressed;

    public static bool Quit() =>
        Keyboard.GetState().IsKeyDown(Keys.Escape) ||
        GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed;
}
