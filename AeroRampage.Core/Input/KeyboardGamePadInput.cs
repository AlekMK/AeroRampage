using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace AeroRampage.Input;

/// <summary>One gamepad, optionally combined with the keyboard.</summary>
public class KeyboardGamePadInput : IPlayerInput
{
    private readonly PlayerIndex _gamePad;
    private readonly bool _useKeyboard;

    public KeyboardGamePadInput(PlayerIndex gamePad, bool useKeyboard)
    {
        _gamePad = gamePad;
        _useKeyboard = useKeyboard;
    }

    public Vector2 Move()
    {
        var stick = GamePad.GetState(_gamePad).ThumbSticks.Left;
        var move = new Vector2(stick.X, -stick.Y);

        if (_useKeyboard)
        {
            var keys = Keyboard.GetState();
            if (keys.IsKeyDown(Keys.Left) || keys.IsKeyDown(Keys.A)) move.X -= 1;
            if (keys.IsKeyDown(Keys.Right) || keys.IsKeyDown(Keys.D)) move.X += 1;
            if (keys.IsKeyDown(Keys.Up) || keys.IsKeyDown(Keys.W)) move.Y -= 1;
            if (keys.IsKeyDown(Keys.Down) || keys.IsKeyDown(Keys.S)) move.Y += 1;
        }

        // Stop diagonals from being faster than straight lines.
        if (move.LengthSquared() > 1) move.Normalize();
        return move;
    }

    public bool Fire() =>
        (_useKeyboard && Keyboard.GetState().IsKeyDown(Keys.Space)) ||
        GamePad.GetState(_gamePad).Buttons.A == ButtonState.Pressed;
}
